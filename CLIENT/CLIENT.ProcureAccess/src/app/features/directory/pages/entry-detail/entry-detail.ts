// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { DOCUMENT } from '@angular/common';
import { afterNextRender, ChangeDetectionStrategy, Component, computed, effect, inject, Injector, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { distinctUntilChanged, merge, skip } from 'rxjs';

import { PageTitleStrategy } from '@app/core/a11y/page-title.strategy';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { ReportAction } from '@app/features/moderation/components/report-action/report-action';
import { ReportedEntry } from '@app/features/moderation/models/report';
import { ErrorPage } from '@app/pages/error/error-page';
import { Breadcrumb, BreadcrumbItem } from '@app/shared/components/breadcrumb/breadcrumb';
import { Notice } from '@app/shared/components/notice/notice';
import { injectServerDay } from '@app/shared/date/server-day';

import { EntryAssessments } from '../../components/entry-assessments/entry-assessments';
import { EntryCard } from '../../components/entry-card/entry-card';
import { DIRECTORY_PATH, ENTRY_ASSESSMENTS_FRAGMENT, ENTRY_VERSION_PARAM, entryPath, productPath } from '../../models/directory';
import { EntryVersionReference } from '../../models/product-page';
import { DirectoryApiService } from '../../services/api/directory-api.service';
import { EntryDetailLoad, EntryDetailView } from './entry-detail-load';

/**
 * S42 · Eintrag – Detail at `/eintraege/:id` (R-ENT-09; Handoff §5.2 S42, §2.6; Figma 360 px
 * `2132:3382`, desktop `2054:2542`; S7-29). Public; „Eintrag ansehen“ and „Einschätzung je
 * Kriterium anzeigen“ of a card on S41 link here. Test-result entries only: an experience report
 * has no detail page (SPEC v2.78-4), it is „Seite nicht gefunden“.
 *
 * - The path „Produkte › {{product}} › Eintrag von {{displayName}}“ above the H1
 *   `directory.entry.title`.
 * - An earlier version (`?fassung=<n>`): the notice `directory.entry.olderVersion` with both days
 *   and the link „Aktuelle Fassung ansehen“ above the card.
 * - The full `pa-entry-card` without its links (K3's label H2, K2 and K1 H3). K1 counts against
 *   the entry's own scope in the public view („Damals nicht im Katalog“ 0); with the list S41
 *   compares with (owner decision S7-29 D1 (a): remembered in memory while the tab is open, never
 *   in the address) against that list — „Abgleich mit Ihrer Kriterienliste …“.
 * - „Einschätzung je Kriterium“ (`pa-entry-assessments`): only when the version has assessments;
 *   without (D2) the section is left out and K1 says `signals.fulfillment.none`.
 * - One link `directory.entry.previousVersion` per other version that is not the current one (the
 *   current one is the notice's link), newest first (PUB-05).
 * - „Eintrag melden“ at the end, for the version shown (`pa-report-action`, R-MOD-01; S9-14).
 * - Another `?fassung=` keeps the page: the resolver reads that version, the page shows it and puts
 *   the focus on the H1 (the router does not count a query change as a new page). Arriving with
 *   `#einschaetzung-je-kriterium` puts the focus on the H2 of the table instead.
 * - Another organisation in the header, or the sign-out, shows the public view of the same version.
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2132-3382
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2054-2542 (desktop)
 * @spec docs/SPEC_v2.md R-ENT-09; docs/design_handoff_procureaccess_v1.md §5.2 (S42), §2.6
 * @invariants SIG-02, SIG-03, SIG-04, SIG-09, SIG-11, CAT-04, PUB-14, A11Y-01, A11Y-09
 */
@Component({
  selector: 'pa-entry-detail',
  imports: [Breadcrumb, EntryAssessments, EntryCard, ErrorPage, Notice, ReportAction, RouterLink, TranslatePipe],
  templateUrl: './entry-detail.html',
  styleUrl: './entry-detail.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EntryDetailPage {
  private readonly load = inject(EntryDetailLoad);
  private readonly pageTitle = inject(PageTitleStrategy);
  private readonly store = inject(ProcureAccessStore);
  private readonly translate = inject(TranslateService);
  private readonly directoryApi = inject(DirectoryApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly document = inject(DOCUMENT);
  private readonly injector = inject(Injector);
  private readonly publishedDay = injectServerDay();

  protected readonly view = signal<EntryDetailView>(this.load.view);

  protected readonly detail = computed(() => {
    const view = this.view();
    return view.kind === 'entry' ? view.detail : null;
  });

  protected readonly path = computed(() => entryPath(this.detail()?.entry.id ?? ''));

  protected readonly breadcrumb = computed<BreadcrumbItem[]>(() => {
    const detail = this.detail();
    if (detail === null) return [];
    return [
      { label: this.translate.instant('shell.nav.directory') as string, link: `/${DIRECTORY_PATH}` },
      { label: detail.product.name, link: productPath(detail.product.id) },
      { label: this.translate.instant('directory.entry.breadcrumb', { displayName: detail.entry.contributor.displayName }) as string },
    ];
  });

  /** The notice of an earlier version: its day and the day of the current one. */
  protected readonly olderVersion = computed(() => {
    const detail = this.detail();
    if (detail === null || detail.isCurrentVersion) return null;
    const current = detail.versions.find((version) => version.isCurrent);
    return {
      date: this.publishedDay(detail.entry.publishedAt),
      currentDate: current === undefined ? '' : this.publishedDay(current.publishedAt),
    };
  });

  /** The other versions to open: neither the one shown nor the current one, newest first. */
  protected readonly otherVersions = computed<readonly EntryVersionReference[]>(() => {
    const detail = this.detail();
    if (detail === null) return [];
    return detail.versions.filter((version) => !version.isCurrent && version.version !== detail.entry.version);
  });

  /** What „Eintrag melden“ reports: the version shown, also an earlier one (R-MOD-01). */
  protected readonly reported = computed<ReportedEntry | null>(() => {
    const detail = this.detail();
    if (detail === null) return null;
    const { id, version, publishedAt, contributor } = detail.entry;
    return { kind: 'entry', id, version, publishedAt, displayName: contributor.displayName, product: detail.product.name };
  });

  constructor() {
    // Another `?fassung=` (or another id): the resolver has read it; show it and focus the H1.
    merge(this.route.paramMap.pipe(skip(1)), this.route.queryParamMap.pipe(skip(1)))
      .pipe(takeUntilDestroyed())
      .subscribe(() => {
        if (this.view() === this.load.view) return;
        this.view.set(this.load.view);
        this.pageTitle.focusPageHeading();
      });

    // The comparison belongs to the organisation it was made in: another one (or the sign-out)
    // shows the public view of the same version.
    toObservable(computed(() => (this.store.signedIn() ? (this.store.activeOrganization()?.id ?? null) : null)))
      .pipe(distinctUntilChanged(), skip(1), takeUntilDestroyed())
      .subscribe(() => void this.showPublic());

    effect(() => {
      const detail = this.detail();
      if (detail !== null) {
        this.pageTitle.setPageTitleState({ params: { displayName: detail.entry.contributor.displayName, product: detail.product.name } });
      }
    });

    // Arriving at „Einschätzung je Kriterium“ (K1's link on S41): the focus goes to its H2 once the
    // route change has focused the H1.
    if (this.route.snapshot.fragment === ENTRY_ASSESSMENTS_FRAGMENT && this.detail()?.assessments) {
      afterNextRender(() => setTimeout(() => this.focusAssessments()), { injector: this.injector });
    }
  }

  /** `?fassung=<n>` of a version (R-ENT-09). */
  protected versionQuery(version: EntryVersionReference): Record<string, number> {
    return { [ENTRY_VERSION_PARAM]: version.version };
  }

  protected previousVersionLabel(version: EntryVersionReference): string {
    return this.translate.instant('directory.entry.previousVersion', { date: this.publishedDay(version.publishedAt) }) as string;
  }

  private async showPublic(): Promise<void> {
    const detail = this.detail();
    if (detail === null || detail.comparison === null) return;
    const version = detail.isCurrentVersion ? null : detail.entry.version;
    this.store.incrementLoadingCount();
    try {
      const answer = await this.directoryApi.entry(detail.entry.id, version, null, false, this.store.signedIn());
      if (this.detail() === detail) this.view.set({ kind: 'entry', detail: answer });
    } catch {
      // The error interceptor shows the failure; the page stays as it was (as S41's compare select).
    } finally {
      this.store.decrementLoadingCount();
    }
  }

  private focusAssessments(): void {
    const heading = this.document.getElementById(ENTRY_ASSESSMENTS_FRAGMENT);
    if (heading === null) return;
    heading.setAttribute('tabindex', '-1');
    heading.focus();
  }
}
