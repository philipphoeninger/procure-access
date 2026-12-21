// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { afterNextRender, ChangeDetectionStrategy, Component, computed, DestroyRef, ElementRef, inject, Injector, input, signal, viewChild } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';

import { ErrorSummaryItem, TextKey } from '@app/core/errors/error-summary-item';
import { problemDetails, problemFieldErrors, problemTypeName } from '@app/core/errors/problem-details';
import { serverFieldMessage } from '@app/core/errors/server-field-messages';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { VENDOR_PROFILE_KINDS } from '@app/features/identity/models/contributor-profile';
import { ConfirmRequiredNotice } from '@app/features/identity/components/confirm-required-notice/confirm-required-notice';
import { ProfileChooser } from '@app/features/identity/components/profile-chooser/profile-chooser';
import { ErrorSummary } from '@app/shared/components/error-summary/error-summary';
import { Notice } from '@app/shared/components/notice/notice';

import { EntryCard } from '../../../components/entry-card/entry-card';
import { EntryPreview } from '../../../models/product-page';
import { VendorPublicationResult } from '../../../models/vendor-publication';
import { DirectoryApiService } from '../../../services/api/directory-api.service';
import { VendorDraft } from '../vendor-draft';

/** What a send of step 5 came to: published, refused at the consent of step 4, or refused here. */
export type VendorSendOutcome =
  | { kind: 'published'; result: VendorPublicationResult }
  /** The server refused a field of the consent (400 at `consent.*`): the page shows step 4 with it. */
  | { kind: 'consent'; error: unknown }
  | { kind: 'shown' };

/** A refusal shown in place: the notice of an unconfirmed address, or an error notice with its text. */
type SendFailure = { kind: 'unconfirmed' } | { kind: 'notice'; text: TextKey };

/**
 * Step 5 „Vorschau und Veröffentlichen“ of S55 (SPEC R-VEN-06, R-VEN-07, §8.26, §8.27; Handoff
 * §5.1 S55, §5.3 — no Figma frame):
 *
 * - **Profile** first, because the preview shows it (K3): „Veröffentlichen als“ — the shared
 *   chooser with only vendor and auditor profiles, no preselection; a profile created in the gate
 *   is chosen. In the update mode no choice: `publish.step3.fixed` names the entry's profile
 *   (PUB-15).
 * - **Preview** once a profile is known: H3 `vendor.step5.preview`, the product's name and vendor
 *   line, then the real entry card K1 – K4 (`pa-entry-card`) from the server's preview (SPEC
 *   §8.27) — the card the product page shows after the publication, member for member; without
 *   assessments K1 reads `signals.fulfillment.none` (PUB-14). The card is not `linked`: no link
 *   to the entry or its criteria, as a product or an entry that does not exist yet has no id. Read
 *   again whenever the step opens or the profile changes.
 * - A refused preview shows its lines in the step's error summary (German texts of the server's
 *   field errors, `serverFieldMessage`, #587; the user
 *   goes back with „Zurück“), so a wrong field shows before a consent is confirmed.
 * - **Send** ({@link send}): the statement with the consent of step 4 and one `clientRequestId`
 *   per page (PUB-06) — `POST`, or `PUT …/{entryId}` in the update mode. A refusal shows here: the
 *   error notice `publish.error.title` with `publish.error.busy` (`conflict`),
 *   `vendor.error.withdrawn`, `publish.error.profileMismatch`, `errors.server.body`
 *   (`request-conflict`, with a new id), `contribute.report.rateLimited` or `errors.antiforgery`,
 *   focused; the notice of S20 for an unconfirmed address.
 *
 * @spec docs/SPEC_v2.md R-VEN-06, R-VEN-07, §8.26, §8.27; docs/design_handoff_procureaccess_v1.md §4.8, §5.1 (S55), §5.3
 * @invariants PUB-06, PUB-08, PUB-14, PUB-15, PRV-04, PRV-08, SIG-09, A11Y-01
 */
@Component({
  selector: 'pa-vendor-preview-step',
  imports: [ConfirmRequiredNotice, EntryCard, ErrorSummary, Notice, ProfileChooser, TranslatePipe],
  templateUrl: './vendor-preview-step.html',
  styleUrl: './vendor-step.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class VendorPreviewStep {
  private readonly directory = inject(DirectoryApiService);
  private readonly store = inject(ProcureAccessStore);
  private readonly injector = inject(Injector);
  private destroyed = false;

  readonly draft = input.required<VendorDraft>();

  protected readonly vendorKinds = VENDOR_PROFILE_KINDS;
  protected readonly preview = signal<EntryPreview | null>(null);
  protected readonly summary = signal<ErrorSummaryItem[]>([]);
  /** The step shows its error summary: the page title starts with „Fehler:“ (Handoff §6.4). */
  readonly hasErrors = computed(() => this.summary().length > 0);
  protected readonly profileError = signal<TextKey | null>(null);
  protected readonly failure = signal<SendFailure | null>(null);
  /** The publication is on its way: the button shows its spinner and does not send again. */
  readonly busy = signal(false);

  private readonly chooser = viewChild(ProfileChooser);
  private readonly failureNotice = viewChild<ElementRef<HTMLElement>>('failureNotice');
  private readonly confirmNotice = viewChild<ElementRef<HTMLElement>>('confirmNotice');

  protected readonly cardId = 'pa-vendor-preview-card';
  protected readonly vendorLine = computed<TextKey | null>(() => {
    const vendor = this.preview()?.product.vendor;
    return vendor ? { key: 'candidate.vendorLine', params: { vendor } } : null;
  });

  private readNumber = 0;

  constructor() {
    inject(DestroyRef).onDestroy(() => (this.destroyed = true));
  }

  /** The page opens step 5: the preview of what steps 1 – 3 hold now. */
  open(): Promise<void> {
    this.failure.set(null);
    return this.readPreview();
  }

  protected chooseProfile(id: string | null): void {
    this.draft().profileId.set(id);
    this.profileError.set(null);
    void this.readPreview();
  }

  /**
   * „Prüfergebnis veröffentlichen“ (R-VEN-06): a profile first, then the request. The page has
   * checked steps 1 – 4 on their „Weiter“.
   */
  async send(): Promise<VendorSendOutcome> {
    const draft = this.draft();
    if (this.busy()) return { kind: 'shown' };
    this.failure.set(null);
    if (draft.profileId() === null) {
      const message: TextKey = { key: 'errors.field.requiredChoice' };
      this.profileError.set(message);
      this.summary.set([{ message, field: { id: this.chooser()?.focusId() ?? '', labelKey: 'vendor.step5.profile' } }]);
      return { kind: 'shown' };
    }
    this.summary.set([]);
    this.busy.set(true);
    this.store.incrementLoadingCount();
    try {
      const result = await this.directory.publishVendor(draft.publicationRequest(), draft.entryId());
      return { kind: 'published', result };
    } catch (error: unknown) {
      if (this.destroyed) return { kind: 'shown' };
      if (problemTypeName(error) === 'validation' && Object.keys(problemFieldErrors(error)).some((path) => path.startsWith('consent.'))) {
        return { kind: 'consent', error };
      }
      this.refused(error);
      return { kind: 'shown' };
    } finally {
      this.store.decrementLoadingCount();
      if (!this.destroyed) this.busy.set(false);
    }
  }

  /** Reads the preview for the chosen profile (SPEC §8.27); an answer for an older state is dropped. */
  private async readPreview(): Promise<void> {
    const draft = this.draft();
    const number = ++this.readNumber;
    this.preview.set(null);
    this.summary.set([]);
    if (draft.profileId() === null) return;
    this.store.incrementLoadingCount();
    try {
      const preview = await this.directory.vendorPreview(draft.previewRequest(), draft.entryId());
      if (this.destroyed || number !== this.readNumber) return;
      this.preview.set(preview);
    } catch (error: unknown) {
      if (!this.destroyed && number === this.readNumber) this.refused(error);
    } finally {
      this.store.decrementLoadingCount();
    }
  }

  /** Shows a refused preview or publication where it belongs (SPEC §8.26, §8.27; UX copy §6.3). */
  private refused(error: unknown): void {
    switch (problemTypeName(error)) {
      case 'validation':
        // A field of steps 1 – 3 the client let through: a line in German without a link, the user goes back (#587)
        this.summary.set(
          Object.entries(problemFieldErrors(error))
            .filter(([, messages]) => messages.length > 0)
            .map(([path, messages]) => ({ message: serverFieldMessage(path, messages) })),
        );
        return;
      case 'selection-excluded':
        this.summary.set([{ message: { key: 'criteria.select.error.excluded' } }]);
        return;
      case 'profile-kind':
        // Only a vendor or auditor profile is offered; another kind is the gate's case (R-VEN-01)
        this.summary.set([{ message: { key: 'vendor.noProfile' } }]);
        return;
      case 'profile-mismatch':
        this.fail({ kind: 'notice', text: { key: 'publish.error.profileMismatch' } });
        return;
      case 'entry-withdrawn':
        this.fail({ kind: 'notice', text: { key: 'vendor.error.withdrawn' } });
        return;
      case 'conflict':
        this.fail({ kind: 'notice', text: { key: 'publish.error.busy' } });
        return;
      case 'request-conflict':
        // An earlier send of this page arrived with other content: a new id lets the next send through
        this.draft().clientRequestId = crypto.randomUUID();
        this.fail({ kind: 'notice', text: { key: 'errors.server.body' } });
        return;
      case 'rate-limit':
        this.fail({ kind: 'notice', text: { key: 'contribute.report.rateLimited', params: { minutes: problemDetails(error)?.retryAfterMinutes ?? 60 } } });
        return;
      case 'antiforgery':
        this.fail({ kind: 'notice', text: { key: 'errors.antiforgery' } });
        return;
      case 'email-unconfirmed':
        this.failure.set({ kind: 'unconfirmed' });
        afterNextRender(() => this.confirmNotice()?.nativeElement.focus(), { injector: this.injector });
        return;
      default:
      // Anything else keeps the system states of the error interceptor (`not-found`, S80)
    }
  }

  private fail(failure: SendFailure): void {
    this.failure.set(failure);
    afterNextRender(() => this.failureNotice()?.nativeElement.focus(), { injector: this.injector });
  }
}
