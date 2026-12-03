// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { DirectoryComparison, DirectoryEntry, ExperienceReport } from '../models/product-page';

// Test data of the product page in the shape of SPEC §8.15, after the S41 frame (`2025:676`).

/** A Kanal-1 entry of an auditor, tested, with assessments, as the first entry of the frame. */
export function vendorEntry(overrides: Partial<DirectoryEntry> = {}): DirectoryEntry {
  return {
    id: 'e-1',
    channel: 'vendorOrAuditor',
    originKind: 'vendorPublication',
    contributor: { displayName: 'Prüfhaus Nord', kind: 'auditor' },
    version: 2,
    publishedAt: '2026-05-14T09:00:00+00:00',
    catalogRelease: '2026.1',
    wasTested: true,
    ageInMonths: 6,
    isStale: false,
    documentation: {
      testEvidences: [
        {
          kind: 'procedure',
          testType: 'BIT inklusiv Software-Test',
          testedBy: 'Prüfstelle Beispiel',
          testDate: '2026-03-14',
          testedVersion: '4.2',
          evidenceUrl: null,
        },
      ],
    },
    fulfillment: {
      fulfilled: 51,
      slightRestriction: 3,
      restriction: 12,
      barrier: 5,
      blockade: 9,
      notApplicable: 4,
      unknown: 6,
      notCovered: 0,
    },
    context: { source: 'vendorDeclared', appTypes: [{ id: 'web', name: 'Website oder Webanwendung' }], useCases: [] },
    procedureAnswers: null,
    ...overrides,
  };
}

/** A Kanal-2 entry of an organisation (Flow B), not tested, with assessments. */
export function independentEntry(overrides: Partial<DirectoryEntry> = {}): DirectoryEntry {
  return vendorEntry({
    id: 'e-2',
    channel: 'independent',
    originKind: 'workspacePublication',
    contributor: { displayName: 'Team Vergabe Nord', kind: 'institution' },
    publishedAt: '2026-09-02T09:00:00+00:00',
    catalogRelease: '2026.2',
    wasTested: false,
    documentation: { testEvidences: [] },
    context: {
      source: 'projectSelection',
      appTypes: [{ id: 'web', name: 'Website oder Webanwendung' }],
      useCases: [{ id: 'hr', name: 'Personalverwaltung' }],
    },
    ...overrides,
  });
}

/** A list of the user's organisation the entries are compared with. */
export const COMPARISON: DirectoryComparison = { configurationId: 'c-1', name: 'HR-Software 2027', release: '2026.2' };

/** An experience report with assessed criteria, as the report card of the frame. */
export function experienceReport(overrides: Partial<ExperienceReport> = {}): ExperienceReport {
  return {
    id: 'r-1',
    contributor: { displayName: 'Lesewelt', kind: 'individual' },
    version: 1,
    publishedAt: '2026-08-21T10:00:00+00:00',
    ageInMonths: 3,
    isStale: false,
    assistiveTechnologyContext: 'Screenreader (NVDA), nur Tastatur',
    productVersionUsed: '4.2',
    narrative: 'Die Stellenausschreibung kann ich gut anlegen.',
    context: { source: 'contributorDeclared', appTypes: [{ id: 'web', name: 'Website oder Webanwendung' }], useCases: [] },
    assessments: [
      {
        criterionRevisionId: 17,
        number: '9.2.1.1',
        title: 'Tastaturbedienung',
        plainLanguageTitle: 'Alles mit der Tastatur bedienbar',
        value: 'barrier',
        note: 'Der Terminplaner geht nur mit der Maus.',
      },
    ],
    ...overrides,
  };
}
