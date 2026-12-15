// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { afterNextRender, ChangeDetectionStrategy, Component, DestroyRef, ElementRef, inject, Injector, signal, viewChild } from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { ErrorStateMatcher } from '@angular/material/core';
import { MAT_DIALOG_DATA, MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';

import { ErrorSummaryItem } from '@app/core/errors/error-summary-item';
import { problemTypeName } from '@app/core/errors/problem-details';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { savedListLabels } from '@app/features/configurator/models/saved-list-labels';
import { SavedListSummary } from '@app/features/configurator/models/saved-lists';
import { ConfirmRequiredNotice } from '@app/features/identity/components/confirm-required-notice/confirm-required-notice';
import { ConflictDialog } from '@app/shared/components/conflict-dialog/conflict-dialog';
import { changesText, EditConflict } from '@app/shared/components/conflict-dialog/edit-conflict';
import { ErrorSummary } from '@app/shared/components/error-summary/error-summary';
import { Notice } from '@app/shared/components/notice/notice';
import { injectServerDay, injectServerTime } from '@app/shared/date/server-day';

import { Project, ProjectCriteriaList } from '../../models/projects';

/** What the dialog is given: the project as S32 shows it and the saved lists it offers, sorted by name. */
export interface AssignCriteriaListData {
  project: Project;
  lists: readonly SavedListSummary[];
}

/**
 * What the dialog closes with: the project's new copy, or the request to read the project again —
 * after „Neue Fassung laden“ in S37, or after a refusal that S32 must show (`announce`): the lock
 * (`projects.detail.criteriaLocked`) or the project archived meanwhile (`projects.archived.note`).
 */
export type AssignCriteriaListResult = { kind: 'assigned'; list: ProjectCriteriaList } | { kind: 'reload'; announce?: string };

/** A failure the dialog shows in its error notice above the actions (Handoff §5.1 S13-E). */
type AssignError = 'failed' | 'antiforgery';

/**
 * Dialog „Kriterienliste zuordnen“ / „Kriterienliste ersetzen“ of S32 (R-PRJ-04; owner decision
 * O-S7-3, UX copy U192, U193; Handoff §5.3: no Figma frame, the S13 dialog rules as S31).
 *
 * - The select „Kriterienliste“ (first focus) with its hint offers the saved lists of the project's
 *   organisation by name, as S31 does: the server lists no project's copy (WSP-02). Without a saved
 *   list the dialog shows `projects.criteria.noLists` and only „Abbrechen“. The choice is required:
 *   submitting without one shows the error summary. Lists that share a name show the day of their
 *   last change, or day and time, after it (`criteria.saved.option`, owner decision O-S8-6, #482);
 *   S37 names the chosen list the same way.
 * - Replacing (the project has a list) asks first in one step (O-S7-3 D2 (a)): the attention notice
 *   `projects.criteria.replace.warning` above the actions says what is deleted, and describes
 *   „Ersetzen“ (`aria-describedby`).
 * - While sending, the submit button shows the spinner and is `aria-disabled`. Success closes the
 *   dialog with the new copy; S32 reads the project again and announces `projects.criteria.assigned`.
 * - The assignment names the project's tag (`If-Match`, API-03). 409 `conflict` opens S37 over the
 *   dialog with the chosen list as text (S6-21); „Neue Fassung laden“ closes both with a reload,
 *   Escape returns here, and the submit button opens S37 again without a request.
 * - 409 `locked-criteria-list` (a product was assessed meanwhile, R-PRJ-04) and 409
 *   `project-archived` close the dialog with a reload: S32 then shows the lock or the archived note
 *   in place of the actions and announces its text. 403 `email-unconfirmed` (SEC-10) shows
 *   `pa-confirm-required-notice`, which takes the focus; `antiforgery` its text; anything else — also
 *   400 at `sourceConfigurationId` for a list deleted meanwhile — `projects.criteria.error`.
 *
 * Below 600 px the dialog fills the screen and stacks its actions in DOM order (S13-M).
 *
 * @spec docs/SPEC_v2.md R-PRJ-04; docs/design_handoff_procureaccess_v1.md §5.3, §6.4
 * @invariants WSP-02, API-03, SEC-10, A11Y-09
 */
@Component({
  selector: 'pa-assign-criteria-list-dialog',
  imports: [
    ConfirmRequiredNotice,
    ErrorSummary,
    MatButtonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatProgressSpinnerModule,
    MatSelectModule,
    Notice,
    ReactiveFormsModule,
    TranslatePipe,
  ],
  templateUrl: './assign-criteria-list-dialog.html',
  styleUrl: './assign-criteria-list-dialog.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AssignCriteriaListDialog {
  /** Opens the dialog for `project` with `lists`; the first focus is the select, or the dialog without lists. */
  static open(
    dialog: MatDialog,
    data: AssignCriteriaListData,
  ): MatDialogRef<AssignCriteriaListDialog, AssignCriteriaListResult> {
    return dialog.open(AssignCriteriaListDialog, {
      data,
      autoFocus: data.lists.length > 0 ? 'mat-select' : 'dialog',
      panelClass: 'pa-dialog',
      maxWidth: '100vw',
    });
  }

  private readonly data = inject<AssignCriteriaListData>(MAT_DIALOG_DATA);
  private readonly store = inject(ProcureAccessStore);
  private readonly translate = inject(TranslateService);
  private readonly dialogRef = inject<MatDialogRef<AssignCriteriaListDialog, AssignCriteriaListResult>>(MatDialogRef);
  private readonly dialog = inject(MatDialog);
  private readonly injector = inject(Injector);
  private readonly confirmNotice = viewChild<ElementRef<HTMLElement>>('confirmNotice');

  /** The project has a list: the dialog replaces it and warns first (O-S7-3 D2 (a)). */
  protected readonly replacing = this.data.project.criteriaList !== null;
  /** `{{current}}` of `projects.criteria.replace.warning`. */
  protected readonly currentName = this.data.project.criteriaList?.name ?? '';
  protected readonly lists = this.data.lists;
  /** The option text of each list by id: the name, with the change when names collide (O-S8-6). */
  protected readonly labels = savedListLabels(this.lists, {
    day: injectServerDay(),
    time: injectServerTime(),
    translate: (key, params) => this.translate.instant(key, params) as string,
  });

  protected readonly list = new FormControl<string | null>(null, { validators: (control) => Validators.required(control) });
  protected readonly listId = 'pa-assign-criteria-list';
  protected readonly hintId = 'pa-assign-criteria-list-hint';
  protected readonly warningId = 'pa-assign-criteria-list-warning';

  protected readonly busy = signal(false);
  protected readonly summary = signal<ErrorSummaryItem[]>([]);
  protected readonly error = signal<AssignError | null>(null);
  /** True after the server refused the unconfirmed address (SEC-10). */
  protected readonly confirmationRequired = signal(false);

  private readonly submitted = signal(false);
  private readonly conflict = new EditConflict();
  private destroyed = false;

  /** The field error shows after the first submit (Handoff §6.4). */
  protected readonly errorState: ErrorStateMatcher = {
    isErrorState: (control) => !!control?.invalid && this.submitted(),
  };

  constructor() {
    inject(DestroyRef).onDestroy(() => (this.destroyed = true));
  }

  protected errorKey(error: AssignError): string {
    return error === 'antiforgery' ? 'errors.antiforgery' : 'projects.criteria.error';
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    if (this.busy()) return;
    this.submitted.set(true);
    const sourceId = this.list.value;
    if (sourceId === null) {
      this.summary.set([
        {
          message: { key: 'errors.field.required', params: { field: this.translate.instant('projects.criteria.list') as string } },
          field: { id: this.listId, labelKey: 'projects.criteria.list' },
        },
      ]);
      return;
    }

    this.summary.set([]);
    this.error.set(null);
    // After a conflict nothing is sent until the project is read again (S37)
    if (this.conflict.blocked) {
      await this.showConflict(sourceId);
      return;
    }
    this.busy.set(true);
    let list: ProjectCriteriaList;
    try {
      list = await this.store.assignCriteriaList(this.data.project.id, sourceId, this.data.project.etag);
    } catch (error: unknown) {
      this.busy.set(false);
      if (this.destroyed) return;
      if (this.conflict.caught(error)) await this.showConflict(sourceId);
      else this.refused(error);
      return;
    } finally {
      this.busy.set(false);
    }

    this.dialogRef.close({ kind: 'assigned', list });
  }

  /** S37 with the chosen list; „Neue Fassung laden“ closes this dialog too, so S32 reads the project again. */
  private async showConflict(sourceId: string): Promise<void> {
    const value = this.labels.get(sourceId) ?? '';
    const reload = await ConflictDialog.show(this.dialog, {
      editorDisplayName: this.conflict.editorDisplayName,
      changes: changesText([{ fields: [{ label: this.translate.instant('projects.criteria.list') as string, value }] }]),
    });
    if (reload && !this.destroyed) this.dialogRef.close({ kind: 'reload' });
  }

  private refused(error: unknown): void {
    switch (problemTypeName(error)) {
      case 'locked-criteria-list':
        this.dialogRef.close({ kind: 'reload', announce: 'projects.detail.criteriaLocked' });
        return;
      case 'project-archived':
        this.dialogRef.close({ kind: 'reload', announce: 'projects.archived.note' });
        return;
      case 'email-unconfirmed':
        this.confirmationRequired.set(true);
        afterNextRender(() => this.confirmNotice()?.nativeElement.focus(), { injector: this.injector });
        return;
      case 'antiforgery':
        this.error.set('antiforgery');
        return;
      default:
        this.error.set('failed');
    }
  }
}
