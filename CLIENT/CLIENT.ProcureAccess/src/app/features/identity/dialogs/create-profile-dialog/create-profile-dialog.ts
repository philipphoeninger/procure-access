// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { TranslatePipe } from '@ngx-translate/core';

import { ProfileForm } from '../../components/profile-form/profile-form';
import { ContributorProfile, PROFILE_KINDS, ProfileKind } from '../../models/contributor-profile';

/** What the dialog is opened with: the kinds its form offers. */
export interface CreateProfileDialogData {
  kinds: readonly ProfileKind[];
}

/**
 * S50 „Beitragsprofil anlegen“ as a dialog (UX copy §5.9 `publish.step3.createProfile` „→ S50 im
 * Dialog“; Handoff §5.3: S13 dialog rules — 600 px, full screen below 600 px, initial focus in the
 * first field, focus back to the opener). The title is the H1 of S50, the intro and the form are
 * the page's (`pa-profile-form` with „Abbrechen“). It closes with the created profile, or with
 * nothing after „Abbrechen“ or Escape.
 *
 * @spec docs/SPEC_v2.md R-CTR-01, R-PUB-05; docs/design_handoff_procureaccess_v1.md §5.3
 * @invariants SEC-10, PRV-04
 */
@Component({
  selector: 'pa-create-profile-dialog',
  imports: [MatDialogModule, ProfileForm, TranslatePipe],
  templateUrl: './create-profile-dialog.html',
  styleUrl: './create-profile-dialog.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CreateProfileDialog {
  /** Opens the dialog with the first focus in the name field; `kinds` limits the kinds offered. */
  static open(
    dialog: MatDialog,
    kinds: readonly ProfileKind[] = PROFILE_KINDS,
  ): MatDialogRef<CreateProfileDialog, ContributorProfile | undefined> {
    return dialog.open<CreateProfileDialog, CreateProfileDialogData, ContributorProfile | undefined>(CreateProfileDialog, {
      autoFocus: 'input',
      panelClass: 'pa-dialog',
      maxWidth: '100vw',
      data: { kinds },
    });
  }

  protected readonly data = inject<CreateProfileDialogData>(MAT_DIALOG_DATA);
  private readonly dialogRef = inject<MatDialogRef<CreateProfileDialog, ContributorProfile | undefined>>(MatDialogRef);

  protected close(profile?: ContributorProfile): void {
    this.dialogRef.close(profile);
  }
}
