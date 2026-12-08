// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { Injectable, signal } from '@angular/core';

/** Response header with the marker of the session an answer belongs to (opaque). */
export const SESSION_MARKER_HEADER = 'X-Session-Marker';

/**
 * The marker of the browser's session as the last answer told it (ARCHITECTURE §8.3, §9.1, C224;
 * owner decision O-S8-2, #484). Every answer to a signed-in request carries a random value that the
 * server made at the sign-in. All tabs of a browser share the session cookie, so an answer with
 * another marker than the one before means that somebody signed in again in another tab — maybe
 * another user. The marker says nothing about the user: `OtherSessionWatch` asks the probe who the
 * session belongs to. In memory only (R-SET-02).
 *
 * A service of its own, without imports, like `SessionLimits`: the session interceptor writes it
 * and must not inject the root store.
 */
@Injectable({ providedIn: 'root' })
export class SessionMarker {
  private held: string | null = null;
  private readonly changes = signal(0);

  /** How often an answer carried another marker than the one held; a watcher reacts to each count. */
  readonly changed = this.changes.asReadonly();

  /** Takes the marker of an answer. The first one after {@link forget} is only kept. */
  receive(marker: string): void {
    const previous = this.held;
    this.held = marker;
    if (previous !== null && previous !== marker) {
      this.changes.update((count) => count + 1);
    }
  }

  /**
   * Forgets the marker: this tab ended its session or is about to sign in itself, so the next
   * marker is the one of a session the tab knows of.
   */
  forget(): void {
    this.held = null;
  }
}
