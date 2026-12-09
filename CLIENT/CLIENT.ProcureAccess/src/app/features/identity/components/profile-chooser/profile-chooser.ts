// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, computed, DestroyRef, inject, input, model, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatRadioChange, MatRadioModule } from '@angular/material/radio';
import { TranslatePipe } from '@ngx-translate/core';
import { firstValueFrom } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { TextKey } from '@app/core/errors/error-summary-item';
import { CreateProfileDialog } from '../../dialogs/create-profile-dialog/create-profile-dialog';
import { ContributorProfile, PROFILE_KINDS, profileKindLabelKey, ProfileKind } from '../../models/contributor-profile';
import { ContributorProfileApiService } from '../../services/api/contributor-profile-api.service';

/** Counts the choosers on a page, so their ids never collide. */
let nextChooserNumber = 0;

/**
 * „Unter welchem Beitragsprofil?“ — choose one of the signed-in user's contributor profiles or
 * create one (SPEC R-PUB-05, R-CTR-01, R-VEN-01; S8-12). The one component S35 step 3
 * (`publish.step3.question`), S51 (`contribute.report.profile`) and S55 (`vendor.step5.profile`)
 * use; the host passes its own text as the legend and, if it has one, a hint.
 *
 * A group of radio buttons, one per profile: the display name and, after it, the kind as the
 * directory names it (`signals.source.kind.*`), so two profiles are told apart and the user sees
 * what readers will see. No profile is preselected. Below the group „Neues Beitragsprofil anlegen“
 * (`publish.step3.createProfile`) opens S50 as a dialog; the new profile joins the group, is
 * chosen and announced (`contribute.profile.created`), and the focus returns to the button.
 * With `kinds` (S55: vendor and auditor) only profiles of these kinds are offered and created.
 * Without any profile the group is not rendered and only the button shows; the host adds its own
 * note (`contribute.report.noProfile`) while {@link empty} is true.
 *
 * The host owns the rule: `value` is the chosen profile id (two-way), `error` the host's message
 * for a missing choice, shown under the group and linked with `aria-describedby`; the error
 * summary of the host links to `focusId`. A host that must not offer a choice (an update, PUB-15)
 * does not render the chooser. The profiles are loaded once when the component is created; a
 * failure keeps the system states of the error interceptor and leaves the button.
 *
 * @spec docs/SPEC_v2.md R-PUB-05, R-CTR-01, R-VEN-01; docs/design_handoff_procureaccess_v1.md §5.3
 * @invariants PRV-04, SEC-10
 */
@Component({
  selector: 'pa-profile-chooser',
  imports: [MatButtonModule, MatRadioModule, TranslatePipe],
  templateUrl: './profile-chooser.html',
  styleUrl: './profile-chooser.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProfileChooser {
  private readonly api = inject(ContributorProfileApiService);
  private readonly dialog = inject(MatDialog);
  private readonly announcer = inject(A11yAnnouncerService);
  private destroyed = false;

  /** The UX copy key of the legend, the host's question or label. */
  readonly legendKey = input.required<string>();
  /** The UX copy key of a hint under the legend, e.g. `publish.step3.hint`. */
  readonly hintKey = input<string | null>(null);
  /** The kinds offered and created; all four by default. */
  readonly kinds = input<readonly ProfileKind[]>(PROFILE_KINDS);
  /** The host's message for the group (a missing choice), or null. */
  readonly error = input<TextKey | null>(null);
  /** The id of the chosen profile; null without a choice. */
  readonly value = model<string | null>(null);

  protected readonly kindLabelKey = profileKindLabelKey;
  private readonly all = signal<readonly ContributorProfile[]>([]);
  /** The profiles of the offered kinds, oldest first as the server lists them. */
  protected readonly profiles = computed(() => this.all().filter((profile) => this.kinds().includes(profile.kind)));
  private readonly loaded = signal(false);
  /** The user's profiles are loaded and none is offered: the host shows its note (S51 `contribute.report.noProfile`). */
  readonly empty = computed(() => this.loaded() && this.profiles().length === 0);

  private readonly prefix = `pa-profile-chooser-${nextChooserNumber++}`;
  protected readonly hintId = `${this.prefix}-hint`;
  protected readonly errorId = `${this.prefix}-error`;
  protected readonly groupName = `${this.prefix}-profile`;
  protected readonly createId = `${this.prefix}-create`;

  /**
   * What the host's error summary links to: the first option, or the button without a profile.
   * MatRadioButton gives its input the host id plus `-input`.
   */
  readonly focusId = computed(() => {
    const first = this.profiles()[0];
    return first ? `${this.optionId(first)}-input` : this.createId;
  });

  /** The ids that describe the group: the hint, then the error. */
  protected readonly describedBy = computed(() => {
    const ids = [this.hintKey() ? this.hintId : null, this.error() ? this.errorId : null].filter((id) => id !== null);
    return ids.length > 0 ? ids.join(' ') : null;
  });

  constructor() {
    inject(DestroyRef).onDestroy(() => (this.destroyed = true));
    void this.load();
  }

  protected optionId(profile: ContributorProfile): string {
    return `${this.prefix}-${profile.id}`;
  }

  protected chosen(change: MatRadioChange): void {
    this.value.set(change.value as string);
  }

  /** Opens S50 as a dialog; a created profile joins the group and is chosen. */
  protected async create(): Promise<void> {
    const profile = await firstValueFrom(CreateProfileDialog.open(this.dialog, this.kinds()).afterClosed(), {
      defaultValue: undefined,
    });
    if (!profile || this.destroyed) {
      return;
    }
    this.all.update((profiles) => [...profiles, profile]);
    this.value.set(profile.id);
    void this.announcer.announce('contribute.profile.created', { name: profile.displayName });
  }

  private async load(): Promise<void> {
    let profiles: ContributorProfile[];
    try {
      profiles = await this.api.mine();
    } catch {
      // The error interceptor has shown the failure; creating a profile stays possible.
      return;
    }
    if (this.destroyed) {
      return;
    }
    // A profile created while the list was on its way stays.
    this.all.update((created) => [...profiles.filter((p) => !created.some((c) => c.id === p.id)), ...created]);
    this.loaded.set(true);
  }
}
