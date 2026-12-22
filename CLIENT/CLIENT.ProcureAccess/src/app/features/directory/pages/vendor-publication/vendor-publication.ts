// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { CdkStepperModule } from '@angular/cdk/stepper';
import { DOCUMENT } from '@angular/common';
import { afterNextRender, ChangeDetectionStrategy, Component, computed, effect, inject, Injector, signal, viewChild } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { RouterLink } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { Observable } from 'rxjs';

import { PageTitleStrategy } from '@app/core/a11y/page-title.strategy';
import { ErrorSummaryItem } from '@app/core/errors/error-summary-item';
import { VENDOR_PROFILE_KINDS } from '@app/features/identity/models/contributor-profile';
import { ProfileChooser } from '@app/features/identity/components/profile-chooser/profile-chooser';
import { ErrorPage } from '@app/pages/error/error-page';
import { Stepper } from '@app/shared/components/stepper/stepper';
import { injectServerToday } from '@app/shared/date/server-day';

import { entryPath } from '../../models/directory';
import { MY_CONTRIBUTIONS_PATH } from '../../models/my-contributions';
import { VendorPublicationResult } from '../../models/vendor-publication';
import { VendorConsentStep } from './steps/vendor-consent-step';
import { VendorCriteriaStep } from './steps/vendor-criteria-step';
import { VendorPreviewStep } from './steps/vendor-preview-step';
import { VendorProductStep } from './steps/vendor-product-step';
import { VendorTestStep } from './steps/vendor-test-step';
import { VendorDraft } from './vendor-draft';
import { VendorPublicationLoad } from './vendor-publication-load';
import { prefillDraft } from './vendor-republish';

/** The UX copy keys of the five step names, in order (`pageTitle.vendor.step`'s `{{step}}`). */
const STEP_NAME_KEYS = ['vendor.step1.name', 'vendor.step2.name', 'vendor.step3.name', 'vendor.step4.name', 'vendor.step5.name'] as const;

/** The index of step 4 „Zustimmung“ and step 5 „Vorschau und Veröffentlichen“. */
const CONSENT_STEP = 3;
const PREVIEW_STEP = 4;

/** What a step of steps 1 – 4 offers the page: its check on „Weiter“, with the lines of its error summary. */
interface CheckedStep {
  check(): Promise<ErrorSummaryItem[]>;
}

/**
 * S55 „Prüfergebnis veröffentlichen“ at `/beitragen/pruefergebnis` (SPEC R-VEN-01 – R-VEN-04;
 * Handoff §5.1 S55, §6.4; Figma step 1 `2145:3653`, step 2 `2145:4312`, step 4 `2027:1125`, error
 * `2039:1644`, 320 px `2039:2739`; S8-19, S8-20): Flow E, the direct way of a vendor or an auditor
 * into the directory, always „Angaben der Anbieterseite“ (Kanal 1, PUB-08). Signed in only
 * (`authGuard`).
 *
 * - H1 `vendor.title`, the intro `vendor.intro`, then `vendor.intro.label` and `vendor.noOrgNote`
 *   in one paragraph as in the frame (owner decision S8-19 2 (a)).
 * - **Without a vendor or auditor profile** (R-VEN-01): `vendor.noProfile` and the shared profile
 *   chooser with only these two kinds, which shows only „Neues Beitragsprofil anlegen“; the created
 *   profile is kept for step 5 and step 1 appears with the focus on its heading.
 * - **Stepper** (`pa-stepper`, linear, five steps; below 600 px the line `vendor.stepIndicator`):
 *   each step an outlined card with its name as H2, which takes the focus on a step change, the
 *   step's intro and `common.requiredNote`; a step change updates `pageTitle.vendor.step`.
 *   1. „Produkt“ ({@link VendorProductStep}); the secondary action is „Abbrechen“ → S53 (U57).
 *   2. „Prüfung“ ({@link VendorTestStep}).
 *   3. „Kriterien (optional)“ ({@link VendorCriteriaStep}) with „Ohne Kriterien weiter“.
 *   4. „Zustimmung“ ⚖️ ({@link VendorConsentStep}), never prefilled (R-VEN-05).
 *   5. „Vorschau und Veröffentlichen“ ({@link VendorPreviewStep}): the profile, the server's preview
 *      with the real entry card and „Prüfergebnis veröffentlichen“ (R-VEN-06). A refused consent
 *      returns to step 4 with its errors.
 * - **Success** in place (owner decision S8-20 1 (a)): H1 `vendor.success.title` with the focus and
 *   `pageTitle.vendor.success`, `vendor.success`, the link „Eintrag ansehen“ to S42.
 * - **Update mode** at `/beitragen/pruefergebnis/:entryId`, from S53 (R-VEN-07): H1
 *   `vendor.republish.title` and `vendor.republish.intro`, everything prefilled except the consent
 *   ({@link prefillDraft}), the product shown as text (owner decision S8-20 2 (a)), the profile
 *   fixed (PUB-15), the title `pageTitle.vendor.republish.step` (3 (a)); the publication is a new
 *   version of the same entry. A withdrawn entry is not offered: the page is „not found“.
 * - „Weiter“ checks its step: with errors the step's error summary takes the focus and the page
 *   title starts with „Fehler:“ (Handoff §6.4, Figma S55-E).
 * - The draft ({@link VendorDraft}) lives in this page's memory across the steps, never in browser
 *   storage (R-SET-02).
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2145-3653
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2145-4312
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2027-1125
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2039-1644 (error)
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2039-2739 (320 px)
 * @spec docs/SPEC_v2.md R-VEN-01 – R-VEN-07, §8.26, §8.27; docs/design_handoff_procureaccess_v1.md §5.1 (S55), §6.4
 * @invariants PUB-04, PUB-05, PUB-06, PUB-08, PUB-15, A11Y-01, A11Y-09
 */
@Component({
  selector: 'pa-vendor-publication',
  imports: [
    CdkStepperModule,
    ErrorPage,
    MatButtonModule,
    MatCardModule,
    MatProgressSpinnerModule,
    ProfileChooser,
    RouterLink,
    Stepper,
    TranslatePipe,
    VendorConsentStep,
    VendorCriteriaStep,
    VendorPreviewStep,
    VendorProductStep,
    VendorTestStep,
  ],
  templateUrl: './vendor-publication.html',
  styleUrl: './vendor-publication.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class VendorPublicationPage {
  private readonly pageTitle = inject(PageTitleStrategy);
  private readonly translate = inject(TranslateService);
  private readonly document = inject(DOCUMENT);
  private readonly injector = inject(Injector);

  protected readonly view = inject(VendorPublicationLoad).view;
  protected readonly draft = new VendorDraft(injectServerToday());
  protected readonly vendorKinds = VENDOR_PROFILE_KINDS;
  protected readonly stepNameKeys = STEP_NAME_KEYS;
  protected readonly cancelLink = `/${MY_CONTRIBUTIONS_PATH}`;

  /** The update mode (R-VEN-07): the entry the publication adds a version to. */
  protected readonly update = computed(() => this.draft.entryId() !== null);
  /** The user has a vendor or auditor profile (or has just created one): the stepper shows. */
  protected readonly profileReady = signal(this.view.kind === 'form' && this.view.hasVendorProfile);
  /** The answer of the publication: the page shows the success in place. */
  protected readonly result = signal<VendorPublicationResult | null>(null);
  protected readonly currentStep = signal(0);
  /** A „Weiter“ found errors in the current step: the page title starts with „Fehler:“. */
  private readonly errorShown = signal(false);
  private readonly checking = signal(false);

  private readonly stepper = viewChild(Stepper);
  private readonly criteriaStep = viewChild(VendorCriteriaStep);
  private readonly consentStep = viewChild(VendorConsentStep);
  private readonly previewStep = viewChild(VendorPreviewStep);
  private readonly stepNames = toSignal(this.translate.stream([...STEP_NAME_KEYS]) as Observable<Record<string, string>>, {
    initialValue: {},
  });

  constructor() {
    if (this.view.kind === 'form') {
      this.draft.options.set(this.view.options);
      this.draft.maxEvidences.set(this.view.maxTestEvidences);
      if (this.view.update !== null) prefillDraft(this.draft, this.view.update);
    }

    // The page title's parameters: the step (and the product of the update mode), and „Fehler:“
    // while the step shows its errors; after the publication the product only
    effect(() => {
      if (this.view.kind !== 'form') return;
      const product = this.draft.productName();
      if (this.result() !== null) {
        this.pageTitle.setPageTitleState({ params: { product } });
        return;
      }
      const step = this.currentStep();
      this.pageTitle.setPageTitleState({
        // `pageTitle.vendor.republish.step` names the product, `pageTitle.vendor.step` does not
        params: { n: step + 1, step: this.stepNames()[STEP_NAME_KEYS[step]] ?? '', ...(this.update() ? { product } : {}) },
        error: this.errorShown() || (step === PREVIEW_STEP && (this.previewStep()?.hasErrors() ?? false)),
      });
    });
  }

  protected stepChanged(index: number): void {
    this.errorShown.set(false);
    this.currentStep.set(index);
    // Step 3 reads its scope for what step 1 holds now (R-VEN-04), step 5 its preview (R-VEN-06)
    if (index === 2) void this.criteriaStep()?.open();
    if (index === PREVIEW_STEP) void this.previewStep()?.open();
  }

  protected entryLink(result: VendorPublicationResult): string {
    return entryPath(result.entryId);
  }

  /**
   * „Prüfergebnis veröffentlichen“ (R-VEN-06): step 5 sends; published, the page shows the success
   * in place; a refused consent returns to step 4, which shows the server's errors at its fields.
   */
  protected async submit(step: VendorPreviewStep): Promise<void> {
    const outcome = await step.send();
    this.errorShown.set(false);
    if (outcome.kind === 'published') {
      this.result.set(outcome.result);
      this.pageTitle.changePageInPlace('pageTitle.vendor.success');
      return;
    }
    if (outcome.kind !== 'consent') return;
    const stepper = this.stepper();
    if (stepper === undefined) return;
    stepper.selectedIndex = CONSENT_STEP;
    // After the step change, which focuses the heading: the summary then takes the focus
    afterNextRender(
      () => {
        if ((this.consentStep()?.showServerErrors(outcome.error) ?? []).length > 0) this.errorShown.set(true);
      },
      { injector: this.injector },
    );
  }

  /** The profile chooser of the gate created a profile: step 1 appears with the focus on its heading. */
  protected profileCreated(id: string | null): void {
    if (id === null) return;
    this.draft.profileId.set(id);
    this.profileReady.set(true);
    afterNextRender(
      () => {
        const heading = this.document.querySelector<HTMLElement>('.pa-vendor .pa-step__title');
        if (heading === null) return;
        heading.setAttribute('tabindex', '-1');
        heading.focus();
      },
      { injector: this.injector },
    );
  }

  /** „Weiter“: the step checks itself; complete, the stepper moves on (linear: the step is marked done first). */
  protected async next(step: CheckedStep): Promise<void> {
    if (this.checking()) return;
    this.checking.set(true);
    let lines: ErrorSummaryItem[];
    try {
      lines = await step.check();
    } finally {
      this.checking.set(false);
    }
    this.errorShown.set(lines.length > 0);
    if (lines.length === 0) this.moveOn(false);
  }

  /** „Ohne Kriterien weiter“ (R-VEN-04): step 3 sends nothing, its inputs stay for a return. */
  protected skipCriteria(): void {
    this.moveOn(true);
  }

  protected back(): void {
    this.stepper()?.previous();
  }

  private moveOn(criteriaSkipped: boolean): void {
    const stepper = this.stepper();
    if (stepper === undefined) return;
    if (stepper.selectedIndex === 2) this.draft.criteriaSkipped.set(criteriaSkipped);
    const current = stepper.selected;
    if (current !== undefined) current.completed = true;
    stepper.next();
  }
}
