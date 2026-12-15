// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { MatDialog } from '@angular/material/dialog';
import { render, screen, within } from '@testing-library/angular';
import { of } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { DirectoryApiService } from '@app/features/directory/services/api/directory-api.service';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideServerTimeZone } from '@app/testing/provide-server-time-zone';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { ProductIdentityRequestItem, ProductIdentityRequestList } from '../../models/admin';
import { AdminApiService } from '../../services/api/admin-api.service';
import { ProductAdministration } from './product-administration';
import { loadProductAdministration, ProductAdministrationLoad, ProductAdministrationView } from './product-administration-load';

const base = 'https://procureaccess.de/problems/';

const OFFICE: ProductIdentityRequestItem = {
  id: 'r-1',
  name: 'Beispiel Office',
  vendor: 'Beispiel GmbH',
  websiteUrl: 'https://office.example.test',
  createdAt: '2026-12-10T09:00:00+00:00',
  matches: [
    { id: 'p-1', name: 'Beispiel Office Suite', vendor: 'Beispiel GmbH', websiteUrl: null },
    { id: 'p-2', name: 'Office Beispiel', vendor: null, websiteUrl: null },
  ],
};
const PORTAL: ProductIdentityRequestItem = {
  id: 'r-2',
  name: 'BewerberPortal',
  vendor: 'Portal AG',
  websiteUrl: null,
  createdAt: '2026-12-11T23:30:00+00:00',
  matches: [],
};

function list(requests: ProductIdentityRequestItem[], total = requests.length): ProductAdministrationView {
  return { kind: 'list', list: { total, requests } };
}

function problem(status: number, type: string): HttpErrorResponse {
  return new HttpErrorResponse({ status, error: { type: `${base}${type}`, status } });
}

async function renderPage(
  view: ProductAdministrationView,
  options: { accept?: ReturnType<typeof vi.fn>; requests?: ReturnType<typeof vi.fn>; rejected?: unknown } = {},
) {
  const load = new ProductAdministrationLoad();
  load.view = view;
  const accept = options.accept ?? vi.fn().mockResolvedValue({ softwareProductId: 'new', requesterNotified: true });
  const requests = options.requests ?? vi.fn().mockResolvedValue({ total: 0, requests: [] } satisfies ProductIdentityRequestList);
  const open = vi.fn(() => ({ afterClosed: () => of(options.rejected) }));
  const announce = vi.fn().mockResolvedValue(undefined);
  const rendered = await render(ProductAdministration, {
    providers: [
      provideTestTranslations(),
      provideServerTimeZone(),
      { provide: ProductAdministrationLoad, useValue: load },
      { provide: AdminApiService, useValue: { accept, requests } },
      { provide: DirectoryApiService, useValue: { identityMatches: vi.fn().mockResolvedValue([]) } },
      { provide: MatDialog, useValue: { open } },
      { provide: A11yAnnouncerService, useValue: { announce } },
    ],
  });
  return { ...rendered, accept, requests, open, announce };
}

async function settle(fixture: { whenStable(): Promise<unknown> }) {
  await fixture.whenStable();
  await new Promise((resolve) => setTimeout(resolve));
  await fixture.whenStable();
}

const cards = () => within(screen.getAllByRole('list')[0]).getAllByRole('listitem');

describe('ProductAdministration (S81, R-ADM-02)', () => {
  it('INV:A11Y-01 shows H1, one card per request with the day, the website and the matches before the buttons, and the merge', async () => {
    const { container } = await renderPage(list([OFFICE, PORTAL]));

    expect(screen.getByRole('heading', { level: 1, name: 'Produktvorschläge' })).toBeTruthy();
    const [office, portal] = cards();
    // The day of the server's time zone (Europe/Berlin): 23:30 UTC is the next day there
    expect(within(office).getByRole('heading', { level: 2 }).textContent?.trim()).toBe('„Beispiel Office“ von Beispiel GmbH · vorgeschlagen am 10.12.2026');
    expect(within(portal).getByRole('heading', { level: 2 }).textContent?.trim()).toBe('„BewerberPortal“ von Portal AG · vorgeschlagen am 12.12.2026');
    expect(within(office).getByRole('link', { name: 'https://office.example.test' }).getAttribute('href')).toBe('https://office.example.test');
    // The resolver's matches first, then the decision (R-ADM-02 UI; S8-22 3 (a))
    const match = within(office).getByText('Ähnliche Produkte im Verzeichnis: Beispiel Office Suite (Beispiel GmbH), Office Beispiel');
    const accept = within(office).getByRole('button', { name: 'Ins Verzeichnis aufnehmen' });
    expect(match.compareDocumentPosition(accept) & Node.DOCUMENT_POSITION_FOLLOWING).toBeTruthy();
    expect(accept.getAttribute('aria-describedby')).toBe(within(office).getByRole('heading', { level: 2 }).id);
    expect(within(office).getByRole('button', { name: 'Ablehnen' })).toBeTruthy();
    expect(within(portal).queryByText(/^Ähnliche Produkte/)).toBeNull();
    // Nothing of the requester (SPEC §8.29)
    expect(screen.queryByText(/@/)).toBeNull();
    expect(screen.getByRole('heading', { level: 2, name: 'Produkte zusammenführen' })).toBeTruthy();
    await expectNoAxeViolations(container);
  });

  it('shows the empty state without requests', async () => {
    await renderPage(list([]));

    expect(screen.getByText('Es gibt keine offenen Produktvorschläge.')).toBeTruthy();
    expect(screen.queryByRole('button', { name: 'Ins Verzeichnis aufnehmen' })).toBeNull();
  });

  it('accepts a request: the card goes, „Erledigt.“ is announced and the focus moves to the next card', async () => {
    const { fixture, accept, announce } = await renderPage(list([OFFICE, PORTAL]));

    within(cards()[0]).getByRole('button', { name: 'Ins Verzeichnis aufnehmen' }).click();
    await settle(fixture);

    expect(accept).toHaveBeenCalledWith('r-1');
    expect(cards()).toHaveLength(1);
    expect(document.activeElement).toBe(within(cards()[0]).getByRole('heading', { level: 2 }));
    expect(announce).toHaveBeenCalledWith('admin.done');
    expect(screen.queryByText('Die E-Mail an die vorschlagende Person konnte nicht gesendet werden.')).toBeNull();
  });

  it('says when the e-mail to the requester could not be sent, and moves the focus to the empty state after the last request', async () => {
    const { fixture, announce } = await renderPage(list([OFFICE]), {
      accept: vi.fn().mockResolvedValue({ softwareProductId: 'new', requesterNotified: false }),
    });

    screen.getByRole('button', { name: 'Ins Verzeichnis aufnehmen' }).click();
    await settle(fixture);

    expect(screen.getByText('Die E-Mail an die vorschlagende Person konnte nicht gesendet werden.')).toBeTruthy();
    expect(announce).toHaveBeenCalledWith('admin.done');
    expect(announce).toHaveBeenCalledWith('admin.requests.notNotified');
    expect(document.activeElement).toBe(screen.getByText('Es gibt keine offenen Produktvorschläge.'));
  });

  it('reads the list again when the shown requests are decided and more are open', async () => {
    const { fixture, requests } = await renderPage(list([OFFICE], 2), {
      requests: vi.fn().mockResolvedValue({ total: 1, requests: [PORTAL] }),
    });

    screen.getByRole('button', { name: 'Ins Verzeichnis aufnehmen' }).click();
    await settle(fixture);

    expect(requests).toHaveBeenCalledTimes(1);
    expect(within(cards()[0]).getByRole('heading', { level: 2 }).textContent).toContain('BewerberPortal');
  });

  it('shows „Über diesen Vorschlag wurde inzwischen entschieden.“ for a request decided by someone else, without buttons, focused', async () => {
    const { fixture, container } = await renderPage(list([OFFICE]), { accept: vi.fn().mockRejectedValue(problem(409, 'conflict')) });

    screen.getByRole('button', { name: 'Ins Verzeichnis aufnehmen' }).click();
    await settle(fixture);

    const card = cards()[0];
    expect(within(card).getByText('Entscheidung nicht gespeichert')).toBeTruthy();
    expect(within(card).getByText('Über diesen Vorschlag wurde inzwischen entschieden.')).toBeTruthy();
    expect(within(card).queryByRole('button')).toBeNull();
    expect((document.activeElement as HTMLElement).id).toBe('pa-admin-request-r-1-error');
    await expectNoAxeViolations(container);
  });

  it.each([
    ['antiforgery', 400, 'Ihre Aktion wurde aus Sicherheitsgründen nicht ausgeführt.'],
    ['server', 500, 'Bitte versuchen Sie es noch einmal.'],
  ])('keeps the buttons after a failure %s', async (type, status, text) => {
    const { fixture } = await renderPage(list([OFFICE]), { accept: vi.fn().mockRejectedValue(problem(status, type)) });

    screen.getByRole('button', { name: 'Ins Verzeichnis aufnehmen' }).click();
    await settle(fixture);

    const card = cards()[0];
    expect(within(card).getByText(new RegExp(`^${text}`))).toBeTruthy();
    expect(within(card).getByRole('button', { name: 'Ins Verzeichnis aufnehmen' })).toBeTruthy();
  });

  it('removes a request the dialog „Ablehnen“ rejected', async () => {
    const { fixture, open, announce } = await renderPage(list([OFFICE, PORTAL]), { rejected: { requesterNotified: true } });

    within(cards()[1]).getByRole('button', { name: 'Ablehnen' }).click();
    await settle(fixture);

    expect(open).toHaveBeenCalledTimes(1);
    expect((open.mock.calls[0] as unknown[])[1]).toMatchObject({ data: PORTAL });
    expect(cards()).toHaveLength(1);
    expect(document.activeElement).toBe(within(cards()[0]).getByRole('heading', { level: 2 }));
    expect(announce).toHaveBeenCalledWith('admin.done');
  });

  it('keeps the request when the dialog „Ablehnen“ is cancelled', async () => {
    const { fixture } = await renderPage(list([OFFICE]), { rejected: undefined });

    screen.getByRole('button', { name: 'Ablehnen' }).click();
    await settle(fixture);

    expect(cards()).toHaveLength(1);
    expect(screen.queryByText('Entscheidung nicht gespeichert')).toBeNull();
  });

  it('shows the notice without buttons when the dialog „Ablehnen“ found the request decided', async () => {
    const { fixture } = await renderPage(list([OFFICE]), { rejected: 'decided' });

    screen.getByRole('button', { name: 'Ablehnen' }).click();
    await settle(fixture);

    expect(screen.getByText('Über diesen Vorschlag wurde inzwischen entschieden.')).toBeTruthy();
    expect(screen.queryByRole('button', { name: 'Ablehnen' })).toBeNull();
  });

  it.each([
    ['forbidden', 'Kein Zugriff'],
    ['server', 'Etwas ist schiefgelaufen'],
  ] as const)('shows S80 „%s“ in place', async (kind, heading) => {
    await renderPage({ kind });

    expect(screen.getByRole('heading', { level: 1, name: heading })).toBeTruthy();
    expect(screen.queryByRole('heading', { name: 'Produktvorschläge' })).toBeNull();
  });
});

describe('loadProductAdministration', () => {
  it('INV:TEN-06 shows „Kein Zugriff“ when the server refuses the role, and the server text for any other failure', async () => {
    const refused = { requests: vi.fn().mockRejectedValue(new HttpErrorResponse({ status: 403 })) } as unknown as AdminApiService;
    const failed = { requests: vi.fn().mockRejectedValue(new HttpErrorResponse({ status: 500 })) } as unknown as AdminApiService;
    const answered = { requests: () => Promise.resolve({ total: 0, requests: [] }) } as unknown as AdminApiService;

    await expect(loadProductAdministration(refused)).resolves.toEqual({ kind: 'forbidden' });
    await expect(loadProductAdministration(failed)).resolves.toEqual({ kind: 'server' });
    await expect(loadProductAdministration(answered)).resolves.toEqual({ kind: 'list', list: { total: 0, requests: [] } });
  });
});
