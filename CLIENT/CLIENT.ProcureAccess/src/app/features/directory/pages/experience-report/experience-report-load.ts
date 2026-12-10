// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';

import { AppTypeOption } from '@app/features/configurator/models/filter-options';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';

import { ProductIdentity } from '../../models/product-page';
import { DirectoryApiService } from '../../services/api/directory-api.service';

/** What S51 shows: the form for a product with the app types of the active release, or the S80 page in place. */
export type ExperienceReportView =
  | { kind: 'form'; product: ProductIdentity; appTypes: AppTypeOption[] }
  | { kind: 'notFound' }
  | { kind: 'server' };

/** The view the resolver loaded, handed to the page; one per route (route-level provider). */
@Injectable()
export class ExperienceReportLoad {
  view: ExperienceReportView = { kind: 'notFound' };
}

/**
 * Reads the product's identity and the app types of the active release side by side (SPEC §8.30,
 * §8.1). The identity, not the header of S41: a product the administration took from a product
 * request has no entry and no page until its first report, and the e-mail to the requester links
 * here (R-CTR-04; S8-22a). A product that is not stored and an installation without an active
 * release are „not found“: the server refuses a report then (SPEC §8.23: 404), and S52 is reached
 * from S40 only (owner decision S8-16 7 (a)). Any other failure is the server's.
 */
export async function loadExperienceReport(
  directory: DirectoryApiService,
  catalog: CatalogApiService,
  productId: string,
): Promise<ExperienceReportView> {
  try {
    const [product, options] = await Promise.all([
      directory.productIdentity(productId),
      catalog.getFilterOptions({ appTypeIds: [], productPartIds: [] }),
    ]);
    return { kind: 'form', product, appTypes: options.layers.appTypes };
  } catch (error: unknown) {
    const status = error instanceof HttpErrorResponse ? error.status : 0;
    return status === 404 || status === 400 ? { kind: 'notFound' } : { kind: 'server' };
  }
}
