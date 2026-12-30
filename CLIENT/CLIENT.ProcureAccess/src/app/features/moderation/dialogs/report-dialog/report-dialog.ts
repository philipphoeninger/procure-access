// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, computed, DestroyRef, ElementRef, inject, signal, viewChild } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { AbstractControl, FormControl, ReactiveFormsModule, ValidationErrors } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { ErrorStateMatcher } from '@angular/material/core';
import { MAT_DIALOG_DATA, MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatRadioModule } from '@angular/material/radio';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { ErrorSummaryItem, TextKey } from '@app/core/errors/error-summary-item';
import { applyServerErrors, problemTypeName } from '@app/core/errors/problem-details';
import { serverFieldMessage } from '@app/core/errors/server-field-messages';
import { ConfirmRequiredNotice } from '@app/features/identity/components/confirm-required-notice/confirm-required-notice';
import { ErrorSummary } from '@app/shared/components/error-summary/error-summary';
import { Notice } from '@app/shared/components/notice/notice';
import { injectServerDay } from '@app/shared/date/server-day';

import { REPORT_DESCRIPTION_COUNTER_FROM, REPORT_DESCRIPTION_MAX_LENGTH, REPORT_REASONS, REPORT_TEXTS, ReportedItem, ReportReason } from '../../models/report';
import { ModerationApiService } from '../../services/api/moderation-api.service';

const REASON_KEY = 'moderation.report.reason';
const DESCRIPTION_KEY = 'moderation.report.description';

function requiredReason(control: AbstractControl<ReportReason | null>): ValidationErrors | null {
  return control.value === null ? { required: true } : null;
}

function requiredText(control: AbstractControl<string>): ValidationErrors | null {
  return control.value.trim().length === 0 ? { required: true } : null;
}

function textLength(control: AbstractControl<string>): ValidationErrors | null {
  return control.value.trim().length > REPORT_DESCRIPTION_MAX_LENGTH ? { maxlength: true } : null;
}

/**
 * S90 „Eintrag melden“ (R-MOD-02; Handoff §5.3 „Step 7: S90“, S13 dialog rules as S36; no Figma
 * frame): what is reported with its publisher, product and day, who learns what, one of five
 * reasons and a description. The texts per kind of item are in `REPORT_TEXTS`.
 *
 * - Title first focus. Checked on submit with the error summary, which takes the focus (API-02);
 *   from 1 800 characters the counter `common.counter`, announced only when the field is left.
 * - While sending: spinner before the label, `aria-disabled`; neither Escape nor „Abbrechen“
 *   closes the dialog until the answer is there.
 * - 201: the content is replaced by the confirmation — the title `moderation.report.sent.title`
 *   takes the focus, the text is announced — and „Schließen“.
 * - Refused: the error notice `moderation.report.error.title` above the actions, announced —
 *   `.own` (409 `own-content`), `.exists` (409 `report-exists`), `.gone` (404), `.rateLimited`
 *   (429), `errors.antiforgery`, else `common.error.retry`. An address that is not confirmed
 *   (403 `email-unconfirmed`; normally `pa-report-action` stopped before) shows its own notice.
 *
 * @spec docs/SPEC_v3.md R-MOD-02, §8.33; docs/design_handoff_procureaccess_v1.md §5.3, §6.4
 * @invariants API-02, API-05, SEC-10, A11Y-01, A11Y-09
 */
@Component({
  selector: 'pa-report-dialog',
  imports: [
    ConfirmRequiredNotice,
    ErrorSummary,
    MatButtonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressSpinnerModule,
    MatRadioModule,
    Notice,
    ReactiveFormsModule,
    TranslatePipe,
  ],
  templateUrl: './report-dialog.html',
  styleUrl: './report-dialog.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ReportDialog {
  /** Opens S90 for `item` with the focus on its title; closing it returns the focus to `opener`. */
  static open(dialog: MatDialog, item: ReportedItem, opener: HTMLElement): MatDialogRef<ReportDialog, void> {
    return dialog.open<ReportDialog, ReportedItem, void>(ReportDialog, {
      data: item,
      autoFocus: 'first-heading',
      // Not what had the focus when it opened: after a sign-in that is the page's H1
      restoreFocus: opener,
      panelClass: 'pa-dialog',
      maxWidth: '100vw',
    });
  }

  private readonly item = inject<ReportedItem>(MAT_DIALOG_DATA);
  private readonly ref = inject<MatDialogRef<ReportDialog, void>>(MatDialogRef);
  private readonly api = inject(ModerationApiService);
  private readonly translate = inject(TranslateService);
  private readonly announcer = inject(A11yAnnouncerService);
  private destroyed = false;

  protected readonly texts = REPORT_TEXTS[this.item.kind];
  protected readonly subject = {
    displayName: this.item.displayName,
    product: this.item.product,
    date: injectServerDay()(this.item.publishedAt),
  };
  protected readonly reasons = REPORT_REASONS;
  protected readonly maxLength = REPORT_DESCRIPTION_MAX_LENGTH;
  protected readonly ids = {
    reason: 'pa-report-reason',
    reasonError: 'pa-report-reason-error',
    description: 'pa-report-description',
  } as const;

  protected readonly reason = new FormControl<ReportReason | null>(null, { validators: [requiredReason] });
  protected readonly description = new FormControl('', { nonNullable: true, validators: [requiredText, textLength] });
  private readonly descriptionText = toSignal(this.description.valueChanges, { initialValue: '' });
  /** The counter's numbers from 1 800 characters on, counted as the server counts (trimmed); null below. */
  protected readonly counter = computed(() => {
    const current = this.descriptionText().trim().length;
    return current >= REPORT_DESCRIPTION_COUNTER_FROM ? { current, max: REPORT_DESCRIPTION_MAX_LENGTH } : null;
  });

  protected readonly busy = signal(false);
  protected readonly sent = signal(false);
  protected readonly summary = signal<ErrorSummaryItem[]>([]);
  /** The UX copy key of the error notice's text, or null. */
  protected readonly error = signal<string | null>(null);
  protected readonly unconfirmed = signal(false);
  private readonly submitted = signal(false);

  private readonly title = viewChild.required<ElementRef<HTMLElement>>('title');
  private readonly confirmNotice = viewChild<ElementRef<HTMLElement>>('confirmNotice');

  /** Field errors show after the first submit (Handoff §6.4), server errors at once. */
  protected readonly errorState: ErrorStateMatcher = {
    isErrorState: (control) => !!control?.invalid && (this.submitted() || !!control.hasError('server')),
  };

  constructor() {
    inject(DestroyRef).onDestroy(() => (this.destroyed = true));
  }

  /** The id of a reason's radio button; its input has the same with `-input`. */
  protected reasonId(reason: ReportReason): string {
    return `${this.ids.reason}-${reason}`;
  }

  /** The message under the reasons, also a line of the error summary (E12). */
  protected reasonMessage(): TextKey | null {
    return this.submitted() && this.reason.invalid ? { key: 'errors.field.requiredChoice' } : null;
  }

  /** The message at the description, also a line of the error summary (E12). */
  protected descriptionMessage(): TextKey | null {
    if (this.description.hasError('server')) return this.description.getError('server') as TextKey;
    if (this.description.hasError('required')) return this.requiredDescription();
    if (this.description.hasError('maxlength')) {
      return { key: 'errors.field.maxLength', params: { max: this.maxLength, current: this.description.value.trim().length } };
    }
    return null;
  }

  /** The counter is announced when the field is left, never while the user types (R-MOD-02). */
  protected descriptionLeft(): void {
    const counter = this.counter();
    if (counter !== null) void this.announcer.announce('common.counter', counter);
  }

  /** „Abbrechen“ and „Schließen“: closes unless the report is on its way. */
  protected close(): void {
    if (!this.busy()) this.ref.close();
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    if (this.busy()) return;
    this.submitted.set(true);
    this.error.set(null);
    this.unconfirmed.set(false);
    const missing = this.formErrors();
    this.summary.set(missing);
    const reason = this.reason.value;
    if (missing.length > 0 || reason === null) return;

    this.busy.set(true);
    this.ref.disableClose = true;
    try {
      await this.api.report(this.item, { reason, description: this.description.value.trim() });
    } catch (error: unknown) {
      if (!this.destroyed) this.refused(error);
      return;
    } finally {
      this.busy.set(false);
      this.ref.disableClose = false;
    }
    if (this.destroyed) return;
    this.sent.set(true);
    this.title().nativeElement.focus();
    void this.announcer.announce('moderation.report.sent');
  }

  private formErrors(): ErrorSummaryItem[] {
    const lines: ErrorSummaryItem[] = [];
    const reason = this.reasonMessage();
    if (reason !== null) lines.push({ message: reason, field: { id: this.firstReasonId, labelKey: REASON_KEY } });
    const description = this.descriptionMessage();
    if (description !== null) lines.push({ message: description, field: { id: this.ids.description, labelKey: DESCRIPTION_KEY } });
    return lines;
  }

  /** What the summary's line of the reasons focuses. */
  private readonly firstReasonId = `${this.reasonId(REPORT_REASONS[0])}-input`;

  private requiredDescription(): TextKey {
    return { key: 'errors.field.required', params: { field: this.translate.instant(DESCRIPTION_KEY) as string } };
  }

  /** Shows a refused report where it belongs (SPEC R-MOD-02, §8.33; UX copy §6.3). */
  private refused(error: unknown): void {
    switch (problemTypeName(error)) {
      case 'validation': {
        const lines = this.serverErrors(error);
        if (lines.length > 0) this.summary.set(lines);
        else this.error.set('common.error.retry');
        return;
      }
      case 'email-unconfirmed':
        this.unconfirmed.set(true);
        setTimeout(() => this.confirmNotice()?.nativeElement.focus());
        return;
      case 'own-content':
        this.error.set('moderation.report.own');
        return;
      case 'report-exists':
        this.error.set('moderation.report.exists');
        return;
      case 'not-found':
        this.error.set('moderation.report.gone');
        return;
      case 'rate-limit':
        this.error.set('moderation.report.rateLimited');
        return;
      case 'antiforgery':
        this.error.set('errors.antiforgery');
        return;
      default:
        this.error.set('common.error.retry');
    }
  }

  /** The field errors of the server in German (#587); a refused version, which nobody can correct here, is a line without a field. */
  private serverErrors(error: unknown): ErrorSummaryItem[] {
    return applyServerErrors(
      error,
      (path) => {
        if (path === 'reason') return { control: this.reason, id: this.firstReasonId, labelKey: REASON_KEY };
        if (path === 'description') return { control: this.description, id: this.ids.description, labelKey: DESCRIPTION_KEY };
        return undefined;
      },
      (path, messages) => {
        if (path === 'reason') return { key: 'errors.field.requiredChoice' };
        if (path !== 'description') return serverFieldMessage(path, messages);
        return serverFieldMessage(path, messages, { required: this.requiredDescription(), length: this.description.value.trim().length });
      },
    );
  }
}
