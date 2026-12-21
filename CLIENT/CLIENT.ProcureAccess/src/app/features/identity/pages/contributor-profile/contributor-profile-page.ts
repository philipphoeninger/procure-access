// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { DOCUMENT } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { PageTitleStrategy } from '@app/core/a11y/page-title.strategy';
import { openingNavigationState } from '@app/core/routing/navigation-state';
import { MY_CONTRIBUTIONS_PATH } from '@app/features/directory/models/my-contributions';
import { ProfileForm } from '../../components/profile-form/profile-form';
import { ContributorProfile, ProfileNavigationState } from '../../models/contributor-profile';
import { safeReturnUrl } from '../../models/return-url';

/**
 * S50 „Beitragsprofil anlegen“ at `/beitragen/profil` (SPEC R-CTR-01; UX copy §5.12; Handoff §5.3:
 * no Figma frame, form card as in S51 and S20). Signed in only; no organisation needed (PUB-04).
 *
 * H1, the intro that says what a profile never shows, then `pa-profile-form`. After the profile is
 * created the page opens the address its caller named in the router state (`returnUrl`, checked by
 * `safeReturnUrl`; never in the URL) — otherwise „Meine Beiträge“ S53 (S8-18b), which links here —
 * and announces `contribute.profile.created` with the name as stored, after the title of that page
 * (TD-115).
 *
 * @spec docs/SPEC_v2.md R-CTR-01; docs/design_handoff_procureaccess_v1.md §5.3, §6.4
 * @invariants API-02, SEC-10, PUB-04, PRV-04, A11Y-09
 */
@Component({
  selector: 'pa-contributor-profile-page',
  imports: [ProfileForm, TranslatePipe],
  templateUrl: './contributor-profile-page.html',
  styleUrl: './contributor-profile-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ContributorProfilePage {
  private readonly router = inject(Router);
  private readonly announcer = inject(A11yAnnouncerService);
  private readonly pageTitle = inject(PageTitleStrategy);

  /** Where to go after the profile exists; read once, from the navigation that opened this page. */
  private readonly returnUrl = safeReturnUrl(openingNavigationState<ProfileNavigationState>(this.router)?.returnUrl, inject(DOCUMENT).location.origin);

  protected errorsShown(shown: boolean): void {
    this.pageTitle.setPageTitleState({ error: shown });
  }

  protected async created(profile: ContributorProfile): Promise<void> {
    await this.router.navigateByUrl(this.returnUrl ?? `/${MY_CONTRIBUTIONS_PATH}`);
    // After the title of the page it opens, which the route change announces once it has rendered (TD-115, as S51)
    await this.pageTitle.afterTitleAnnouncement();
    void this.announcer.announce('contribute.profile.created', { name: profile.displayName });
  }
}
