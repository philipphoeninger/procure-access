// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

import { ProcureAccessStore } from '@app/core/state/app.store';
import type { SessionCheck } from '@app/features/identity/state/with-identity';
import { SignOutService } from '@features/identity/services/sign-out.service';
import { OtherSessionWatch } from './other-session-watch.service';
import { SessionMarker } from './session-marker';

describe('OtherSessionWatch (a tab in use notices another user, #484; SEC-07)', () => {
  let session: ReturnType<typeof signal<{ id: string } | null>>;
  let refreshSession: ReturnType<typeof vi.fn<() => Promise<SessionCheck>>>;
  let anotherUserSignedInElsewhere: ReturnType<typeof vi.fn>;
  let marker: SessionMarker;

  /** A tab that holds user `u1` and has seen the marker of their session. */
  function start(check: SessionCheck, signedIn = true) {
    session = signal<{ id: string } | null>(signedIn ? { id: 'u1' } : null);
    refreshSession = vi.fn<() => Promise<SessionCheck>>().mockResolvedValue(check);
    anotherUserSignedInElsewhere = vi.fn().mockResolvedValue(undefined);
    TestBed.configureTestingModule({
      providers: [
        { provide: ProcureAccessStore, useValue: { session, refreshSession } },
        { provide: SignOutService, useValue: { anotherUserSignedInElsewhere } },
      ],
    });
    marker = TestBed.inject(SessionMarker);
    marker.receive('session-of-u1');
    const watch = TestBed.inject(OtherSessionWatch);
    watch.start();
    watch.start();
    TestBed.tick();
  }

  /** Lets the effect and the awaited probe settle. */
  async function settled(): Promise<void> {
    TestBed.tick();
    await Promise.resolve();
    await Promise.resolve();
  }

  it('AnswerOfAnotherSession_ProbeShowsAnotherUser_EndsThePreviousUsersPageWithTheNotice INV:SEC-07', async () => {
    start('otherUser');
    expect(refreshSession).not.toHaveBeenCalled();

    marker.receive('session-of-u2');
    await settled();

    expect(refreshSession).toHaveBeenCalledOnce();
    expect(anotherUserSignedInElsewhere).toHaveBeenCalledOnce();
  });

  it('AnswerOfAnotherSession_TheSameUserSignedInAgain_KeepsThePage INV:SEC-07', async () => {
    start('signedIn');

    marker.receive('second-session-of-u1');
    await settled();

    expect(refreshSession).toHaveBeenCalledOnce();
    expect(anotherUserSignedInElsewhere).not.toHaveBeenCalled();
  });

  it('keeps the page when the probe fails or shows nobody: the next request decides', async () => {
    start('unknown');
    marker.receive('a');
    await settled();
    refreshSession.mockResolvedValue('signedOut');
    marker.receive('b');
    await settled();

    expect(refreshSession).toHaveBeenCalledTimes(2);
    expect(anotherUserSignedInElsewhere).not.toHaveBeenCalled();
  });

  it('asks no probe for answers of the same session', async () => {
    start('otherUser');

    marker.receive('session-of-u1');
    await settled();

    expect(refreshSession).not.toHaveBeenCalled();
  });

  it('asks no probe in a tab that holds nobody', async () => {
    start('otherUser', false);

    marker.receive('session-of-u2');
    await settled();

    expect(refreshSession).not.toHaveBeenCalled();
    expect(anotherUserSignedInElsewhere).not.toHaveBeenCalled();
  });
});
