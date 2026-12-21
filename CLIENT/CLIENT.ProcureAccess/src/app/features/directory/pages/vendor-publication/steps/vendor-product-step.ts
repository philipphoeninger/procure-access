// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { DOCUMENT } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, DestroyRef, inject, input, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { AbstractControl, FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatAutocompleteModule, MatAutocompleteSelectedEvent } from '@angular/material/autocomplete';
import { MatButtonModule } from '@angular/material/button';
import { ErrorStateMatcher } from '@angular/material/core';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatRadioModule } from '@angular/material/radio';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { debounceTime } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { ErrorSummaryItem, TextKey } from '@app/core/errors/error-summary-item';
import { FilterOptionCheckbox } from '@app/features/configurator/components/filter-option/filter-option';
import { APP_TYPE_HINT_KEYS, FilterOptionsLayers, UseCaseOption } from '@app/features/configurator/models/filter-options';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';
import { exclusionReasonLines, ReasonLine } from '@app/features/configurator/state/selection-rules';
import { ErrorSummary } from '@app/shared/components/error-summary/error-summary';
import { Notice } from '@app/shared/components/notice/notice';
import { pluralKey } from '@app/shared/pipes/translate-plural.pipe';

import { IDENTITY_MATCH_NAME_MIN_LENGTH } from '../../../models/directory';
import { VENDOR_PRODUCT_LIMITS } from '../../../models/vendor-publication';
import { DirectoryApiService } from '../../../services/api/directory-api.service';
import { VendorDraft } from '../vendor-draft';
import { availableIds, filterOptionsFor, NEW_PRODUCT } from '../vendor-publication-rules';

/** The matches are read when typing pauses this long (the server allows 30 reads a minute, SPEC §7.3). */
const MATCH_DEBOUNCE_MS = 400;

type TextField = 'name' | 'vendor' | 'website';

const LABELS: Readonly<Record<TextField, string>> = {
  name: 'vendor.step1.search',
  vendor: 'vendor.step1.vendorName',
  website: 'vendor.step1.website',
};

function normalize(text: string): string {
  return text.trim().toLocaleLowerCase('de');
}

/**
 * Step 1 „Produkt“ of S55 (SPEC R-VEN-02; Handoff §5.1 S55; Figma S55-1 `2145:3653`), in the
 * order of UX copy U57:
 *
 * - „Produktname“; from three characters the matches of the shared resolver (SPEC §8.22, the same
 *   source as S35 and S33) appear directly below as radios, „Keines davon – … neu ins Verzeichnis
 *   aufnehmen“ last, without a preselection. Without a match the product is new.
 * - „Anbieter“ and „Webseite des Produkts“: for a new product the vendor is required and the
 *   website optional (`https://`); for a product of the directory both show its stored values read
 *   only, as the publication keeps them (SPEC §8.26, S8-17 P4).
 * - In the update mode (R-VEN-07, S8-20) the entry keeps its product: name, vendor line and
 *   website as text instead of these fields, no matches (owner decision S8-20 2 (a)).
 * - The use cases (optional, several): the chosen ones as a list of chips, each with its remove
 *   button `vendor.step1.useCases.remove`, above a searchable list (Handoff H19; not a chip grid,
 *   which may not hold the combobox, #580), before the app types, because a use case can exclude app types as in S10. The page asks the filter options
 *   once per use case and merges them; a ticked app type that becomes excluded is unticked and
 *   shows its reason (owner decision S8-19 7 (a)).
 * - The app types: a required checkbox group whose question is the `legend`; excluded types stay
 *   visible with `aria-disabled` and their reason (`pa-filter-option` of S10, CFG-02).
 * - The info notice `vendor.step1.context.hint`.
 *
 * Checked on „Weiter“ only ({@link check}), after the matches and exclusions for what was typed
 * have arrived; the error summary then takes the focus (Handoff §6.4).
 *
 * @spec docs/SPEC_v2.md R-VEN-02, §8.1, §8.22, §8.26; docs/design_handoff_procureaccess_v1.md §5.1 (S55)
 * @invariants CFG-02, API-02, A11Y-01
 */
@Component({
  selector: 'pa-vendor-product-step',
  imports: [
    ErrorSummary,
    FilterOptionCheckbox,
    MatAutocompleteModule,
    MatButtonModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatRadioModule,
    Notice,
    ReactiveFormsModule,
    TranslatePipe,
  ],
  templateUrl: './vendor-product-step.html',
  styleUrl: './vendor-step.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class VendorProductStep implements OnInit {
  private readonly directory = inject(DirectoryApiService);
  private readonly catalog = inject(CatalogApiService);
  private readonly translate = inject(TranslateService);
  private readonly announcer = inject(A11yAnnouncerService);
  private readonly document = inject(DOCUMENT);
  private readonly destroyRef = inject(DestroyRef);
  private destroyed = false;

  readonly draft = input.required<VendorDraft>();
  /** The use cases of the active release (the page's load). */
  readonly useCaseOptions = input.required<readonly UseCaseOption[]>();

  protected readonly newProduct = NEW_PRODUCT;
  protected readonly summary = signal<ErrorSummaryItem[]>([]);
  private readonly submitted = signal(false);
  /** Joins several names in a reason line („A oder B“), as S10. */
  private readonly names = new Intl.ListFormat(this.document.documentElement.lang || 'de', { type: 'disjunction' });

  protected readonly ids = {
    name: 'pa-vendor-name',
    products: 'pa-vendor-products',
    productError: 'pa-vendor-products-error',
    vendor: 'pa-vendor-vendor',
    website: 'pa-vendor-website',
    useCaseQuestion: 'pa-vendor-use-cases-question',
    useCases: 'pa-vendor-use-cases',
    appTypesHint: 'pa-vendor-app-types-hint',
    appTypesError: 'pa-vendor-app-types-error',
  };

  // The use-case field: the typed text filters the list of the use cases not chosen yet
  protected readonly useCaseSearch = new FormControl('', { nonNullable: true });
  private readonly typed = toSignal(this.useCaseSearch.valueChanges, { initialValue: '' });
  protected readonly offeredUseCases = computed(() => {
    const chosen = this.draft().useCases();
    const query = normalize(this.typed());
    return this.useCaseOptions().filter((option) => !chosen.includes(option.id) && (query === '' || normalize(option.name).includes(query)));
  });

  protected readonly appTypes = computed(() => this.draft().options()?.appTypes ?? []);
  protected readonly reasons = computed(() => {
    const join = (names: string[]) => this.names.format(names);
    return new Map<string, ReasonLine[]>(this.appTypes().map((option) => [option.id, exclusionReasonLines(option, join)]));
  });

  protected readonly productError = signal<TextKey | null>(null);
  protected readonly appTypeError = signal<TextKey | null>(null);

  /** The name the shown matches belong to, for „Keines davon – „{{name}}“ …“. */
  protected readonly matchedName = signal('');

  /** Field errors show after the first „Weiter“ (Handoff §6.4). */
  protected readonly errorState: ErrorStateMatcher = {
    isErrorState: (control) => !!control?.invalid && this.submitted(),
  };

  /** The read of the matches and of the exclusions still running, which „Weiter“ waits for. */
  private matchRead: Promise<void> | null = null;
  private matchReadNumber = 0;
  private matchReadName: string | null = null;
  private exclusionRead: Promise<void> | null = null;
  private exclusionReadNumber = 0;

  constructor() {
    this.destroyRef.onDestroy(() => (this.destroyed = true));
  }

  ngOnInit(): void {
    // The draft arrives as an input: its name control is known from here on
    this.matchedName.set(this.draft().matchedName ?? '');
    this.draft()
      .name.valueChanges.pipe(debounceTime(MATCH_DEBOUNCE_MS), takeUntilDestroyed(this.destroyRef))
      .subscribe(() => void this.readMatches());
  }

  protected message(field: TextField): TextKey | null {
    const control = this.control(field);
    if (control.hasError('required')) {
      return { key: 'errors.field.required', params: { field: this.translate.instant(LABELS[field]) as string } };
    }
    if (control.hasError('url')) return { key: 'errors.field.url' };
    if (control.hasError('maxlength')) {
      return { key: 'errors.field.maxLength', params: { max: VENDOR_PRODUCT_LIMITS[field], current: control.value.trim().length } };
    }
    return null;
  }

  protected matchVendor(vendor: string | null): TextKey | null {
    return vendor ? { key: 'candidate.vendorLine', params: { vendor } } : null;
  }

  protected productOptionId(id: string): string {
    return `${this.ids.products}-${id}`;
  }

  protected chooseProduct(id: string): void {
    this.draft().product.set(id);
    this.productError.set(null);
    this.draft().vendor.updateValueAndValidity();
  }

  protected useCaseName(id: string): string {
    return this.useCaseOptions().find((option) => option.id === id)?.name ?? id;
  }

  protected addUseCase(event: MatAutocompleteSelectedEvent): void {
    const id = event.option.value as string;
    const draft = this.draft();
    if (!draft.useCases().includes(id)) draft.useCases.set([...draft.useCases(), id]);
    this.useCaseSearch.setValue('');
    event.option.deselect();
    void this.readExclusions();
  }

  protected removeUseCase(id: string): void {
    const draft = this.draft();
    draft.useCases.set(draft.useCases().filter((chosen) => chosen !== id));
    // The chip and its button are gone: the focus goes to the field, which stays
    this.document.getElementById(this.ids.useCases)?.focus();
    void this.readExclusions();
  }

  protected appTypeChecked(id: string): boolean {
    return this.draft().appTypes().includes(id);
  }

  protected appTypeHintKey(id: string): string | null {
    return APP_TYPE_HINT_KEYS[id] ?? null;
  }

  protected toggleAppType(id: string): void {
    const draft = this.draft();
    const option = this.appTypes().find((candidate) => candidate.id === id);
    if (option === undefined || option.excludedBy.length > 0) return;
    const chosen = draft.appTypes();
    draft.appTypes.set(chosen.includes(id) ? chosen.filter((other) => other !== id) : [...chosen, id]);
    if (this.submitted()) this.appTypeError.set(this.appTypeMessage());
  }

  /**
   * „Weiter“ of step 1: waits for the matches of the typed name and the exclusions of the chosen
   * use cases, then checks the step. Returns the lines of the error summary, empty when the step
   * is complete.
   */
  async check(): Promise<ErrorSummaryItem[]> {
    const draft = this.draft();
    // The update mode reads no matches: the entry keeps its product (SPEC §8.26)
    if (draft.fixedProduct() === null) await this.readMatches();
    if (this.exclusionRead !== null) await this.exclusionRead;
    this.submitted.set(true);
    for (const control of [draft.name, draft.vendor, draft.website]) control.updateValueAndValidity({ emitEvent: false });
    this.productError.set(this.productMessage());
    this.appTypeError.set(this.appTypeMessage());
    const lines = this.lines();
    this.summary.set(lines);
    return lines;
  }

  private typedName(): string {
    return this.draft().name.value.trim();
  }

  /**
   * Reads the matches for the typed name (SPEC §8.22). A name shorter than three characters has
   * none. A chosen match that is not offered again is no longer chosen; „Keines davon“ stays.
   * A name that is being read or was read last is not read again: the read of „Weiter“ and the one
   * after the pause in typing are one, so neither discards the other's answer.
   */
  private readMatches(): Promise<void> {
    const draft = this.draft();
    const name = this.typedName();
    if (this.matchRead !== null && this.matchReadName === name) return this.matchRead;
    if (this.matchRead === null && draft.matchedName === name) return Promise.resolve();
    this.matchReadName = name;
    const number = ++this.matchReadNumber;
    const read = (async () => {
      let matches: Awaited<ReturnType<DirectoryApiService['identityMatches']>> = [];
      if (name.length >= IDENTITY_MATCH_NAME_MIN_LENGTH && name.length <= VENDOR_PRODUCT_LIMITS.name) {
        try {
          matches = await this.directory.identityMatches(name, null);
        } catch {
          // The error interceptor shows the failure; the step goes on as if there were no match
          matches = [];
        }
      }
      if (this.destroyed || number !== this.matchReadNumber) return;
      draft.matches.set(matches);
      draft.matchedName = name;
      this.matchedName.set(name);
      const product = draft.product();
      if (product !== null && product !== NEW_PRODUCT && !matches.some((match) => match.id === product)) draft.product.set(null);
      if (matches.length === 0) draft.product.set(null);
      draft.vendor.updateValueAndValidity({ emitEvent: false });
      if (this.submitted()) this.productError.set(this.productMessage());
    })();
    this.matchRead = read;
    void read.finally(() => {
      if (this.matchRead === read) this.matchRead = null;
    });
    return read;
  }

  /**
   * Reads the exclusions of the chosen use cases: one filter-options answer per use case (S10
   * takes one), merged; without a use case one answer without it. Ticked app types that are now
   * excluded are unticked (owner decision S8-19 7 (a)) and that is announced (`vendor.step1.appTypes.reset`, O-S9-2).
   */
  private readExclusions(): Promise<void> {
    const draft = this.draft();
    const useCases = draft.useCases();
    const number = ++this.exclusionReadNumber;
    const read = (async () => {
      let options: FilterOptionsLayers;
      try {
        options = await filterOptionsFor(this.catalog, useCases, []);
      } catch {
        // The error interceptor shows the failure; the exclusions stay as they were
        return;
      }
      if (this.destroyed || number !== this.exclusionReadNumber) return;
      draft.options.set(options);
      const ticked = draft.appTypes();
      const kept = availableIds(ticked, options.appTypes);
      draft.appTypes.set(kept);
      // The reason line under the unticked type is not read out: say that it changed (TD-115)
      const unticked = ticked.length - kept.length;
      if (unticked > 0) void this.announcer.announce(pluralKey(this.translate, 'vendor.step1.appTypes.reset', unticked), { count: unticked });
    })();
    this.exclusionRead = read;
    void read.finally(() => {
      if (this.exclusionRead === read) this.exclusionRead = null;
    });
    return read;
  }

  private control(field: TextField): FormControl<string> {
    return this.draft()[field];
  }

  private productMessage(): TextKey | null {
    const draft = this.draft();
    return draft.fixedProduct() === null && draft.matches().length > 0 && draft.product() === null ? { key: 'errors.field.requiredChoice' } : null;
  }

  private appTypeMessage(): TextKey | null {
    return this.draft().appTypes().length === 0 ? { key: 'vendor.step1.appTypes.error' } : null;
  }

  /** The lines of the error summary in the order of the step. */
  private lines(): ErrorSummaryItem[] {
    const draft = this.draft();
    const lines: ErrorSummaryItem[] = [];
    const text = (field: TextField, id: string, control: AbstractControl) => {
      const message = this.message(field);
      if (message !== null && control.invalid) lines.push({ message, field: { id, labelKey: LABELS[field] } });
    };
    // The update mode shows the product as text: nothing of it to check
    if (draft.fixedProduct() !== null) {
      const appTypes = this.appTypeError();
      if (appTypes !== null) lines.push(this.appTypeLine(appTypes));
      return lines;
    }
    text('name', this.ids.name, draft.name);
    const product = this.productError();
    if (product !== null) {
      const first = draft.matches()[0];
      lines.push({ message: product, field: { id: `${this.productOptionId(first.id)}-input`, labelKey: 'vendor.step1.name' } });
    }
    if (draft.isNew()) {
      text('vendor', this.ids.vendor, draft.vendor);
      text('website', this.ids.website, draft.website);
    }
    const appTypes = this.appTypeError();
    if (appTypes !== null) lines.push(this.appTypeLine(appTypes));
    return lines;
  }

  /** The message names the group: the line is the message alone (as the consent of S51). */
  private appTypeLine(message: TextKey): ErrorSummaryItem {
    const first = this.appTypes().find((option) => option.excludedBy.length === 0) ?? this.appTypes()[0];
    return { message, field: { id: `pa-vendor-app-type-${first?.id ?? ''}-input` } };
  }
}
