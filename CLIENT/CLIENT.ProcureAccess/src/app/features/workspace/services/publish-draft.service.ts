// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { Injectable, signal } from '@angular/core';

/** „Keines davon – … neu ins Verzeichnis aufnehmen“ in step 1 of S35 (`publish.step1.newProduct`). */
export const NEW_PRODUCT = 'new';

/**
 * The state of one S35 form (R-PUB-04, R-PUB-06): the step it shows, the choices of steps 1, 3 and
 * 4, and the `clientRequestId` of the form instance (PUB-06), so sending the same form again
 * publishes nothing new.
 */
export interface PublishDraft {
  candidateId: string;
  clientRequestId: string;
  /** The stepper's index: 0 – 3. */
  step: number;
  /** A product of the directory, {@link NEW_PRODUCT}, or null without a choice. */
  product: string | null;
  profileId: string | null;
  confirmed: boolean;
}

/**
 * The S35 form while the user edits the assessments on S34b (R-PUB-04: „Einschätzungen und
 * Begründungen bearbeiten“ and back with `publish.backToPublish`, the stepper state kept). In
 * memory only, never in browser storage (R-SET-02): a reload starts a new form. One draft at a
 * time — S35 shows one candidate — and `returning` only while S34b may offer the way back.
 */
@Injectable({ providedIn: 'root' })
export class PublishDraftService {
  private readonly draft = signal<PublishDraft | null>(null);
  private readonly returnTo = signal<string | null>(null);

  /** A new form for the candidate, replacing any earlier one. */
  start(candidateId: string): PublishDraft {
    const draft: PublishDraft = {
      candidateId,
      clientRequestId: crypto.randomUUID(),
      step: 0,
      product: null,
      profileId: null,
      confirmed: false,
    };
    this.draft.set(draft);
    this.returnTo.set(null);
    return draft;
  }

  /** The form the user left for S34b, if it is the candidate's; it is not taken away. */
  resume(candidateId: string): PublishDraft | null {
    const draft = this.draft();
    this.returnTo.set(null);
    return draft?.candidateId === candidateId ? draft : null;
  }

  /** Keeps what the form shows now. */
  save(draft: PublishDraft): void {
    this.draft.set(draft);
  }

  /** S35 opens S34b of the candidate: S34b shows `publish.backToPublish` until it is left. */
  leaveForAssessments(candidateId: string): void {
    if (this.draft()?.candidateId === candidateId) this.returnTo.set(candidateId);
  }

  /** Whether S34b of the candidate offers the way back to S35. */
  returning(candidateId: string): boolean {
    return this.returnTo() === candidateId;
  }

  /** S34b was left: the way back is gone (the form stays until S35 starts a new one). */
  stopReturning(candidateId: string): void {
    if (this.returnTo() === candidateId) this.returnTo.set(null);
  }

  /** After the publication: nothing to come back to. */
  clear(): void {
    this.draft.set(null);
    this.returnTo.set(null);
  }
}
