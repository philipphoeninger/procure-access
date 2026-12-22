// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { LabelledList } from '@app/features/configurator/models/saved-list-labels';
import { SavedListSummary } from '@app/features/configurator/models/saved-lists';
import { ProjectSummary } from '@app/features/workspace/models/projects';

import { DirectoryContributor } from '../../models/product-page';

/**
 * The two orders of the statements on S41 (R-ENT-05; owner decision S7-28 3 (a)): „Zuletzt
 * veröffentlicht“ (default) and „Name“ of the publisher — never by matching or a count (D3).
 */
export type ProductSort = 'recent' | 'name';
export const PRODUCT_SORTS: readonly ProductSort[] = ['recent', 'name'];
export const DEFAULT_PRODUCT_SORT: ProductSort = 'recent';

/** What S41 orders: an entry or an experience report. */
interface Statement {
  id: string;
  publishedAt: string;
  contributor: DirectoryContributor;
}

/**
 * The statements of one section in `sort` order, a new array: newest first, or by the publisher's
 * name (German collation), each with the newest first and then the id among equals, so the order
 * is the same on every render. The channels are never mixed: the page sorts each list by itself.
 */
export function sortStatements<T extends Statement>(statements: readonly T[], sort: ProductSort, collator: Intl.Collator): T[] {
  const newest = (a: T, b: T) => Date.parse(b.publishedAt) - Date.parse(a.publishedAt);
  const byId = (a: T, b: T) => (a.id < b.id ? -1 : a.id > b.id ? 1 : 0);
  const byName = (a: T, b: T) => collator.compare(a.contributor.displayName, b.contributor.displayName);
  return [...statements].sort((a, b) => (sort === 'name' ? byName(a, b) || newest(a, b) : newest(a, b)) || byId(a, b));
}

/**
 * One list the compare select offers (R-ENT-04): a saved list of the organisation by its name, or
 * the copy of a running project, named after the project (`directory.product.compare.projectCopy`).
 */
export interface CompareOption {
  configurationId: string;
  kind: 'list' | 'projectCopy';
  /** The list's name, or the project's for a copy. */
  name: string;
}

/**
 * The options of the compare select after „Keine“: the organisation's saved lists by name, then the
 * copies of its projects in the state „Laufend“ (owner decision S7-28 2 (a)(i)) by project name.
 * A project without a list offers nothing; done and archived projects are left out.
 */
export function compareOptions(
  lists: readonly SavedListSummary[],
  projects: readonly ProjectSummary[],
  collator: Intl.Collator,
): CompareOption[] {
  const byName = (a: CompareOption, b: CompareOption) => collator.compare(a.name, b.name);
  const saved = lists.map((list): CompareOption => ({ configurationId: list.id, kind: 'list', name: list.name })).sort(byName);
  const copies = offeredProjectCopies(projects)
    .map((copy): CompareOption => ({ configurationId: copy.id, kind: 'projectCopy', name: copy.name }))
    .sort(byName);
  return [...saved, ...copies];
}

/**
 * The project copies the compare select offers — running projects with a list —, each by the id
 * of its list with the project's name and last change: what `savedListLabels` with
 * `PROJECT_COPY_KEYS` tells apart when names collide (#579, U270).
 */
export function offeredProjectCopies(projects: readonly ProjectSummary[]): LabelledList[] {
  return projects
    .filter((project) => project.status === 'open' && project.criteriaListId !== null)
    .map((project) => ({ id: project.criteriaListId!, name: project.name, modifiedAt: project.modifiedAt }));
}
