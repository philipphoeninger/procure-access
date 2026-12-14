// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { afterNextRender, ChangeDetectionStrategy, Component, DestroyRef, ElementRef, inject, Injector, signal, viewChild } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatRadioModule } from '@angular/material/radio';
import { TranslatePipe } from '@ngx-translate/core';

import { ConfirmRequiredNotice } from '@app/features/identity/components/confirm-required-notice/confirm-required-notice';
import { ProjectSummary } from '@app/features/workspace/models/projects';
import { CandidatesApiService } from '@app/features/workspace/services/api/candidates-api.service';
import {
  AddFromDirectoryError,
  addFromDirectoryError,
  addFromDirectoryErrorKey,
} from '@app/features/workspace/services/add-from-directory';
import { Notice } from '@app/shared/components/notice/notice';

/** What the dialog is given: the product of S41 and the running projects it offers, sorted by name. */
export interface AddToProjectData {
  product: { id: string; name: string };
  projects: readonly ProjectSummary[];
}

/** What the dialog closes with after adding: the project, for `directory.product.addToProject.done`. */
export interface AddToProjectResult {
  project: ProjectSummary;
}

/**
 * Dialog „Zu welchem Projekt hinzufügen?“ of S41 („Merken“, R-ENT-11, R-CAN-01; Handoff §5.2:
 * „project chooser dialog as S13“, no Figma frame; owner decision S8-21 4 (a); S8-21b).
 *
 * - A radio group named by the dialog title, one option per project in the state „Laufend“ of the
 *   active organisation, by name; no preselection, the first option takes the first focus. Without
 *   such a project `directory.product.addToProject.empty` and only „Abbrechen“.
 * - „Hinzufügen“ without a choice shows `errors.field.requiredChoice` under the title, in the
 *   group's `aria-describedby`, and focuses the first option. While sending, the button shows the
 *   spinner and is `aria-disabled`. Success closes the dialog with the project; S41 announces
 *   `directory.product.addToProject.done`.
 * - A refusal shows the error notice `directory.product.addToProject.error.title` with
 *   `candidate.duplicate` (the product is in that project already), `projects.archived.note` (the
 *   project was archived meanwhile), `errors.antiforgery` or `common.error.retry`; an unconfirmed
 *   address `pa-confirm-required-notice`, focused (SEC-10). The choice stays, so another project
 *   can be chosen.
 *
 * Below 600 px the dialog fills the screen and stacks its actions in DOM order (S13-M).
 *
 * @spec docs/SPEC_v2.md R-ENT-11, R-CAN-01, §8.32; docs/design_handoff_procureaccess_v1.md §5.2, §5.3
 * @invariants SEC-10, TEN-01, A11Y-09
 */
@Component({
  selector: 'pa-add-to-project-dialog',
  imports: [ConfirmRequiredNotice, MatButtonModule, MatDialogModule, MatProgressSpinnerModule, MatRadioModule, Notice, TranslatePipe],
  templateUrl: './add-to-project-dialog.html',
  styleUrl: './add-to-project-dialog.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AddToProjectDialog {
  /** Opens the dialog; the first focus is the first project, or the dialog without one. */
  static open(dialog: MatDialog, data: AddToProjectData): MatDialogRef<AddToProjectDialog, AddToProjectResult> {
    return dialog.open(AddToProjectDialog, {
      data,
      autoFocus: data.projects.length > 0 ? 'input[type="radio"]' : 'dialog',
      panelClass: 'pa-dialog',
      maxWidth: '100vw',
    });
  }

  private readonly data = inject<AddToProjectData>(MAT_DIALOG_DATA);
  private readonly dialogRef = inject<MatDialogRef<AddToProjectDialog, AddToProjectResult>>(MatDialogRef);
  private readonly candidatesApi = inject(CandidatesApiService);
  private readonly injector = inject(Injector);
  private readonly group = viewChild<ElementRef<HTMLElement>>('group');
  private readonly confirmNotice = viewChild<ElementRef<HTMLElement>>('confirmNotice');

  protected readonly projects = this.data.projects;
  protected readonly titleId = 'pa-add-to-project-title';
  protected readonly errorId = 'pa-add-to-project-error';

  protected readonly chosen = signal<string | null>(null);
  /** `errors.field.requiredChoice` after „Hinzufügen“ without a choice. */
  protected readonly choiceMissing = signal(false);
  protected readonly busy = signal(false);
  protected readonly error = signal<Exclude<AddFromDirectoryError, 'unconfirmed'> | null>(null);
  /** True after the server refused the unconfirmed address (SEC-10). */
  protected readonly confirmationRequired = signal(false);
  private destroyed = false;

  constructor() {
    inject(DestroyRef).onDestroy(() => (this.destroyed = true));
  }

  protected errorKey(error: Exclude<AddFromDirectoryError, 'unconfirmed'>): string {
    return addFromDirectoryErrorKey(error);
  }

  protected choose(projectId: string): void {
    this.chosen.set(projectId);
    this.choiceMissing.set(false);
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    if (this.busy()) return;
    const project = this.projects.find((candidate) => candidate.id === this.chosen());
    if (project === undefined) {
      this.choiceMissing.set(true);
      this.group()?.nativeElement.querySelector<HTMLInputElement>('input[type="radio"]')?.focus();
      return;
    }

    this.error.set(null);
    this.busy.set(true);
    try {
      await this.candidatesApi.addFromDirectory(project.id, this.data.product.id);
    } catch (error: unknown) {
      if (!this.destroyed) this.refused(addFromDirectoryError(error));
      return;
    } finally {
      this.busy.set(false);
    }
    this.dialogRef.close({ project });
  }

  private refused(error: AddFromDirectoryError): void {
    if (error === 'unconfirmed') {
      this.confirmationRequired.set(true);
      afterNextRender(() => this.confirmNotice()?.nativeElement.focus(), { injector: this.injector });
      return;
    }
    this.error.set(error);
  }
}
