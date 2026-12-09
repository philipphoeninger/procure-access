// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, computed, effect, inject, Signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { MatButtonModule } from '@angular/material/button';
import { RouterLink, RouterOutlet } from '@angular/router';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { Observable } from 'rxjs';

import { PageTitleStrategy } from '@app/core/a11y/page-title.strategy';
import { ProcureAccessStore } from '@app/core/state/app.store';
import { ErrorPage } from '@app/pages/error/error-page';
import { Breadcrumb, BreadcrumbItem } from '@app/shared/components/breadcrumb/breadcrumb';
import { Notice } from '@app/shared/components/notice/notice';

import { CandidateTabs } from '../../components/candidate-tabs/candidate-tabs';
import { CandidateTab, publishPath } from '../../models/candidates';
import { projectPath, PROJECTS_PATH } from '../../models/projects';
import { CandidateLoad, isProjectEditor } from './candidate-load';

/**
 * The page title of a tab of S34, „{{tab}} – {{product}} – {{project}}“ (`pageTitle.candidate`,
 * R-CAN-03): the full name of the tab also below 600 px, where the tab shows its short label (U31).
 * Called by each tab, since every tab change is a page change that clears the title's parameters.
 * A tab with a form passes `error`, so the title starts with „Fehler:“ while its error summary shows.
 */
export function candidateTabTitle(tab: CandidateTab, error?: Signal<boolean>): void {
  const load = inject(CandidateLoad);
  const pageTitle = inject(PageTitleStrategy);
  // A stream, not `instant`: on a direct load the texts may arrive after the page opened
  const tabName = toSignal(inject(TranslateService).stream(`candidate.tabs.${tab}`) as Observable<string>, { initialValue: '' });
  effect(() => {
    const view = load.view();
    if (view.kind !== 'candidate' || view.candidate === null) return;
    const params = { tab: tabName(), product: view.candidate.name, project: view.project.name };
    pageTitle.setPageTitleState(error === undefined ? { params } : { params, error: error() });
  });
}

/**
 * S34 „Produkt im Projekt“ at `/projekte/:id/produkte/:pid` (R-CAN-03; Handoff §5.1, Figma 360
 * `2134:3184`, desktop `2097:2627`): the frame around the three tabs.
 *
 * - Title row: the product name as H1 and „Im Produktverzeichnis veröffentlichen“ (`candidate.publish.cta`,
 *   a link to S35; R-PUB-01): always enabled, for Editor and Owner of a project that is not
 *   archived, while the candidate has no entry; `candidate.publish.cta.hint` under it and in its
 *   `aria-describedby` only while the test status is „Nicht bekannt“. With an entry under the
 *   user's own profile „Eintrag aktualisieren“ (`candidate.published.republish`, S35 in update
 *   mode; S8-15) in its place, described by `candidate.published.changed` while a published field
 *   changed since (R-PUB-09).
 * - The vendor line `candidate.vendorLine` („Anbieter: …“, owner decision S6-16 D6 (a)), left out
 *   without a vendor; `projects.archived.note` for an archived project (R-PRJ-05).
 * - `pa-candidate-tabs` with the tabs as routes: Überblick (no suffix, default), Prüfnachweis
 *   (`pruefnachweis`), Einschätzung nach Kriterien (`einschaetzung`). Each tab is a page with its
 *   own title ({@link candidateTabTitle}); the route change moves the focus to the H1.
 * - A project or candidate the user cannot see shows „Seite nicht gefunden“ in place, a failed read
 *   the S80 server text.
 * - Above the H1 the path „Projekte › {{project}} › {{product}}“ (`pa-breadcrumb`; owner
 *   decisions S6-16 D6 (a), S6-14 D6 (a)).
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2134-3184
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2097-2627
 * @spec docs/SPEC_v2.md R-CAN-03, R-CAN-04, R-PUB-01; docs/design_handoff_procureaccess_v1.md §5.1
 * @invariants TEN-01, A11Y-09
 */
@Component({
  selector: 'pa-candidate-detail',
  imports: [Breadcrumb, CandidateTabs, ErrorPage, MatButtonModule, Notice, RouterLink, RouterOutlet, TranslatePipe],
  templateUrl: './candidate-detail.html',
  styleUrl: './candidate-detail.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CandidateDetailPage {
  private readonly load = inject(CandidateLoad);
  private readonly translate = inject(TranslateService);
  private readonly store = inject(ProcureAccessStore);

  protected readonly view = this.load.view;

  /** The project and candidate shown; null for the S80 page in place. */
  protected readonly shown = computed(() => {
    const view = this.view();
    return view.kind === 'candidate' && view.candidate !== null ? { project: view.project, candidate: view.candidate } : null;
  });

  /**
   * „Im Produktverzeichnis veröffentlichen“ → S35 (R-PUB-01): for Editor and Owner of a project that
   * is not archived, while the candidate has no entry; else null.
   */
  protected readonly publishLink = computed(() => {
    const shown = this.shown();
    if (shown === null || shown.candidate.publication != null || !this.mayPublish()) return null;
    return publishPath(shown.project.id, shown.candidate.id);
  });

  /**
   * „Eintrag aktualisieren“ → S35 in update mode (S8-15; R-PUB-07, PUB-15; Figma `2097:2627`): in its
   * place for a candidate with an entry under the user's own profile, for Editor and Owner of a
   * project that is not archived; else null. Another user's entry gets the hint
   * `candidate.published.otherProfile` on the card „Veröffentlichung“ of Überblick instead.
   */
  protected readonly updateLink = computed(() => {
    const shown = this.shown();
    if (shown === null || shown.candidate.publication?.ownProfile !== true || !this.mayPublish()) return null;
    return publishPath(shown.project.id, shown.candidate.id);
  });

  /** Editor or Owner of a project that is not archived: may publish (R-PUB-01, R-PRJ-05). */
  private readonly mayPublish = computed(() => {
    const shown = this.shown();
    return shown !== null && shown.project.status !== 'archived' && isProjectEditor(this.store.organizations(), shown.project);
  });

  protected readonly breadcrumb = computed<BreadcrumbItem[]>(() => {
    const shown = this.shown();
    return shown === null
      ? []
      : [
          { label: this.translate.instant('shell.nav.projects') as string, link: `/${PROJECTS_PATH}` },
          { label: shown.project.name, link: projectPath(shown.project.id) },
          { label: shown.candidate.name },
        ];
  });

  protected readonly errorKind = computed(() => {
    const view = this.view();
    return view.kind === 'server' ? 'server' : 'notFound';
  });
}
