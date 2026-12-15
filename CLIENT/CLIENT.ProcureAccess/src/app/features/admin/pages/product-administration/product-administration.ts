// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { afterNextRender, ChangeDetectionStrategy, Component, DOCUMENT, inject, Injector, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { TranslatePipe } from '@ngx-translate/core';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { problemTypeName } from '@app/core/errors/problem-details';
import { ErrorPage } from '@app/pages/error/error-page';
import { injectServerDay } from '@app/shared/date/server-day';
import { Notice } from '@app/shared/components/notice/notice';

import { ProductMerge } from '../../components/product-merge/product-merge';
import { RejectRequestDialog } from '../../dialogs/reject-request-dialog/reject-request-dialog';
import { ProductIdentityRequestItem, RequestDecision } from '../../models/admin';
import { AdminApiService } from '../../services/api/admin-api.service';
import { ProductAdministrationLoad, ProductAdministrationView } from './product-administration-load';

/** The text of a card's error notice (UX copy U248). */
type DecisionError = 'admin.requests.decided' | 'errors.antiforgery' | 'common.error.retry';

/**
 * S81 „Produktvorschläge“ at `/verwaltung/produktvorschlaege` (SPEC R-ADM-02, §8.29, §8.31; SD22;
 * UX copy §5.18, U247 – U250; Handoff §5.3: Angular Material defaults, no Figma frame; S8-23). Only
 * for the platform role `PlatformAdmin` (`platformAdminGuard`; TEN-06); reached from
 * „Produktvorschläge“ in the menu „Konto“.
 *
 * - H1 `admin.requests.title`, then one card per open request, the oldest first (at most 50, SPEC
 *   §8.29): its H2 `admin.requests.item` (name, vendor, the day of the request — nothing of the
 *   requester), the proposed website as a link, then **the resolver's matches first**
 *   (`admin.requests.match`, „Name (Anbieter)“) so the administrator sees a product that is listed
 *   already before deciding, then „Ins Verzeichnis aufnehmen“ and „Ablehnen“ (both described by the
 *   card's H2). No request: `admin.requests.empty`.
 * - „Ins Verzeichnis aufnehmen“ accepts at once (spinner, `aria-disabled`); „Ablehnen“ opens the
 *   dialog with the reason. A decided request leaves the list, `admin.done` is announced and the
 *   focus moves to the next card's H2 (else the previous one, else the empty state). When the
 *   requester's e-mail could not be sent, `admin.requests.notNotified` shows above the list and is
 *   announced too (S8-22a P3). When the shown list is empty and more requests are open, it is read
 *   again.
 * - A refused decision shows the error notice `admin.requests.error.title` in the card, which takes
 *   the focus: `admin.requests.decided` (409, 404 — another administrator decided first; the card
 *   loses its buttons), `errors.antiforgery`, else `common.error.retry`.
 * - Below the list „Produkte zusammenführen“ (`pa-product-merge`).
 * - A refused list (403) shows „Kein Zugriff“, any other failure the S80 server text, in place.
 *
 * @spec docs/SPEC_v2.md R-ADM-02, §8.29, §8.31; docs/design_handoff_procureaccess_v1.md §5.3
 * @invariants TEN-06, A11Y-01, A11Y-08, A11Y-09
 */
@Component({
  selector: 'pa-product-administration',
  imports: [ErrorPage, MatButtonModule, MatProgressSpinnerModule, Notice, ProductMerge, TranslatePipe],
  templateUrl: './product-administration.html',
  styleUrl: './product-administration.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProductAdministration {
  private readonly api = inject(AdminApiService);
  private readonly dialog = inject(MatDialog);
  private readonly announcer = inject(A11yAnnouncerService);
  private readonly injector = inject(Injector);
  private readonly document = inject(DOCUMENT);
  protected readonly day = injectServerDay();

  protected readonly view = signal<ProductAdministrationView>(inject(ProductAdministrationLoad).view);
  /** The request being accepted; one decision at a time. */
  protected readonly busyId = signal<string | null>(null);
  /** True while the dialog „Ablehnen“ is open. */
  private rejecting = false;
  /** The text of each card's error notice, by request id. */
  protected readonly errors = signal<ReadonlyMap<string, DecisionError>>(new Map());
  /** True after a decision whose e-mail to the requester could not be sent. */
  protected readonly notNotified = signal(false);

  protected headingId(requestId: string): string {
    return `pa-admin-request-${requestId}`;
  }

  protected errorId(requestId: string): string {
    return `pa-admin-request-${requestId}-error`;
  }

  /** The matches as `admin.requests.match` names them: „Name (Anbieter)“, separated by „, “ (U250). */
  protected matchList(request: ProductIdentityRequestItem): string {
    return request.matches.map((match) => (match.vendor ? `${match.name} (${match.vendor})` : match.name)).join(', ');
  }

  protected decided(requestId: string): boolean {
    return this.errors().get(requestId) === 'admin.requests.decided';
  }

  /** „Ins Verzeichnis aufnehmen“. */
  protected async accept(request: ProductIdentityRequestItem): Promise<void> {
    if (this.busyId() !== null || this.rejecting) return;
    this.busyId.set(request.id);
    this.setError(request.id, null);
    let decision: RequestDecision;
    try {
      decision = await this.api.accept(request.id);
    } catch (error: unknown) {
      this.refused(request.id, errorOf(error));
      return;
    } finally {
      this.busyId.set(null);
    }
    await this.done(request.id, decision);
  }

  /** „Ablehnen“: the dialog with the reason sends the rejection itself. */
  protected async reject(request: ProductIdentityRequestItem): Promise<void> {
    if (this.busyId() !== null || this.rejecting) return;
    this.rejecting = true;
    this.setError(request.id, null);
    let result: Awaited<ReturnType<typeof RejectRequestDialog.reject>>;
    try {
      result = await RejectRequestDialog.reject(this.dialog, request);
    } finally {
      this.rejecting = false;
    }
    if (result === undefined) return;
    if (result === 'decided') {
      this.refused(request.id, 'admin.requests.decided');
      return;
    }
    await this.done(request.id, result);
  }

  /** The request leaves the list; the focus goes to its neighbour and the result is announced. */
  private async done(requestId: string, decision: RequestDecision): Promise<void> {
    const view = this.view();
    if (view.kind !== 'list') return;
    const requests = view.list.requests;
    const index = requests.findIndex((request) => request.id === requestId);
    const rest = requests.filter((request) => request.id !== requestId);
    let list = { total: Math.max(view.list.total - 1, rest.length), requests: rest };
    if (rest.length === 0 && list.total > 0) list = await this.readAgain(list);
    this.view.set({ kind: 'list', list });
    this.notNotified.set(!decision.requesterNotified);
    const next = list.requests[Math.min(index, list.requests.length - 1)];
    this.focusAfterRender(next ? this.headingId(next.id) : 'pa-admin-empty');
    void this.announcer.announce('admin.done');
    if (!decision.requesterNotified) void this.announcer.announce('admin.requests.notNotified');
  }

  /** The next open requests once the shown ones are decided; without an answer the list stays empty. */
  private async readAgain(fallback: { total: number; requests: ProductIdentityRequestItem[] }) {
    try {
      return await this.api.requests();
    } catch {
      return fallback;
    }
  }

  private refused(requestId: string, error: DecisionError): void {
    this.setError(requestId, error);
    this.focusAfterRender(this.errorId(requestId));
  }

  private setError(requestId: string, error: DecisionError | null): void {
    this.errors.update((errors) => {
      const next = new Map(errors);
      if (error === null) next.delete(requestId);
      else next.set(requestId, error);
      return next;
    });
  }

  private focusAfterRender(id: string): void {
    afterNextRender(() => this.document.getElementById(id)?.focus(), { injector: this.injector });
  }
}

/** The text of a refused acceptance (SPEC §8.29, UX copy U248). */
function errorOf(error: unknown): DecisionError {
  switch (problemTypeName(error)) {
    case 'conflict':
    case 'not-found':
      return 'admin.requests.decided';
    case 'antiforgery':
      return 'errors.antiforgery';
    default:
      return 'common.error.retry';
  }
}
