// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';

import { ActivatedRouteSnapshot, convertToParamMap, provideRouter, RedirectCommand, RouterStateSnapshot } from '@angular/router';

import { ProcureAccessStore } from '@app/core/state/app.store';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';

import { DirectoryApiService } from '../services/api/directory-api.service';
import { ExperienceReportLoad } from './experience-report/experience-report-load';
import { experienceReportResolver } from './experience-report/experience-report.routing';
import { ProductPageLoad } from './product-detail/product-page-load';
import { productPageResolver } from './product-detail/product-detail.routing';

const DUPLICATE = '11111111-1111-4111-8111-111111111111';
const TARGET = '22222222-2222-4222-8222-222222222222';

/** S41 and S51 at the address of a product that was merged into another (SPEC §8.31; owner decision S8-22 4 (a)). */
describe('the address of a merged product (INV:PUB-07)', () => {
  let answeredId: string;
  let productLoad: ProductPageLoad;
  let reportLoad: ExperienceReportLoad;

  beforeEach(() => {
    answeredId = TARGET;
    productLoad = new ProductPageLoad();
    reportLoad = new ExperienceReportLoad();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        { provide: ProductPageLoad, useValue: productLoad },
        { provide: ExperienceReportLoad, useValue: reportLoad },
        {
          provide: ProcureAccessStore,
          useValue: {
            incrementLoadingCount: vi.fn(),
            decrementLoadingCount: vi.fn(),
            forgetComparison: vi.fn(),
            signedIn: () => false,
          },
        },
        {
          provide: DirectoryApiService,
          useValue: {
            product: () => Promise.resolve({ id: answeredId, name: 'BewerberPro' }),
            entries: () => of({ product: { id: answeredId }, entries: [], experienceReports: [], comparison: null }),
            productIdentity: () => Promise.resolve({ id: answeredId, name: 'BewerberPro', vendor: null, hasPage: true }),
          },
        },
        { provide: CatalogApiService, useValue: { getFilterOptions: () => Promise.resolve({ layers: { appTypes: [] } }) } },
      ],
    });
  });

  const route = (id: string) => ({ paramMap: convertToParamMap({ id }) }) as ActivatedRouteSnapshot;
  const at = (url: string) => ({ url }) as RouterStateSnapshot;
  const run = (resolver: typeof productPageResolver, id: string, url: string) =>
    TestBed.runInInjectionContext(() => resolver(route(id), at(url))) as Promise<string | RedirectCommand>;

  it('S41 replaces the address of the duplicate by the address of its target, keeping query and fragment', async () => {
    const result = await run(productPageResolver, DUPLICATE, `/produkte/${DUPLICATE}?ansicht=liste#berichte`);

    expect(result).toBeInstanceOf(RedirectCommand);
    const redirect = result as RedirectCommand;
    expect(redirect.redirectTo.toString()).toBe(`/produkte/${TARGET}?ansicht=liste#berichte`);
    expect(redirect.navigationBehaviorOptions).toEqual({ replaceUrl: true });
  });

  it('S41 shows a product at its own address, also when the address writes the id in capitals', async () => {
    expect(await run(productPageResolver, TARGET, `/produkte/${TARGET}`)).toBe('pageTitle.directory.product');
    expect(await run(productPageResolver, TARGET.toUpperCase(), `/produkte/${TARGET.toUpperCase()}`)).toBe('pageTitle.directory.product');
    expect(productLoad.view.kind).toBe('product');
  });

  it('S51 replaces the address of the duplicate by the report form of its target', async () => {
    const result = await run(experienceReportResolver, DUPLICATE, `/produkte/${DUPLICATE}/erfahrungsbericht`);

    expect(result).toBeInstanceOf(RedirectCommand);
    expect((result as RedirectCommand).redirectTo.toString()).toBe(`/produkte/${TARGET}/erfahrungsbericht`);
    expect((result as RedirectCommand).navigationBehaviorOptions).toEqual({ replaceUrl: true });
  });

  it('S51 shows the form of a product at its own address', async () => {
    expect(await run(experienceReportResolver, TARGET, `/produkte/${TARGET}/erfahrungsbericht`)).toBe('pageTitle.contribute.report');
    expect(reportLoad.view.kind).toBe('form');
  });
});
