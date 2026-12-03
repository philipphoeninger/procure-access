// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

/**
 * The central list of suppressed axe violations (TESTING §9 step 0, §12.4).
 *
 * Rules for every entry:
 * - suppress one axe rule on the elements matched by one CSS selector, never a rule globally;
 * - link the GitHub issue that tracks the fix;
 * - say in one sentence why the violation cannot be fixed now.
 *
 * The list is reviewed at the end of every migration step and must be empty before the pilot.
 * `validateAxeSuppressions` enforces the format; the helper self-test runs it on this list.
 */
export interface AxeSuppression {
  /** axe rule id, e.g. "button-name" */
  readonly rule: string;
  /** CSS selector; an element is suppressed if it matches or lies inside a match */
  readonly selector: string;
  /** GitHub issue that tracks the fix */
  readonly issue: string;
  /** why the violation is suppressed instead of fixed */
  readonly reason: string;
}

export const ISSUE_URL_PATTERN = /^https:\/\/github\.com\/philipphoeninger\/procure-access\/issues\/\d+$/;

/**
 * Empty from S4-13 (the entry for #52, the stepper of the legacy `/filters`, went when J1 moved to
 * S10) until S7-19, which added axe to every reflow test and found #502 (owner decision O-S7-13 (2):
 * suppress centrally only what would otherwise block CI).
 */
export const axeSuppressions: readonly AxeSuppression[] = [
  {
    rule: 'scrollable-region-focusable',
    selector: 'pa-session-warning-dialog mat-dialog-content',
    issue: 'https://github.com/philipphoeninger/procure-access/issues/502',
    reason:
      'At 320 × 256 px the text of the session warning scrolls without a focusable element; the fix is a design choice for the dialog outside S7-19.',
  },
];

/** Throws if an entry is incomplete, has no issue link, or repeats another entry. */
export function validateAxeSuppressions(suppressions: readonly AxeSuppression[]): void {
  const problems: string[] = [];
  const seen = new Set<string>();

  suppressions.forEach((entry, index) => {
    const label = `axe suppression #${index + 1} (${entry.rule || '?'} on ${entry.selector || '?'})`;
    if (!entry.rule?.trim()) problems.push(`${label}: rule is missing`);
    if (!entry.selector?.trim()) problems.push(`${label}: selector is missing`);
    if (!entry.reason?.trim()) problems.push(`${label}: reason is missing`);
    if (!ISSUE_URL_PATTERN.test(entry.issue ?? '')) {
      problems.push(`${label}: issue must be a link like https://github.com/philipphoeninger/procure-access/issues/123`);
    }
    const key = `${entry.rule}\u0000${entry.selector}`;
    if (seen.has(key)) problems.push(`${label}: duplicate entry`);
    seen.add(key);
  });

  if (problems.length > 0) {
    throw new Error(`Invalid axe suppression list:\n- ${problems.join('\n- ')}`);
  }
}
