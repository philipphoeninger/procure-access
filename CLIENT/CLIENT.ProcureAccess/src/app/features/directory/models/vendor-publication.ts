// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

// Import-free on purpose: `app.routes.ts` reads the path from here (CLAUDE §3, client routing).

/** S55 „Prüfergebnis veröffentlichen“ (UX copy §3: `/beitragen/pruefergebnis`), signed in only. */
export const VENDOR_PUBLICATION_PATH = 'beitragen/pruefergebnis';

/** Field limits of step 1 (SPEC §7.2, §8.26); the server checks the same, after trimming. */
export const VENDOR_PRODUCT_LIMITS = { name: 200, vendor: 200, website: 2048 } as const;

/** What `productIdentity` names (SPEC §8.26): a product of the directory, or a new one. */
export type VendorProductIdentity = { softwareProductId: string } | { name: string; vendor: string; website?: string };

/** One evidence as the publication sends it (SPEC §8.26): the members of the Workspace's evidence without its private note. */
export interface VendorTestEvidence {
  testKind: 'procedure' | 'other' | 'own';
  testTypeId: string | null;
  otherTestTypeName: string | null;
  testedBy: string;
  /** `yyyy-MM-dd`. */
  testDate: string;
  testedVersion?: string;
  evidenceUrl?: string;
}

/** One assessment of step 3; a criterion that is not assessed is left out (never `unknown`). */
export interface VendorAssessment {
  criterionRevisionId: number;
  value: 'fulfilled' | 'slightRestriction' | 'restriction' | 'barrier' | 'blockade' | 'notApplicable';
  note?: string;
}

/**
 * What steps 1 – 3 state: the body of `POST /api/v1/directory/vendor-publications/preview` (SPEC
 * §8.27), to which the publication adds `contributorProfileId`, `clientRequestId` and `consent`
 * (§8.26, S8-20). `scope` and `assessments` only together: a skipped step 3 sends neither (R-VEN-04).
 */
export interface VendorStatement {
  productIdentity: VendorProductIdentity;
  context: { appTypeIds: string[]; useCaseTemplateIds: string[] };
  wasTested: boolean;
  testEvidences: VendorTestEvidence[];
  scope?: { productPartIds: string[] };
  assessments?: VendorAssessment[];
}
