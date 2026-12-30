// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { API_URL } from '@app/app.config';

import { AppSettings } from './app-settings';

const DIRECTORY = { name: 'Verzeichnis A', url: 'https://a.example/', description: null };

describe('AppSettings (SPEC §8.17, §8.39; S9-20)', () => {
  let settings: AppSettings;
  let backend: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), { provide: API_URL, useValue: '/api' }],
    });
    settings = TestBed.inject(AppSettings);
    backend = TestBed.inject(HttpTestingController);
  });

  afterEach(() => backend.verify());

  it('has no advice address and no directory before the answer, and the answer’s values after it', async () => {
    expect(settings.adviceUrl()).toBeNull();
    expect(settings.externalDirectories()).toEqual([]);

    const loaded = settings.load();
    backend
      .expectOne({ method: 'GET', url: '/api/v1/settings' })
      .flush({ timeZone: 'Europe/Berlin', adviceUrl: 'https://beratung.example/', externalDirectories: [DIRECTORY] });

    expect(await loaded).toBe(true);
    expect(settings.timeZone()).toBe('Europe/Berlin');
    expect(settings.adviceUrl()).toBe('https://beratung.example/');
    expect(settings.externalDirectories()).toEqual([DIRECTORY]);
  });

  it('takes a cached answer from before S9-20 as nothing configured', async () => {
    const loaded = settings.load();
    backend.expectOne('/api/v1/settings').flush({ timeZone: 'Europe/Berlin' });

    expect(await loaded).toBe(true);
    expect(settings.adviceUrl()).toBeNull();
    expect(settings.externalDirectories()).toEqual([]);
  });
});
