// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';

import { CriteriaResponse, Criterion } from '@app/features/configurator/models/criteria';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';
import { criterion as catalogCriterion } from '@app/features/configurator/testing/criteria-fixture';
import { filterOptions } from '@app/features/configurator/testing/filter-options-fixture';
import { ContributorProfile } from '@app/features/identity/models/contributor-profile';
import { ContributorProfileApiService } from '@app/features/identity/services/api/contributor-profile-api.service';
import { EvidenceCard } from '@app/features/workspace/pages/candidate-detail/evidence/evidence-card';

import { EntryAssessment } from '../../models/product-page';
import { DirectoryApiService } from '../../services/api/directory-api.service';
import { entryDetail, vendorEntry } from '../../testing/product-page-fixtures';
import { VendorDraft } from './vendor-draft';
import { loadVendorPublication } from './vendor-publication-load';
import { cardOf, prefillDraft, profileOfEntry, storedScope, VendorUpdate } from './vendor-republish';

const AUDITOR: ContributorProfile = { id: 'cp-1', displayName: 'Prüfhaus Nord', kind: 'auditor', createdAt: '2026-12-01T09:00:00Z' };

function criterion(revisionId: number, productPart: string | null): Criterion {
  return catalogCriterion(`K${revisionId}`, 'A', null, { revisionId, number: `9.${revisionId}`, title: `K ${revisionId}`, plainLanguage: null, productPart, allowedRatings: ['fulfilled', 'barrier'] });
}

function row(criterionRevisionId: number, value: EntryAssessment['value'], note: string | null = null): EntryAssessment {
  return { criterionRevisionId, number: null, title: `K ${criterionRevisionId}`, plainLanguageTitle: null, value, note };
}

const SCOPE: CriteriaResponse = { release: 'T.1', criteria: [criterion(1, null), criterion(2, 'video'), criterion(3, 'audio')], appTypesWithoutCriteria: [] };

/** Today as the server counts it, after every date of these tests. */
const TODAY = () => '2026-12-22';

describe('vendor-republish (S55 update mode, R-VEN-07)', () => {
  it('INV:PRV-04 finds the entry\'s profile among the user\'s own by display name and kind, never another kind or account', () => {
    const entry = vendorEntry();

    expect(profileOfEntry(entry, [AUDITOR])).toEqual({ id: 'cp-1', displayName: 'Prüfhaus Nord' });
    expect(profileOfEntry(entry, [{ ...AUDITOR, kind: 'vendor' }])).toBeNull();
    expect(profileOfEntry(entry, [{ ...AUDITOR, displayName: 'Prüfhaus Süd' }])).toBeNull();
  });

  it('INV:CAT-15 finds the product parts again from the stored criteria; keeps the levels the scope still allows; drops „Nicht eingeschätzt“', () => {
    const parts = filterOptions().productParts;
    const stored = [row(1, 'fulfilled', 'Gut'), row(2, 'barrier'), row(3, 'unknown'), row(99, 'fulfilled')];

    const scope = storedScope(SCOPE, parts, stored);

    // Criterion 3 (audio) is stored as „Nicht eingeschätzt“: its part counts, as the version's scope held it
    expect(scope.productPartIds).toEqual(['base', 'audio', 'video']);
    expect(scope.criteria?.map((criterion) => criterion.criterionRevisionId)).toEqual([1, 2, 3]);
    expect([...scope.assessments.entries()]).toEqual([
      [1, { value: 'fulfilled', note: 'Gut' }],
      [2, { value: 'barrier', note: '' }],
    ]);
  });

  it('drops a stored level the criterion no longer allows', () => {
    const scope = storedScope(SCOPE, filterOptions().productParts, [row(1, 'blockade')]);

    expect(scope.assessments.size).toBe(0);
    expect(scope.productPartIds).toEqual(['base']);
  });

  it('fills a card of step 2 from a published evidence: a procedure by its catalog name, „Andere Prüfung“ with its name, „Eigene Prüfung“', () => {
    const testTypes = filterOptions().testTypes;
    const procedure = cardOf(new EvidenceCard('a', TODAY), { kind: 'procedure', testType: 'Software', testedBy: 'Prüfhaus', testDate: '2026-03-14', testedVersion: '4.2', evidenceUrl: 'https://x.example' }, testTypes);
    const other = cardOf(new EvidenceCard('b', TODAY), { kind: 'other', testType: 'Eigenes Verfahren', testedBy: 'Prüfhaus', testDate: '2026-03-14', testedVersion: null, evidenceUrl: null }, testTypes);
    const unknown = cardOf(new EvidenceCard('c', TODAY), { kind: 'procedure', testType: 'Nicht mehr im Katalog', testedBy: 'Prüfhaus', testDate: '2026-03-14', testedVersion: null, evidenceUrl: null }, testTypes);

    expect([procedure.kind.value, procedure.testDate.value, procedure.testedVersion.value, procedure.evidenceUrl.value]).toEqual(['softwareTest', '14.03.2026', '4.2', 'https://x.example']);
    expect([other.kind.value, other.otherName.value]).toEqual(['other', 'Eigenes Verfahren']);
    // A procedure the release no longer names: „Art der Prüfung“ is chosen again on step 2
    expect(unknown.kind.value).toBe('');
  });

  it('INV:PUB-05 prefills steps 1 – 3, fixes the product and the profile and leaves the consent empty', () => {
    const draft = new VendorDraft(TODAY);
    const update: VendorUpdate = {
      entryId: 'e-1',
      product: { id: 'p-1', name: 'BewerberPro', vendor: 'Beispiel GmbH', websiteUrl: null },
      profile: { id: 'cp-1', displayName: 'Prüfhaus Nord' },
      options: filterOptions(),
      useCaseIds: ['hr'],
      appTypeIds: ['web'],
      wasTested: true,
      evidences: vendorEntry().documentation.testEvidences,
      productPartIds: ['base'],
      criteria: null,
      assessments: new Map(),
    };

    prefillDraft(draft, update);

    expect(draft.entryId()).toBe('e-1');
    expect(draft.identity()).toEqual({ softwareProductId: 'p-1' });
    expect(draft.profileId()).toBe('cp-1');
    expect([draft.useCases(), draft.appTypes(), draft.tested.value, draft.cards().length]).toEqual([['hr'], ['web'], 'yes', 1]);
    expect([draft.givenBy.value, draft.onBehalfOf.value, draft.consentedAt.value, draft.evidenceNote.value, draft.confirmed.value]).toEqual(['', '', '', '', false]);
  });

  describe('loadVendorPublication with an entry', () => {
    function apis(entry: ReturnType<typeof vi.fn>, mine: ContributorProfile[] = [AUDITOR]) {
      return {
        profiles: { mine: vi.fn().mockResolvedValue(mine) } as unknown as ContributorProfileApiService,
        catalog: {
          getFilterOptions: vi.fn().mockResolvedValue({ release: 'T.1', layers: filterOptions() }),
          getCriteria: vi.fn().mockResolvedValue(SCOPE),
        } as unknown as CatalogApiService,
        directory: {
          vendorPublicationSettings: vi.fn().mockResolvedValue({ maxTestEvidences: 20 }),
          entry,
          product: vi.fn().mockResolvedValue({ id: 'p-1', name: 'BewerberPro', vendor: 'Beispiel Software GmbH', websiteUrl: 'https://bewerberpro.example' }),
        } as unknown as DirectoryApiService,
      };
    }

    it('reads the entry, its product\'s website and the scope of its parts', async () => {
      const detail = entryDetail({ assessments: [row(2, 'barrier')] });
      const view = await loadVendorPublication(apis(vi.fn().mockResolvedValue(detail)), 'e-1');

      expect(view.kind).toBe('form');
      const update = view.kind === 'form' ? view.update : null;
      expect(update?.product).toEqual({ id: 'p-1', name: 'BewerberPro', vendor: 'Beispiel Software GmbH', websiteUrl: 'https://bewerberpro.example' });
      expect(update?.productPartIds).toEqual(['base', 'video']);
      expect(update?.profile.id).toBe('cp-1');
    });

    it('INV:PUB-15 is „not found“ for an entry of another account, an entry from a project and a withdrawn entry (404)', async () => {
      expect(await loadVendorPublication(apis(vi.fn().mockResolvedValue(entryDetail()), []), 'e-1')).toEqual({ kind: 'notFound' });
      const project = entryDetail({ entry: vendorEntry({ originKind: 'workspacePublication' }) });
      expect(await loadVendorPublication(apis(vi.fn().mockResolvedValue(project)), 'e-1')).toEqual({ kind: 'notFound' });
      const withdrawn = vi.fn().mockRejectedValue(new HttpErrorResponse({ status: 404 }));
      expect(await loadVendorPublication(apis(withdrawn), 'e-1')).toEqual({ kind: 'notFound' });
      // An address whose id is no GUID (400, SPEC §8.16) names no entry either
      expect(await loadVendorPublication(apis(vi.fn().mockRejectedValue(new HttpErrorResponse({ status: 400 }))), 'kein-guid')).toEqual({ kind: 'notFound' });
    });
  });
});
