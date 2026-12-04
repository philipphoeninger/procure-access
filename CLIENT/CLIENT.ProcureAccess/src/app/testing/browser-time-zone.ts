// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

/**
 * Puts the test's „browser“ into another time zone (S8-07): Node applies a changed `TZ` at once to
 * `Date` and to `Intl.DateTimeFormat` without a zone of its own. Call {@link restoreBrowserTimeZone}
 * in `afterEach`.
 */
export function useBrowserTimeZone(zone: string): void {
  vi.stubEnv('TZ', zone);
}

/** Undoes {@link useBrowserTimeZone}. */
export function restoreBrowserTimeZone(): void {
  vi.unstubAllEnvs();
}

/** The zone the browser formats in when a format names none. */
export function browserTimeZone(): string {
  return new Intl.DateTimeFormat().resolvedOptions().timeZone;
}
