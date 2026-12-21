// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { serverFieldMessage } from './server-field-messages';

// The sentences are the server's, as the three write paths answer them (protocol S9-03 §2).
describe('serverFieldMessage (#587, UX copy U267)', () => {
  const required = { key: 'errors.field.required', params: { field: 'einen Namen' } };

  it('gives the form\'s own required text for every wording of the required rule', () => {
    for (const sentence of ['Required.', 'The report is required.', 'The test date is required.']) {
      expect(serverFieldMessage('x', [sentence], { required })).toEqual(required);
    }
  });

  it('gives the length text with the limit the server names and the length now', () => {
    expect(serverFieldMessage('narrative', ['At most 5000 characters.'], { length: 5012 })).toEqual({
      key: 'errors.field.maxLength',
      params: { max: 5000, current: 5012 },
    });
  });

  it('recognises the address, the date and the exclusion rules wherever they arrive', () => {
    expect(serverFieldMessage('productIdentity.website', ['An address that starts with https:// is required.'], { required })).toEqual({ key: 'errors.field.url' });
    expect(serverFieldMessage('consent.consentedAt', ['The date of the consent lies in the future.'])).toEqual({ key: 'errors.field.dateFuture' });
    expect(serverFieldMessage('consent.consentedAt', ['The date of the consent cannot be stored.'], {})).toEqual({ key: 'errors.field.date' });
    expect(serverFieldMessage('context.appTypeIds[0]', ["'document' is excluded by use case 'hr', app type 'web'."])).toEqual({
      key: 'criteria.select.error.excluded',
    });
  });

  it('says it is our error for the request id and the body as a whole', () => {
    expect(serverFieldMessage('clientRequestId', ['The id of the form instance is required.'], { required })).toEqual({ key: 'errors.server.body' });
    expect(serverFieldMessage('$', ['The JSON value could not be converted.'])).toEqual({ key: 'errors.server.body' });
  });

  it('gives the field\'s own text, else the generic one, for a rule it does not recognise or cannot word', () => {
    const choice = { key: 'errors.field.requiredChoice' };
    expect(serverFieldMessage('contributorProfileId', ['One of your contributor profiles is required.'], { other: choice })).toEqual(choice);
    expect(serverFieldMessage('consent.givenBy', ['No control characters.'], {})).toEqual({ key: 'errors.field.rejected' });
    // A length without the value's length, a required rule without the form's text
    expect(serverFieldMessage('x', ['At most 200 characters.'], {})).toEqual({ key: 'errors.field.rejected' });
    expect(serverFieldMessage('assessments[0].criterionRevisionId', ['The criterion is required.'])).toEqual({ key: 'errors.field.rejected.other' });
    expect(serverFieldMessage('scope', ['Product parts are stated only together with assessments.'])).toEqual({ key: 'errors.field.rejected.other' });
  });
});
