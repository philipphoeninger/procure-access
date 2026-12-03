// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

// The values the domain components K1–K4 show, as the directory API sends them (SPEC §8.15).
// Shared, because K1–K4 serve the directory (S41, S42), the contribution previews (S55) and
// „Meine Beiträge“ (S53) (Figma mapping §2).

/** Kanal 1 (Anbieterseite, Flow E) or Kanal 2 (unabhängig, Flows B and D); never merged (PRD §7). */
export type SourceChannel = 'vendorOrAuditor' | 'independent';

/** The self-declared kind of the publishing profile (`signals.source.kind.*`). */
export type ContributorKind = 'vendor' | 'auditor' | 'institution' | 'individual';

/** A procedure of the catalog, „Andere Prüfung“ or „Eigene Prüfung ohne festes Verfahren“. */
export type EvidenceKind = 'procedure' | 'other' | 'own';

/**
 * One published test evidence (SPEC §8.15 `documentation.testEvidences[]`). `testType` is the
 * catalog name of the procedure or the stated name of another test, `null` for an own test;
 * `testDate` is a calendar day `yyyy-MM-dd`.
 */
export interface TestEvidenceSummary {
  kind: EvidenceKind;
  testType: string | null;
  testedBy: string | null;
  testDate: string | null;
  testedVersion: string | null;
  evidenceUrl: string | null;
}

/** The UX key of the channel label (K3, the source line of `pa-entry-row`). */
export function channelLabelKey(channel: SourceChannel): string {
  return channel === 'vendorOrAuditor' ? 'signals.source.vendor' : 'signals.source.independent';
}

/** The UX key that names a test evidence whose `testType` is null: an own test (`testType.own`). */
export const OWN_TEST_KEY = 'testType.own';
