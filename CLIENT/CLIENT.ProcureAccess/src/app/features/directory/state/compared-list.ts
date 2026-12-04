// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

/** What the root store offers to find the list S41 compares with (`withIdentity`, `withDirectory`). */
export interface ComparisonMemory {
  signedIn(): boolean;
  activeOrganization(): { id: string } | null;
  comparedListIn(organizationId: string | null): string | null;
}

/**
 * The list a directory page compares with: the one chosen in S41's compare select, while the user
 * is signed in with the organisation it belongs to; else null, the public view (owner decision
 * S7-29 D1 (a)).
 */
export function comparedList(store: ComparisonMemory): string | null {
  return store.signedIn() ? store.comparedListIn(store.activeOrganization()?.id ?? null) : null;
}
