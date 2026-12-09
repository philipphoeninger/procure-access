// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { MATERIAL_ANIMATIONS } from '@angular/material/core';
import { fireEvent } from '@testing-library/dom';
import { render, screen, within } from '@testing-library/angular';

import { PageTitleStrategy } from '@app/core/a11y/page-title.strategy';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { ProductRequest } from '../../models/product-request';
import { DirectoryApiService } from '../../services/api/directory-api.service';
import { ProductRequestPage } from './product-request';

function problem(status: number, type: string, errors?: Record<string, string[]>): HttpErrorResponse {
  return new HttpErrorResponse({ status, error: { type: `https://procureaccess.example/problems/${type}`, status, errors } });
}

describe('ProductRequestPage (S52, R-CTR-04)', () => {
  let requestProduct: ReturnType<typeof vi.fn>;
  let setPageTitleState: ReturnType<typeof vi.fn>;

  async function openPage() {
    requestProduct = vi.fn().mockResolvedValue({ id: 'r-1', reviewWorkingDays: 5 });
    setPageTitleState = vi.fn();
    const rendered = await render(ProductRequestPage, {
      providers: [
        provideTestTranslations(),
        { provide: MATERIAL_ANIMATIONS, useValue: { animationsDisabled: true } },
        { provide: PageTitleStrategy, useValue: { setPageTitleState } },
        { provide: DirectoryApiService, useValue: { requestProduct } },
        {
          provide: ProcureAccessStore,
          useValue: {
            incrementLoadingCount: vi.fn(),
            decrementLoadingCount: vi.fn(),
            session: () => ({ id: 'u1', email: 'ada@example.test' }),
            resendConfirmation: vi.fn(),
          },
        },
      ],
    });
    await rendered.fixture.whenStable();
    return rendered;
  }

  async function settle(fixture: { whenStable(): Promise<unknown> }) {
    await fixture.whenStable();
    await new Promise((resolve) => setTimeout(resolve));
    await fixture.whenStable();
  }

  async function type(name: string | RegExp, value: string, fixture: { whenStable(): Promise<unknown> }) {
    fireEvent.input(screen.getByRole('textbox', { name }), { target: { value } });
    await fixture.whenStable();
  }

  async function send(fixture: { whenStable(): Promise<unknown> }) {
    screen.getByRole('button', { name: 'Vorschlag senden' }).click();
    await settle(fixture);
  }

  const summary = () => screen.getByRole('heading', { level: 2, name: /müssen noch korrigiert werden|muss noch korrigiert werden/ }).closest('pa-notice') as HTMLElement;

  it('INV:A11Y-09 shows the H1, the intro, the required note and the three fields, the website optional', async () => {
    await openPage();

    expect(screen.getByRole('heading', { level: 1, name: 'Produkt zur Aufnahme vorschlagen' })).toBeTruthy();
    expect(screen.getByText(/^Das Produkt, zu dem Sie schreiben möchten, ist noch nicht im Verzeichnis\?/)).toBeTruthy();
    expect(screen.getByText('Alle Felder ohne „(optional)“ müssen ausgefüllt werden.')).toBeTruthy();
    expect(screen.getByRole('textbox', { name: 'Produktname' }).hasAttribute('required')).toBe(true);
    expect(screen.getByRole('textbox', { name: 'Anbieter' }).hasAttribute('required')).toBe(true);
    expect(screen.getByRole('textbox', { name: 'Webseite des Produkts (optional)' }).hasAttribute('required')).toBe(false);
    expect(setPageTitleState).toHaveBeenLastCalledWith({ error: false });
    await expectNoAxeViolations();
  });

  it('INV:API-02 checks on submit: name and vendor required, the summary takes the focus, nothing is sent', async () => {
    const { fixture } = await openPage();

    await send(fixture);

    expect(within(summary()).getAllByRole('link').map((link) => link.textContent?.trim())).toEqual([
      'Produktname: Bitte geben Sie Produktname an.',
      'Anbieter: Bitte geben Sie Anbieter an.',
    ]);
    expect(summary().contains(document.activeElement)).toBe(true);
    // Material sets no aria-invalid on an empty required field: the error is in its description (CLAUDE §3)
    const describedBy = screen.getByRole('textbox', { name: 'Produktname' }).getAttribute('aria-describedby') ?? '';
    expect(describedBy.split(' ').map((id) => document.getElementById(id)?.textContent?.trim())).toContain('Bitte geben Sie Produktname an.');
    expect(setPageTitleState).toHaveBeenLastCalledWith({ error: true });
    expect(requestProduct).not.toHaveBeenCalled();
    await expectNoAxeViolations();
  });

  it('refuses a website that is not an https address, and a name over 200 characters', async () => {
    const { fixture } = await openPage();
    await type('Produktname', 'x'.repeat(201), fixture);
    await type('Anbieter', 'Beispiel GmbH', fixture);
    await type('Webseite des Produkts (optional)', 'http://example.org', fixture);

    await send(fixture);

    expect(within(summary()).getAllByRole('link').map((link) => link.textContent?.trim())).toEqual([
      'Produktname: Bitte kürzen Sie den Text auf höchstens 200 Zeichen. Derzeit sind es 201.',
      'Webseite des Produkts (optional): Bitte geben Sie eine vollständige Webadresse ein, die mit https:// beginnt.',
    ]);
    expect(requestProduct).not.toHaveBeenCalled();
  });

  it('INV:PUB-03 sends the trimmed proposal without an empty website and shows the confirmation with the server\'s working days, focused', async () => {
    const { fixture } = await openPage();
    await type('Produktname', '  Urlaubsplaner Neu ', fixture);
    await type('Anbieter', ' Beispiel GmbH ', fixture);

    await send(fixture);

    expect(requestProduct).toHaveBeenCalledWith({ name: 'Urlaubsplaner Neu', vendor: 'Beispiel GmbH' } satisfies ProductRequest);
    const sent = screen.getByText('Danke. Wir prüfen Ihren Vorschlag, in der Regel innerhalb von 5 Werktagen.');
    expect(document.activeElement?.contains(sent)).toBe(true);
    expect(screen.queryByRole('button', { name: 'Vorschlag senden' })).toBeNull();
    await expectNoAxeViolations();
  });

  it('sends a website trimmed', async () => {
    const { fixture } = await openPage();
    await type('Produktname', 'Urlaubsplaner Neu', fixture);
    await type('Anbieter', 'Beispiel GmbH', fixture);
    await type('Webseite des Produkts (optional)', ' https://urlaubsplaner.example ', fixture);

    await send(fixture);

    expect(requestProduct).toHaveBeenCalledWith({ name: 'Urlaubsplaner Neu', vendor: 'Beispiel GmbH', website: 'https://urlaubsplaner.example' });
  });

  it('INV:API-02 puts the server\'s field errors at their fields', async () => {
    const { fixture } = await openPage();
    await type('Produktname', 'Urlaubsplaner Neu', fixture);
    await type('Anbieter', 'Beispiel GmbH', fixture);
    requestProduct.mockRejectedValue(problem(400, 'validation', { vendor: ['Steuerzeichen sind nicht erlaubt.'] }));

    await send(fixture);

    expect(within(summary()).getByRole('link', { name: 'Anbieter: Steuerzeichen sind nicht erlaubt.' })).toBeTruthy();
    expect(screen.getByRole('textbox', { name: 'Anbieter' }).getAttribute('aria-invalid')).toBe('true');
  });

  it('INV:SEC-10 shows the notice of an unconfirmed address, focused, and keeps the input', async () => {
    const { fixture } = await openPage();
    await type('Produktname', 'Urlaubsplaner Neu', fixture);
    await type('Anbieter', 'Beispiel GmbH', fixture);
    requestProduct.mockRejectedValue(problem(403, 'email-unconfirmed'));

    await send(fixture);

    expect(document.activeElement?.querySelector('pa-confirm-required-notice')).toBeTruthy();
    expect(screen.getByRole<HTMLInputElement>('textbox', { name: 'Produktname' }).value).toBe('Urlaubsplaner Neu');
  });

  it('shows a refused antiforgery token as a line of the summary (as S50)', async () => {
    const { fixture } = await openPage();
    await type('Produktname', 'Urlaubsplaner Neu', fixture);
    await type('Anbieter', 'Beispiel GmbH', fixture);
    requestProduct.mockRejectedValue(problem(400, 'antiforgery'));

    await send(fixture);

    expect(within(summary()).getByText(/^Ihre Aktion wurde aus Sicherheitsgründen nicht ausgeführt\./)).toBeTruthy();
  });
});
