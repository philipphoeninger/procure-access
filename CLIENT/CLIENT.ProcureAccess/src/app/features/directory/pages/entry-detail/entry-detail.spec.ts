// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { BreakpointObserver } from '@angular/cdk/layout';
import { HttpErrorResponse } from '@angular/common/http';
import { signal, WritableSignal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { MATERIAL_ANIMATIONS } from '@angular/material/core';
import { MatDialog } from '@angular/material/dialog';
import { provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { screen, within } from '@testing-library/angular';
import { firstValueFrom, of, throwError } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { PageTitleStrategy } from '@app/core/a11y/page-title.strategy';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { AccountApiService } from '@app/features/identity/services/api/account-api.service';
import { AuthService } from '@app/features/identity/services/auth.service';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideServerTimeZone } from '@app/testing/provide-server-time-zone';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { EntryDetail } from '../../models/product-page';
import { DirectoryApiService } from '../../services/api/directory-api.service';
import { COMPARISON, entryDetail, vendorEntry } from '../../testing/product-page-fixtures';
import { ENTRY_DETAIL_ROUTES } from './entry-detail.routing';

/** Version 1 of the entry of the frame, read with `?fassung=1`. */
const VERSION_1 = entryDetail({
  entry: vendorEntry({ version: 1, publishedAt: '2026-02-02T09:00:00+00:00' }),
  isCurrentVersion: false,
});

/** A failed read as HttpClient answers it. */
const failure = (status: number): Promise<never> => firstValueFrom(throwError(() => new HttpErrorResponse({ status })));

describe('EntryDetailPage (S42)', () => {
  let entry: ReturnType<typeof vi.fn>;
  let setPageTitleState: ReturnType<typeof vi.fn>;
  let focusPageHeading: ReturnType<typeof vi.fn>;
  let forgetComparison: ReturnType<typeof vi.fn>;
  let signedIn: WritableSignal<boolean>;
  let activeOrganization: WritableSignal<{ id: string } | null>;
  let remembered: { organizationId: string; configurationId: string } | null;

  const accountGet = vi.fn().mockResolvedValue({ email: 'ada@example.test', emailConfirmed: true });
  const openDialog = vi.fn();

  /** Answers per version; with a list the compared variant, unless `failCompared`. */
  function answers(byVersion: Record<string, EntryDetail | number>, failCompared = false) {
    entry = vi.fn((_id: string, version: number | null, configurationId?: string | null): Promise<EntryDetail> => {
      const list = configurationId ?? null;
      if (list !== null && failCompared) return failure(404);
      const answer = byVersion[String(version)];
      if (typeof answer === 'number') return failure(answer);
      return Promise.resolve(list === null ? answer : { ...answer, comparison: { ...COMPARISON, configurationId: list } });
    });
  }

  async function open(url: string, session: 'anonymous' | 'organization' = 'anonymous') {
    setPageTitleState = vi.fn();
    focusPageHeading = vi.fn();
    forgetComparison = vi.fn();
    signedIn = signal(session === 'organization');
    activeOrganization = signal(session === 'organization' ? { id: 'org-1' } : null);
    TestBed.configureTestingModule({
      providers: [
        provideTestTranslations(),
        provideServerTimeZone(),
        provideRouter([
          { path: 'produkte', children: [] },
          { path: 'produkte/:id', children: [] },
          { path: 'eintraege/:id', children: ENTRY_DETAIL_ROUTES },
        ]),
        { provide: MATERIAL_ANIMATIONS, useValue: { animationsDisabled: true } },
        { provide: BreakpointObserver, useValue: { observe: () => of({ matches: true }), isMatched: () => true } },
        { provide: A11yAnnouncerService, useValue: { announce: vi.fn().mockResolvedValue(undefined) } },
        { provide: PageTitleStrategy, useValue: { setPageTitleState, focusPageHeading } },
        { provide: DirectoryApiService, useValue: { entry } },
        { provide: MatDialog, useValue: { open: openDialog } },
        { provide: AccountApiService, useValue: { get: accountGet } },
        { provide: AuthService, useValue: { showLogin: vi.fn() } },
        {
          provide: ProcureAccessStore,
          useValue: {
            signedIn,
            activeOrganization,
            comparedListIn: (organizationId: string | null) =>
              remembered !== null && remembered.organizationId === organizationId ? remembered.configurationId : null,
            forgetComparison,
            incrementLoadingCount: vi.fn(),
            decrementLoadingCount: vi.fn(),
          },
        },
      ],
    });
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl(url);
    await harness.fixture.whenStable();
    return harness;
  }

  beforeEach(() => {
    openDialog.mockReset();
    remembered = null;
    answers({ null: entryDetail(), 1: VERSION_1 });
  });

  it('INV:A11Y-01 shows the path, the H1, the full card, the table and the link to the earlier version (Handoff §5.2 S42)', async () => {
    await open('/eintraege/e-1');

    expect(entry).toHaveBeenCalledWith('e-1', null, null, true, false);
    const path = screen.getByRole('navigation', { name: 'Sie sind hier' });
    expect(within(path).getByRole('link', { name: 'Produkte' }).getAttribute('href')).toBe('/produkte');
    expect(within(path).getByRole('link', { name: 'BewerberPro' }).getAttribute('href')).toBe('/produkte/p-1');
    expect(within(path).getByText('Eintrag von Prüfhaus Nord').getAttribute('aria-current')).toBe('page');
    expect(screen.getByRole('heading', { level: 1, name: 'Eintrag von Prüfhaus Nord zu BewerberPro' })).toBeTruthy();
    expect(setPageTitleState).toHaveBeenCalledWith({ params: { displayName: 'Prüfhaus Nord', product: 'BewerberPro' } });

    expect(screen.getAllByRole('heading', { level: 2 }).map((heading) => heading.textContent?.trim())).toEqual([
      'Angaben der Anbieterseite',
      'Einschätzung je Kriterium',
    ]);
    const card = screen.getByRole('article', { name: 'Angaben der Anbieterseite' });
    expect(within(card).queryByRole('link')).toBeNull(); // the card on S42 has no „Eintrag ansehen“ and no details link
    expect(within(card).getByRole('region', { name: 'Eingeschätzte Kriterien' }).textContent).toContain('Damals nicht im Katalog');
    expect(screen.getByRole('table', { name: 'Einschätzung je Kriterium' })).toBeTruthy();
    expect(screen.queryByRole('note')).toBeNull();

    const earlier = screen.getByRole('link', { name: 'Frühere Fassung vom 02.02.2026 ansehen' });
    expect(earlier.getAttribute('href')).toBe('/eintraege/e-1?fassung=1');
    // No verdict anywhere outside the criterion texts (a title of the frame says „200 %“)
    expect(card.textContent).not.toMatch(/%|Gesamtwert|Punkte|Sterne/);
    expect(document.body.textContent).not.toMatch(/Gesamtwert|Punkte|Sterne/);
    await expectNoAxeViolations();
  });

  it.each([
    ['the current version', '/eintraege/e-1', { version: 2, publishedAt: entryDetail().entry.publishedAt }],
    ['an earlier version', '/eintraege/e-1?fassung=1', { version: 1, publishedAt: '2026-02-02T09:00:00+00:00' }],
  ])('offers „Eintrag melden“ last on the page, for the version shown: %s (R-MOD-01)', async (_case, url, version) => {
    const { fixture } = await open(url, 'organization');

    const button = screen.getByRole('button', { name: 'Eintrag melden' });
    const controls = [...document.querySelectorAll('pa-entry-detail a, pa-entry-detail button')];
    expect(controls.at(-1)).toBe(button);
    button.click();
    await fixture.whenStable();

    expect(openDialog).toHaveBeenCalledOnce();
    expect(openDialog.mock.calls[0]?.[1]).toMatchObject({
      data: { kind: 'entry', id: entryDetail().entry.id, displayName: 'Prüfhaus Nord', product: 'BewerberPro', ...version },
    });
  });

  it('INV:PUB-14 leaves out „Einschätzung je Kriterium“ for an entry without assessments, K1 saying so (D2)', async () => {
    answers({ null: entryDetail({ entry: vendorEntry({ fulfillment: null }), assessments: null, versions: [entryDetail().versions[0]] }) });
    await open('/eintraege/e-1');

    expect(screen.queryByRole('region', { name: 'Einschätzung je Kriterium' })).toBeNull();
    expect(screen.getByText('Keine Einschätzungen einzelner Kriterien veröffentlicht.')).toBeTruthy();
    expect(screen.queryByRole('link', { name: /Frühere Fassung/ })).toBeNull();
  });

  it('shows an earlier version with the notice and the link to the current one (R-ENT-09, U77)', async () => {
    await open('/eintraege/e-1?fassung=1');

    expect(entry).toHaveBeenCalledWith('e-1', 1, null, true, false);
    const notice = screen.getByRole('note');
    expect(notice.textContent).toContain('Sie sehen eine frühere Fassung vom 02.02.2026. Die aktuelle Fassung ist vom 14.05.2026.');
    expect(within(notice).getByRole('link', { name: 'Aktuelle Fassung ansehen' }).getAttribute('href')).toBe('/eintraege/e-1');
    // Neither the version shown nor the current one is offered again
    expect(screen.queryByRole('link', { name: /Frühere Fassung/ })).toBeNull();
    await expectNoAxeViolations();
  });

  it('keeps the page for another version, shows it and focuses the H1', async () => {
    const harness = await open('/eintraege/e-1');

    screen.getByRole('link', { name: 'Frühere Fassung vom 02.02.2026 ansehen' }).click();
    await harness.fixture.whenStable();

    expect(entry).toHaveBeenLastCalledWith('e-1', 1, null, true, false);
    expect(screen.getByRole('note').textContent).toContain('Sie sehen eine frühere Fassung vom 02.02.2026.');
    expect(focusPageHeading).toHaveBeenCalledOnce();
  });

  it('is „Seite nicht gefunden“ for a version that is not a whole number from 1, without asking the server', async () => {
    for (const url of ['/eintraege/e-1?fassung=0', '/eintraege/e-1?fassung=abc', '/eintraege/e-1?fassung=1.5']) {
      TestBed.resetTestingModule();
      await open(url);
      expect(screen.getByRole('heading', { level: 1, name: 'Seite nicht gefunden' })).toBeTruthy();
      expect(entry).not.toHaveBeenCalled();
    }
  });

  it('is „Seite nicht gefunden“ for an entry without a detail (a report, hidden, unknown) and the server text for another failure', async () => {
    answers({ null: 404 });
    await open('/eintraege/r-1');
    expect(screen.getByRole('heading', { level: 1, name: 'Seite nicht gefunden' })).toBeTruthy();
    expect(setPageTitleState).not.toHaveBeenCalled();

    TestBed.resetTestingModule();
    answers({ null: 503 });
    await open('/eintraege/e-1');
    expect(screen.queryByRole('heading', { level: 1, name: 'Seite nicht gefunden' })).toBeNull();
    expect(screen.queryByRole('article')).toBeNull();
  });

  it('INV:CAT-04 compares with the list S41 compares with, labelled in K1 and above the table (S7-29 D1 (a), D2 (a))', async () => {
    remembered = { organizationId: 'org-1', configurationId: 'list-1' };
    await open('/eintraege/e-1', 'organization');

    expect(entry).toHaveBeenCalledWith('e-1', null, 'list-1');
    expect(screen.getByRole('region', { name: 'Abgleich mit Ihrer Kriterienliste „HR-Software 2027“' })).toBeTruthy();
    const section = screen.getByRole('region', { name: 'Einschätzung je Kriterium' });
    expect(within(section).getByText('Abgleich mit Ihrer Kriterienliste „HR-Software 2027“')).toBeTruthy();
    expect(forgetComparison).not.toHaveBeenCalled();
    await expectNoAxeViolations();
  });

  it('INV:TEN-03 compares with nothing in another organisation than the list’s, and never anonymously', async () => {
    remembered = { organizationId: 'org-2', configurationId: 'list-9' };
    await open('/eintraege/e-1', 'organization');
    expect(entry).toHaveBeenCalledWith('e-1', null, null, true, true);

    TestBed.resetTestingModule();
    remembered = { organizationId: 'org-1', configurationId: 'list-1' };
    await open('/eintraege/e-1');
    expect(entry).not.toHaveBeenCalledWith('e-1', null, 'list-1');
    expect(screen.queryByText(/Abgleich mit Ihrer Kriterienliste/)).toBeNull();
  });

  it('shows the public view and forgets the list when the comparison fails (the list was deleted)', async () => {
    remembered = { organizationId: 'org-1', configurationId: 'list-1' };
    answers({ null: entryDetail() }, true);
    await open('/eintraege/e-1', 'organization');

    expect(entry).toHaveBeenLastCalledWith('e-1', null, null, true, true);
    expect(forgetComparison).toHaveBeenCalledOnce();
    expect(screen.getByRole('region', { name: 'Eingeschätzte Kriterien' })).toBeTruthy();
  });

  it('keeps the list when the entry itself is gone', async () => {
    remembered = { organizationId: 'org-1', configurationId: 'list-1' };
    answers({ null: 404 }, true);
    await open('/eintraege/e-1', 'organization');

    expect(screen.getByRole('heading', { level: 1, name: 'Seite nicht gefunden' })).toBeTruthy();
    expect(forgetComparison).not.toHaveBeenCalled();
  });

  it('INV:TEN-01 shows the public view of the same version when the header switches to another organisation (R-SHL-03)', async () => {
    remembered = { organizationId: 'org-1', configurationId: 'list-1' };
    const harness = await open('/eintraege/e-1?fassung=1', 'organization');

    activeOrganization.set({ id: 'org-2' });
    await harness.fixture.whenStable();
    await new Promise((resolve) => setTimeout(resolve));
    await harness.fixture.whenStable();

    expect(entry).toHaveBeenLastCalledWith('e-1', 1, null, false, true);
    expect(screen.queryByText(/Abgleich mit Ihrer Kriterienliste/)).toBeNull();
  });

  it('puts the focus on „Einschätzung je Kriterium“ when K1’s link of S41 leads here', async () => {
    await open('/eintraege/e-1#einschaetzung-je-kriterium');
    await new Promise((resolve) => setTimeout(resolve));

    expect(document.activeElement).toBe(screen.getByRole('heading', { level: 2, name: 'Einschätzung je Kriterium' }));
  });
});
