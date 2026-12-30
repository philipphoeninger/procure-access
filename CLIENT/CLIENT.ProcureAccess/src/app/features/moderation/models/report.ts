// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

// The report of an item of the directory (SPEC R-MOD-01, R-MOD-02, §8.33).

/** The reasons of a report in the order S90 shows them (SPEC §8.33; ⚖️ whether the list is complete). */
export const REPORT_REASONS = ['falseClaim', 'rightsViolation', 'missingConsent', 'wrongProductOrSpam', 'other'] as const;
export type ReportReason = (typeof REPORT_REASONS)[number];

/** Longest description after trimming, the server's limit (SPEC §7.2). */
export const REPORT_DESCRIPTION_MAX_LENGTH = 2000;

/** From this many characters the field shows its counter (SPEC §7.2, R-MOD-02). */
export const REPORT_DESCRIPTION_COUNTER_FROM = 1800;

/**
 * An entry of the directory as the page shows it: a test result (S42) or an experience report (a
 * card of S41), with the version shown — also an earlier one —, its publisher and its day.
 */
export interface ReportedEntry {
  kind: 'entry';
  id: string;
  version: number;
  displayName: string;
  product: string;
  /** Publication of the version shown (ISO 8601). */
  publishedAt: string;
}

/**
 * What S90 reports. S9-17 adds the counter-statement as a second kind: a member here, a row in
 * {@link REPORT_TEXTS} and its address in `ModerationApiService.report`.
 */
export type ReportedItem = ReportedEntry;

/** The UX copy keys that differ per kind: the button on the page, the dialog's title and its first sentence. */
export const REPORT_TEXTS: Readonly<Record<ReportedItem['kind'], { action: string; title: string; subject: string }>> = {
  entry: { action: 'directory.entry.report', title: 'moderation.report.title', subject: 'moderation.report.subject' },
};

/** What the user states in S90. */
export interface ReportStatement {
  reason: ReportReason;
  /** Trimmed, 1 – 2 000 characters. */
  description: string;
}
