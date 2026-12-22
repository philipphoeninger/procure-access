// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import {
  afterNextRender,
  ChangeDetectionStrategy,
  Component,
  computed,
  ElementRef,
  inject,
  Injector,
  input,
  output,
  signal,
  viewChild,
} from '@angular/core';
import { AbstractControl, FormControl, ReactiveFormsModule, ValidationErrors } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { ErrorStateMatcher } from '@angular/material/core';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatRadioModule } from '@angular/material/radio';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';

import { ErrorSummaryItem, TextKey } from '@app/core/errors/error-summary-item';
import { applyServerErrors, problemDetails, problemTypeName, ServerErrorField } from '@app/core/errors/problem-details';
import { ErrorSummary } from '@app/shared/components/error-summary/error-summary';
import { pluralKey } from '@app/shared/pipes/translate-plural.pipe';
import { ConfirmRequiredNotice } from '../confirm-required-notice/confirm-required-notice';
import {
  ContributorProfile,
  DISPLAY_NAME_MAX_LENGTH,
  normalizeDisplayName,
  PROFILE_KINDS,
  profileKindKey,
  ProfileKind,
} from '../../models/contributor-profile';
import { ContributorProfileApiService } from '../../services/api/contributor-profile-api.service';

function requiredName(control: AbstractControl<string>): ValidationErrors | null {
  return normalizeDisplayName(control.value).length === 0 ? { required: true } : null;
}

function nameLength(control: AbstractControl<string>): ValidationErrors | null {
  return normalizeDisplayName(control.value).length > DISPLAY_NAME_MAX_LENGTH ? { maxlength: true } : null;
}

function requiredKind(control: AbstractControl<ProfileKind | null>): ValidationErrors | null {
  return control.value === null ? { required: true } : null;
}

type Field = ServerErrorField & { path: string; message: () => TextKey | null };

/** Counts the forms on a page, so the ids of two (a page and a dialog above it) never collide. */
let nextFormNumber = 0;

/**
 * The form of S50 „Beitragsprofil anlegen“ (SPEC R-CTR-01; UX copy §5.12; Handoff §5.3: form card
 * as in S51), used by the page at `/beitragen/profil` and by the dialog the profile chooser opens
 * (`publish.step3.createProfile` „→ S50 im Dialog“).
 *
 * `common.requiredNote`, „Anzeigename“ with the pseudonymity hint `contribute.profile.name.hint`,
 * the radio group „Als wer schreiben Sie?“ without a preselection, then „Profil anlegen“ with the
 * button spinner and, with `cancelable`, „Abbrechen“ before it. Fields are checked on submit
 * (Handoff §6.4): the name is required and at most 60 characters in its normal form (trimmed, runs
 * of white space as one space, NFC), the kind required (`errors.field.requiredChoice`); the server
 * checks the same. A failed submit shows the error summary with the focus. The server answers
 * 409 `display-name-taken` for a name that exists apart from case, spaces or composition: then
 * `contribute.profile.name.taken` shows at the field and in the summary until the name is edited.
 * 403 `email-unconfirmed` (SEC-10) shows `pa-confirm-required-notice` with the focus and keeps the
 * input for a second submit. Name and kind cannot be changed later; the form says nothing the UX
 * copy does not.
 *
 * @spec docs/SPEC_v2.md R-CTR-01, §7.2, §8.6; docs/design_handoff_procureaccess_v1.md §5.3, §6.4
 * @invariants API-02, SEC-10, PRV-04
 */
@Component({
  selector: 'pa-profile-form',
  imports: [
    ConfirmRequiredNotice,
    ErrorSummary,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressSpinnerModule,
    MatRadioModule,
    ReactiveFormsModule,
    TranslatePipe,
  ],
  templateUrl: './profile-form.html',
  styleUrl: './profile-form.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProfileForm {
  private readonly api = inject(ContributorProfileApiService);
  private readonly translate = inject(TranslateService);
  private readonly injector = inject(Injector);

  /** The kinds offered; S55 offers only vendor and auditor. All four by default. */
  readonly kinds = input<readonly ProfileKind[]>(PROFILE_KINDS);
  /** Shows „Abbrechen“ before the submit button (the dialog). */
  readonly cancelable = input(false);

  /** The profile as the server stored it. */
  readonly created = output<ContributorProfile>();
  /** „Abbrechen“ was chosen. */
  readonly cancelled = output<void>();
  /** Whether the error summary shows lines, for the page title's error state. */
  readonly errorsShown = output<boolean>();

  protected readonly kindKey = profileKindKey;
  protected readonly name = new FormControl('', { nonNullable: true, validators: [requiredName, nameLength] });
  protected readonly kind = new FormControl<ProfileKind | null>(null, { validators: [requiredKind] });

  protected readonly busy = signal(false);
  protected readonly summary = signal<ErrorSummaryItem[]>([]);
  /** True after the server refused the unconfirmed address (SEC-10). */
  protected readonly confirmationRequired = signal(false);
  protected readonly kindError = signal<TextKey | null>(null);

  private readonly prefix = `pa-profile-form-${nextFormNumber++}`;
  protected readonly nameId = `${this.prefix}-name`;
  protected readonly hintId = `${this.prefix}-name-hint`;
  protected readonly kindGroupId = `${this.prefix}-kind`;
  protected readonly kindErrorId = `${this.prefix}-kind-error`;
  /** The summary links to the first option; MatRadioButton gives its input the host id plus `-input`. */
  protected readonly firstKindInputId = computed(() => `${this.optionId(this.kinds()[0])}-input`);

  private readonly submitted = signal(false);
  private readonly confirmNotice = viewChild<ElementRef<HTMLElement>>('confirmNotice');

  /** Field errors show after the first submit (Handoff §6.4), server errors at once. */
  protected readonly errorState: ErrorStateMatcher = {
    isErrorState: (control) => !!control?.invalid && (this.submitted() || !!control.hasError('server') || !!control.hasError('taken')),
  };

  private fields(): Field[] {
    return [
      { path: 'displayName', control: this.name, id: this.nameId, labelKey: 'contribute.profile.name', message: () => this.nameMessage() },
      { path: 'kind', control: this.kind, id: this.firstKindInputId(), labelKey: 'contribute.profile.kind', message: () => this.kindMessage() },
    ];
  }

  protected optionId(kind: ProfileKind): string {
    return `${this.kindGroupId}-${kind}`;
  }

  /** The message at the name field, also the line of the error summary (E12). */
  protected nameMessage(): TextKey | null {
    if (this.name.hasError('server')) return { key: 'errors.field.server', params: { message: this.name.getError('server') } };
    if (this.name.hasError('taken')) return { key: 'contribute.profile.name.taken' };
    if (this.name.hasError('required')) {
      return { key: 'errors.field.required', params: { field: this.translate.instant('contribute.profile.name') as string } };
    }
    if (this.name.hasError('maxlength')) {
      return {
        key: 'errors.field.maxLength',
        params: { max: DISPLAY_NAME_MAX_LENGTH, current: normalizeDisplayName(this.name.value).length },
      };
    }
    return null;
  }

  /** The message under the kind group, also the line of the error summary. */
  protected kindMessage(): TextKey | null {
    if (this.kind.hasError('server')) return { key: 'errors.field.server', params: { message: this.kind.getError('server') } };
    if (this.kind.hasError('required')) return { key: 'errors.field.requiredChoice' };
    return null;
  }

  /** Choosing a kind clears its error. */
  protected kindChanged(): void {
    this.kindError.set(this.submitted() ? this.kindMessage() : null);
  }

  protected cancel(): void {
    this.cancelled.emit();
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    if (this.busy()) {
      return;
    }
    this.submitted.set(true);
    // An answer of the server still at the field (taken, server) is dropped and asked again;
    // the client's own rules stay.
    this.name.updateValueAndValidity();
    this.kindError.set(this.kindMessage());
    const invalid = this.fieldLines();
    if (invalid.length > 0) {
      this.showErrors(invalid);
      return;
    }
    this.busy.set(true);
    let profile: ContributorProfile;
    try {
      profile = await this.api.create({ displayName: normalizeDisplayName(this.name.value), kind: this.kind.value! });
    } catch (error: unknown) {
      this.busy.set(false);
      this.refused(error);
      return;
    }
    // Still busy: the host leaves the page or closes the dialog, and a second click must not
    // ask for the name that now exists.
    this.showErrors([]);
    this.created.emit(profile);
  }

  private refused(error: unknown): void {
    switch (problemTypeName(error)) {
      case 'email-unconfirmed':
        this.showErrors([]);
        this.confirmationRequired.set(true);
        afterNextRender(() => this.confirmNotice()?.nativeElement.focus(), { injector: this.injector });
        return;
      case 'antiforgery':
        this.showErrors([{ message: { key: 'errors.antiforgery' } }]);
        return;
      case 'rate-limit': {
        // 5 profiles per day per user 🔧 (SPEC §7.3; S9-06, #526): the minutes of the whole day.
        const minutes = problemDetails(error)?.retryAfterMinutes ?? 1;
        this.showErrors([{ message: { key: pluralKey(this.translate, 'errors.rateLimit', minutes), params: { minutes } } }]);
        return;
      }
      case 'display-name-taken':
        // Gone with the next edit of the field, like a server field error.
        this.name.setErrors({ ...this.name.errors, taken: true });
        this.name.markAsTouched();
        this.showErrors(this.fieldLines());
        return;
      case 'validation': {
        const fields = this.fields();
        const lines = applyServerErrors(error, (path) => fields.find((field) => field.path === path));
        this.kindError.set(this.kindMessage());
        this.showErrors(lines);
        return;
      }
      default:
        // Anything else keeps the system states of the error interceptor.
        this.showErrors([]);
    }
  }

  private showErrors(lines: ErrorSummaryItem[]): void {
    this.summary.set(lines);
    this.errorsShown.emit(lines.length > 0);
  }

  private fieldLines(): ErrorSummaryItem[] {
    return this.fields().flatMap((field) => {
      const message = field.message();
      return message ? [{ message, field: { id: field.id, labelKey: field.labelKey } }] : [];
    });
  }
}
