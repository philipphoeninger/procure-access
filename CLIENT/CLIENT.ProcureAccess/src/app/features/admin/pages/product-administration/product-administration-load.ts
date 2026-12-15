// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';

import { ProductIdentityRequestList } from '../../models/admin';
import { AdminApiService } from '../../services/api/admin-api.service';

/**
 * What S81 shows: the open requests (possibly none), „Kein Zugriff“ when the server refuses the
 * role (revoked since the session probe, TEN-06), or the S80 server text in place.
 */
export type ProductAdministrationView = { kind: 'list'; list: ProductIdentityRequestList } | { kind: 'forbidden' } | { kind: 'server' };

/** The view the resolver loaded, handed to the page; one per route (route-level provider). */
@Injectable()
export class ProductAdministrationLoad {
  view: ProductAdministrationView = { kind: 'server' };
}

/** Reads the open requests; 403 is „Kein Zugriff“, any other failure the server's. */
export async function loadProductAdministration(api: AdminApiService): Promise<ProductAdministrationView> {
  try {
    return { kind: 'list', list: await api.requests() };
  } catch (error: unknown) {
    return error instanceof HttpErrorResponse && error.status === 403 ? { kind: 'forbidden' } : { kind: 'server' };
  }
}
