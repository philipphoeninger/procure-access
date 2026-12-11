// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

/**
 * Answer of `GET /api/v1/catalog/filter-options` (SPEC §8.1).
 * Names and hints are catalog texts in the language of the answer; the client never shows a reason
 * text from the server, it builds the reason from `criteria.select.excluded.*` and `excludedBy[]`.
 */
export interface FilterOptionsResponse {
  release: string;
  layers: FilterOptionsLayers;
}

export interface FilterOptionsLayers {
  useCases: UseCaseOption[];
  appTypes: AppTypeOption[];
  productParts: ProductPartOption[];
  testTypes: TestTypeOption[];
}

/** A higher layer that can exclude values of a lower one (`excludedBy[].layer`). */
export type ExcludingLayer = 'useCase' | 'appType' | 'productPart';

/** A selected higher-layer value that excludes an option. */
export interface ExcludingValue {
  layer: ExcludingLayer;
  id: string;
  name: string;
}

/** What every option of every layer has; an empty `excludedBy` means available. */
export interface FilterOption {
  id: string;
  name: string;
  excludedBy: ExcludingValue[];
}

export interface UseCaseOption extends FilterOption {
  hint: string | null;
}

export interface AppTypeOption extends FilterOption {
  hint: string | null;
}

export interface ProductPartOption extends FilterOption {
  explanation: string;
  /** Basisfunktionalität: always part of the selection and never removable (R-CON-04). */
  alwaysSelected: boolean;
}

export interface TestTypeOption extends FilterOption {
  url: string;
}

/**
 * Hint lines of step 2 by app-type key (UX copy §5.4, `criteria.select.step2.*.hint`); the app
 * types without one have no hint. The catalog `hint` of the answer holds the same text and is not
 * shown, so the wording has one source. S10 step 2 and S55 step 1 show them.
 */
export const APP_TYPE_HINT_KEYS: Readonly<Record<string, string>> = {
  softwareOpen: 'criteria.select.step2.open.hint',
  mobileOpen: 'criteria.select.step2.open.hint',
  softwareClosed: 'criteria.select.step2.closed.hint',
  mobileClosed: 'criteria.select.step2.closedMobile.hint',
};
