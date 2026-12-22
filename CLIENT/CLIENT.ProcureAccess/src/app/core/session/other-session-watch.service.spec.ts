// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

import { SnackbarService } from '@app/core/services/snackbar.service';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { provideTestTranslations } from '@app/testing/provide-test-translations';
import type { SessionCheck } from '@app/features/identity/state/with-identity';
import { SignOutService } from '@features/identity/services/sign-out.service';
import { OtherSessionWatch } from './other-session-watch.service';
import { SessionMarker } from './session-marker';

describe('OtherSessionWatch (a tab in use notices another user, #484; SEC-07)', () => {
  let session: ReturnType<typeof signal<{ id: string } | null>>;
  let refreshSession: ReturnType<typeof vi.fn<() => Promise<SessionCheck>>>;
  let anotherUserSignedInElsewhere: ReturnType<typeof vi.fn>;
  let showInfo: ReturnType<typeof vi.fn<(message: string) => void>>;
  let marker: SessionMarker;

  /** A tab that holds user `u1` and has seen the marker of their session. */
  function start(check: SessionCheck, signedIn = true) {
    session = signal<{ id: string } | null>(signedIn ? { id: 'u1' } : null);
    refreshSession = vi.fn<() => Promise<SessionCheck>>().mockResolvedValue(check);
    anotherUserSignedInElsewhere = vi.fn().mockResolvedValue(undefined);
    showInfo = vi.fn<(message: string) => void>();
    TestBed.configureTestingModule({
      providers: [
        provideTestTranslations(),
        { provide: SnackbarService, useValue: { showInfo } },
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

  /** Lets the effect, the awaited probe and the text of a notice settle. */
  async function settled(): Promise<void> {
    TestBed.tick();
    await new Promise((resolve) => setTimeout(resolve));
  }

  const REFUSED = 'Sie haben sich in einem anderen Tab neu angemeldet. Die Aktion wurde nicht ausgeführt. Bitte versuchen Sie es erneut.';

  /** A write the server refused: its answer names the session of the browser, then it is counted (`authInterceptor`). */
  function refuseWrite(answerMarker: string): void {
    marker.receive(answerMarker);
    marker.writeRefused();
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

  describe('a write the server refused as session-changed (S9-06, #543)', () => {
    it('RefusedWrite_AnotherUserSignedIn_EndsThePageWithTheNoticeOfTheOtherAccountOnly INV:SEC-07', async () => {
      start('otherUser');

      refuseWrite('session-of-u2');
      await settled();

      expect(refreshSession).toHaveBeenCalledOnce();
      expect(anotherUserSignedInElsewhere).toHaveBeenCalledOnce();
      expect(showInfo).not.toHaveBeenCalled();
    });

    it('RefusedWrite_TheSameUserSignedInAgain_KeepsThePageAndSaysThatNothingWasDone INV:SEC-07', async () => {
      start('signedIn');

      refuseWrite('second-session-of-u1');
      await settled();

      expect(refreshSession).toHaveBeenCalledOnce();
      expect(anotherUserSignedInElsewhere).not.toHaveBeenCalled();
      expect(showInfo).toHaveBeenCalledExactlyOnceWith(REFUSED);
    });

    it('shows no notice when the same user signed in again and no write was refused', async () => {
      start('signedIn');

      marker.receive('second-session-of-u1');
      await settled();

      expect(showInfo).not.toHaveBeenCalled();
    });

    it('says nothing more for a write of the previous page that was refused after the page ended', async () => {
      start('otherUser');
      marker.receive('session-of-u2');
      await settled();
      expect(anotherUserSignedInElsewhere).toHaveBeenCalledOnce();

      // The store holds the new user by now; the refused write was under way when the page ended.
      refreshSession.mockResolvedValue('signedIn');
      refuseWrite('session-of-u2');
      await settled();

      expect(anotherUserSignedInElsewhere).toHaveBeenCalledOnce();
      expect(showInfo).not.toHaveBeenCalled();
    });

    it('explains a refused write in a tab that holds nobody, without asking the probe', async () => {
      start('signedIn', false);

      refuseWrite('session-of-u2');
      await settled();

      expect(refreshSession).not.toHaveBeenCalled();
      expect(showInfo).toHaveBeenCalledExactlyOnceWith(REFUSED);
    });

    it('shows no notice when the probe fails or shows nobody', async () => {
      start('unknown');
      refuseWrite('a');
      await settled();
      refreshSession.mockResolvedValue('signedOut');
      refuseWrite('b');
      await settled();

      expect(showInfo).not.toHaveBeenCalled();
    });
  });
});
