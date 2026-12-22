// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, computed, inject, input, signal } from '@angular/core';
import { AbstractControl, ReactiveFormsModule } from '@angular/forms';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { ErrorStateMatcher } from '@angular/material/core';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';

import { ErrorSummaryItem, TextKey } from '@app/core/errors/error-summary-item';
import { applyServerErrors } from '@app/core/errors/problem-details';
import { serverFieldMessage, ServerFieldTexts } from '@app/core/errors/server-field-messages';
import { injectWideLayout } from '@app/layout/shell/wide-layout';
import { ErrorSummary } from '@app/shared/components/error-summary/error-summary';
import { Notice } from '@app/shared/components/notice/notice';
import { formatGermanDate } from '@app/shared/date/german-date';

import { VENDOR_CONSENT_LIMITS } from '../../../models/vendor-publication';
import { VendorDraft } from '../vendor-draft';

/** The text fields of step 4, in the order of the frame (2 × 2 from 600 px). */
type ConsentField = 'givenBy' | 'onBehalfOf' | 'consentedAt' | 'evidenceNote';
const CONSENT_FIELDS: readonly ConsentField[] = ['givenBy', 'onBehalfOf', 'consentedAt', 'evidenceNote'];

/** The labels ⚖️ (UX copy §5.13); „Wie wurde zugestimmt? (optional)“ carries the word in its own text. */
const LABELS: Readonly<Record<ConsentField, string>> = {
  givenBy: 'vendor.step4.givenBy',
  onBehalfOf: 'vendor.step4.onBehalfOf',
  consentedAt: 'vendor.step4.date',
  evidenceNote: 'vendor.step4.note',
};

/** The server's field path of each control (SPEC §8.26). */
const PATHS: Readonly<Record<string, ConsentField | 'confirmed'>> = {
  'consent.givenBy': 'givenBy',
  'consent.onBehalfOf': 'onBehalfOf',
  'consent.consentedAt': 'consentedAt',
  'consent.evidenceNote': 'evidenceNote',
  'consent.confirmed': 'confirmed',
};

/**
 * Step 4 „Zustimmung“ of S55 ⚖️ (SPEC R-VEN-05, §8.26; Handoff §5.1 S55; Figma step 4 `2027:1125`,
 * error `2039:1644`):
 *
 * - In the update mode first `vendor.republish.consentNote` (PUB-05): the consent is asked again for
 *   every new version.
 * - „Zustimmung erteilt von“ and „für (auftraggebende Stelle)“ (required, ≤ 200), „Datum der
 *   Zustimmung“ (`TT.MM.JJJJ`, a text field as step 2, not in the future, `common.date.hint`) and
 *   „Wie wurde zugestimmt? (optional)“ (≤ 200): one column at 360 px, 2 × 2 from 600 px.
 * - The checkbox `vendor.step4.confirm` (required; `vendor.step4.confirm.error` under it), then the
 *   info notice `vendor.step4.notShown`.
 * - **Never prefilled** (PUB-05, PUB-08): the draft starts empty and the update mode leaves it so.
 *
 * Checked on „Weiter“ ({@link check}); the server's field errors at `consent.*` land at their
 * field ({@link showServerErrors}).
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2027-1125
 * @spec docs/SPEC_v2.md R-VEN-05, §8.26; docs/design_handoff_procureaccess_v1.md §5.1 (S55), §6.4
 * @invariants PUB-05, PUB-08, PRV-08, API-02, A11Y-01
 */
@Component({
  selector: 'pa-vendor-consent-step',
  imports: [ErrorSummary, MatCheckboxModule, MatFormFieldModule, MatInputModule, Notice, ReactiveFormsModule, TranslatePipe],
  templateUrl: './vendor-consent-step.html',
  styleUrl: './vendor-step.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class VendorConsentStep {
  private readonly translate = inject(TranslateService);

  readonly draft = input.required<VendorDraft>();

  protected readonly fields = CONSENT_FIELDS;
  protected readonly labels = LABELS;
  /** From 600 px a long label floats in its field; below it stands above (#586). */
  protected readonly wideLayout = injectWideLayout();
  /** `common.date.hint`'s example: the server's today, the latest day the field accepts (TD-116). */
  protected readonly dateExample = computed(() => formatGermanDate(this.draft().today()));
  protected readonly summary = signal<ErrorSummaryItem[]>([]);
  /** Field errors show after the first „Weiter“ (Handoff §6.4), or once the server named the field. */
  private readonly submitted = signal(false);
  protected readonly confirmError = signal<TextKey | null>(null);
  protected readonly update = computed(() => this.draft().entryId() !== null);

  protected readonly ids = {
    confirm: 'pa-vendor-consent-confirm',
    confirmError: 'pa-vendor-consent-confirm-error',
  };

  protected readonly errorState: ErrorStateMatcher = {
    isErrorState: (control) => !!control?.invalid && (this.submitted() || control.hasError('server')),
  };

  protected fieldId(field: ConsentField): string {
    return `pa-vendor-consent-${field}`;
  }

  protected control(field: ConsentField): AbstractControl<string> {
    return this.draft()[field];
  }

  /** The message the field shows: only in its error state, so the date hint stays until then. */
  protected shownMessage(field: ConsentField): TextKey | null {
    return this.errorState.isErrorState(this.control(field), null) ? this.message(field) : null;
  }

  protected confirmChanged(): void {
    if (this.confirmError() !== null) this.confirmError.set(this.confirmMessage());
  }

  /** „Weiter“ of step 4: every field and the confirmation (R-VEN-05). Returns the lines of the error summary. */
  check(): Promise<ErrorSummaryItem[]> {
    const draft = this.draft();
    this.submitted.set(true);
    for (const field of CONSENT_FIELDS) this.control(field).updateValueAndValidity({ emitEvent: false });
    draft.confirmed.updateValueAndValidity({ emitEvent: false });
    this.confirmError.set(this.confirmMessage());
    const lines = this.lines();
    this.summary.set(lines);
    return Promise.resolve(lines);
  }

  /**
   * The server refused the consent (400 at `consent.*`, SPEC §8.26): each message at its field and
   * the lines in the step's summary, which the page shows when it returns here; a message of
   * another step's field stays a line without a link. Returns the lines.
   */
  showServerErrors(error: unknown): ErrorSummaryItem[] {
    const draft = this.draft();
    const lines = applyServerErrors(
      error,
      (path) => {
        const field = PATHS[path];
        if (field === undefined) return undefined;
        if (field === 'confirmed') return { control: draft.confirmed, id: `${this.ids.confirm}-input`, labelKey: '' };
        return { control: this.control(field), id: this.fieldId(field), labelKey: LABELS[field] };
      },
      (path, messages, field) => serverFieldMessage(path, messages, field && this.serverTexts(PATHS[path])),
    );
    if (lines.length === 0) return [];
    this.confirmError.set(this.confirmMessage());
    // The checkbox's label is the whole confirmation: its line is the message alone (as S51's consent)
    const shown = lines.map((line) => (line.field !== undefined && line.field.labelKey === '' ? { message: line.message, field: { id: line.field.id } } : line));
    this.summary.set(shown);
    return shown;
  }

  /** The step's own texts for a field the server refused (#587): its required text, its length, the confirmation's text. */
  private serverTexts(field: ConsentField | 'confirmed' | undefined): ServerFieldTexts {
    if (field === undefined) return {};
    if (field === 'confirmed') return { other: { key: 'vendor.step4.confirm.error' } };
    return { required: this.requiredMessage(field), length: this.control(field).value.trim().length };
  }

  private requiredMessage(field: ConsentField): TextKey {
    return { key: 'errors.field.required', params: { field: this.translate.instant(LABELS[field]) as string } };
  }

  /** The message at a field, also its line of the error summary (E12); a server error holds its German text (#587). */
  private message(field: ConsentField): TextKey | null {
    const control = this.control(field);
    if (control.hasError('server')) return control.getError('server') as TextKey;
    if (control.hasError('required')) return this.requiredMessage(field);
    if (control.hasError('date')) return { key: 'errors.field.date' };
    if (control.hasError('dateFuture')) return { key: 'errors.field.dateFuture' };
    if (control.hasError('maxlength')) {
      return { key: 'errors.field.maxLength', params: { max: VENDOR_CONSENT_LIMITS[field as keyof typeof VENDOR_CONSENT_LIMITS], current: control.value.trim().length } };
    }
    return null;
  }

  private confirmMessage(): TextKey | null {
    const confirmed = this.draft().confirmed;
    if (confirmed.hasError('server')) return confirmed.getError('server') as TextKey;
    return confirmed.value ? null : { key: 'vendor.step4.confirm.error' };
  }

  private lines(): ErrorSummaryItem[] {
    const lines: ErrorSummaryItem[] = [];
    for (const field of CONSENT_FIELDS) {
      const message = this.control(field).invalid ? this.message(field) : null;
      if (message !== null) lines.push({ message, field: { id: this.fieldId(field), labelKey: LABELS[field] } });
    }
    const confirm = this.confirmError();
    // The checkbox's label is the whole confirmation: the line is the message alone (Figma S55-E)
    if (confirm !== null) lines.push({ message: confirm, field: { id: `${this.ids.confirm}-input` } });
    return lines;
  }
}
