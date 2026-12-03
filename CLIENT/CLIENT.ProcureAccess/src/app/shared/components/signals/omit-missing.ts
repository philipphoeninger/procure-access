// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

/**
 * Leaves out the parts of a translated text whose value was missing, together with their
 * separator, as the UX copy asks for `signals.tested.evidence.item` („fehlende Teile samt
 * Trennzeichen weglassen“) and `directory.entry.context` („fehlende Teile weglassen“).
 *
 * ngx-translate keeps a placeholder whose parameter is `undefined` (`{{testedBy}}`). A part is the
 * text from the separator before such a placeholder (` · `, ` – `, `, `) or from the start up to
 * the placeholder, so a label in front of it goes too („Verwendungszweck: {{useCases}}“). A
 * separator left at the start is removed.
 *
 * `omitMissing('BIT inklusiv Software-Test – {{testedBy}}, 14.03.2026')` → `'BIT inklusiv Software-Test, 14.03.2026'`
 */
export function omitMissing(text: string): string {
  return text
    .replace(/(?:^|\s·\s|\s–\s|,\s)[^·–,{]*\{\{\s*\w+\s*\}\}/g, '')
    .replace(/^(?:\s*[·–,]\s*)+/, '')
    .trim();
}

/** The parameters with every empty value as `undefined`, so `omitMissing` finds its placeholder. */
export function filledOnly(params: Record<string, string | null | undefined>): Record<string, string> {
  return Object.fromEntries(
    Object.entries(params).filter((entry): entry is [string, string] => entry[1] !== null && entry[1] !== undefined && entry[1] !== ''),
  );
}
