// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { TextFieldModule } from '@angular/cdk/text-field';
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
  viewChild,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormControl, ReactiveFormsModule, ValidationErrors } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { ErrorStateMatcher } from '@angular/material/core';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { Router, RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { Subscription } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { PageTitleStrategy } from '@app/core/a11y/page-title.strategy';
import { ErrorSummaryItem, TextKey } from '@app/core/errors/error-summary-item';
import { applyServerErrors, problemDetails, problemTypeName, ServerErrorField } from '@app/core/errors/problem-details';
import { serverFieldMessage, ServerFieldTexts } from '@app/core/errors/server-field-messages';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { ConfirmRequiredNotice } from '@app/features/identity/components/confirm-required-notice/confirm-required-notice';
import { ProfileChooser } from '@app/features/identity/components/profile-chooser/profile-chooser';
import { injectWideLayout } from '@app/layout/shell/wide-layout';
import { ErrorPage } from '@app/pages/error/error-page';
import { Breadcrumb, BreadcrumbItem } from '@app/shared/components/breadcrumb/breadcrumb';
import { ErrorSummary } from '@app/shared/components/error-summary/error-summary';
import { Notice } from '@app/shared/components/notice/notice';
import { pluralKey } from '@app/shared/pipes/translate-plural.pipe';

import {
  assessmentsToSend,
  hasTooLongNote,
  keptAssessments,
  optionalText,
  ReportAssessments,
} from '../../components/report-assessments/report-assessment-rules';
import { ReportAssessmentList } from '../../components/report-assessments/report-assessments';
import { DIRECTORY_PATH, productPath } from '../../models/directory';
import {
  ASSESSMENT_NOTE_MAX_LENGTH,
  CONSENT_TEXT_VERSION,
  ContributionCriterion,
  ContributionRequest,
  NARRATIVE_MAX_LENGTH,
  REPORT_CONTEXT_MAX_LENGTH,
  ReportPublishedState,
} from '../../models/experience-report';
import { DirectoryApiService } from '../../services/api/directory-api.service';
import { ExperienceReportLoad } from './experience-report-load';

/** The announcement of the offered count after the app types changed, as the list's search does. */
const RESULTS_KEY = 'common.results.shown';
const RESULTS_THROTTLE_MS = 1000;

function trimmedLength(control: AbstractControl<string>): number {
  return control.value.trim().length;
}

function requiredText(control: AbstractControl<string>): ValidationErrors | null {
  return trimmedLength(control) === 0 ? { required: true } : null;
}

function maxTrimmed(max: number): (control: AbstractControl<string>) => ValidationErrors | null {
  return (control) => (trimmedLength(control) > max ? { maxlength: { max, current: trimmedLength(control) } } : null);
}

function requiredValue(control: AbstractControl<string | null>): ValidationErrors | null {
  return control.value === null ? { required: true } : null;
}

function requiredTrue(control: AbstractControl<boolean>): ValidationErrors | null {
  return control.value ? null : { required: true };
}

/** A failed send shown in the error notice above the actions (UX copy U229). */
type SendFailure = { kind: 'unconfirmed' } | { kind: 'notice'; text: TextKey };

type Field = Omit<ServerErrorField, 'labelKey'> & { message: () => TextKey | null; labelKey?: string };

/**
 * S51 · Erfahrungsbericht at `/produkte/:id/erfahrungsbericht` (SPEC R-CTR-02, R-CTR-03; Handoff
 * §5.1 S51, §6.4; Figma 360 `2136:4005`, keyboard `2136:4187`, desktop `2026:1036`, error
 * `2039:1803`; S8-16a). Signed in only: `authGuard` asks a signed-out user to sign in and returns
 * here (owner decision S8-16 1 (a)); a draft survives an ended session, because the sign-in opens
 * over the page and the send is repeated after it (R-AUTH-03).
 *
 * - The path „Produkte › {{product}} › Erfahrungsbericht“ (`contribute.report.breadcrumb`), the H1
 *   `contribute.report.title`, the intro, then the form card: `common.requiredNote`, the error
 *   summary, the profile choice `pa-profile-chooser` (`contribute.report.profile` with the hint
 *   `publish.step3.hint`, owner decision 4 (a); without a profile `contribute.report.noProfile`),
 *   „Ihre Erfahrung“ (required, ≤ 5 000), the two optional fields with their question as a visible
 *   label above and the short label inside (Handoff v1.12, `aria-labelledby`), the app types
 *   (optional, several, `common.multiSelect.hint`; D5), „Zusätzlich einzelne Kriterien
 *   einschätzen“ (a disclosure with `pa-report-assessments`) and the consent checkbox — always
 *   shown, required, with the hint `contribute.report.consent.withdraw` (PRV-09 ⚖️).
 * - The criteria of the list are read when it opens and again when the app types change (SPEC
 *   §8.25, the same resolution the server checks against, CAT-15); an assessment of a criterion
 *   still offered keeps its note and its level while still allowed. The count is announced.
 * - Checked on submit only (Handoff §6.4): the summary takes the focus, each field shows its error,
 *   the page title starts with „Fehler:“. The server's field errors land at their fields
 *   (`applyServerErrors`, API-02) with German texts, never the server's sentence
 *   (`serverFieldMessage`, #587); `consent-required` at the checkbox (U233).
 * - The send carries the consent-text version and one `clientRequestId` per page (PUB-06); a
 *   `request-conflict` takes a new one. A refused send shows `contribute.report.error.title` with
 *   `contribute.report.rateLimited`, `errors.antiforgery` or `errors.server.body` above the actions,
 *   focused (U229); an unconfirmed address the notice of S20.
 * - After the send: S41 with the notice `contribute.report.success`, announced (owner decision 6 (a)).
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2136-4005
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2026-1036
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2136-4187 (keyboard)
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2039-1803 (error)
 * @spec docs/SPEC_v2.md R-CTR-02, R-CTR-03, §7.1, §7.2, §8.23, §8.25; docs/design_handoff_procureaccess_v1.md §5.1 (S51), §6.4
 * @invariants PUB-03, PUB-06, PUB-16, PRV-09, CAT-15, API-02, SEC-10, A11Y-01, A11Y-09
 */
@Component({
  selector: 'pa-experience-report',
  imports: [
    Breadcrumb,
    ConfirmRequiredNotice,
    ErrorPage,
    ErrorSummary,
    MatButtonModule,
    MatCheckboxModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressSpinnerModule,
    MatSelectModule,
    Notice,
    ProfileChooser,
    ReactiveFormsModule,
    ReportAssessmentList,
    RouterLink,
    TextFieldModule,
    TranslatePipe,
  ],
  templateUrl: './experience-report.html',
  styleUrl: './experience-report.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ExperienceReportPage {
  private readonly api = inject(DirectoryApiService);
  private readonly store = inject(ProcureAccessStore);
  private readonly router = inject(Router);
  private readonly announcer = inject(A11yAnnouncerService);
  private readonly pageTitle = inject(PageTitleStrategy);
  private readonly translate = inject(TranslateService);
  private readonly injector = inject(Injector);
  private destroyed = false;

  protected readonly view = inject(ExperienceReportLoad).view;
  protected readonly product = this.view.kind === 'form' ? this.view.product : null;
  protected readonly appTypeOptions = this.view.kind === 'form' ? this.view.appTypes : [];
  private readonly wide = injectWideLayout();
  protected readonly layout = computed(() => (this.wide() ? 'radios' : 'compact'));

  protected readonly breadcrumb: BreadcrumbItem[] =
    this.product === null
      ? []
      : [
          { label: this.translate.instant('shell.nav.directory') as string, link: `/${DIRECTORY_PATH}` },
          // A product taken from a product request has no page before its first report (S8-22a, P1 (a)).
          { label: this.product.name, link: this.product.hasPage ? productPath(this.product.id) : undefined },
          { label: this.translate.instant('contribute.report.breadcrumb') as string },
        ];
  /** „Abbrechen“ leads to S41, or to the search S40 while the product has no page. */
  protected readonly productLink =
    this.product === null ? '' : this.product.hasPage ? productPath(this.product.id) : `/${DIRECTORY_PATH}`;

  // The form (one instance per page; PUB-06)
  private clientRequestId = crypto.randomUUID();
  protected readonly profile = new FormControl<string | null>(null, { validators: [requiredValue] });
  protected readonly narrative = new FormControl('', { nonNullable: true, validators: [requiredText, maxTrimmed(NARRATIVE_MAX_LENGTH)] });
  protected readonly at = new FormControl('', { nonNullable: true, validators: [maxTrimmed(REPORT_CONTEXT_MAX_LENGTH)] });
  protected readonly version = new FormControl('', { nonNullable: true, validators: [maxTrimmed(REPORT_CONTEXT_MAX_LENGTH)] });
  protected readonly appTypes = new FormControl<string[]>([], { nonNullable: true });
  protected readonly consent = new FormControl(false, { nonNullable: true, validators: [requiredTrue] });

  /** The profile chosen in the chooser, mirrored for its two-way binding. */
  protected readonly profileId = signal<string | null>(null);
  protected readonly profileError = signal<TextKey | null>(null);
  protected readonly consentError = signal<TextKey | null>(null);

  protected readonly assessmentsOpen = signal(false);
  /** The offered criteria for the stated app types; null before the list was opened. */
  protected readonly criteria = signal<readonly ContributionCriterion[] | null>(null);
  protected readonly assessments = signal<ReportAssessments>(new Map());
  private criteriaRead: Subscription | null = null;

  protected readonly summary = signal<ErrorSummaryItem[]>([]);
  protected readonly failure = signal<SendFailure | null>(null);
  protected readonly busy = signal(false);
  private readonly submitted = signal(false);

  protected readonly ids = {
    narrative: 'pa-report-narrative',
    atQuestion: 'pa-report-at-question',
    at: 'pa-report-at',
    versionQuestion: 'pa-report-version-question',
    version: 'pa-report-version',
    appTypeQuestion: 'pa-report-app-type-question',
    appTypes: 'pa-report-app-types',
    assessments: 'pa-report-assessments',
    consent: 'pa-report-consent',
    consentError: 'pa-report-consent-error',
    consentHint: 'pa-report-consent-hint',
  };

  private readonly chooser = viewChild(ProfileChooser);
  private readonly confirmNotice = viewChild<ElementRef<HTMLElement>>('confirmNotice');
  private readonly failureNotice = viewChild<ElementRef<HTMLElement>>('failureNotice');

  /** Field errors show after the first submit (Handoff §6.4), server errors at once. */
  protected readonly errorState: ErrorStateMatcher = {
    isErrorState: (control) => !!control?.invalid && (this.submitted() || !!control.hasError('server')),
  };

  /** The ids that describe the checkbox: its error, then the hint. */
  protected readonly consentDescribedBy = computed(() =>
    [this.consentError() ? this.ids.consentError : null, this.ids.consentHint].filter((id) => id !== null).join(' '),
  );

  constructor() {
    inject(DestroyRef).onDestroy(() => {
      this.destroyed = true;
      this.criteriaRead?.unsubscribe();
    });

    // Other app types offer other criteria and levels (SPEC §8.25): read them again while the list was opened
    this.appTypes.valueChanges.pipe(takeUntilDestroyed()).subscribe(() => {
      if (this.criteria() !== null || this.criteriaRead !== null) this.readCriteria(true);
    });
    // Editing a field clears its server error, which the next submit would ask again; the consent its error
    this.consent.valueChanges.pipe(takeUntilDestroyed()).subscribe(() => this.consentError.set(this.submitted() ? this.consentMessage() : null));

    effect(() => {
      if (this.product !== null) {
        this.pageTitle.setPageTitleState({ params: { product: this.product.name }, error: this.summary().length > 0 });
      }
    });
  }

  protected profileChosen(id: string | null): void {
    this.profileId.set(id);
    this.profile.setValue(id);
    if (id !== null) this.profileError.set(null);
  }

  protected noProfile(): boolean {
    return this.chooser()?.empty() ?? false;
  }

  /** „Zusätzlich einzelne Kriterien einschätzen“: opens the list (and reads it the first time) or closes it; the focus stays. */
  protected toggleAssessments(): void {
    const open = !this.assessmentsOpen();
    this.assessmentsOpen.set(open);
    if (open && this.criteria() === null && this.criteriaRead === null) this.readCriteria(false);
  }

  protected narrativeMessage(): TextKey | null {
    if (this.narrative.hasError('server')) return this.serverMessage(this.narrative);
    if (this.narrative.hasError('required')) return { key: 'contribute.report.narrative.error' };
    return this.lengthMessage(this.narrative);
  }

  protected atMessage(): TextKey | null {
    return this.narrowMessage(this.at);
  }

  protected versionMessage(): TextKey | null {
    return this.narrowMessage(this.version);
  }

  protected appTypesMessage(): TextKey | null {
    return this.appTypes.hasError('server') ? this.serverMessage(this.appTypes) : null;
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    if (this.busy() || this.product === null) return;
    this.submitted.set(true);
    this.failure.set(null);
    // An answer of the server still at a field is dropped and asked again; the client's own rules stay
    for (const control of [this.profile, this.narrative, this.at, this.version, this.appTypes, this.consent]) control.updateValueAndValidity({ emitEvent: false });
    this.profileError.set(this.profileMessage());
    this.consentError.set(this.consentMessage());
    const lines = this.fieldLines();
    if (hasTooLongNote(this.assessments(), ASSESSMENT_NOTE_MAX_LENGTH)) {
      // K6 shows the error at its note field once it was left (Handoff §4.6)
      lines.push({ message: { key: 'errors.field.maxLength', params: { max: ASSESSMENT_NOTE_MAX_LENGTH, current: this.longestNote() } } });
    }
    if (lines.length > 0) {
      this.summary.set(lines);
      return;
    }
    this.summary.set([]);

    const body = this.body();
    const product = this.product;
    this.busy.set(true);
    this.store.incrementLoadingCount();
    try {
      await this.api.contribute(product.id, body);
    } catch (error: unknown) {
      if (!this.destroyed) this.refused(error);
      return;
    } finally {
      this.store.decrementLoadingCount();
      if (!this.destroyed) this.busy.set(false);
    }
    const state: ReportPublishedState = { reportPublished: true };
    await this.router.navigateByUrl(productPath(product.id), { state });
    // After S41's title, which the route change announces once S41 has rendered (S8-16b)
    await this.pageTitle.afterTitleAnnouncement();
    void this.announcer.announce('contribute.report.success', { product: product.name });
  }

  private body(): ContributionRequest {
    const appTypeIds = this.appTypes.value;
    const assessments = assessmentsToSend(this.assessments(), this.criteria() ?? []);
    return {
      contributorProfileId: this.profile.value!,
      clientRequestId: this.clientRequestId,
      narrative: this.narrative.value.trim(),
      assistiveTechnologyContext: optionalText(this.at.value),
      productVersionUsed: optionalText(this.version.value),
      ...(appTypeIds.length > 0 ? { context: { appTypeIds } } : {}),
      consent: { given: this.consent.value, textVersion: CONSENT_TEXT_VERSION },
      ...(assessments.length > 0 ? { assessments } : {}),
    };
  }

  /** Shows a refused report where it belongs (SPEC §8.23, UX copy §6.3 U233). */
  private refused(error: unknown): void {
    switch (problemTypeName(error)) {
      case 'validation': {
        const lines = applyServerErrors(
          error,
          (path) => this.serverField(path),
          (path, messages, field) => serverFieldMessage(path, messages, field && this.serverTexts(path)),
        );
        this.profileError.set(this.profileMessage());
        this.consentError.set(this.consentMessage());
        // The chooser and the checkbox show their own errors: their lines link to them
        this.summary.set(lines.map((line) => this.linkedLine(line)));
        return;
      }
      case 'consent-required':
        this.consent.setErrors({ required: true });
        this.consentError.set(this.consentMessage());
        this.summary.set(this.fieldLines());
        return;
      case 'email-unconfirmed':
        this.fail({ kind: 'unconfirmed' }, () => this.confirmNotice()?.nativeElement.focus());
        return;
      case 'rate-limit':
        this.fail({ kind: 'notice', text: { key: 'contribute.report.rateLimited', params: { minutes: problemDetails(error)?.retryAfterMinutes ?? 60 } } });
        return;
      case 'antiforgery':
        this.fail({ kind: 'notice', text: { key: 'errors.antiforgery' } });
        return;
      case 'request-conflict':
        // An earlier send of this page arrived with other content: a new id lets the next send through
        this.clientRequestId = crypto.randomUUID();
        this.fail({ kind: 'notice', text: { key: 'errors.server.body' } });
        return;
      default:
      // Anything else keeps the system states of the error interceptor (`not-found`, S80)
    }
  }

  private fail(failure: SendFailure, focus: () => void = () => this.failureNotice()?.nativeElement.focus()): void {
    this.failure.set(failure);
    afterNextRender(focus, { injector: this.injector });
  }

  /** Reads the offered criteria for the stated app types; a read still running is cancelled. */
  private readCriteria(changed: boolean): void {
    this.criteriaRead?.unsubscribe();
    this.store.incrementLoadingCount();
    let counted = true;
    const done = () => {
      if (counted) this.store.decrementLoadingCount();
      counted = false;
      this.criteriaRead = null;
    };
    this.criteriaRead = this.api.contributionCriteria(this.appTypes.value).subscribe({
      next: (answer) => {
        this.criteria.set(answer.criteria);
        this.assessments.set(keptAssessments(this.assessments(), answer.criteria));
        if (changed && this.assessmentsOpen()) {
          const count = answer.criteria.length;
          void this.announcer.announce(pluralKey(this.translate, RESULTS_KEY, count), { count }, {
            throttleMs: RESULTS_THROTTLE_MS,
            throttleKey: RESULTS_KEY,
          });
        }
      },
      // The error interceptor shows the failure; the list keeps what it showed
      error: done,
      complete: done,
    });
    // Unsubscribed before an answer (newer app types, the page left): the loading bar goes
    this.criteriaRead.add(done);
  }

  private profileMessage(): TextKey | null {
    if (this.profile.hasError('server')) return this.serverMessage(this.profile);
    return this.profile.hasError('required') ? { key: 'errors.field.requiredChoice' } : null;
  }

  private consentMessage(): TextKey | null {
    if (this.consent.hasError('server')) return this.serverMessage(this.consent);
    return this.consent.hasError('required') ? { key: 'contribute.report.consent.error' } : null;
  }

  private narrowMessage(control: FormControl<string>): TextKey | null {
    return control.hasError('server') ? this.serverMessage(control) : this.lengthMessage(control);
  }

  private lengthMessage(control: FormControl<string>): TextKey | null {
    const length = control.getError('maxlength') as { max: number; current: number } | null;
    return length ? { key: 'errors.field.maxLength', params: length } : null;
  }

  /** The German text `applyServerErrors` stored at the control (#587). */
  private serverMessage(control: AbstractControl): TextKey {
    return control.getError('server') as TextKey;
  }

  /**
   * The form's own texts for a field the server refused (SPEC §8.23; #587): the profile and the
   * consent keep the texts of their own checks, the narrative its required text, the text fields
   * their length; a consent to an older text version says so (U268).
   */
  private serverTexts(path: string): ServerFieldTexts {
    const length = (control: FormControl<string>) => control.value.trim().length;
    switch (path.split(/[.[]/)[0]) {
      case 'contributorProfileId':
        return { other: { key: 'errors.field.requiredChoice' } };
      case 'narrative':
        return { required: { key: 'contribute.report.narrative.error' }, length: length(this.narrative) };
      case 'assistiveTechnologyContext':
        return { length: length(this.at) };
      case 'productVersionUsed':
        return { length: length(this.version) };
      case 'consent':
        return { other: { key: path === 'consent.textVersion' ? 'contribute.report.consent.outdated' : 'contribute.report.consent.error' } };
      default:
        return {};
    }
  }

  /** The fields in the order of the form, with the label of their summary line (a visible label without „(optional)“). */
  private fields(): Field[] {
    return [
      { control: this.profile, id: this.chooser()?.focusId() ?? '', labelKey: 'contribute.report.profile', message: () => this.profileMessage() },
      { control: this.narrative, id: this.ids.narrative, labelKey: 'contribute.report.narrative', message: () => this.narrativeMessage() },
      { control: this.at, id: this.ids.at, labelKey: 'contribute.report.at.short', message: () => this.atMessage() },
      { control: this.version, id: this.ids.version, labelKey: 'contribute.report.version.short', message: () => this.versionMessage() },
      { control: this.appTypes, id: this.ids.appTypes, labelKey: 'contribute.report.appType.short', message: () => this.appTypesMessage() },
      // The checkbox's label is the whole consent text: its line is the message alone (Figma S51-E)
      { control: this.consent, id: `${this.ids.consent}-input`, message: () => this.consentMessage() },
    ];
  }

  private fieldLines(): ErrorSummaryItem[] {
    return this.fields().flatMap((field) => {
      const message = field.message();
      return message ? [{ message, field: field.labelKey ? { id: field.id, labelKey: field.labelKey } : { id: field.id } }] : [];
    });
  }

  /** The field of a server path (SPEC §8.23); `assessments[i]…` and `clientRequestId` stay lines without a link. */
  private serverField(path: string): ServerErrorField | undefined {
    const controls: Record<string, AbstractControl> = {
      contributorProfileId: this.profile,
      narrative: this.narrative,
      assistiveTechnologyContext: this.at,
      productVersionUsed: this.version,
      context: this.appTypes,
      consent: this.consent,
    };
    const control = controls[path.split(/[.[]/)[0]];
    const field = this.fields().find((candidate) => candidate.control === control);
    // `applyServerErrors` needs a label key; the consent's empty one is dropped by `linkedLine`
    return field ? { control: field.control, id: field.id, labelKey: field.labelKey ?? '' } : undefined;
  }

  /** A line of the consent has no label (see {@link fields}). */
  private linkedLine(line: ErrorSummaryItem): ErrorSummaryItem {
    return line.field?.labelKey === '' ? { message: line.message, field: { id: line.field.id } } : line;
  }

  private longestNote(): number {
    return Math.max(0, ...[...this.assessments().values()].map((draft) => draft.note.trim().length));
  }
}
