// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';

import { AppTypeOption } from '@app/features/configurator/models/filter-options';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';

import { DirectoryProduct } from '../../models/product-page';
import { DirectoryApiService } from '../../services/api/directory-api.service';

/** What S51 shows: the form for a product with the app types of the active release, or the S80 page in place. */
export type ExperienceReportView =
  | { kind: 'form'; product: DirectoryProduct; appTypes: AppTypeOption[] }
  | { kind: 'notFound' }
  | { kind: 'server' };

/** The view the resolver loaded, handed to the page; one per route (route-level provider). */
@Injectable()
export class ExperienceReportLoad {
  view: ExperienceReportView = { kind: 'notFound' };
}

/**
 * Reads the product's header facts and the app types of the active release side by side (SPEC
 * §8.15, §8.1). A product that is not in the directory — unknown, merged, without a visible entry —
 * and an installation without an active release are „not found“: the server refuses a report then
 * (SPEC §8.23: 404, R-CTR-04), and S52 is reached from S40 only (owner decision S8-16 7 (a)). Any
 * other failure is the server's.
 */
export async function loadExperienceReport(
  directory: DirectoryApiService,
  catalog: CatalogApiService,
  productId: string,
): Promise<ExperienceReportView> {
  try {
    const [product, options] = await Promise.all([
      directory.product(productId),
      catalog.getFilterOptions({ appTypeIds: [], productPartIds: [] }),
    ]);
    return { kind: 'form', product, appTypes: options.layers.appTypes };
  } catch (error: unknown) {
    const status = error instanceof HttpErrorResponse ? error.status : 0;
    return status === 404 || status === 400 ? { kind: 'notFound' } : { kind: 'server' };
  }
}
