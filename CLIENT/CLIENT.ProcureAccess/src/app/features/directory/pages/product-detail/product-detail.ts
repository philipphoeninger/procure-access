// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { DOCUMENT } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, DestroyRef, effect, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { distinctUntilChanged, skip, Subscription } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { PageTitleStrategy } from '@app/core/a11y/page-title.strategy';
import { SnackbarService } from '@app/core/services/snackbar.service';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { PROJECT_COPY_KEYS, SavedListLabelFormat, savedListLabels } from '@app/features/configurator/models/saved-list-labels';
import { ConfiguratorApiService } from '@app/features/configurator/services/api/configurator-api.service';
import { ProjectSummary } from '@app/features/workspace/models/projects';
import { ProjectsApiService } from '@app/features/workspace/services/api/projects-api.service';
import { ErrorPage } from '@app/pages/error/error-page';
import { Breadcrumb, BreadcrumbItem } from '@app/shared/components/breadcrumb/breadcrumb';
import { Notice } from '@app/shared/components/notice/notice';
import { RatingLegend } from '@app/shared/components/rating-legend/rating-legend';
import { injectServerDay, injectServerTime } from '@app/shared/date/server-day';
import { pluralKey } from '@app/shared/pipes/translate-plural.pipe';

import { EntryCard } from '../../components/entry-card/entry-card';
import { AddToProjectDialog } from '../../dialogs/add-to-project-dialog/add-to-project-dialog';
import { EntryRow } from '../../components/entry-row/entry-row';
import { ReportCard } from '../../components/report-card/report-card';
import { DIRECTORY_PATH, productPath, reportPath } from '../../models/directory';
import { ReportPublishedState } from '../../models/experience-report';
import { ProductEntries } from '../../models/product-page';
import { DirectoryApiService } from '../../services/api/directory-api.service';
import { ProductPageLoad, ProductPageView } from './product-page-load';
import { CompareOption, compareOptions, DEFAULT_PRODUCT_SORT, offeredProjectCopies, PRODUCT_SORTS, ProductSort, sortStatements } from './product-page-rules';

/** The general notice of the error interceptor, when the projects cannot be read. */
const GENERAL_ERROR_KEY = 'ERROR.GENERIC';

/**
 * S41 · Produktseite at `/produkte/:id` (R-ENT-01 – R-ENT-08, R-ENT-10; Handoff §5.2 S41; Figma
 * desktop `2025:676`, 320 px `2039:2139`; S7-28b). Public; the results of S40 link here.
 *
 * - Above the H1 the path „Produkte › {{product}}“ (`pa-breadcrumb`). Header facts: „Anbieter: …“
 *   with „Webseite des Anbieters“ (same tab), the entry counts as on S40 (`directory.result.*`,
 *   reports only from 1, joined by „, “; UX copy U89), „Link zur Produktseite kopieren“ (R-ENT-10;
 *   announces `directory.product.linkCopied`, or shows `criteria.share.copyFailed` with the address
 *   when the browser refuses the clipboard), then the notice `directory.product.noVerdict`.
 * - Compare select (R-ENT-04) only signed in with an organisation: „Keine“, the organisation's saved
 *   lists, then the copies of its running projects (`directory.product.compare.projectCopy`; owner
 *   decision S7-28 2 (a)(i)); saved lists that share a name show the day of their last change, or day
 *   and time, after it (`criteria.saved.option`, owner decision O-S8-6, #482), and so do the copies
 *   of running projects that share a name, with the project's last change
 *   (`directory.product.compare.projectCopy.changed`, `.changed.time`; #579, S9-05). A choice reads the
 *   entries with `configurationId`, cancels a read still running, keeps the focus on the select and
 *   announces `directory.product.compare.updated` or `.off`; a failed read keeps the previous choice
 *   and entries (the error interceptor shows the failure). Anonymous: `directory.product.compare.login`;
 *   signed in without organisation: nothing.
 *   Another organisation in the header, or the sign-out, turns the comparison off. The choice is
 *   remembered in memory for S42 and for S41 opened again in this tab, never in the address (owner
 *   decision S7-29 D1 (a)); the resolver compares with it.
 * - Sort select (R-ENT-05; owner decision 3 (a)): „Zuletzt veröffentlicht“ (default) and „Name“ of
 *   the publisher, applied inside each section to entries and reports alike; announces
 *   `directory.sort.updated`. Never by matching or a count (D3).
 * - `pa-rating-legend` once, below the selects, collapsed (Handoff §4.11).
 * - Two sections with an H2 that never merge and never disappear (R-ENT-01, PRD §7): „Angaben der
 *   Anbieterseite“ and „Unabhängige Angaben“, each a `<ul>` of `pa-entry-row` with its `pa-entry-card`
 *   right after it in the same `<li>`, hidden until the row's toggle opens it (the row's
 *   `aria-controls` names it, so it stays in the DOM). An empty section keeps its H2 and shows its
 *   empty text; the independent one only when it has neither entries nor reports.
 * - Experience reports only under the H3 „Erfahrungsberichte“ with `directory.product.reports.note`,
 *   as `pa-report-card`s (E13, SIG-12, SIG-14).
 * - Each card links to S42: „Eintrag ansehen“ and K1's „Einschätzung je Kriterium anzeigen“ (S7-29).
 * - „Erfahrungsbericht schreiben“ (`directory.product.writeReport`, R-CTR-02) last in „Unabhängige
 *   Angaben“: a link to S51, which asks a signed-out user to sign in first (owner decision S8-16
 *   1 (a)). After S51 published a report it opens this page with {@link ReportPublishedState}: the
 *   notice `contribute.report.success` shows below the H1 until the page is left (6 (a)); S51
 *   announces it. Signed in, the resolver reads past the browser cache, so the report is there.
 * - „Zu einem Projekt hinzufügen“ (R-ENT-11, „Merken“; S8-21b) beside the copy button, only for an
 *   Editor or Owner of the active organisation: it reads the organisation's projects (a failed read
 *   shows the general notice) and opens {@link AddToProjectDialog} with those in the state
 *   „Laufend“, by name. After adding, the focus returns to the button and
 *   `directory.product.addToProject.done` is announced; the page stays as it is.
 * - A product without a page shows „Seite nicht gefunden“ in place, a failed read the S80 text.
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2025-676
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2039-2139 (320 px)
 * @spec docs/SPEC_v2.md R-ENT-01 – R-ENT-08, R-ENT-10, R-ENT-11; docs/design_handoff_procureaccess_v1.md §5.2 (S41)
 * @invariants SIG-04, SIG-09, SIG-11, SIG-12, SIG-14, TEN-03, A11Y-01, A11Y-09
 */
@Component({
  selector: 'pa-product-detail',
  imports: [
    Breadcrumb,
    EntryCard,
    EntryRow,
    ErrorPage,
    MatButtonModule,
    MatFormFieldModule,
    MatSelectModule,
    Notice,
    RatingLegend,
    ReportCard,
    RouterLink,
    TranslatePipe,
  ],
  templateUrl: './product-detail.html',
  styleUrl: './product-detail.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProductDetailPage {
  private readonly load = inject(ProductPageLoad);
  private readonly pageTitle = inject(PageTitleStrategy);
  private readonly store = inject(ProcureAccessStore);
  private readonly announcer = inject(A11yAnnouncerService);
  private readonly translate = inject(TranslateService);
  private readonly directoryApi = inject(DirectoryApiService);
  private readonly configuratorApi = inject(ConfiguratorApiService);
  private readonly projectsApi = inject(ProjectsApiService);
  private readonly document = inject(DOCUMENT);
  private readonly dialog = inject(MatDialog);
  private readonly snackbar = inject(SnackbarService);
  private readonly collator = new Intl.Collator('de');

  protected readonly view = signal<ProductPageView>(this.load.view);
  /** The entries shown: the public variant, or the comparison with the chosen list. */
  protected readonly entries = signal<ProductEntries | null>(this.entriesOf(this.load.view));
  protected readonly sort = signal<ProductSort>(DEFAULT_PRODUCT_SORT);
  /** The ids of the entries whose card is open. */
  protected readonly expanded = signal<ReadonlySet<string>>(new Set());
  protected readonly copyFailed = signal(false);
  /** S51 published a report just before this page opened (owner decision S8-16 6 (a)). */
  protected readonly reportPublished = signal(
    (inject(Router).currentNavigation()?.extras.state as ReportPublishedState | undefined)?.reportPublished === true,
  );

  /** The lists the compare select offers after „Keine“ (R-ENT-04). */
  protected readonly options = signal<readonly CompareOption[]>([]);
  /** The text of each option by list id: the name, with the change when names collide — saved lists (O-S8-6) and project copies (#579). */
  private listLabels = new Map<string, string>();
  private readonly labelFormat: SavedListLabelFormat = {
    day: injectServerDay(),
    time: injectServerTime(),
    translate: (key, params) => this.translate.instant(key, params) as string,
  };
  /** The chosen list; null for „Keine“. The resolver may have compared with the remembered one. */
  protected readonly compared = signal<string | null>(this.comparedOf(this.load.view));
  /** The organisation the shown comparison belongs to. */
  private comparedIn: string | null = this.compared() === null ? null : (this.store.activeOrganization()?.id ?? null);
  private comparing: Subscription | null = null;
  /** The page was left while the projects were read: no dialog over the next page. */
  private destroyed = false;

  protected readonly sorts = PRODUCT_SORTS;

  protected readonly product = computed(() => {
    const view = this.view();
    return view.kind === 'product' ? view.product : null;
  });

  /** Signed in with an organisation: the compare select; anonymous: its hint; else nothing. */
  protected readonly compareState = computed<'select' | 'login' | 'none'>(() => {
    if (!this.store.signedIn()) return 'login';
    return this.store.activeOrganization() === null ? 'none' : 'select';
  });

  /** „Zu einem Projekt hinzufügen“: Editor or Owner of the active organisation (R-ENT-11). */
  protected readonly canAddToProject = computed(() => {
    const role = this.store.signedIn() ? this.store.activeOrganization()?.role : undefined;
    return role === 'owner' || role === 'editor';
  });

  protected readonly vendorEntries = computed(() =>
    sortStatements(this.entries()?.entries.filter((entry) => entry.channel === 'vendorOrAuditor') ?? [], this.sort(), this.collator),
  );
  protected readonly independentEntries = computed(() =>
    sortStatements(this.entries()?.entries.filter((entry) => entry.channel === 'independent') ?? [], this.sort(), this.collator),
  );
  protected readonly reports = computed(() => sortStatements(this.entries()?.experienceReports ?? [], this.sort(), this.collator));

  /** S51 for this product (R-CTR-02). */
  protected readonly reportLink = computed(() => {
    const product = this.product();
    return product === null ? null : reportPath(product.id);
  });

  protected readonly breadcrumb = computed<BreadcrumbItem[]>(() => [
    { label: this.translate.instant('shell.nav.directory') as string, link: `/${DIRECTORY_PATH}` },
    { label: this.product()?.name ?? '' },
  ]);

  /**
   * „1 Eintrag der Anbieterseite, 2 unabhängige Einträge, 1 Erfahrungsbericht“: the counts of S40,
   * one key each with its plural forms, reports only from 1, joined by „, “ (UX copy U88, U89).
   */
  protected readonly counts = computed(() => {
    const product = this.product();
    if (product === null) return '';
    const count = (key: string, value: number) => this.translate.instant(pluralKey(this.translate, key, value), { count: value }) as string;
    return [
      count('directory.result.vendorEntries', product.vendorEntryCount),
      count('directory.result.independentEntries', product.independentEntryCount),
      ...(product.reportCount > 0 ? [count('directory.result.reports', product.reportCount)] : []),
    ].join(', ');
  });

  /** The public address of the product (R-ENT-10). */
  protected readonly address = computed(() => {
    const product = this.product();
    return product === null ? '' : `${this.document.location.origin}${productPath(product.id)}`;
  });

  constructor() {
    const destroyRef = inject(DestroyRef);
    destroyRef.onDestroy(() => {
      this.comparing?.unsubscribe();
      this.destroyed = true;
    });

    // Angular keeps the page when only the id changes: take the view the resolver loaded again.
    inject(ActivatedRoute)
      .paramMap.pipe(skip(1), takeUntilDestroyed())
      .subscribe(() => this.reset());

    // The compare select belongs to the active organisation: another one (or none) offers its own
    // lists and turns a comparison with the previous one's list off.
    toObservable(computed(() => (this.compareState() === 'select' ? (this.store.activeOrganization()?.id ?? null) : null)))
      .pipe(distinctUntilChanged(), takeUntilDestroyed())
      .subscribe((organizationId) => {
        if (this.compared() !== null && organizationId !== this.comparedIn) {
          this.store.forgetComparison();
          this.choose(null, false);
        }
        this.options.set([]);
        if (organizationId !== null) void this.loadOptions(organizationId);
      });

    // The route change clears the title state; the name is known from the resolver.
    effect(() => {
      const product = this.product();
      if (product !== null) this.pageTitle.setPageTitleState({ params: { product: product.name } });
    });
  }

  protected sortKey(sort: ProductSort): string {
    return `directory.sort.${sort}`;
  }

  protected cardId(entryId: string): string {
    return `pa-entry-card-${entryId}`;
  }

  protected isExpanded(entryId: string): boolean {
    return this.expanded().has(entryId);
  }

  protected setExpanded(entryId: string, expanded: boolean): void {
    const next = new Set(this.expanded());
    if (expanded) next.add(entryId);
    else next.delete(entryId);
    this.expanded.set(next);
  }

  protected chooseSort(sort: ProductSort): void {
    if (sort === this.sort()) return;
    this.sort.set(sort);
    void this.announcer.announce('directory.sort.updated', { sort: this.translate.instant(this.sortKey(sort)) as string });
  }

  protected optionLabel(option: CompareOption): string {
    return this.listLabels.get(option.configurationId) ?? option.name;
  }

  /**
   * A choice of the compare select: reads the entries for it (cancelling a read still running), and
   * announces the result. The select keeps the focus (Material returns it on close).
   */
  protected choose(configurationId: string | null, announce = true): void {
    const product = this.product();
    if (product === null) return;
    const previous = this.compared();
    const organizationId = this.store.activeOrganization()?.id ?? null;
    this.compared.set(configurationId);
    this.comparing?.unsubscribe();
    this.store.incrementLoadingCount();
    let done = false;
    const finish = () => {
      if (!done) this.store.decrementLoadingCount();
      done = true;
    };
    this.comparing = this.directoryApi.entries(product.id, configurationId).subscribe({
      next: (entries) => {
        finish();
        this.entries.set(entries);
        // Remembered for S42 and for S41 opened again in this tab (owner decision S7-29 D1 (a))
        this.comparedIn = entries.comparison === null ? null : organizationId;
        this.store.rememberComparison(
          entries.comparison === null || organizationId === null ? null : { organizationId, configurationId: entries.comparison.configurationId },
        );
        if (!announce) return;
        void (entries.comparison === null
          ? this.announcer.announce('directory.product.compare.off')
          : this.announcer.announce('directory.product.compare.updated', { name: entries.comparison.name }));
      },
      // The error interceptor shows the failure; the previous choice and its entries stay.
      error: () => {
        finish();
        this.compared.set(previous);
      },
      complete: finish,
    });
    this.comparing.add(finish);
  }

  /** „Link zur Produktseite kopieren“ (R-ENT-10): the clipboard, or the address shown to copy by hand. */
  protected async copyLink(): Promise<void> {
    try {
      // Without a clipboard (an insecure origin, an old browser) the address is shown instead.
      const clipboard = this.document.defaultView?.navigator.clipboard;
      if (clipboard === undefined) throw new Error('No clipboard');
      await clipboard.writeText(this.address());
      this.copyFailed.set(false);
      void this.announcer.announce('directory.product.linkCopied');
    } catch {
      this.copyFailed.set(true);
    }
  }

  /** True while „Zu einem Projekt hinzufügen“ reads the projects: a second click opens no second dialog. */
  private choosingProject = false;

  /**
   * „Zu einem Projekt hinzufügen“ (R-ENT-11): the running projects of the active organisation by name
   * (German collation), then the chooser; after adding, `directory.product.addToProject.done`.
   */
  protected async addToProject(product: { id: string; name: string }): Promise<void> {
    const organizationId = this.store.activeOrganization()?.id;
    if (this.choosingProject || organizationId === undefined) return;
    this.choosingProject = true;
    this.store.incrementLoadingCount();
    let projects: ProjectSummary[];
    try {
      projects = await this.projectsApi.list(organizationId);
    } catch {
      this.snackbar.showError(this.translate.instant(GENERAL_ERROR_KEY) as string);
      return;
    } finally {
      this.store.decrementLoadingCount();
      this.choosingProject = false;
    }
    if (this.destroyed || this.store.activeOrganization()?.id !== organizationId) return;
    const running = projects.filter((project) => project.status === 'open').sort((a, b) => this.collator.compare(a.name, b.name));
    AddToProjectDialog.open(this.dialog, { product: { id: product.id, name: product.name }, projects: running })
      .afterClosed()
      .subscribe((result) => {
        if (result !== undefined) {
          void this.announcer.announce('directory.product.addToProject.done', { product: product.name, project: result.project.name });
        }
      });
  }

  private async loadOptions(organizationId: string): Promise<void> {
    try {
      const [lists, projects] = await Promise.all([this.configuratorApi.list(organizationId), this.projectsApi.list(organizationId)]);
      // The organisation may have changed meanwhile
      if (this.store.activeOrganization()?.id !== organizationId) return;
      this.listLabels = new Map([
        ...savedListLabels(lists, this.labelFormat),
        ...savedListLabels(offeredProjectCopies(projects), this.labelFormat, PROJECT_COPY_KEYS),
      ]);
      this.options.set(compareOptions(lists, projects, this.collator));
    } catch {
      // The error interceptor shows the failure; the select offers „Keine“ only.
    }
  }

  private reset(): void {
    this.comparing?.unsubscribe();
    this.view.set(this.load.view);
    this.entries.set(this.entriesOf(this.load.view));
    this.compared.set(this.comparedOf(this.load.view));
    this.comparedIn = this.compared() === null ? null : (this.store.activeOrganization()?.id ?? null);
    this.expanded.set(new Set());
    this.copyFailed.set(false);
    this.reportPublished.set(false);
  }

  private entriesOf(view: ProductPageView): ProductEntries | null {
    return view.kind === 'product' ? view.entries : null;
  }

  private comparedOf(view: ProductPageView): string | null {
    return view.kind === 'product' ? (view.entries.comparison?.configurationId ?? null) : null;
  }
}
