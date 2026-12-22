// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';

import { FilterOptionsLayers } from '@app/features/configurator/models/filter-options';
import { CatalogApiService } from '@app/features/configurator/services/api/catalog-api.service';
import { VENDOR_PROFILE_KINDS } from '@app/features/identity/models/contributor-profile';
import { ContributorProfileApiService } from '@app/features/identity/services/api/contributor-profile-api.service';

import { DirectoryApiService } from '../../services/api/directory-api.service';
import { loadVendorUpdate, VendorUpdate } from './vendor-republish';

/**
 * What S55 shows: the form with the filter options of the active release and whether the user
 * already has a vendor or auditor profile — in the update mode with the entry to prefill (S8-20) —,
 * or the S80 page in place.
 */
export type VendorPublicationView =
  | { kind: 'form'; options: FilterOptionsLayers; hasVendorProfile: boolean; maxTestEvidences: number; update: VendorUpdate | null }
  | { kind: 'notFound' }
  | { kind: 'server' };

/** The view the resolver loaded, handed to the page; one per route (route-level provider). */
@Injectable()
export class VendorPublicationLoad {
  view: VendorPublicationView = { kind: 'notFound' };
}

/** The services the load reads. */
export interface VendorPublicationApis {
  profiles: ContributorProfileApiService;
  catalog: CatalogApiService;
  directory: DirectoryApiService;
}

/**
 * Reads the user's contributor profiles, the filter options of the active release and the limit on
 * the test evidences side by side (SPEC §8.18, §8.1, §8.26) and, for `entryId`, the entry to update (R-VEN-07). Without an active release
 * the publication is refused (SPEC §8.26: 404), so the page is „not found“, as for an entry that
 * is unknown, withdrawn, no test result of the vendor side or not the user's; any other failure is
 * the server's.
 */
export async function loadVendorPublication(apis: VendorPublicationApis, entryId: string | null = null): Promise<VendorPublicationView> {
  try {
    const [mine, options, settings] = await Promise.all([
      apis.profiles.mine(),
      apis.catalog.getFilterOptions({ appTypeIds: [], productPartIds: [] }),
      apis.directory.vendorPublicationSettings(),
    ]);
    let update: VendorUpdate | null = null;
    if (entryId !== null) {
      update = await loadVendorUpdate(apis.directory, apis.catalog, entryId, mine, options.layers);
      if (update === null) return { kind: 'notFound' };
    }
    return {
      kind: 'form',
      options: options.layers,
      hasVendorProfile: mine.some((profile) => VENDOR_PROFILE_KINDS.includes(profile.kind)),
      maxTestEvidences: settings.maxTestEvidences,
      update,
    };
  } catch (error: unknown) {
    // An entry id that is no GUID answers 400 (SPEC §8.16): an address that names no entry
    const notFound = error instanceof HttpErrorResponse && (error.status === 404 || (entryId !== null && error.status === 400));
    return notFound ? { kind: 'notFound' } : { kind: 'server' };
  }
}
