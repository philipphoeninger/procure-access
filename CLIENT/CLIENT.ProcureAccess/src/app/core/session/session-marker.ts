// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { Injectable, signal } from '@angular/core';

/**
 * Header with the marker of a session (opaque): on an answer the session it belongs to, on a
 * request the session the tab last saw.
 */
export const SESSION_MARKER_HEADER = 'X-Session-Marker';

/** Problem type of a write the server refused because the tab's session is no longer the browser's (SPEC §8.6). */
export const SESSION_CHANGED_PROBLEM = 'session-changed';

/**
 * The marker of the browser's session as the last answer told it (ARCHITECTURE §8.3, §9.1, C225;
 * owner decision O-S8-2, #484). Every answer to a signed-in request carries a random value that the
 * server made at the sign-in. All tabs of a browser share the session cookie, so an answer with
 * another marker than the one before means that somebody signed in again in another tab — maybe
 * another user. The marker says nothing about the user: `OtherSessionWatch` asks the probe who the
 * session belongs to. In memory only (R-SET-02).
 *
 * The tab sends the marker it holds with every request (S9-06, #543, owner decision O-S9-4): the
 * server refuses a write that names another session than the cookie's with 409 `session-changed`,
 * before it changes anything, so a page loaded for one user never stores its change under the
 * account that signed in in another tab since. Such a refusal is counted in {@link refused}.
 *
 * A service of its own, without imports, like `SessionLimits`: the session interceptor writes it
 * and must not inject the root store.
 */
@Injectable({ providedIn: 'root' })
export class SessionMarker {
  private held: string | null = null;
  private readonly changes = signal(0);
  private readonly refusals = signal(0);

  /** How often an answer carried another marker than the one held; a watcher reacts to each count. */
  readonly changed = this.changes.asReadonly();

  /**
   * How often the server refused a write the user asked for as `session-changed`; a watcher reacts
   * to each count.
   */
  readonly refused = this.refusals.asReadonly();

  /** The marker held, which a request names; null before the first answer and after {@link forget}. */
  current(): string | null {
    return this.held;
  }

  /** Counts a write of the user that the server refused as `session-changed`. */
  writeRefused(): void {
    this.refusals.update((count) => count + 1);
  }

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
