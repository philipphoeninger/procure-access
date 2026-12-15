// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, computed, DestroyRef, effect, inject, input, model, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatRadioModule } from '@angular/material/radio';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { debounceTime } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { TextKey } from '@app/core/errors/error-summary-item';
import { IDENTITY_MATCH_NAME_MIN_LENGTH, ProductIdentityMatch } from '@app/features/directory/models/directory';
import { DirectoryApiService } from '@app/features/directory/services/api/directory-api.service';
import { pluralKey } from '@app/shared/pipes/translate-plural.pipe';

/** The pause in typing after which the field asks for matches, as S55 step 1. */
const SEARCH_DEBOUNCE_MS = 400;

/** How often the number of matches is read out while typing (Handoff §3.4). */
const RESULTS_THROTTLE_MS = 1000;

/**
 * One product search of the merge on S81 (R-ADM-02, UX copy U249; S8-23): a text field, whose
 * question stands above it as a `<label>` (it names a product and wraps), and, from
 * three characters on, the stored products the identity resolver offers for it (SPEC §8.22 — also
 * products without an entry, never a merged one) as radio buttons under the legend
 * `admin.merge.matches`, each with its name, `candidate.vendorLine` and website, as S55 step 1. No
 * match: `directory.results.zero`. The number of matches is announced (`directory.results`).
 *
 * `exclude` leaves one product out (the duplicate in the target search); a chosen product that is
 * not offered again is no longer chosen. `error` is the field error of the merge form
 * (`errors.field.requiredChoice`): under the legend, or under the field while no match is shown.
 * {@link focusId} is the element the error summary links to. A failed search is the error
 * interceptor's (`errors.rateLimit` for the limit of §7.3) and shows no result.
 *
 * @spec docs/SPEC_v2.md R-ADM-02, §8.22, §8.31; docs/design_handoff_procureaccess_v1.md §5.3
 * @invariants A11Y-01, A11Y-09
 */
@Component({
  selector: 'pa-product-choice',
  imports: [MatFormFieldModule, MatInputModule, MatRadioModule, ReactiveFormsModule, TranslatePipe],
  templateUrl: './product-choice.html',
  styleUrl: './product-choice.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProductChoice {
  /** The visible label of the field, translated; above the field, so that a long one wraps. */
  readonly label = input.required<string>();
  /** The start of every id of this search; unique on the page. */
  readonly idPrefix = input.required<string>();
  /** A product that is never offered (the duplicate, in the target search). */
  readonly exclude = input<string | null>(null);
  /** The field error of the form, or null. */
  readonly error = input<TextKey | null>(null);
  /** The chosen product, or null. */
  readonly chosen = model<ProductIdentityMatch | null>(null);

  private readonly api = inject(DirectoryApiService);
  private readonly announcer = inject(A11yAnnouncerService);
  private readonly translate = inject(TranslateService);
  private destroyed = false;
  private searchNumber = 0;

  protected readonly query = new FormControl('', { nonNullable: true });
  /** The matches of the last search; null before a search of at least three characters. */
  private readonly found = signal<ProductIdentityMatch[] | null>(null);
  protected readonly searched = computed(() => this.found() !== null);
  protected readonly matches = computed(() => (this.found() ?? []).filter((match) => match.id !== this.exclude()));

  protected readonly inputId = computed(() => `${this.idPrefix()}-query`);
  protected readonly errorId = computed(() => `${this.idPrefix()}-error`);
  protected readonly groupName = computed(() => `${this.idPrefix()}-matches`);

  /** The element the error summary links to: the first match, or the field without one. */
  readonly focusId = computed(() => {
    const first = this.matches()[0];
    return first ? this.optionId(first.id) : this.inputId();
  });

  constructor() {
    inject(DestroyRef).onDestroy(() => (this.destroyed = true));
    this.query.valueChanges.pipe(debounceTime(SEARCH_DEBOUNCE_MS), takeUntilDestroyed()).subscribe((text) => void this.search(text));
    // A chosen product that the search no longer offers is not chosen any more
    effect(() => {
      const chosen = this.chosen();
      if (chosen !== null && this.searched() && !this.matches().some((match) => match.id === chosen.id)) this.chosen.set(null);
    });
  }

  /** Empties the field, the matches and the choice (after a merge). */
  reset(): void {
    this.searchNumber++;
    this.query.setValue('', { emitEvent: false });
    this.found.set(null);
    this.chosen.set(null);
  }

  protected optionId(productId: string): string {
    return `${this.idPrefix()}-option-${productId}`;
  }

  protected vendorLine(vendor: string | null): string | null {
    return vendor ? (this.translate.instant('candidate.vendorLine', { vendor }) as string) : null;
  }

  protected choose(productId: string): void {
    this.chosen.set(this.matches().find((match) => match.id === productId) ?? null);
  }

  private async search(text: string): Promise<void> {
    const number = ++this.searchNumber;
    const name = text.trim();
    if (name.length < IDENTITY_MATCH_NAME_MIN_LENGTH) {
      this.found.set(null);
      return;
    }
    let matches: ProductIdentityMatch[];
    try {
      matches = await this.api.identityMatches(name, null);
    } catch {
      // The error interceptor shows the failure (errors.rateLimit, S80); no result, not „Kein Produkt gefunden.“
      if (!this.destroyed && number === this.searchNumber) this.found.set(null);
      return;
    }
    if (this.destroyed || number !== this.searchNumber) return;
    this.found.set(matches);
    const count = this.matches().length;
    void this.announcer.announce(
      pluralKey(this.translate, 'directory.results', count),
      { count },
      { throttleMs: RESULTS_THROTTLE_MS, throttleKey: `${this.idPrefix()}-results` },
    );
  }
}
