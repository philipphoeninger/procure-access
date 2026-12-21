// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { TextKey } from './error-summary-item';

/**
 * What a form knows about one of its fields when the server refuses it: its own texts, so a
 * refusal reads as the form's own check would (E12). Without it the refusal is a summary line
 * without a field.
 */
export interface ServerFieldTexts {
  /** The form's text for a missing value, e.g. `errors.field.required` with the field's name. */
  required?: TextKey;
  /** The length of the value now, as the server counts it (trimmed), for `errors.field.maxLength`. */
  length?: number;
  /** The field's text for any refusal whose rule the client does not recognise, e.g. the choice of a profile. */
  other?: TextKey;
}

/**
 * Paths the user cannot correct: the form's request id or the body as a whole (only a defect of
 * the client sends them wrong), so the text says it is our error.
 */
const CLIENT_DEFECT_PATHS: readonly string[] = ['clientRequestId', '$'];

type Rule = { pattern: RegExp; text: (match: RegExpExecArray, texts: ServerFieldTexts) => TextKey | undefined };

/**
 * The rules of the server's field messages (SPEC §7.2, §8.6) that the client recognises. The
 * server sends no codes, only one English sentence per field path (protocol S9-03 §2 lists them);
 * its shared helpers word each rule the same way on every field, so the sentence names the rule.
 * The first rule that matches wins.
 */
const RULES: readonly Rule[] = [
  // `An address that starts with https:// is required.` — before the required rule, which it also matches
  { pattern: /starts with https:\/\//, text: () => ({ key: 'errors.field.url' }) },
  // `Required.`, `The report is required.`, `The test date is required.`
  { pattern: /^(?:Required|.* is required)\.$/, text: (_, texts) => texts.required },
  // `At most 200 characters.`
  {
    pattern: /^At most (\d+) characters\.$/,
    text: (match, texts) => (texts.length === undefined ? undefined : { key: 'errors.field.maxLength', params: { max: Number(match[1]), current: texts.length } }),
  },
  // `The test date lies in the future.`, `The date of the consent lies in the future.`
  { pattern: /lies in the future\.$/, text: () => ({ key: 'errors.field.dateFuture' }) },
  // `The date of the consent cannot be stored.` (a date before the year 2)
  { pattern: /cannot be stored\.$/, text: () => ({ key: 'errors.field.date' }) },
  // `'document' is excluded by use case 'hr'.` (an exclusion rule of the active release)
  { pattern: /^'[^']*' is excluded by /, text: () => ({ key: 'criteria.select.error.excluded' }) },
];

/**
 * The German text of a field error the server answered at `path` (#587; UX copy §6.1, U267), never
 * the server's sentence (owner decision O-S9-2 (a)): the request id → `errors.server.body`; a
 * recognised rule → its text; anything else → the field's own text, else `errors.field.rejected`
 * at a field and `errors.field.rejected.other` on a line without one (`texts` undefined).
 */
export function serverFieldMessage(path: string, messages: readonly string[], texts?: ServerFieldTexts): TextKey {
  if (CLIENT_DEFECT_PATHS.includes(path)) return { key: 'errors.server.body' };
  const own = texts ?? {};
  // The server answers one sentence per path (a later check replaces an earlier one)
  const message = messages[0] ?? '';
  for (const rule of RULES) {
    const match = rule.pattern.exec(message);
    if (match !== null) {
      const text = rule.text(match, own);
      if (text !== undefined) return text;
      break;
    }
  }
  return own.other ?? { key: texts === undefined ? 'errors.field.rejected.other' : 'errors.field.rejected' };
}
