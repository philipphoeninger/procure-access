// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

// The models of the platform administration S81 (R-ADM-02, S8-23). Import-free: `app.routes.ts` and
// the menu read the path from here (CLAUDE §3, client routing).

/** S81 „Produktvorschläge“ (UX copy §3, S81). */
export const ADMIN_REQUESTS_PATH = 'verwaltung/produktvorschlaege';

/** The longest reason of a rejection the server takes (SPEC §8.29). */
export const REJECTION_REASON_MAX_LENGTH = 1000;

/** A stored product the identity resolver offers (SPEC §8.29 `matches`, §8.22). */
export interface AdminProductMatch {
  id: string;
  name: string;
  vendor: string | null;
  websiteUrl: string | null;
}

/** An open product request as the administration lists it — nothing of the requester (SPEC §8.29). */
export interface ProductIdentityRequestItem {
  id: string;
  name: string;
  vendor: string;
  websiteUrl: string | null;
  /** ISO 8601 date-time of the request. */
  createdAt: string;
  matches: AdminProductMatch[];
}

/** `GET /api/v1/admin/product-identity-requests`: all open requests counted, at most 50 listed, the oldest first. */
export interface ProductIdentityRequestList {
  total: number;
  requests: ProductIdentityRequestItem[];
}

/** The answer of accept and reject: whether the requester's e-mail was sent (owner decision S8-22 6 (a)). */
export interface RequestDecision {
  requesterNotified: boolean;
}

/** The answer of a merge: the duplicate, and the product the merge ended at (SPEC §8.31). */
export interface MergeResult {
  softwareProductId: string;
  targetProductId: string;
}
