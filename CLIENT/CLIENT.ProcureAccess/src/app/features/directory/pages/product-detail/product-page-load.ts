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
 * Reads the header facts and the entries side by side — compared with the list S41 compared with
 * last (owner decision S7-29 D1 (a)), else public. When the comparison fails (the list was deleted,
 * the session ended) the public entries follow, and the list is forgotten if they arrive. A product
 * without a page — unknown or without a visible entry (404, SPEC v2.77-4), or a malformed id
 * (404 by the route constraint) — is „not found“, any other failure the server's. A product merged
 * into another is answered with that product, whose id the answer names: the resolver then replaces
 * the address (S8-22b). `fresh` reads
 * past the browser cache: a signed-in reader sees their own report or withdrawal at once (S8-16a).
 */
export async function loadProductPage(
  api: DirectoryApiService,
  productId: string,
  configurationId: string | null = null,
  forgetComparison: () => void = () => undefined,
  fresh = false,
): Promise<ProductPageView> {
  const entries = async () => {
    if (configurationId !== null) {
      try {
        return await firstValueFrom(api.entries(productId, configurationId, true));
      } catch {
        const publicEntries = await firstValueFrom(api.entries(productId, null, true, fresh));
        forgetComparison();
        return publicEntries;
      }
    }
    return firstValueFrom(api.entries(productId, null, true, fresh));
  };
  try {
    const [product, read] = await Promise.all([api.product(productId, fresh), entries()]);
    return { kind: 'product', product, entries: read };
  } catch (error: unknown) {
    const status = error instanceof HttpErrorResponse ? error.status : 0;
    return status === 404 || status === 400 ? { kind: 'notFound' } : { kind: 'server' };
  }
}
