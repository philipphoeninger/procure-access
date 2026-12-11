// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { RedirectCommand, Router } from '@angular/router';

/**
 * The address of a product that was merged into another leads to that product (SPEC §8.31, R-ADM-02;
 * owner decision S8-22 4 (a); S8-22b): the API answers the id of a merged duplicate with its target,
 * naming the target's id. When the answer's id is not the one of the address, the resolver returns
 * this redirect — the same address with the target's id, query and fragment kept, replacing the
 * history entry, so „back“ does not return to the duplicate. `null` when the ids are the same
 * (GUIDs compare without case).
 */
export function mergedProductRedirect(router: Router, url: string, requestedId: string, answeredId: string): RedirectCommand | null {
  if (requestedId.toLowerCase() === answeredId.toLowerCase() || !url.includes(requestedId)) {
    return null;
  }
  return new RedirectCommand(router.parseUrl(url.replace(requestedId, answeredId)), { replaceUrl: true });
}
