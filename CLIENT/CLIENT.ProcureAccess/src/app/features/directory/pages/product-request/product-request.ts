// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import {
  afterNextRender,
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  effect,
  ElementRef,
  inject,
  Injector,
  signal,
  viewChild,
} from '@angular/core';
import { AbstractControl, FormControl, ReactiveFormsModule, ValidationErrors, ValidatorFn } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { ErrorStateMatcher } from '@angular/material/core';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';

import { PageTitleStrategy } from '@app/core/a11y/page-title.strategy';
import { ErrorSummaryItem, TextKey } from '@app/core/errors/error-summary-item';
import { applyServerErrors, problemTypeName, ServerErrorField } from '@app/core/errors/problem-details';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { ConfirmRequiredNotice } from '@app/features/identity/components/confirm-required-notice/confirm-required-notice';
import { ErrorSummary } from '@app/shared/components/error-summary/error-summary';
import { Notice } from '@app/shared/components/notice/notice';

import { PRODUCT_REQUEST_LIMITS, ProductRequest } from '../../models/product-request';
import { DirectoryApiService } from '../../services/api/directory-api.service';

type FieldName = keyof typeof PRODUCT_REQUEST_LIMITS;

function required(control: AbstractControl<string>): ValidationErrors | null {
  return control.value.trim().length === 0 ? { required: true } : null;
}

function maxLength(max: number): ValidatorFn {
  return (control: AbstractControl<string>) => (control.value.trim().length > max ? { maxlength: true } : null);
}

/** An address that starts with https:// (SPEC §7.2), checked like the server's absolute `https` URI (as S33). */
function httpsAddress(control: AbstractControl<string>): ValidationErrors | null {
  const value = control.value.trim();
  if (value.length === 0) return null;
  try {
    return new URL(value).protocol === 'https:' && /^https:\/\//i.test(value) ? null : { url: true };
  } catch {
    return { url: true };
  }
}

/** The fields in the order of the form. */
const FIELDS: readonly { name: FieldName; labelKey: string; id: string }[] = [
  { name: 'name', labelKey: 'contribute.productRequest.name', id: 'pa-product-request-name' },
  { name: 'vendor', labelKey: 'contribute.productRequest.vendor', id: 'pa-product-request-vendor' },
  { name: 'website', labelKey: 'contribute.productRequest.website', id: 'pa-product-request-website' },
];

/**
 * S52 · Produkt zur Aufnahme vorschlagen at `/beitragen/produkt-vorschlagen` (SPEC R-CTR-04, §8.24;
 * Handoff §5.3: no frame, form card as in S51; S8-16b). Signed in only (`authGuard`), no
 * organisation needed; reached from the empty state of S40 (owner decision S8-16 7 (a)).
 *
 * - H1 `contribute.productRequest.title`, the intro, then the form card: `common.requiredNote`,
 *   „Produktname“ and „Anbieter“ (required, ≤ 200 after trimming), „Webseite des Produkts
 *   (optional)“ (`https://` only, ≤ 2 048), and „Vorschlag senden“ with the button spinner.
 * - Checked on submit only (Handoff §6.4): `errors.field.required`, `.maxLength`, `.url`; the
 *   summary takes the focus, the page title starts with „Fehler:“. The server's field errors land
 *   at their fields (API-02); antiforgery is a line of the summary (as S50); an unconfirmed address
 *   shows the notice of S20 (SEC-10). The rate limit keeps the error interceptor's text.
 * - After the send the form gives way to `contribute.productRequest.sent` with the server's working
 *   days, focused (owner decision S8-16 6 (a)); the same proposal may be sent again later and is
 *   stored again (owner decision S8-13b 2 (a)).
 *
 * @spec docs/SPEC_v2.md R-CTR-04, §7.1, §7.2, §8.24; docs/design_handoff_procureaccess_v1.md §5.3, §6.4
 * @invariants API-02, SEC-10, PUB-03, A11Y-01, A11Y-09
 */
@Component({
  selector: 'pa-product-request',
  imports: [
    ConfirmRequiredNotice,
    ErrorSummary,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressSpinnerModule,
    Notice,
    ReactiveFormsModule,
    TranslatePipe,
  ],
  templateUrl: './product-request.html',
  styleUrl: './product-request.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProductRequestPage {
  private readonly api = inject(DirectoryApiService);
  private readonly store = inject(ProcureAccessStore);
  private readonly pageTitle = inject(PageTitleStrategy);
  private readonly translate = inject(TranslateService);
  private readonly injector = inject(Injector);
  private destroyed = false;

  protected readonly fields = FIELDS;
  protected readonly controls: Record<FieldName, FormControl<string>> = {
    name: new FormControl('', { nonNullable: true, validators: [required, maxLength(PRODUCT_REQUEST_LIMITS.name)] }),
    vendor: new FormControl('', { nonNullable: true, validators: [required, maxLength(PRODUCT_REQUEST_LIMITS.vendor)] }),
    website: new FormControl('', { nonNullable: true, validators: [httpsAddress, maxLength(PRODUCT_REQUEST_LIMITS.website)] }),
  };

  protected readonly summary = signal<ErrorSummaryItem[]>([]);
  protected readonly busy = signal(false);
  protected readonly confirmationRequired = signal(false);
  /** The working days the server named after the send; null while the form shows. */
  protected readonly sentDays = signal<number | null>(null);
  private readonly submitted = signal(false);

  private readonly confirmNotice = viewChild<ElementRef<HTMLElement>>('confirmNotice');
  private readonly sentNotice = viewChild<ElementRef<HTMLElement>>('sentNotice');

  /** Field errors show after the first submit (Handoff §6.4), server errors at once. */
  protected readonly errorState: ErrorStateMatcher = {
    isErrorState: (control) => !!control?.invalid && (this.submitted() || !!control.hasError('server')),
  };

  constructor() {
    inject(DestroyRef).onDestroy(() => (this.destroyed = true));
    effect(() => this.pageTitle.setPageTitleState({ error: this.summary().length > 0 }));
  }

  /** The message at a field, also its line of the error summary (E12). */
  protected message(name: FieldName): TextKey | null {
    const control = this.controls[name];
    if (control.hasError('server')) return { key: 'errors.field.server', params: { message: control.getError('server') as string } };
    if (control.hasError('required')) {
      const field = FIELDS.find((candidate) => candidate.name === name)!;
      return { key: 'errors.field.required', params: { field: this.translate.instant(field.labelKey) as string } };
    }
    if (control.hasError('url')) return { key: 'errors.field.url' };
    if (control.hasError('maxlength')) {
      return { key: 'errors.field.maxLength', params: { max: PRODUCT_REQUEST_LIMITS[name], current: control.value.trim().length } };
    }
    return null;
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    if (this.busy()) return;
    this.submitted.set(true);
    this.confirmationRequired.set(false);
    // An answer of the server still at a field is dropped and asked again; the client's own rules stay
    for (const field of FIELDS) this.controls[field.name].updateValueAndValidity();
    const lines = this.fieldLines();
    if (lines.length > 0) {
      this.summary.set(lines);
      return;
    }
    this.summary.set([]);

    const website = this.controls.website.value.trim();
    const body: ProductRequest = {
      name: this.controls.name.value.trim(),
      vendor: this.controls.vendor.value.trim(),
      ...(website === '' ? {} : { website }),
    };
    this.busy.set(true);
    this.store.incrementLoadingCount();
    try {
      const result = await this.api.requestProduct(body);
      if (this.destroyed) return;
      this.sentDays.set(result.reviewWorkingDays);
      afterNextRender(() => this.sentNotice()?.nativeElement.focus(), { injector: this.injector });
    } catch (error: unknown) {
      if (!this.destroyed) this.refused(error);
    } finally {
      this.store.decrementLoadingCount();
      if (!this.destroyed) this.busy.set(false);
    }
  }

  private refused(error: unknown): void {
    switch (problemTypeName(error)) {
      case 'validation':
        this.summary.set(applyServerErrors(error, (path) => this.serverField(path)));
        return;
      case 'email-unconfirmed':
        this.confirmationRequired.set(true);
        afterNextRender(() => this.confirmNotice()?.nativeElement.focus(), { injector: this.injector });
        return;
      case 'antiforgery':
        this.summary.set([{ message: { key: 'errors.antiforgery' } }]);
        return;
      default:
      // Anything else keeps the system states of the error interceptor (the rate limit, S80)
    }
  }

  private serverField(path: string): ServerErrorField | undefined {
    const field = FIELDS.find((candidate) => candidate.name === path);
    return field ? { control: this.controls[field.name], id: field.id, labelKey: this.labelOf(field.name) } : undefined;
  }

  private fieldLines(): ErrorSummaryItem[] {
    return FIELDS.flatMap((field) => {
      const message = this.message(field.name);
      return message ? [{ message, field: { id: field.id, labelKey: this.labelOf(field.name) } }] : [];
    });
  }

  /**
   * The label of a summary line. UX copy `errors.summary.item` asks for the visible label without
   * „(optional)“; the website's key has it in its text and no shorter key exists, so its line keeps
   * it (protocol S8-16b, open point).
   */
  private labelOf(name: FieldName): string {
    return FIELDS.find((field) => field.name === name)!.labelKey;
  }
}
