// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { of, throwError } from 'rxjs';

import { DirectoryApiService } from '../../services/api/directory-api.service';
import { loadProductPage } from './product-page-load';

const ENTRIES = { product: { id: 'p-1', name: 'BewerberPro', vendor: null }, entries: [], experienceReports: [], comparison: null };

function api(product: ReturnType<typeof vi.fn>, entries: (productId: string, list: string | null) => unknown = () => of(ENTRIES)) {
  const entriesSpy = vi.fn().mockImplementation(entries);
  return { service: { product, entries: entriesSpy } as unknown as DirectoryApiService, entriesSpy };
}

describe('loadProductPage (S41 resolver)', () => {
  it('reads product and public entries, the entries with the failures left to the page', async () => {
    const { service, entriesSpy } = api(vi.fn().mockResolvedValue({ id: 'p-1', name: 'BewerberPro' }));

    const view = await loadProductPage(service, 'p-1');

    expect(view).toEqual({ kind: 'product', product: { id: 'p-1', name: 'BewerberPro' }, entries: ENTRIES });
    expect(entriesSpy).toHaveBeenCalledWith('p-1', null, true, false);
  });

  it('reads past the browser cache when asked: a signed-in reader sees their own report at once (S8-16a)', async () => {
    const product = vi.fn().mockResolvedValue({ id: 'p-1' });
    const { service, entriesSpy } = api(product);

    await loadProductPage(service, 'p-1', null, undefined, true);

    expect(product).toHaveBeenCalledWith('p-1', true);
    expect(entriesSpy).toHaveBeenCalledWith('p-1', null, true, true);
  });

  it('compares with the remembered list (S7-29 D1 (a))', async () => {
    const compared = { ...ENTRIES, comparison: { configurationId: 'list-1', name: 'HR', release: 'T.1' } };
    const { service, entriesSpy } = api(vi.fn().mockResolvedValue({ id: 'p-1' }), () => of(compared));
    const forget = vi.fn();

    await expect(loadProductPage(service, 'p-1', 'list-1', forget)).resolves.toEqual({ kind: 'product', product: { id: 'p-1' }, entries: compared });
    expect(entriesSpy).toHaveBeenCalledWith('p-1', 'list-1', true);
    expect(forget).not.toHaveBeenCalled();
  });

  it('shows the public entries and forgets the list when the comparison fails (list deleted, session ended)', async () => {
    const { service, entriesSpy } = api(vi.fn().mockResolvedValue({ id: 'p-1' }), (_: string, list: string | null) =>
      list === null ? of(ENTRIES) : throwError(() => new HttpErrorResponse({ status: 404 })),
    );
    const forget = vi.fn();

    await expect(loadProductPage(service, 'p-1', 'list-1', forget)).resolves.toEqual({ kind: 'product', product: { id: 'p-1' }, entries: ENTRIES });
    expect(entriesSpy).toHaveBeenLastCalledWith('p-1', null, true, false);
    expect(forget).toHaveBeenCalledOnce();
  });

  it('is „not found“ for a product without a page (404) and a malformed id (400)', async () => {
    for (const status of [404, 400]) {
      const { service } = api(vi.fn().mockRejectedValue(new HttpErrorResponse({ status })));
      await expect(loadProductPage(service, 'x')).resolves.toEqual({ kind: 'notFound' });
    }
  });

  it('is the server’s failure for any other error, also of the entries', async () => {
    const { service } = api(
      vi.fn().mockResolvedValue({ id: 'p-1' }),
      () => throwError(() => new HttpErrorResponse({ status: 503 })),
    );

    await expect(loadProductPage(service, 'p-1')).resolves.toEqual({ kind: 'server' });
  });
});
