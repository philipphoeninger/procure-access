// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { afterNextRender, ChangeDetectionStrategy, Component, computed, ElementRef, inject, Injector, viewChild } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { Router, RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { distinctUntilChanged, from, of, switchMap } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { problemTypeName } from '@app/core/errors/problem-details';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { WithdrawDialog } from '@app/features/directory/dialogs/withdraw-dialog/withdraw-dialog';
import { productPath } from '@app/features/directory/models/directory';
import { DirectoryApiService } from '@app/features/directory/services/api/directory-api.service';
import { ConfirmDialog } from '@app/shared/components/confirm-dialog/confirm-dialog';
import { Notice } from '@app/shared/components/notice/notice';
import { RatingLegend } from '@app/shared/components/rating-legend/rating-legend';
import { FulfillmentBreakdown } from '@app/shared/components/signals/fulfillment-breakdown/fulfillment-breakdown';
import { injectServerDay } from '@app/shared/date/server-day';
import { pluralKey, TranslatePluralPipe } from '@app/shared/pipes/translate-plural.pipe';

import { Candidate, candidatePath, editCandidatePath, TestEvidence, testStatusKey } from '../../../models/candidates';
import { Project, projectPath } from '../../../models/projects';
import { CandidatesApiService } from '../../../services/api/candidates-api.service';
import { candidateTabTitle } from '../candidate-detail';
import { CandidateCriteria, CandidateLoad, isProjectEditor } from '../candidate-load';

/** What the overview shows: the loaded project, candidate and copy of the list. */
interface Overview {
  project: Project;
  candidate: Candidate;
  criteria: CandidateCriteria | null;
}

/** What the card „Veröffentlichung“ shows for a candidate with an entry (R-CAN-04, R-PUB-07 – R-PUB-09). */
interface PublishedCard {
  entryId: string;
  /** The day of the version the directory shows (`publishedAt`), in the server's time zone. */
  date: string;
  /** `candidate.published.profile`: the profile's name, unless the other-profile hint names it or the profile is gone. */
  profileName: string | null;
  /** `candidate.published.otherProfile`, where the title row would offer „Eintrag aktualisieren“ to the profile's user: the other profile's name. */
  otherProfileName: string | null;
  /** „Veröffentlichung zurückziehen“ where the server allows it (SPEC §8.21, TEN-10). */
  canWithdraw: boolean;
}

/** The row „Im Produktverzeichnis“: the linked product with the count of its visible entries, or none. */
type DirectoryRow = { kind: 'none' } | { kind: 'linked'; productId: string; name: string; count: number };

/**
 * S34 Überblick, the default tab of `/projekte/:id/produkte/:pid` (R-CAN-04; Handoff §5.1, Figma 360
 * `2134:3184`, desktop `2097:2627`): facts and the ways to the other tabs, no verdict.
 *
 * Four cards, each a `<section>` without an accessible name under its H2 (owner decision S6-16 D5 (a)):
 * - „Produktangaben“: `<dl>` with the name, vendor, website (a link), summary — an optional fact
 *   that is empty is left out —, the app types of the project's copy („Noch keine
 *   Kriterienliste“ without one) and „Im Produktverzeichnis“: for a linked candidate — by „Merken“,
 *   S33's name hint or its first publication — the link to S41 with the product's name and the
 *   count of its visible entries (`candidate.overview.directory.linked`, `.one`, `.zero`; #588,
 *   S9-05), shown once the count is read; otherwise „Nicht verknüpft“; „Bearbeiten“ → S33.
 * - „Stand der Bewertung“: Prüfnachweis (the test status, with evidences „Ja – n Prüfnachweise: …“
 *   as on S32) and „Zum Prüfnachweis“; Einschätzung nach Kriterien with the progress line, K1 in
 *   the workspace scope with seven rows, the rating legend and „Zur Einschätzung“. Without a list
 *   `projects.detail.noCriteria` instead of progress and K1. Two columns from an 840 px container.
 * - „Veröffentlichung“: `candidate.overview.publication.none` and `.explain`; for a candidate with
 *   an entry instead (S8-15, SPEC §8.20) `candidate.published.status` with the day of the version
 *   the directory shows (Figma `2097:2627`) and `candidate.published.profile` with the profile's
 *   name; „Eintrag aktualisieren“ is in the title row of S34 (PUB-15). Another Editor or Owner of
 *   a project that is not archived gets the hint `candidate.published.otherProfile` instead of
 *   the profile line, which names the profile (R-PUB-07). „Veröffentlichung zurückziehen“ (S36)
 *   for every Editor and Owner — also of an archived project, a withdrawal changes nothing in it
 *   — and for the profile's user (TEN-10). After the withdrawal
 *   the card shows the candidate unpublished at once (`publication` is null then, SPEC §8.20),
 *   `publish.withdraw.done` is announced and the card's heading takes the focus.
 * - „Nur für Ihre Organisation“ on surface-container-low: `candidate.form.privateSection.text`, the
 *   contacts and internal notes; „Bearbeiten“ → S33. Never part of a publication (PRV-02).
 *
 * „Bearbeiten“ only for Editor and Owner of a project that is not archived (R-PRJ-05); each is
 * described by its card's heading. Readers see the tab without any action (R-CAN-10).
 *
 * „Produkt aus dem Projekt entfernen“ (R-CAN-09, WSP-04; S6-22) for the same roles, below the cards
 * (owner decision D4 (a)): `ConfirmDialog` with `candidate.remove.*`, then `DELETE` with the
 * candidate's tag, S32 — the route change moves the focus to its H1 — and `candidate.removed`
 * announced. A product another session removed meanwhile counts as removed. Any other failure
 * shows the error interceptor's text (a stale tag the general one, owner decision D3 (a)); the
 * product is then read again, so the tab shows what is stored and the next try carries its tag.
 * For a candidate with an entry the confirmation adds `candidate.remove.publishedNote` with the
 * profile's name: the entry stays, and afterwards only the profile's user can withdraw it (WSP-04).
 *
 * Progress and K1 are the server's (S6-18, owner decision S6-16 D3 (b)): requirement criteria
 * only, never „Geprüft nach …“ (CAT-17), seven counts without `notCovered` (SIG-13); the copy is
 * read only for its name, release and app types.
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2134-3184
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2097-2627
 * @spec docs/SPEC_v2.md R-CAN-04; docs/design_handoff_procureaccess_v1.md §5.1
 * @invariants SIG-08, SIG-13, PRV-02, PUB-15, TEN-10, WSP-04
 */
@Component({
  selector: 'pa-candidate-overview',
  imports: [FulfillmentBreakdown, MatButtonModule, Notice, RatingLegend, RouterLink, TranslatePipe, TranslatePluralPipe],
  templateUrl: './candidate-overview.html',
  styleUrl: './candidate-overview.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CandidateOverview {
  private readonly load = inject(CandidateLoad);
  private readonly store = inject(ProcureAccessStore);
  private readonly translate = inject(TranslateService);
  private readonly api = inject(CandidatesApiService);
  private readonly dialog = inject(MatDialog);
  private readonly router = inject(Router);
  private readonly announcer = inject(A11yAnnouncerService);
  private readonly injector = inject(Injector);
  private readonly serverDay = injectServerDay();
  private readonly directoryApi = inject(DirectoryApiService);
  private readonly publicationTitle = viewChild<ElementRef<HTMLElement>>('publicationTitle');

  /** A removal is on its way: a second click does nothing. */
  private removing = false;
  /** The withdrawal dialog is open: a second click does nothing. */
  private withdrawing = false;

  constructor() {
    candidateTabTitle('overview');
  }

  protected readonly overview = computed<Overview | null>(() => {
    const view = this.load.view();
    return view.kind === 'candidate' && view.candidate !== null
      ? { project: view.project, candidate: view.candidate, criteria: view.criteria }
      : null;
  });

  /** „Bearbeiten“: Editor or Owner of the project's organisation, not for an archived project (R-PRJ-05). */
  protected readonly canEdit = computed(() => {
    const overview = this.overview();
    return overview !== null && overview.project.status !== 'archived' && isProjectEditor(this.store.organizations(), overview.project);
  });

  /** Editor or Owner of the project's organisation, archived or not. */
  private readonly isEditor = computed(() => {
    const overview = this.overview();
    return overview !== null && isProjectEditor(this.store.organizations(), overview.project);
  });

  /** The card „Veröffentlichung“ of a candidate with an entry; null without one. */
  protected readonly published = computed<PublishedCard | null>(() => {
    const overview = this.overview();
    const publication = overview?.candidate.publication;
    if (overview == null || publication == null) return null;
    const otherProfileName = this.canEdit() && !publication.ownProfile ? publication.profileDisplayName : null;
    return {
      entryId: publication.entryId,
      date: this.serverDay(publication.publishedAt),
      profileName: otherProfileName === null ? publication.profileDisplayName : null,
      otherProfileName,
      canWithdraw: this.isEditor() || publication.ownProfile,
    };
  });

  /**
   * The count of visible entries of the linked product, read from S41's header (`GET
   * /directory/products/{id}`, past the browser cache; owner decision S9-05 2 (a)): the candidate's
   * answer names the product only (SPEC §8.32). Vendor entries, independent entries and experience
   * reports — everything S41 shows. A product without a visible entry has no page (404), and a
   * failed read says nothing either: both show the link without a count (`.zero`, U87).
   */
  private readonly linkedEntries = toSignal(
    toObservable(computed(() => this.overview()?.candidate.directoryProduct?.id ?? null)).pipe(
      distinctUntilChanged(),
      switchMap((productId) => (productId === null ? of(null) : from(this.countEntries(productId)))),
    ),
    { initialValue: null },
  );

  /** The row „Im Produktverzeichnis“ (R-CAN-04, #588); null while the count of a linked product is read. */
  protected readonly directoryRow = computed<DirectoryRow | null>(() => {
    const product = this.overview()?.candidate.directoryProduct;
    if (product == null) return { kind: 'none' };
    const entries = this.linkedEntries();
    return entries?.productId === product.id ? { kind: 'linked', productId: product.id, name: product.name, count: entries.count } : null;
  });

  protected productPath = productPath;

  /** Changes when the texts arrive (a direct load may open the page first), so {@link testedStatus} follows. */
  private readonly language = toSignal(this.translate.onLangChange, { initialValue: null });

  /** The `{{status}}` of `candidate.overview.status.tested`: with evidences as S32 names them (U60, U88). */
  protected readonly testedStatus = computed(() => {
    this.language();
    const candidate = this.overview()?.candidate;
    if (candidate === undefined) return '';
    const evidences = candidate.testEvidences;
    if (candidate.testStatus !== 'tested' || evidences.length === 0) {
      return this.translate.instant(testStatusKey(candidate.testStatus)) as string;
    }
    const types = evidences.map((evidence) => this.evidenceTypeName(evidence)).join(', ');
    return this.translate.instant(pluralKey(this.translate, 'projects.detail.row.tested.evidences', evidences.length), {
      count: evidences.length,
      types,
    }) as string;
  });

  /** „Produkt aus dem Projekt entfernen“: confirm, remove, S32, announce. */
  protected async remove(overview: Overview): Promise<void> {
    if (this.removing) return;
    const { project, candidate } = overview;
    this.removing = true;
    try {
      const profile = candidate.publication?.profileDisplayName;
      const confirmed = await ConfirmDialog.confirm(this.dialog, {
        titleKey: 'candidate.remove.title',
        bodyKey: 'candidate.remove.body',
        bodyParams: { product: candidate.name },
        // WSP-04: the entry stays; named only while its profile exists
        note: profile == null ? undefined : { key: 'candidate.remove.publishedNote', params: { displayName: profile } },
        confirmKey: 'candidate.remove.confirm',
      });
      if (!confirmed) return;
      try {
        await this.api.remove(candidate.id, candidate.etag);
      } catch (error: unknown) {
        if (problemTypeName(error) !== 'not-found') {
          await this.readAgain(candidate.id);
          return;
        }
      }
      await this.router.navigateByUrl(projectPath(project.id));
      void this.announcer.announce('candidate.removed', { product: candidate.name });
    } finally {
      this.removing = false;
    }
  }

  /**
   * „Veröffentlichung zurückziehen“ (R-PUB-08): S36 withdraws the entry; then the candidate has no
   * publication any more (SPEC §8.20; the candidate itself and its tag are unchanged), the card's
   * heading takes the focus in place of the button that is gone, and the withdrawal is announced.
   */
  protected async withdraw(overview: Overview, entryId: string): Promise<void> {
    if (this.withdrawing) return;
    this.withdrawing = true;
    try {
      if (!(await WithdrawDialog.withdraw(this.dialog, { entryId }))) return;
    } finally {
      this.withdrawing = false;
    }
    const candidateId = overview.candidate.id;
    this.load.view.update((view) =>
      view.kind === 'candidate' && view.candidate?.id === candidateId ? { ...view, candidate: { ...view.candidate, publication: null } } : view,
    );
    afterNextRender(() => this.publicationTitle()?.nativeElement.focus(), { injector: this.injector });
    void this.announcer.announce('publish.withdraw.done');
  }

  /** See {@link linkedEntries}; with the loading bar. */
  private async countEntries(productId: string): Promise<{ productId: string; count: number }> {
    this.store.incrementLoadingCount();
    try {
      const product = await this.directoryApi.product(productId, true);
      return { productId, count: product.vendorEntryCount + product.independentEntryCount + product.reportCount };
    } catch {
      return { productId, count: 0 };
    } finally {
      this.store.decrementLoadingCount();
    }
  }

  /** After a refused removal: what is stored now, with its tag. A failed read keeps what is shown. */
  private async readAgain(candidateId: string): Promise<void> {
    try {
      const candidate = await this.api.get(candidateId);
      this.load.view.update((view) => (view.kind === 'candidate' && view.candidate?.id === candidateId ? { ...view, candidate } : view));
    } catch {
      // The removal's failure is already shown.
    }
  }

  protected editPath(overview: Overview): string {
    return editCandidatePath(overview.project.id, overview.candidate.id);
  }

  protected tabPath(overview: Overview, tab: 'evidence' | 'assessment'): string {
    return candidatePath(overview.project.id, overview.candidate.id, tab);
  }

  /** The kind of a test evidence as „Art der Prüfung“ names it (`testType.*`, or the name given to „Andere Prüfung“). */
  private evidenceTypeName(evidence: TestEvidence): string {
    switch (evidence.testKind) {
      case 'other':
        return evidence.otherTestTypeName ?? (this.translate.instant('testType.other') as string);
      case 'own':
        return this.translate.instant('testType.own') as string;
      default:
        return this.translate.instant(`testType.${evidence.testTypeId}`) as string;
    }
  }
}
