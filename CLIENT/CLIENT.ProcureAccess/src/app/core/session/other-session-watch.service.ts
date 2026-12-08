// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { effect, inject, Injectable, Injector, untracked } from '@angular/core';

import { ProcureAccessStore } from '@app/core/state/app.store';
import { SignOutService } from '@features/identity/services/sign-out.service';
import { SessionMarker } from './session-marker';

/**
 * Lets a tab in use notice that another user signed in in another tab (ARCHITECTURE §8.3, C224;
 * owner decision O-S8-2, #484). The session warning asks the probe only when the tab was idle up to
 * its warning time (S7-12); a tab that keeps sending requests never gets there. So when an answer
 * carries the marker of another session ({@link SessionMarker}), this service asks the probe at
 * once: for another user the previous user's in-memory data and page go, as in the probe case of
 * S7-12, and the notice says why. The same user who signed in again keeps the page. `App` starts it.
 *
 * The answer that carried the new marker has already run as the new user: the server decides every
 * request by the cookie. This service only ends what the tab still shows and holds.
 */
@Injectable({ providedIn: 'root' })
export class OtherSessionWatch {
  private readonly store = inject(ProcureAccessStore);
  private readonly marker = inject(SessionMarker);
  private readonly signOutService = inject(SignOutService);
  private readonly injector = inject(Injector);
  private started = false;

  /** Starts following the marker; a second call does nothing. */
  start(): void {
    if (this.started) {
      return;
    }
    this.started = true;
    effect(
      () => {
        if (this.marker.changed() > 0) {
          untracked(() => void this.sessionChanged());
        }
      },
      { injector: this.injector },
    );
  }

  private async sessionChanged(): Promise<void> {
    // A tab that holds nobody has no user's data to end.
    if (this.store.session() === null) {
      return;
    }
    if ((await this.store.refreshSession()) === 'otherUser') {
      await this.signOutService.anotherUserSignedInElsewhere();
    }
  }
}
