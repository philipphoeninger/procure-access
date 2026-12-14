// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { problemTypeName } from '@app/core/errors/problem-details';

/**
 * How a refused „Merken“ (`POST /api/v1/projects/{id}/candidates { softwareProductId }`, SPEC §8.32)
 * is shown by the dialogs of S32 and S41 (S8-21b; owner decision S8-21 4 (a)):
 *
 * - `duplicate`: 409 `candidate-duplicate` — `candidate.duplicate` in the dialog's error notice;
 * - `archived`: 409 `project-archived` — the project was archived meanwhile;
 * - `unconfirmed`: 403 `email-unconfirmed` — `pa-confirm-required-notice`, focused (SEC-10);
 * - `antiforgery`: `errors.antiforgery` in the error notice;
 * - `failed`: anything else — `common.error.retry` in the error notice.
 */
export type AddFromDirectoryError = 'duplicate' | 'archived' | 'unconfirmed' | 'antiforgery' | 'failed';

/** The kind of a refused „Merken“. */
export function addFromDirectoryError(error: unknown): AddFromDirectoryError {
  switch (problemTypeName(error)) {
    case 'candidate-duplicate':
      return 'duplicate';
    case 'project-archived':
      return 'archived';
    case 'email-unconfirmed':
      return 'unconfirmed';
    case 'antiforgery':
      return 'antiforgery';
    default:
      return 'failed';
  }
}

/** The text of the error notice for a refusal that shows there. */
export function addFromDirectoryErrorKey(error: Exclude<AddFromDirectoryError, 'unconfirmed'>): string {
  switch (error) {
    case 'duplicate':
      return 'candidate.duplicate';
    case 'archived':
      return 'projects.archived.note';
    case 'antiforgery':
      return 'errors.antiforgery';
    default:
      return 'common.error.retry';
  }
}
