// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { afterNextRender, ChangeDetectionStrategy, Component, DestroyRef, ElementRef, inject, Injector, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorIntl, MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { catchError, debounceTime, EMPTY, Observable, of, Subject, switchMap } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import {
  DIRECTORY_PAGE_SIZE,
  DirectoryProductSummary,
  DirectorySearchResponse,
  EMPTY_DIRECTORY_QUERY,
  RESULTS_ANNOUNCEMENT_THROTTLE_MS,
  SEARCH_DEBOUNCE_MS,
  SEARCH_MAX_LENGTH,
} from '@app/features/directory/models/directory';
import { DirectoryApiService } from '@app/features/directory/services/api/directory-api.service';
import { ConfirmRequiredNotice } from '@app/features/identity/components/confirm-required-notice/confirm-required-notice';
import { Notice } from '@app/shared/components/notice/notice';
import { TranslatedPaginatorIntl } from '@app/shared/paginator/translated-paginator-intl';
import { pluralKey, TranslatePluralPipe } from '@app/shared/pipes/translate-plural.pipe';

import { Candidate } from '../../models/candidates';
import { Project } from '../../models/projects';
import { CandidatesApiService } from '../../services/api/candidates-api.service';
import { AddFromDirectoryError, addFromDirectoryError, addFromDirectoryErrorKey } from '../../services/add-from-directory';

/**
 * What the dialog closes with: the new candidate (S32 opens its S34), or the request to read the
 * project again because it was archived meanwhile (S32 then announces `projects.archived.note`).
 * Nothing after „Abbrechen“ or Escape.
 */
export type FromDirectoryResult = { kind: 'added'; candidate: Candidate } | { kind: 'reload'; announce: string };

/** One search of the dialog: the text, trimmed, and the page from 1. */
interface Search {
  q: string;
  page: number;
}

/**
 * Dialog „Produkt aus dem Verzeichnis übernehmen“ of S32 („Merken“, R-CAN-01; owner decision S8-21
 * 2 (a): a dialog with the rules of S13, no Figma frame — Handoff §5.3; S8-21b).
 *
 * - The search field `directory.search` (first focus) searches the directory as S40 does: 300 ms
 *   after the last keystroke, Enter at once; an empty field shows nothing. The count line
 *   `directory.results` („Kein Produkt gefunden.“ for none) is shown and announced (throttled).
 * - The results of S40's order, 20 per page: each its name, `candidate.vendorLine` and the button
 *   „„{{product}}“ übernehmen“ — facts only, no count of entries (SIG-01). More than one page adds
 *   `mat-paginator` with the labels of S40 (`common.paginator.*`).
 * - „Übernehmen“ adds the product to the project with name, vendor and website prefilled; while it
 *   sends, its button shows the spinner and every „Übernehmen“ is `aria-disabled`. Success closes
 *   the dialog with the new candidate.
 * - A refusal shows the error notice `projects.detail.fromDirectory.error.title` with
 *   `candidate.duplicate` (the product is in the project already), `errors.antiforgery` or
 *   `common.error.retry`; an unconfirmed address `pa-confirm-required-notice`, focused (SEC-10); a
 *   project archived meanwhile closes the dialog with a reload.
 *
 * Below 600 px the dialog fills the screen (S13-M).
 *
 * @spec docs/SPEC_v2.md R-CAN-01, §8.32; docs/design_handoff_procureaccess_v1.md §5.3
 * @invariants SIG-01, SEC-10, A11Y-09
 */
@Component({
  selector: 'pa-from-directory-dialog',
  imports: [
    ConfirmRequiredNotice,
    MatButtonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatPaginatorModule,
    MatProgressSpinnerModule,
    Notice,
    ReactiveFormsModule,
    TranslatePipe,
    TranslatePluralPipe,
  ],
  providers: [{ provide: MatPaginatorIntl, useClass: TranslatedPaginatorIntl }],
  templateUrl: './from-directory-dialog.html',
  styleUrl: './from-directory-dialog.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FromDirectoryDialog {
  /**
   * Opens the dialog for `project`; the first focus is the search field. `opener`: the selector of the
   * element that gets the focus back — the menu button. The menu item itself, focused while the dialog
   * opens, is gone with the menu by the time the dialog closes (#633).
   */
  static open(dialog: MatDialog, project: Project, opener: string): MatDialogRef<FromDirectoryDialog, FromDirectoryResult> {
    return dialog.open(FromDirectoryDialog, {
      data: project,
      autoFocus: 'input',
      restoreFocus: opener,
      panelClass: 'pa-dialog',
      maxWidth: '100vw',
    });
  }

  private readonly project = inject<Project>(MAT_DIALOG_DATA);
  private readonly dialogRef = inject<MatDialogRef<FromDirectoryDialog, FromDirectoryResult>>(MatDialogRef);
  private readonly directoryApi = inject(DirectoryApiService);
  private readonly candidatesApi = inject(CandidatesApiService);
  private readonly announcer = inject(A11yAnnouncerService);
  private readonly translate = inject(TranslateService);
  private readonly injector = inject(Injector);
  private readonly confirmNotice = viewChild<ElementRef<HTMLElement>>('confirmNotice');

  protected readonly searchField = new FormControl('', { nonNullable: true });
  protected readonly searchMaxLength = SEARCH_MAX_LENGTH;
  protected readonly pageSize = DIRECTORY_PAGE_SIZE;

  /** The answer of the last search; null while the field is empty. */
  protected readonly result = signal<DirectorySearchResponse | null>(null);
  protected readonly pageIndex = signal(0);
  /** The product being added; null while nothing is sent. */
  protected readonly busy = signal<string | null>(null);
  protected readonly error = signal<Exclude<AddFromDirectoryError, 'unconfirmed' | 'archived'> | null>(null);
  /** True after the server refused the unconfirmed address (SEC-10). */
  protected readonly confirmationRequired = signal(false);

  private readonly typed = new Subject<string>();
  private readonly searches = new Subject<Search | null>();
  private destroyed = false;

  constructor() {
    const destroyRef = inject(DestroyRef);
    destroyRef.onDestroy(() => (this.destroyed = true));
    this.typed.pipe(debounceTime(SEARCH_DEBOUNCE_MS), takeUntilDestroyed(destroyRef)).subscribe((text) => this.search(text, 1));
    // A newer search cancels the one still running; a failed one keeps the shown results (the
    // error interceptor shows the failure, as on S40).
    this.searches
      .pipe(
        switchMap(
          (search): Observable<DirectorySearchResponse | null> =>
            search === null
              ? of(null)
              : this.directoryApi.search({ ...EMPTY_DIRECTORY_QUERY, q: search.q, page: search.page }).pipe(catchError(() => EMPTY)),
        ),
        takeUntilDestroyed(destroyRef),
      )
      .subscribe((answer) => this.show(answer));
  }

  protected errorKey(error: Exclude<AddFromDirectoryError, 'unconfirmed'>): string {
    return addFromDirectoryErrorKey(error);
  }

  protected onSearchInput(): void {
    this.typed.next(this.searchField.value);
  }

  /** Enter searches at once. */
  protected onSearchEnter(event: Event): void {
    event.preventDefault();
    this.search(this.searchField.value, 1);
  }

  protected choosePage(event: PageEvent): void {
    this.search(this.searchField.value, event.pageIndex + 1);
  }

  protected async add(product: DirectoryProductSummary): Promise<void> {
    if (this.busy() !== null) return;
    this.error.set(null);
    this.busy.set(product.id);
    let candidate: Candidate;
    try {
      candidate = await this.candidatesApi.addFromDirectory(this.project.id, product.id);
    } catch (error: unknown) {
      if (!this.destroyed) this.refused(addFromDirectoryError(error));
      return;
    } finally {
      this.busy.set(null);
    }
    this.dialogRef.close({ kind: 'added', candidate });
  }

  private refused(error: AddFromDirectoryError): void {
    switch (error) {
      case 'archived':
        this.dialogRef.close({ kind: 'reload', announce: 'projects.archived.note' });
        return;
      case 'unconfirmed':
        this.confirmationRequired.set(true);
        afterNextRender(() => this.confirmNotice()?.nativeElement.focus(), { injector: this.injector });
        return;
      default:
        this.error.set(error);
    }
  }

  private search(text: string, page: number): void {
    const q = text.trim();
    this.pageIndex.set(page - 1);
    this.searches.next(q === '' ? null : { q, page });
  }

  private show(answer: DirectorySearchResponse | null): void {
    const previous = this.result();
    this.result.set(answer);
    // A page change is announced by the paginator's range only, as on S40
    if (answer === null || (previous !== null && answer.page !== 1)) return;
    void this.announcer.announce(pluralKey(this.translate, 'directory.results', answer.total), { count: answer.total }, {
      throttleMs: RESULTS_ANNOUNCEMENT_THROTTLE_MS,
      throttleKey: 'directory.results',
    });
  }
}
