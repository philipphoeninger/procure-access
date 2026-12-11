// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';

import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';

import { DirectoryApiService } from '../../services/api/directory-api.service';
import { loadExperienceReport } from './experience-report-load';

const WEB = { id: 'web', name: 'Website oder Webanwendung', hint: null, excludedBy: [] };

function apis(product: ReturnType<typeof vi.fn>, options: ReturnType<typeof vi.fn>) {
  return {
    directory: { productIdentity: product } as unknown as DirectoryApiService,
    catalog: { getFilterOptions: options } as unknown as CatalogApiService,
  };
}

describe('loadExperienceReport (S51 resolver)', () => {
  it('reads the identity of the product — not the page, which a product without an entry lacks — and the app types of the active release', async () => {
    const options = vi.fn().mockResolvedValue({ release: 'T.1', layers: { useCases: [], appTypes: [WEB], productParts: [], testTypes: [] } });
    const { directory, catalog } = apis(vi.fn().mockResolvedValue({ id: 'p-1', name: 'BewerberPro' }), options);

    await expect(loadExperienceReport(directory, catalog, 'p-1')).resolves.toEqual({
      kind: 'form',
      product: { id: 'p-1', name: 'BewerberPro' },
      appTypes: [WEB],
    });
    expect(options).toHaveBeenCalledWith({ appTypeIds: [], productPartIds: [] });
  });

  it('INV:PUB-03 is „not found“ for a product not in the directory and without an active release (R-CTR-04)', async () => {
    const missing = () => vi.fn().mockRejectedValue(new HttpErrorResponse({ status: 404 }));
    const found = () => vi.fn().mockResolvedValue({ id: 'p-1' });
    const options = () => vi.fn().mockResolvedValue({ layers: { appTypes: [] } });

    for (const [product, filterOptions] of [
      [missing(), options()],
      [found(), missing()],
    ]) {
      const { directory, catalog } = apis(product, filterOptions);
      await expect(loadExperienceReport(directory, catalog, 'x')).resolves.toEqual({ kind: 'notFound' });
    }
  });

  it('is the server’s failure for any other error', async () => {
    const { directory, catalog } = apis(
      vi.fn().mockRejectedValue(new HttpErrorResponse({ status: 503 })),
      vi.fn().mockResolvedValue({ layers: { appTypes: [] } }),
    );

    await expect(loadExperienceReport(directory, catalog, 'p-1')).resolves.toEqual({ kind: 'server' });
  });
});
