// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { CdkStepperModule } from '@angular/cdk/stepper';
import { DOCUMENT } from '@angular/common';
import {
  afterNextRender,
  ChangeDetectionStrategy,
  Component,
  computed,
  DestroyRef,
  effect,
  ElementRef,
  inject,
  Injector,
  signal,
  untracked,
  viewChild,
} from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDialog } from '@angular/material/dialog';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatRadioModule } from '@angular/material/radio';
import { Router, RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { Observable } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { PageTitleStrategy } from '@app/core/a11y/page-title.strategy';
import { ErrorSummaryItem, TextKey } from '@app/core/errors/error-summary-item';
import { problemFieldErrors, problemTypeName } from '@app/core/errors/problem-details';
import { serverFieldMessage } from '@app/core/errors/server-field-messages';
import { openingNavigationState } from '@app/core/routing/navigation-state';
import { SnackbarService } from '@app/core/services/snackbar.service';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { SavedListSummary } from '@app/features/configurator/models/saved-lists';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';
import { ConfiguratorApiService } from '@app/features/configurator/services/api/configurator-api.service';
import { entryPath } from '@app/features/directory/models/directory';
import { DirectoryApiService } from '@app/features/directory/services/api/directory-api.service';
import { ConfirmRequiredNotice } from '@app/features/identity/components/confirm-required-notice/confirm-required-notice';
import { ProfileChooser } from '@app/features/identity/components/profile-chooser/profile-chooser';
import { ErrorPage, ErrorPageKind } from '@app/pages/error/error-page';
import { Breadcrumb, BreadcrumbItem } from '@app/shared/components/breadcrumb/breadcrumb';
import { ErrorSummary } from '@app/shared/components/error-summary/error-summary';
import { Notice } from '@app/shared/components/notice/notice';
import { Stepper } from '@app/shared/components/stepper/stepper';

import { AssignCriteriaListDialog, AssignCriteriaListResult } from '../../dialogs/assign-criteria-list-dialog/assign-criteria-list-dialog';
import {
  candidatePath,
  CandidateNavigationState,
  PublicationRequest,
  PublicationResult,
  PublishNavigationState,
} from '../../models/candidates';
import { Project, projectPath, PROJECTS_PATH } from '../../models/projects';
import { CandidatesApiService } from '../../services/api/candidates-api.service';
import { ProjectsApiService } from '../../services/api/projects-api.service';
import { NEW_PRODUCT, PublishDraft, PublishDraftService } from '../../services/publish-draft.service';
import { blockedBy, choosesProduct, loadPublishView, PublishLoad, PublishView, publishState, publishTitleKey, updatesEntry } from './publish-load';

/** The UX copy keys of the four step names, in order (`pageTitle.publish.step`'s `{{step}}`). */
const STEP_NAME_KEYS = ['publish.step1.name', 'publish.step2.name', 'publish.step3.name', 'publish.step4.name'] as const;

const PRODUCT_STEP = 0;
const CONTENT_STEP = 1;
const PROFILE_STEP = 2;

/** The id of step 4's checkbox; Material gives its input the host id plus `-input`. */
const CONFIRM_ID = 'pa-publish-confirm';

/** What the error notice of step 4 says (`publish.error.title`), or the confirmation notice. */
type SubmitFailure = { kind: 'notice'; text: TextKey } | { kind: 'unconfirmed' };

/**
 * S35 „Eintrag veröffentlichen“ at `/projekte/:id/produkte/:pid/veroeffentlichen` (R-PUB-01 –
 * R-PUB-06; Handoff §5.1, §5.3; Figma blocked `2023:633`, step 2 `2053:2438`): Flow B from the
 * project into the directory, always „Unabhängige Angaben“ (PUB-09).
 *
 * - Path „Projekte › {{project}} › {{product}} › Veröffentlichen“, H1 `publish.title`, intro.
 * - **Blocked** (R-PUB-02) instead of the stepper: while the test status is „Nicht bekannt“ the
 *   attention notice `publish.blocked.*` and „Zum Prüfnachweis“, a link to S34a that moves the
 *   focus to its test status; while the project has no criteria list the notice
 *   `publish.blocked.noCriteria` and `projects.detail.noCriteria.cta`, which opens the dialog of
 *   S32 here and then shows the stepper. Both notices when both apply, the test status first
 *   (owner decision S8-14a 4). Then `publish.blocked.nextSteps` and „Zurück zum Produkt“.
 * - **Stepper** (`pa-stepper`, linear, four steps; each step an outlined card with its name as
 *   H2, which takes the focus on a step change, then Zurück / Weiter):
 *   1. „Produkt zuordnen“ (R-PUB-03, PUB-07): the matches of the shared resolver, then „Keines
 *      davon – … neu aufnehmen“; no preselection, `errors.field.requiredChoice` under the group.
 *      Skipped when the candidate has an entry or is linked to a product of the directory („Merken“,
 *      the hint of S33; S8-21b), whose product the server keeps: the stepper opens at step 2 with
 *      step 1 done.
 *   2. „Inhalt prüfen“ (R-PUB-04, PRV-01, PRV-02): what is and is not published as two lists,
 *      `publish.step2.checkNotes`, and „Einschätzungen und Begründungen bearbeiten“ → S34b, which
 *      offers `publish.backToPublish` back to this step with the form kept (in memory, R-SET-02).
 *   3. „Unter welchem Namen?“ (R-PUB-05, PUB-09): `pa-profile-chooser`, the channel note
 *      `publish.step3.sourceNote`; `profile-mismatch` shows `publish.error.profileMismatch` here.
 *   4. „Bestätigen“ (R-PUB-06): the checkbox, the snapshot note and „Eintrag veröffentlichen“
 *      with the button spinner; an unticked box fills the error summary (title „Fehler:“).
 *      One `clientRequestId` per form instance, so sending again publishes nothing new (PUB-06).
 * - Server errors land where they belong: `productIdentity` in step 1, `contributorProfileId` and
 *   `profile-mismatch` in step 3, `test-status-unknown` / `no-criteria-list` read the candidate
 *   again and show the blocked state, `email-unconfirmed` the notice of S20, `conflict` and
 *   `request-conflict` the error notice of step 4 (UX copy §6.3, U221).
 * - **Success** in place: H1 `publish.success.title` with the focus and its page title,
 *   „Eintrag ansehen“ → S42 and „Zurück zum Produkt“.
 * - A Reader gets „Kein Zugriff“ in place, an archived project its note (R-PRJ-05).
 * - **Update mode** (S8-15; R-PUB-05, R-PUB-07, PUB-15) for a candidate with an entry, opened by
 *   „Eintrag aktualisieren“ on S34: H1, page titles, the button and the success page say
 *   „aktualisieren“ (`publish.update.*`, `pageTitle.publish.update*`; UX copy U224, U225); step 1
 *   is skipped; step 3 renders no chooser but `publish.step3.fixed` with the profile of the first
 *   publication, which the request sends. When the entry belongs to another user's profile (the
 *   page reached by its address), step 3 shows `publish.error.profileMismatch` instead and offers
 *   no way on, as the server would refuse every profile.
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2023-633
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2053-2438
 * @spec docs/SPEC_v2.md R-PUB-01 – R-PUB-06, §8.19, §8.22; docs/design_handoff_procureaccess_v1.md §5.1, §5.3
 * @invariants PUB-06, PUB-07, PUB-09, PRV-01, PRV-02, SIG-10, PUB-14, API-02, SEC-10, A11Y-01, A11Y-09
 */
@Component({
  selector: 'pa-publish',
  imports: [
    Breadcrumb,
    CdkStepperModule,
    ConfirmRequiredNotice,
    ErrorPage,
    ErrorSummary,
    MatButtonModule,
    MatCardModule,
    MatCheckboxModule,
    MatProgressSpinnerModule,
    MatRadioModule,
    Notice,
    ProfileChooser,
    RouterLink,
    Stepper,
    TranslatePipe,
  ],
  templateUrl: './publish.html',
  styleUrl: './publish.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PublishPage {
  private readonly load = inject(PublishLoad);
  private readonly store = inject(ProcureAccessStore);
  private readonly candidatesApi = inject(CandidatesApiService);
  private readonly projectsApi = inject(ProjectsApiService);
  private readonly configuratorApi = inject(ConfiguratorApiService);
  private readonly catalogApi = inject(CatalogApiService);
  private readonly directoryApi = inject(DirectoryApiService);
  private readonly drafts = inject(PublishDraftService);
  private readonly dialog = inject(MatDialog);
  private readonly snackbar = inject(SnackbarService);
  private readonly announcer = inject(A11yAnnouncerService);
  private readonly pageTitle = inject(PageTitleStrategy);
  private readonly translate = inject(TranslateService);
  private readonly router = inject(Router);
  private readonly injector = inject(Injector);
  private readonly document = inject(DOCUMENT);
  private destroyed = false;

  protected readonly stepNameKeys = STEP_NAME_KEYS;
  protected readonly newProduct = NEW_PRODUCT;
  protected readonly confirmId = CONFIRM_ID;
  protected readonly focusTestStatus: CandidateNavigationState = { focusTestStatus: true };

  private readonly stepper = viewChild(Stepper);
  private readonly productGroup = viewChild<ElementRef<HTMLElement>>('productGroup');
  private readonly profileChooser = viewChild(ProfileChooser);
  private readonly confirmNotice = viewChild<ElementRef<HTMLElement>>('confirmNotice');
  private readonly mismatchNotice = viewChild<ElementRef<HTMLElement>>('mismatchNotice');
  private readonly failureNotice = viewChild<ElementRef<HTMLElement>>('failureNotice');

  protected readonly view = this.load.view;
  protected readonly state = computed(() => publishState(this.view(), this.store.organizations()));
  protected readonly shown = computed(() => {
    const view = this.view();
    return view.kind === 'publish' ? view : null;
  });
  protected readonly blocked = computed(() => {
    const shown = this.shown();
    return shown === null ? null : blockedBy(shown.project, shown.candidate);
  });
  /** A new version of the candidate's entry (S8-15): step 1 skipped, the profile fixed. */
  protected readonly update = computed(() => {
    const shown = this.shown();
    return shown !== null && updatesEntry(shown.candidate);
  });
  /** In update mode the profile of the first publication when it is the user's own; else null (PUB-15). */
  protected readonly fixedProfile = computed(() => fixedProfileOf(this.view()));
  /** In update mode an entry under another user's profile: no profile can be sent (R-PUB-07). */
  protected readonly otherProfile = computed(() => this.update() && this.fixedProfile() === null);
  /** Step 1 shows unless the candidate has an entry or a linked product (R-PUB-03, SPEC §8.32). */
  protected readonly withProductStep = computed(() => {
    const shown = this.shown();
    return shown !== null && choosesProduct(shown.candidate);
  });
  protected readonly errorKind = computed<ErrorPageKind>(() => {
    const state = this.state();
    return state === 'forbidden' || state === 'server' ? state : 'notFound';
  });

  // The form (one instance per draft; PUB-06)
  private draft: PublishDraft;
  /** Where a stepper that is shown opens: the form's step, or after the blocked page the first open step. */
  protected readonly firstStep = signal(0);
  protected readonly currentStep = signal(0);
  protected readonly product = signal<string | null>(null);
  protected readonly profileId = signal<string | null>(null);
  protected readonly confirmed = signal(false);
  protected readonly productError = signal<TextKey | null>(null);
  protected readonly profileError = signal<TextKey | null>(null);
  protected readonly profileMismatch = signal(false);
  protected readonly confirmError = signal(false);
  protected readonly summary = signal<ErrorSummaryItem[]>([]);
  protected readonly failure = signal<SubmitFailure | null>(null);
  protected readonly submitting = signal(false);
  protected readonly result = signal<PublicationResult | null>(null);

  private readonly stepNames = toSignal(this.translate.stream([...STEP_NAME_KEYS]) as Observable<Record<string, string>>, {
    initialValue: {},
  });

  protected readonly breadcrumb = computed<BreadcrumbItem[]>(() => {
    const shown = this.shown();
    if (shown === null) return [];
    return [
      { label: this.translate.instant('shell.nav.projects') as string, link: `/${PROJECTS_PATH}` },
      { label: shown.project.name, link: projectPath(shown.project.id) },
      { label: shown.candidate.name, link: candidatePath(shown.project.id, shown.candidate.id) },
      { label: this.translate.instant('publish.breadcrumb') as string },
    ];
  });

  protected readonly candidateLink = computed(() => {
    const shown = this.shown();
    return shown === null ? null : candidatePath(shown.project.id, shown.candidate.id);
  });
  protected readonly evidenceLink = computed(() => {
    const shown = this.shown();
    return shown === null ? null : candidatePath(shown.project.id, shown.candidate.id, 'evidence');
  });
  protected readonly assessmentLink = computed(() => {
    const shown = this.shown();
    return shown === null ? null : candidatePath(shown.project.id, shown.candidate.id, 'assessment');
  });

  constructor() {
    inject(DestroyRef).onDestroy(() => (this.destroyed = true));
    const view = this.view();
    const candidateId = view.kind === 'publish' ? view.candidate.id : '';
    const resume = openingNavigationState<PublishNavigationState>(this.router)?.resumePublish === true;
    this.draft = (resume ? this.drafts.resume(candidateId) : null) ?? this.drafts.start(candidateId);
    if (resume && this.draft.step === PRODUCT_STEP) this.draft = { ...this.draft, step: CONTENT_STEP };
    this.product.set(this.draft.product);
    this.profileId.set(profileOf(view, this.draft.profileId));
    this.confirmed.set(this.draft.confirmed);
    // „Zurück zum Veröffentlichen“ returns to step 2 (R-PUB-04); without step 1 the stepper starts there
    this.firstStep.set(view.kind === 'publish' && !choosesProduct(view.candidate) ? Math.max(this.draft.step, CONTENT_STEP) : this.draft.step);
    this.currentStep.set(this.firstStep());

    // Keep the form for the way back from S34b
    effect(() => {
      const draft = {
        ...this.draft,
        step: this.currentStep(),
        product: this.product(),
        profileId: this.profileId(),
        confirmed: this.confirmed(),
      };
      untracked(() => {
        this.draft = draft;
        this.drafts.save(draft);
      });
    });

    // The page title's parameters: the step while the stepper shows, „Fehler:“ with the summary
    effect(() => {
      const shown = this.shown();
      if (shown === null) return;
      const product = shown.candidate.name;
      if (this.result() !== null || this.state() !== 'steps') {
        this.pageTitle.setPageTitleState({ params: { product } });
        return;
      }
      const step = this.currentStep();
      this.pageTitle.setPageTitleState({
        params: { n: step + 1, step: this.stepNames()[STEP_NAME_KEYS[step]] ?? '', product },
        error: this.summary().length > 0,
      });
    });
  }

  protected matchVendor(vendor: string | null): TextKey | null {
    return vendor ? { key: 'candidate.vendorLine', params: { vendor } } : null;
  }

  /** The id of an option of step 1; Material gives its input the host id plus `-input`. */
  protected productOptionId(value: string): string {
    return `pa-publish-product-${value}`;
  }

  protected chooseProduct(value: string): void {
    this.product.set(value);
    this.productError.set(null);
  }

  protected chooseProfile(id: string | null): void {
    this.profileId.set(id);
    if (id !== null) this.profileError.set(null);
    this.profileMismatch.set(false);
  }

  protected confirmChanged(checked: boolean): void {
    this.confirmed.set(checked);
    if (checked) {
      // The only line of the summary is fixed: it and „Fehler:“ in the title go
      this.confirmError.set(false);
      this.summary.set([]);
    }
  }

  protected stepChanged(index: number): void {
    this.currentStep.set(index);
  }

  /** „Weiter“ of step 1: a product must be chosen (R-PUB-03). */
  protected nextFromProduct(): void {
    if (this.product() === null) {
      this.productError.set({ key: 'errors.field.requiredChoice' });
      this.focusProductGroup();
      return;
    }
    this.stepper()?.next();
  }

  protected next(): void {
    this.stepper()?.next();
  }

  protected previous(): void {
    this.stepper()?.previous();
  }

  /** „Weiter“ of step 3: a profile must be chosen (R-PUB-05); with another user's entry there is none to choose (R-PUB-07). */
  protected nextFromProfile(): void {
    if (this.profileId() === null) {
      if (!this.otherProfile()) this.profileError.set({ key: 'errors.field.requiredChoice' });
      this.focusProfile();
      return;
    }
    this.stepper()?.next();
  }

  /** „Einschätzungen und Begründungen bearbeiten“: S34b offers the way back (R-PUB-04). */
  protected leaveForAssessments(): void {
    const shown = this.shown();
    if (shown !== null) this.drafts.leaveForAssessments(shown.candidate.id);
  }

  /** „Eintrag veröffentlichen“ (R-PUB-06): the checkbox first, then the request. */
  protected async submit(): Promise<void> {
    const shown = this.shown();
    if (shown === null || this.submitting()) return;
    this.failure.set(null);
    if (!this.confirmed()) {
      this.confirmError.set(true);
      this.summary.set([
        { message: { key: 'publish.step4.confirm.error' }, field: { id: `${CONFIRM_ID}-input`, labelKey: 'publish.step4.name' } },
      ]);
      return;
    }
    this.summary.set([]);
    const profileId = this.profileId();
    if (profileId === null) {
      this.goToStep(PROFILE_STEP, () => this.focusProfile());
      if (!this.otherProfile()) this.profileError.set({ key: 'errors.field.requiredChoice' });
      return;
    }

    const body: PublicationRequest = { contributorProfileId: profileId, clientRequestId: this.draft.clientRequestId };
    const product = this.product();
    if (this.withProductStep() && product !== null) {
      body.productIdentity = product === NEW_PRODUCT ? { createNew: true } : { softwareProductId: product };
    }

    this.submitting.set(true);
    this.store.incrementLoadingCount();
    try {
      const result = await this.candidatesApi.publish(shown.candidate.id, body);
      if (this.destroyed) return;
      this.drafts.clear();
      this.result.set(result);
      this.pageTitle.changePageInPlace(this.update() ? 'pageTitle.publish.update.success' : 'pageTitle.publish.success');
    } catch (error: unknown) {
      if (!this.destroyed) await this.refused(error);
    } finally {
      this.store.decrementLoadingCount();
      this.submitting.set(false);
    }
  }

  protected entryLink(result: PublicationResult): string {
    return entryPath(result.entryId);
  }

  /** „Kriterienliste zuordnen“ (R-PUB-02): the dialog of S32, then the page as the project is now. */
  protected async chooseList(project: Project): Promise<void> {
    this.store.incrementLoadingCount();
    let lists: SavedListSummary[];
    try {
      lists = await this.configuratorApi.list(project.organizationId);
    } catch {
      this.snackbar.showError(this.translate.instant('ERROR.GENERIC') as string);
      return;
    } finally {
      this.store.decrementLoadingCount();
    }
    if (this.destroyed) return;
    const sorted = [...lists].sort((a, b) => a.name.localeCompare(b.name, 'de'));
    AssignCriteriaListDialog.open(this.dialog, { project, lists: sorted })
      .afterClosed()
      .subscribe((result) => void this.listChosen(result));
  }

  private async listChosen(result: AssignCriteriaListResult | undefined): Promise<void> {
    if (result === undefined) return;
    await this.reload();
    if (result.kind === 'assigned') void this.announcer.announce('projects.criteria.assigned', { name: result.list.name });
    else if (result.announce !== undefined) void this.announcer.announce(result.announce);
  }

  /** Reads the page again — after the list dialog or a blocked answer — and opens it as a new page. */
  private async reload(): Promise<void> {
    const shown = this.shown();
    if (shown === null) return;
    this.store.incrementLoadingCount();
    try {
      const view = await loadPublishView(
        {
          projects: this.projectsApi,
          candidates: this.candidatesApi,
          configurator: this.configuratorApi,
          catalog: this.catalogApi,
          directory: this.directoryApi,
        },
        this.store.organizations(),
        shown.project.id,
        shown.candidate.id,
      );
      if (this.destroyed) return;
      // A stepper shown again opens at its first open step (what step 2 shows may have changed)
      // and emits no step change for it
      const first = view.kind === 'publish' && !choosesProduct(view.candidate) ? CONTENT_STEP : PRODUCT_STEP;
      this.firstStep.set(first);
      this.currentStep.set(first);
      this.load.view.set(view);
      this.profileId.set(profileOf(view, this.profileId()));
    } finally {
      this.store.decrementLoadingCount();
    }
    this.pageTitle.changePageInPlace(publishTitleKey(this.view(), this.state() === 'steps'));
  }

  /** Shows a refused publication where it belongs (SPEC §8.19, UX copy §6.3). */
  private async refused(error: unknown): Promise<void> {
    switch (problemTypeName(error)) {
      case 'validation':
        this.showFieldErrors(problemFieldErrors(error));
        return;
      case 'profile-mismatch':
        this.profileMismatch.set(true);
        this.goToStep(PROFILE_STEP, () => this.mismatchNotice()?.nativeElement.focus());
        return;
      case 'test-status-unknown':
      case 'no-criteria-list':
        await this.reload();
        return;
      case 'email-unconfirmed':
        this.fail({ kind: 'unconfirmed' }, () => this.confirmNotice()?.nativeElement.focus());
        return;
      case 'antiforgery':
        this.fail({ kind: 'notice', text: { key: 'errors.antiforgery' } });
        return;
      case 'conflict':
        this.fail({ kind: 'notice', text: { key: 'publish.error.busy' } });
        return;
      case 'request-conflict':
        // An earlier send of this form arrived with other choices: a new instance id lets the next send through
        this.draft = { ...this.draft, clientRequestId: crypto.randomUUID() };
        this.drafts.save(this.draft);
        this.fail({ kind: 'notice', text: { key: 'errors.server.body' } });
        return;
      default:
      // Anything else keeps the system states of the error interceptor (`project-archived`, the rate limit, S80)
    }
  }

  /**
   * `productIdentity` → step 1, `contributorProfileId` → step 3, each with the text of its own
   * check; anything else into the notice of step 4 — the request id or a path only a defect of the
   * client sends, so `errors.server.body`. Never the server's sentence (#587).
   */
  private showFieldErrors(fields: Readonly<Record<string, string[]>>): void {
    const choice: TextKey = { key: 'errors.field.requiredChoice' };
    const product = fields['productIdentity'];
    const profile = fields['contributorProfileId'];
    if (profile) this.profileError.set(serverFieldMessage('contributorProfileId', profile, { other: choice }));
    if (product && this.withProductStep()) {
      this.productError.set(serverFieldMessage('productIdentity', product, { other: choice }));
      this.goToStep(PRODUCT_STEP, () => this.focusProductGroup());
      return;
    }
    if (profile) {
      this.goToStep(PROFILE_STEP, () => this.focusProfile());
      return;
    }
    this.fail({ kind: 'notice', text: { key: 'errors.server.body' } });
  }

  private fail(failure: SubmitFailure, focus: () => void = () => this.failureNotice()?.nativeElement.focus()): void {
    this.failure.set(failure);
    afterNextRender(focus, { injector: this.injector });
  }

  /** Moves the stepper to a step; the stepper focuses its heading, then `focus` the field. */
  private goToStep(index: number, focus: () => void): void {
    const stepper = this.stepper();
    if (stepper === undefined) return;
    if (stepper.selectedIndex !== index) stepper.selectedIndex = index;
    // After the stepper has moved its focus to the heading of the step
    afterNextRender(focus, { injector: this.injector });
  }

  /** The chosen option of step 1, else its first one. */
  private focusProductGroup(): void {
    const group = this.productGroup()?.nativeElement;
    const input =
      group?.querySelector<HTMLInputElement>('input[type="radio"]:checked') ?? group?.querySelector<HTMLInputElement>('input[type="radio"]');
    input?.focus();
  }

  /** What the error summary of the chooser links to: its first option, or its button without a profile; without a chooser the mismatch notice. */
  private focusProfile(): void {
    if (this.otherProfile()) {
      this.mismatchNotice()?.nativeElement.focus();
      return;
    }
    const id = this.profileChooser()?.focusId();
    if (id) this.document.getElementById(id)?.focus();
  }
}

/** The user's own profile that an update keeps (SPEC §8.20: its id only for its own user); null otherwise. */
function fixedProfileOf(view: PublishView): { id: string; displayName: string } | null {
  const publication = view.kind === 'publish' ? view.candidate.publication : null;
  if (publication == null || !publication.ownProfile || publication.contributorProfileId === null) return null;
  return { id: publication.contributorProfileId, displayName: publication.profileDisplayName ?? '' };
}

/** The profile the form starts with: an update's fixed one (none for another user's entry), else the one chosen before. */
function profileOf(view: PublishView, chosen: string | null): string | null {
  if (view.kind === 'publish' && updatesEntry(view.candidate)) return fixedProfileOf(view)?.id ?? null;
  return chosen;
}
