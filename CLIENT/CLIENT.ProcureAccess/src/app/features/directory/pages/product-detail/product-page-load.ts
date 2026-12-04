// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';

import { DirectoryProduct, ProductEntries } from '../../models/product-page';
import { DirectoryApiService } from '../../services/api/directory-api.service';

/** What S41 shows: the product with its public entries, or the S80 page in place. */
export type ProductPageView =
  | { kind: 'product'; product: DirectoryProduct; entries: ProductEntries }
  | { kind: 'notFound' }
  | { kind: 'server' };

/** The view the resolver loaded, handed to the page; one per route (route-level provider). */
@Injectable()
export class ProductPageLoad {
  view: ProductPageView = { kind: 'notFound' };
}

/**
 * Reads the header facts and the public entries side by side. A product without a page — unknown,
 * merged, without a visible entry (404, SPEC v2.77-4), or a malformed id (404 by the route
 * constraint) — is „not found“, any other failure the server's.
 */
export async function loadProductPage(api: DirectoryApiService, productId: string): Promise<ProductPageView> {
  try {
    const [product, entries] = await Promise.all([api.product(productId), firstValueFrom(api.entries(productId, null, true))]);
    return { kind: 'product', product, entries };
  } catch (error: unknown) {
    const status = error instanceof HttpErrorResponse ? error.status : 0;
    return status === 404 || status === 400 ? { kind: 'notFound' } : { kind: 'server' };
  }
}
