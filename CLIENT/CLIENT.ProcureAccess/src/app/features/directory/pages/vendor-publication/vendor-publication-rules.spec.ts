// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { CriteriaResponse, Criterion } from '@app/features/configurator/models/criteria';
import { criterion as catalogCriterion } from '@app/features/configurator/testing/criteria-fixture';
import { excluded, filterOptions, filterOptionsAnswer } from '@app/features/configurator/testing/filter-options-fixture';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';

import { VendorDraft } from './vendor-draft';
import { availableIds, filterOptionsFor, mergeExclusions, NEW_PRODUCT, productPartSelection, scopeCriteria } from './vendor-publication-rules';

const HR = { layer: 'useCase' as const, id: 'hr', name: 'HR' };
const CITIZEN = { layer: 'useCase' as const, id: 'citizen', name: 'Citizen' };

function criterion(revisionId: number, extra: Partial<Criterion> = {}): Criterion {
  return catalogCriterion(`K${revisionId}`, 'A', null, {
    revisionId,
    number: `9.${revisionId}`,
    title: `Kriterium ${revisionId}`,
    plainLanguage: null,
    productPart: null,
    allowedRatings: ['fulfilled', 'barrier'],
    ...extra,
  });
}

/** Today as the server counts it, after every date of these tests. */
const TODAY = () => '2026-12-22';

describe('S55 rules (R-VEN-02 – R-VEN-04)', () => {
  it('merges the answers of several use cases: an option is excluded by every use case that excludes it, once each', () => {
    const byHr = excluded(filterOptions(), 'appTypes', 'document', HR);
    const byCitizen = excluded(excluded(filterOptions(), 'appTypes', 'document', CITIZEN, HR), 'appTypes', 'closed', CITIZEN);

    const merged = mergeExclusions([byHr, byCitizen]);

    expect(merged.appTypes.map((option) => option.id)).toEqual(['web', 'document', 'closed']);
    expect(merged.appTypes.find((option) => option.id === 'document')!.excludedBy).toEqual([HR, CITIZEN]);
    expect(merged.appTypes.find((option) => option.id === 'closed')!.excludedBy).toEqual([CITIZEN]);
    expect(merged.appTypes.find((option) => option.id === 'web')!.excludedBy).toEqual([]);
  });

  it('asks the filter options once per use case with the app types, and once without a use case when none is chosen', async () => {
    const getFilterOptions = vi.fn().mockResolvedValue(filterOptionsAnswer());
    const catalog = { getFilterOptions } as unknown as CatalogApiService;

    await filterOptionsFor(catalog, ['hr', 'citizen'], ['web']);
    expect(getFilterOptions.mock.calls.map((call) => call[0] as unknown)).toEqual([
      { useCase: 'hr', appTypeIds: ['web'], productPartIds: [] },
      { useCase: 'citizen', appTypeIds: ['web'], productPartIds: [] },
    ]);

    getFilterOptions.mockClear();
    await filterOptionsFor(catalog, [], []);
    expect(getFilterOptions.mock.calls.map((call) => call[0] as unknown)).toEqual([{ useCase: undefined, appTypeIds: [], productPartIds: [] }]);
  });

  it('INV:CFG-02 drops a chosen value that is excluded or no longer offered, never keeps it checked', () => {
    const options = excluded(filterOptions(), 'appTypes', 'document', HR).appTypes;

    expect(availableIds(['document', 'web', 'gone'], options)).toEqual(['web']);
  });

  it('keeps the always-selected product part and the available chosen ones, in catalog order', () => {
    const parts = excluded(filterOptions(), 'productParts', 'audio', { layer: 'appType', id: 'document', name: 'Document' }).productParts;

    expect(productPartSelection(['video', 'audio'], parts)).toEqual(['base', 'video']);
    expect(productPartSelection([], parts)).toEqual(['base']);
  });

  it('INV:CAT-17 offers only requirement criteria for K6, with their levels and the name of their product part', () => {
    const answer: CriteriaResponse = {
      release: 'T.1',
      criteria: [
        criterion(1, { productPart: 'video', plainLanguage: 'Untertitel' }),
        criterion(2),
        criterion(3, { kind: 'testProcedure', number: null, allowedRatings: [] }),
      ],
      appTypesWithoutCriteria: [],
    };

    expect(scopeCriteria(answer, filterOptions().productParts)).toEqual([
      {
        criterionRevisionId: 1,
        number: '9.1',
        title: 'Kriterium 1',
        plainLanguageTitle: 'Untertitel',
        productPart: { id: 'video', name: 'Video' },
        allowedValues: ['fulfilled', 'barrier'],
      },
      { criterionRevisionId: 2, number: '9.2', title: 'Kriterium 2', plainLanguageTitle: null, productPart: null, allowedValues: ['fulfilled', 'barrier'] },
    ]);
  });

  describe('the statement of steps 1 – 3 (SPEC §8.26)', () => {
    function filledDraft(): VendorDraft {
      const draft = new VendorDraft(TODAY);
      draft.name.setValue('  BewerberPro ');
      draft.vendor.setValue(' Beispiel GmbH ');
      draft.website.setValue('');
      draft.useCases.set(['hr']);
      draft.appTypes.set(['web']);
      draft.tested.setValue('yes');
      const card = draft.newCard();
      card.kind.setValue('bikWeb');
      card.testedBy.setValue(' Prüfstelle Nord ');
      card.testDate.setValue('14.03.2026');
      card.testedVersion.setValue('4.2');
      draft.cards.set([card]);
      draft.productParts.set(['base', 'video']);
      draft.criteria.set([
        { criterionRevisionId: 1, number: '9.1', title: 'K1', plainLanguageTitle: null, productPart: null, allowedValues: ['fulfilled'] },
        { criterionRevisionId: 2, number: '9.2', title: 'K2', plainLanguageTitle: null, productPart: null, allowedValues: ['fulfilled'] },
      ]);
      draft.assessments.set(new Map([
        [1, { value: 'fulfilled', note: ' gut ' }],
        [2, { value: 'unknown', note: 'nur eine Notiz' }],
      ]));
      return draft;
    }

    it('names a new product by name, vendor and its website only when given; evidences trimmed, optional texts only when given', () => {
      const statement = filledDraft().statement();

      expect(statement.productIdentity).toEqual({ name: 'BewerberPro', vendor: 'Beispiel GmbH' });
      expect(statement.context).toEqual({ appTypeIds: ['web'], useCaseTemplateIds: ['hr'] });
      expect(statement.wasTested).toBe(true);
      expect(statement.testEvidences).toEqual([
        { testKind: 'procedure', testTypeId: 'bikWeb', otherTestTypeName: null, testedBy: 'Prüfstelle Nord', testDate: '2026-03-14', testedVersion: '4.2' },
      ]);
    });

    it('INV:PUB-12 INV:PUB-14 sends the product parts with the assessed criteria only; a skipped step 3 sends neither', () => {
      const draft = filledDraft();
      expect(draft.statement().scope).toEqual({ productPartIds: ['base', 'video'] });
      expect(draft.statement().assessments).toEqual([{ criterionRevisionId: 1, value: 'fulfilled', note: 'gut' }]);

      draft.criteriaSkipped.set(true);
      expect('scope' in draft.statement()).toBe(false);
      expect('assessments' in draft.statement()).toBe(false);

      draft.criteriaSkipped.set(false);
      draft.assessments.set(new Map());
      expect('scope' in draft.statement()).toBe(false);
    });

    it('INV:SIG-03 sends no evidence with „Nein“', () => {
      const draft = filledDraft();
      draft.tested.setValue('no');

      expect(draft.statement().wasTested).toBe(false);
      expect(draft.statement().testEvidences).toEqual([]);
    });

    it('INV:PUB-07 names a chosen product of the directory by its id; its stored vendor and website are not sent', () => {
      const draft = filledDraft();
      draft.matches.set([{ id: 'p-1', name: 'BewerberPro', vendor: 'Beispiel Software GmbH', websiteUrl: null }]);
      draft.product.set('p-1');
      expect(draft.statement().productIdentity).toEqual({ softwareProductId: 'p-1' });
      expect(draft.isNew()).toBe(false);

      draft.product.set(NEW_PRODUCT);
      draft.website.setValue(' https://bewerberpro.example ');
      expect(draft.statement().productIdentity).toEqual({ name: 'BewerberPro', vendor: 'Beispiel GmbH', website: 'https://bewerberpro.example' });
    });

    it('requires the vendor of a new product only', () => {
      const draft = new VendorDraft(TODAY);
      draft.vendor.updateValueAndValidity();
      expect(draft.vendor.hasError('required')).toBe(true);

      draft.matches.set([{ id: 'p-1', name: 'BewerberPro', vendor: null, websiteUrl: null }]);
      draft.product.set('p-1');
      draft.vendor.updateValueAndValidity();
      expect(draft.vendor.valid).toBe(true);
    });
  });
});
