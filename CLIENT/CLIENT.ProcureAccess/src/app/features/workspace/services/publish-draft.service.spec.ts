// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { TestBed } from '@angular/core/testing';

import { PublishDraftService } from './publish-draft.service';

describe('PublishDraftService (the S35 form while S34b is open, R-PUB-04)', () => {
  let drafts: PublishDraftService;

  beforeEach(() => {
    drafts = TestBed.inject(PublishDraftService);
  });

  it('INV:PUB-06 starts each form with its own request id, no step and no choice', () => {
    const first = drafts.start('c-1');
    const second = drafts.start('c-1');

    expect(first).toEqual({ candidateId: 'c-1', clientRequestId: first.clientRequestId, step: 0, product: null, profileId: null, confirmed: false });
    expect(second.clientRequestId).not.toBe(first.clientRequestId);
  });

  it('gives the kept form back for its candidate only', () => {
    const draft = drafts.start('c-1');
    drafts.save({ ...draft, step: 1, product: 'new' });

    expect(drafts.resume('c-2')).toBeNull();
    expect(drafts.resume('c-1')).toEqual({ ...draft, step: 1, product: 'new' });
  });

  it('offers the way back while S34b of the candidate is open, until it is left or the form is published', () => {
    drafts.start('c-1');
    drafts.leaveForAssessments('c-2');
    expect(drafts.returning('c-2')).toBe(false);

    drafts.leaveForAssessments('c-1');
    expect(drafts.returning('c-1')).toBe(true);
    drafts.stopReturning('c-1');
    expect(drafts.returning('c-1')).toBe(false);

    drafts.leaveForAssessments('c-1');
    drafts.clear();
    expect(drafts.returning('c-1')).toBe(false);
    expect(drafts.resume('c-1')).toBeNull();
  });
});
