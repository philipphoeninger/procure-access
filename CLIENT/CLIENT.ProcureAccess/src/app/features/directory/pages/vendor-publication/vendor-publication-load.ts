// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';

import { FilterOptionsLayers } from '@app/features/configurator/models/filter-options';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';
import { VENDOR_PROFILE_KINDS } from '@app/features/identity/models/contributor-profile';
import { ContributorProfileApiService } from '@app/features/identity/services/api/contributor-profile-api.service';

/**
 * What S55 shows: the form with the filter options of the active release and whether the user
 * already has a vendor or auditor profile, or the S80 page in place.
 */
export type VendorPublicationView =
  | { kind: 'form'; options: FilterOptionsLayers; hasVendorProfile: boolean }
  | { kind: 'notFound' }
  | { kind: 'server' };

/** The view the resolver loaded, handed to the page; one per route (route-level provider). */
@Injectable()
export class VendorPublicationLoad {
  view: VendorPublicationView = { kind: 'notFound' };
}

/**
 * Reads the user's contributor profiles and the filter options of the active release side by side
 * (SPEC §8.18, §8.1). Without an active release the publication is refused (SPEC §8.26: 404), so
 * the page is „not found“; any other failure is the server's.
 */
export async function loadVendorPublication(
  profiles: ContributorProfileApiService,
  catalog: CatalogApiService,
): Promise<VendorPublicationView> {
  try {
    const [mine, options] = await Promise.all([profiles.mine(), catalog.getFilterOptions({ appTypeIds: [], productPartIds: [] })]);
    return {
      kind: 'form',
      options: options.layers,
      hasVendorProfile: mine.some((profile) => VENDOR_PROFILE_KINDS.includes(profile.kind)),
    };
  } catch (error: unknown) {
    return error instanceof HttpErrorResponse && error.status === 404 ? { kind: 'notFound' } : { kind: 'server' };
  }
}
