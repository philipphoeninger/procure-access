// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { DOCUMENT, NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, DestroyRef, effect, ElementRef, inject, signal, untracked, viewChild } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatAutocompleteModule, MatAutocompleteTrigger } from '@angular/material/autocomplete';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorIntl, MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatSelectModule } from '@angular/material/select';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { debounceTime, Subject } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { FilterOption, FilterOptionsLayers, UseCaseOption } from '@app/features/configurator/models/filter-options';
import { exclusionReasonLines, ReasonLine } from '@app/features/configurator/state/selection-rules';
import { injectWideLayout } from '@app/layout/shell/wide-layout';
import { ErrorPage } from '@app/pages/error/error-page';
import { AdviceNote } from '@app/shared/components/advice-note/advice-note';
import { Notice } from '@app/shared/components/notice/notice';
import { TranslatedPaginatorIntl } from '@app/shared/paginator/translated-paginator-intl';
import { pluralKey, TranslatePluralPipe } from '@app/shared/pipes/translate-plural.pipe';

import { ProductResult } from '../../components/product-result/product-result';
import {
  DIRECTORY_PAGE_SIZE,
  DIRECTORY_SORTS,
  DIRECTORY_TEST_KINDS,
  DirectoryQuery,
  DirectorySort,
  DirectoryTestKind,
  RESULTS_ANNOUNCEMENT_THROTTLE_MS,
  SEARCH_DEBOUNCE_MS,
  SEARCH_MAX_LENGTH,
} from '../../models/directory';
import { PRODUCT_REQUEST_PATH } from '../../models/product-request';
import { activeFilterCount, channelOf, paramsFromQuery, queryFromParams, sameQuery } from '../../state/directory-query';

/** One option of the multi-selects „Anwendungstyp“ and „Prüfverfahren“. */
export interface FilterChoice {
  /** The value of the option: a catalog id, or `kind:other` / `kind:own` for the two test kinds. */
  value: string;
  name: string;
  /** Why the option is excluded (`criteria.select.excluded.*`); empty = available. */
  reasons: ReasonLine[];
}

/** A lower filter a higher one made invalid, for `directory.filter.reset` (R-DIR-02). */
interface FilterReset {
  filterKey: 'directory.filter.appType' | 'directory.filter.testType';
  /** The names of the higher values that exclude the dropped ones. */
  higher: string[];
}

/** The query as the catalog allows it, and what was dropped from it. */
interface CheckedQuery {
  query: DirectoryQuery;
  resets: FilterReset[];
}

const KIND_PREFIX = 'kind:';
/** 840 px of Handoff §2.2 at the default font size. */
const CONTAINER_WIDE_REM = 52.5;
const MATCHES_THROTTLE_MS = 1000;

/**
 * S40 „Produktverzeichnis“ at `/produkte` (R-DIR-01 – R-DIR-07; Handoff §5.1 S40, §2.2 „Filters
 * (S40)“; UX copy §5.10), public, reached from „Produkte“ in the header and on the start page.
 *
 * - **The URL query is the state** (R-DIR-03): every change the user makes writes it — a filter,
 *   the sort or the page as a new history entry, the search text in place of the current one —
 *   and the page searches for whatever the URL holds, so a reload, a shared link and the back
 *   button show the same results. Values the active release does not offer are dropped first.
 * - The search text is sent 300 ms after the last keystroke (Enter at once), and every search
 *   cancels the one still running (`withDirectory()`, R-DIR-01).
 * - Filters in layer order (R-DIR-02): „Verwendungszweck“ (searchable, single; the clear button
 *   removes it), „Anwendungstyp“ and „Prüfverfahren“ (multi; the catalog procedures plus „Andere
 *   Prüfung“ and „Eigene Prüfung …“), „Herkunft der Angaben“ (both or none checked = both).
 *   „Mit Konformitätsbericht“ is left out until `ConformanceReport` exists (SPEC v2.76-2, O-33).
 *   Excluded values show their reason as in S10 and cannot be chosen; a higher filter that
 *   makes chosen lower values invalid removes them and announces `directory.filter.reset`.
 * - Below 840 px of container width the filters and the sort sit in the disclosure
 *   „Filter und Sortierung (n aktiv)“ (closed at first); from 840 px they are one open row and
 *   the sort stands next to the count (Figma `2053:2051`). Below 600 px the fields have no hint;
 *   `directory.filter.hint.mobile` stands in the disclosure instead (UX copy U31).
 * - `directory.results` is shown and announced (polite, at most once a second); a changed sort
 *   announces `directory.sort.updated`, a page change only the paginator's range. One info notice:
 *   `directory.results.orderNote`, after `directory.results.useCaseNote` while a use case is
 *   filtered (S40-V). Results are `pa-product-result` cards; `mat-paginator` only above 20.
 * - No result: `directory.empty` and the link „Produkt vorschlagen“ to S52 (R-CTR-04; owner decisions
 *   S7-26 2 (a), S8-16 7 (a)), which asks a signed-out user to sign in first; below it
 *   `pa-advice-note` while the advice address is configured (R-ADV-01, S9-20).
 *   A failed search shows the S80 server text in place.
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2134-2905
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2053-2051
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2142-3850 (use case selected)
 * @spec docs/SPEC_v2.md R-DIR-01 – R-DIR-07; docs/design_handoff_procureaccess_v1.md §5.1 S40, §2.2
 * @invariants DIR-01, DIR-02 (the client sends only what the server checks), A11Y-09
 */
@Component({
  selector: 'pa-product-search',
  imports: [
    AdviceNote,
    ErrorPage,
    MatAutocompleteModule,
    MatButtonModule,
    MatCheckboxModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatPaginatorModule,
    MatSelectModule,
    NgTemplateOutlet,
    Notice,
    ProductResult,
    ReactiveFormsModule,
    RouterLink,
    TranslatePipe,
    TranslatePluralPipe,
  ],
  providers: [{ provide: MatPaginatorIntl, useClass: TranslatedPaginatorIntl }],
  templateUrl: './product-search.html',
  styleUrl: './product-search.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '[class.pa-product-search--wide]': 'containerWide()' },
})
export class ProductSearch {
  private readonly store = inject(ProcureAccessStore);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly announcer = inject(A11yAnnouncerService);
  private readonly translate = inject(TranslateService);
  private readonly document = inject(DOCUMENT);
  private readonly language = this.document.documentElement.lang || 'de';
  /** Joins the names of the values that exclude an option („A oder B“, as S10). */
  private readonly alternatives = new Intl.ListFormat(this.language, { type: 'disjunction' });
  /** Joins the higher values a reset names. */
  private readonly together = new Intl.ListFormat(this.language, { type: 'conjunction' });
  /** S52 from the empty state (R-CTR-04). */
  protected readonly productRequestLink = `/${PRODUCT_REQUEST_PATH}`;

  protected readonly wide = injectWideLayout();
  /**
   * The page is at least 840 px (52.5rem) wide: the filters are one open row and the sort stands
   * next to the count (Handoff §2.2, a container breakpoint). Measured on the page itself; without
   * `ResizeObserver` the 600 px viewport breakpoint stands in.
   */
  protected readonly containerWide = signal(this.wide());
  protected readonly sorts = DIRECTORY_SORTS;
  protected readonly pageSize = DIRECTORY_PAGE_SIZE;
  protected readonly searchMaxLength = SEARCH_MAX_LENGTH;
  protected readonly filtersId = 'pa-product-search-filters';

  private readonly useCaseInput = viewChild<ElementRef<HTMLInputElement>>('useCaseInput');
  private readonly useCaseTrigger = viewChild(MatAutocompleteTrigger);

  /** The query the URL holds, as the page reads it. */
  private readonly urlQuery = computed(() => queryFromParams(this.params()));
  private readonly params = toSignal(this.route.queryParams, { initialValue: this.route.snapshot.queryParams });

  /** The query the page shows: the URL's, once checked against the catalog. */
  protected readonly query = signal<DirectoryQuery | null>(null);

  protected readonly searchField = new FormControl('', { nonNullable: true });
  protected readonly useCaseField = new FormControl<string | UseCaseOption>('', { nonNullable: true });
  protected readonly useCaseFocused = signal(false);
  private readonly typedUseCase = signal('');
  /** „Herkunft der Angaben“ as checked; both or none mean every channel. */
  protected readonly vendorChecked = signal(true);
  protected readonly independentChecked = signal(true);
  protected readonly filtersOpen = signal(false);

  private readonly directory = computed(() => this.store.directory());
  private readonly options = computed<FilterOptionsLayers | null>(() =>
    this.directory().optionsStatus === 'loaded' ? this.directory().options : null,
  );
  /** Without an active release (or its options) the page offers no catalog filter. */
  protected readonly catalogFilters = computed(() => this.options() !== null);

  protected readonly status = computed(() => this.directory().status);
  /** The answer to the query shown; the previous one stays while the next loads. */
  protected readonly result = computed(() => this.directory().result);
  protected readonly total = computed(() => this.result()?.total ?? 0);

  protected readonly useCases = computed(() => this.options()?.useCases ?? []);
  protected readonly useCaseMatches = computed(() => {
    const typed = normalize(this.typedUseCase());
    return typed === '' ? this.useCases() : this.useCases().filter((useCase) => normalize(useCase.name).includes(typed));
  });
  /** The use case filtered by the query shown, with its name. */
  protected readonly chosenUseCase = computed(() => {
    const id = this.query()?.useCase;
    return id === undefined ? null : (this.useCases().find((useCase) => useCase.id === id) ?? null);
  });
  /** The use-case name the results and the notice name; only while the results answer it. */
  protected readonly resultUseCase = computed(() => {
    const shown = this.directory().query;
    return shown?.useCase === undefined ? null : (this.useCases().find((useCase) => useCase.id === shown.useCase)?.name ?? null);
  });

  protected readonly appTypeChoices = computed<FilterChoice[]>(() =>
    (this.options()?.appTypes ?? []).map((appType) => ({
      value: appType.id,
      name: appType.name,
      reasons: this.reasonsOf(appType),
    })),
  );
  protected readonly testTypeChoices = computed<FilterChoice[]>(() => [
    ...(this.options()?.testTypes ?? []).map((testType) => ({
      value: testType.id,
      name: testType.name,
      reasons: this.reasonsOf(testType),
    })),
    ...DIRECTORY_TEST_KINDS.map((kind) => ({
      value: `${KIND_PREFIX}${kind}`,
      name: this.translate.instant(`testType.${kind}`) as string,
      reasons: [],
    })),
  ]);
  protected readonly appTypeValue = computed(() => this.query()?.appTypeIds ?? []);
  protected readonly testTypeValue = computed(() => {
    const query = this.query();
    return query === null ? [] : [...query.testTypeIds, ...query.testKinds.map((kind) => `${KIND_PREFIX}${kind}`)];
  });

  protected readonly activeFilters = computed(() => {
    const query = this.query();
    return query === null ? 0 : activeFilterCount(query);
  });
  protected readonly sort = computed(() => this.query()?.sort ?? 'name');
  protected readonly pageIndex = computed(() => (this.result()?.page ?? 1) - 1);

  private readonly typedSearch = new Subject<string>();
  /** Each URL the page follows; an older one stops when a newer one comes. */
  private follows = 0;
  /** The query of the last answer the page announced. */
  private announced: DirectoryQuery | null = null;
  private destroyed = false;

  constructor() {
    const destroyRef = inject(DestroyRef);
    destroyRef.onDestroy(() => (this.destroyed = true));
    this.observeWidth(destroyRef);

    // The URL is the state (R-DIR-03): every change of it, also through the back button, is searched
    effect(() => {
      const query = this.urlQuery();
      untracked(() => void this.follow(query));
    });

    // The search text 300 ms after the last keystroke, in place of the current history entry
    this.typedSearch
      .pipe(debounceTime(SEARCH_DEBOUNCE_MS), takeUntilDestroyed(destroyRef))
      .subscribe((text) => void this.apply({ q: text }, { replaceUrl: true }));
  }

  /** Follows the page's width for {@link containerWide}; the threshold follows the root font size. */
  private observeWidth(destroyRef: DestroyRef): void {
    const window = this.document.defaultView;
    if (!window?.ResizeObserver) return;
    const host = inject<ElementRef<HTMLElement>>(ElementRef).nativeElement;
    const observer = new window.ResizeObserver(() => {
      const rem = parseFloat(window.getComputedStyle(this.document.documentElement).fontSize) || 16;
      this.containerWide.set(host.getBoundingClientRect().width >= CONTAINER_WIDE_REM * rem);
    });
    observer.observe(host);
    destroyRef.onDestroy(() => observer.disconnect());
  }

  protected onSearchInput(): void {
    this.typedSearch.next(this.searchField.value);
  }

  /** Enter sends the text at once. */
  protected onSearchEnter(event: Event): void {
    event.preventDefault();
    void this.apply({ q: this.searchField.value }, { replaceUrl: true });
  }

  protected toggleFilters(): void {
    this.filtersOpen.update((open) => !open);
  }

  // „Verwendungszweck“ (searchable, single; UX copy: empty = every use case)

  protected readonly displayUseCase = (value: string | UseCaseOption | null): string =>
    value === null || typeof value === 'string' ? (value ?? '') : value.name;

  protected readonly useCaseFieldValue = toSignal(this.useCaseField.valueChanges, { initialValue: '' });

  protected onUseCaseInput(text: string): void {
    this.typedUseCase.set(text);
    void this.announcer.announce(
      'criteria.select.step1.matches',
      { count: this.useCaseMatches().length },
      { throttleMs: MATCHES_THROTTLE_MS },
    );
  }

  protected chooseUseCase(useCase: UseCaseOption): void {
    this.typedUseCase.set('');
    void this.apply({ useCase: useCase.id });
  }

  /** „Eingabe löschen“: removes the use-case filter, the focus stays in the field. */
  protected clearUseCase(): void {
    this.useCaseField.setValue('');
    this.typedUseCase.set('');
    this.useCaseInput()?.nativeElement.focus();
    if (this.query()?.useCase !== undefined) void this.apply({ useCase: undefined });
  }

  /** Text that chose nothing does not stay; an emptied field removes the filter. */
  protected onUseCasePanelClosed(): void {
    this.typedUseCase.set('');
    // An option was just chosen: the field shows it, and the URL follows (`chooseUseCase`)
    if (typeof this.useCaseField.value !== 'string') return;
    const text = this.useCaseField.value.trim();
    if (text === '' && this.query()?.useCase !== undefined) {
      void this.apply({ useCase: undefined });
      return;
    }
    this.showUseCase();
  }

  /** On a narrow screen the field moves to the top of the visible area (Handoff §2.2, as S10). */
  protected onUseCaseFocus(): void {
    this.useCaseFocused.set(true);
    if (this.wide()) return;
    this.useCaseInput()?.nativeElement.closest('mat-form-field')?.scrollIntoView({ block: 'start' });
  }

  // „Anwendungstyp“, „Prüfverfahren“, „Herkunft der Angaben“, sort, page

  protected chooseAppTypes(values: string[]): void {
    void this.apply({ appTypeIds: values });
  }

  protected chooseTestTypes(values: string[]): void {
    const kinds = values.filter((value) => value.startsWith(KIND_PREFIX)).map((value) => value.slice(KIND_PREFIX.length) as DirectoryTestKind);
    void this.apply({ testTypeIds: values.filter((value) => !value.startsWith(KIND_PREFIX)), testKinds: kinds });
  }

  protected chooseVendor(checked: boolean): void {
    this.vendorChecked.set(checked);
    void this.apply({ channel: channelOf(checked, this.independentChecked()) });
  }

  protected chooseIndependent(checked: boolean): void {
    this.independentChecked.set(checked);
    void this.apply({ channel: channelOf(this.vendorChecked(), checked) });
  }

  protected chooseSort(sort: DirectorySort): void {
    void this.apply({ sort });
  }

  protected choosePage(event: PageEvent): void {
    void this.apply({ page: event.pageIndex + 1 });
  }

  protected sortKey(sort: DirectorySort): string {
    return `directory.sort.${sort}`;
  }

  /**
   * A change the user made: checked against the catalog, written into the URL — a new history
   * entry, the typed text in place of the current one — and each lower filter it made invalid
   * announced. Any change but the page starts at page 1.
   */
  private async apply(change: Partial<DirectoryQuery>, { replaceUrl = false } = {}): Promise<void> {
    const current = this.query() ?? this.urlQuery();
    const wanted: DirectoryQuery = { ...current, ...change, page: change.page ?? 1 };
    if ('useCase' in change && change.useCase === undefined) delete wanted.useCase;
    if ('channel' in change && change.channel === undefined) delete wanted.channel;
    const { query, resets } = await this.check(wanted);
    if (this.destroyed) return;
    for (const reset of resets) {
      void this.announcer.announce('directory.filter.reset', {
        filter: this.translate.instant(reset.filterKey) as string,
        higher: this.together.format(reset.higher),
      });
    }
    if (sameQuery(query, this.urlQuery())) {
      // The URL holds it already (the same sort chosen again): only the fields follow
      this.show(query);
      return;
    }
    await this.router.navigate([], { relativeTo: this.route, queryParams: paramsFromQuery(query), replaceUrl });
  }

  /** Searches for the query of the URL, after the values the catalog does not allow are dropped. */
  private async follow(urlQuery: DirectoryQuery): Promise<void> {
    const follow = ++this.follows;
    const { query } = await this.check(urlQuery);
    if (follow !== this.follows || this.destroyed) return;
    if (!sameQuery(query, urlQuery)) {
      // A link with values the release does not offer: the page shows what it can search for
      await this.router.navigate([], { relativeTo: this.route, queryParams: paramsFromQuery(query), replaceUrl: true });
      return;
    }
    this.show(query);

    // Signed in past the browser cache: an hour-old anonymous answer would hide the reader's own entry (TD-117)
    const answer = await this.store.searchDirectory(query, this.store.signedIn());
    if (answer === null || follow !== this.follows || this.destroyed) return;
    if (answer.items.length === 0 && answer.total > 0 && query.page > 1) {
      // A page beyond the last one (fewer results since the link was made): the last page
      const last = Math.ceil(answer.total / DIRECTORY_PAGE_SIZE);
      await this.router.navigate([], { relativeTo: this.route, queryParams: paramsFromQuery({ ...query, page: last }), replaceUrl: true });
      return;
    }
    this.announce(query, answer.total);
  }

  /**
   * A new sort is announced by its name, a new page only by the paginator's range; any other new
   * result by its count, at most once a second (R-DIR-01).
   */
  private announce(query: DirectoryQuery, total: number): void {
    const previous = this.announced;
    this.announced = query;
    if (previous !== null && sameQuery({ ...previous, page: query.page }, query)) return;
    if (previous !== null && previous.sort !== query.sort && sameQuery({ ...previous, sort: query.sort, page: query.page }, query)) {
      void this.announcer.announce('directory.sort.updated', { sort: this.translate.instant(this.sortKey(query.sort)) as string });
      return;
    }
    void this.announcer.announce(pluralKey(this.translate, 'directory.results', total), { count: total }, {
      throttleMs: RESULTS_ANNOUNCEMENT_THROTTLE_MS,
      throttleKey: 'directory.results',
    });
  }

  /** The fields show the query, without starting a search of their own. */
  private show(query: DirectoryQuery): void {
    this.query.set(query);
    if (this.searchField.value.trim() !== query.q) this.searchField.setValue(query.q, { emitEvent: false });
    if (channelOf(this.vendorChecked(), this.independentChecked()) !== query.channel) {
      this.vendorChecked.set(query.channel !== 'independent');
      this.independentChecked.set(query.channel !== 'vendorOrAuditor');
    }
    if (!this.useCaseTrigger()?.panelOpen) this.showUseCase();
  }

  private showUseCase(): void {
    const chosen = this.chosenUseCase();
    const shown = this.useCaseField.value;
    if (chosen === null ? shown !== '' : shown !== chosen) this.useCaseField.setValue(chosen ?? '');
  }

  /**
   * The query with only what the active release offers (R-DIR-02): an unknown use case, app type
   * or procedure is dropped; an app type the use case excludes, and a procedure the use case or the
   * app types exclude, are dropped and reported. Without an active release no catalog filter stays.
   * A failed read of the options keeps the query: the server checks it.
   */
  private async check(wanted: DirectoryQuery): Promise<CheckedQuery> {
    let query = wanted;
    const resets: FilterReset[] = [];
    let options = await this.store.loadDirectoryOptions({ useCase: query.useCase, appTypeIds: query.appTypeIds });
    if (options === null) {
      if (this.store.directory().optionsStatus === 'unavailable') {
        query = { ...query, appTypeIds: [], testTypeIds: [] };
        delete query.useCase;
      }
      return { query, resets };
    }

    if (query.useCase !== undefined && !options.useCases.some((useCase) => useCase.id === query.useCase)) {
      query = { ...query };
      delete query.useCase;
      options = (await this.store.loadDirectoryOptions({ appTypeIds: query.appTypeIds })) ?? options;
    }

    const appTypes = new Map(options.appTypes.map((appType) => [appType.id, appType]));
    const excludedAppTypes = query.appTypeIds.filter((id) => (appTypes.get(id)?.excludedBy.length ?? 0) > 0);
    const keptAppTypes = query.appTypeIds.filter((id) => appTypes.has(id) && !excludedAppTypes.includes(id));
    if (excludedAppTypes.length > 0) {
      resets.push({ filterKey: 'directory.filter.appType', higher: excludingNames(excludedAppTypes.map((id) => appTypes.get(id)!)) });
    }
    if (keptAppTypes.length !== query.appTypeIds.length) {
      query = { ...query, appTypeIds: keptAppTypes };
      options = (await this.store.loadDirectoryOptions({ useCase: query.useCase, appTypeIds: keptAppTypes })) ?? options;
    }

    const testTypes = new Map(options.testTypes.map((testType) => [testType.id, testType]));
    const excludedTestTypes = query.testTypeIds.filter((id) => (testTypes.get(id)?.excludedBy.length ?? 0) > 0);
    const keptTestTypes = query.testTypeIds.filter((id) => testTypes.has(id) && !excludedTestTypes.includes(id));
    if (excludedTestTypes.length > 0) {
      resets.push({ filterKey: 'directory.filter.testType', higher: excludingNames(excludedTestTypes.map((id) => testTypes.get(id)!)) });
    }
    if (keptTestTypes.length !== query.testTypeIds.length) query = { ...query, testTypeIds: keptTestTypes };
    return { query, resets };
  }

  private reasonsOf(option: FilterOption): ReasonLine[] {
    return exclusionReasonLines(option, (names) => this.alternatives.format(names));
  }
}

/** The names of the higher values that exclude the given options, each once. */
function excludingNames(options: { excludedBy: { name: string }[] }[]): string[] {
  return [...new Set(options.flatMap((option) => option.excludedBy.map((value) => value.name)))];
}

/** Case and surrounding spaces do not matter when a use case is typed (as S10). */
function normalize(text: string): string {
  return text.trim().toLocaleLowerCase('de');
}
