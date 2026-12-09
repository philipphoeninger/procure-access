// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

// Import-free on purpose: `app.routes.ts` and S40 read the path from here (CLAUDE §3, client routing).

/** S52 „Produkt zur Aufnahme vorschlagen“ (UX copy §3: `/beitragen/produkt-vorschlagen`), signed in only. */
export const PRODUCT_REQUEST_PATH = 'beitragen/produkt-vorschlagen';

/** Field limits of a product request (SPEC §7.2, §8.24); the server checks the same, after trimming. */
export const PRODUCT_REQUEST_LIMITS = { name: 200, vendor: 200, website: 2048 } as const;

/** The body of `POST /api/v1/directory/product-identity-requests` (SPEC §8.24). */
export interface ProductRequest {
  name: string;
  vendor: string;
  website?: string;
}

/** Its answer: the 🔧 working days of `contribute.productRequest.sent`, so the client keeps no copy. */
export interface ProductRequestResult {
  id: string;
  reviewWorkingDays: number;
}
