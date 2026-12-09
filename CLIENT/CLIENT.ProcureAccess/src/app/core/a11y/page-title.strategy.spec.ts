// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, effect, inject, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { MatDialog } from '@angular/material/dialog';
import { Title } from '@angular/platform-browser';
import { provideRouter, Router, RouterOutlet, Routes, TitleStrategy } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { screen } from '@testing-library/angular';

import { provideTestTranslations } from '@app/testing/provide-test-translations';
import { A11yAnnouncerService } from './a11y-announcer.service';
import { PAGE_TITLE_KEY, PageTitleStrategy } from './page-title.strategy';

@Component({
  template: '<h1>Impressum</h1><p>Text</p>',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
class PageWithHeading {}

@Component({
  template: '<p>Seite ohne Überschrift</p>',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
class PageWithoutHeading {}

@Component({
  template: '<h1>Anmelden</h1><p>Formular</p>',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
class LoginOutlet {}

@Component({
  template: '<p>Dialog</p>',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
class SomeDialog {}

/** Fills its title parameter while it renders, as S10 does with its step number. */
@Component({
  template: '<h1>Kriterien zusammenstellen</h1>',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
class PageWithTitleParams {
  constructor() {
    const strategy = inject(PageTitleStrategy);
    effect(() => strategy.setPageTitleState({ params: { n: 2 } }));
  }
}

/** The shell's `main#main` as in `app.html`: the primary page, hidden while the `login` outlet is open. */
@Component({
  imports: [RouterOutlet],
  template: `
    <a href="#main">Zum Inhalt springen</a>
    <main id="main" tabindex="-1">
      <div [hidden]="loginOpen()"><router-outlet /></div>
      <router-outlet name="login" (activate)="loginOpen.set(true)" (deactivate)="loginOpen.set(false)" />
    </main>
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
class Shell {
  protected readonly loginOpen = signal(false);
}

/** Asks for the focus on its field instead of the H1 while it is created, as S34a opened from S35 does. */
@Component({
  template: '<h1>Prüfnachweis</h1><input id="pa-test-field" aria-label="Feld" />',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
class PageWithFocusTarget {
  constructor() {
    inject(PageTitleStrategy).focusOnOpen(() => document.getElementById('pa-test-field'));
  }
}

/** A page with a nested outlet, as S34 with its tabs: the outlet and its page exist only once this page has rendered. */
@Component({
  imports: [RouterOutlet],
  template: '<router-outlet />',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
class PageWithTabs {}

const ROUTES: Routes = [
  { path: 'pruefnachweis', component: PageWithFocusTarget, data: { [PAGE_TITLE_KEY]: 'pageTitle.legal.imprint' } },
  {
    path: 'produkt',
    component: PageWithTabs,
    children: [{ path: 'pruefnachweis', component: PageWithFocusTarget, data: { [PAGE_TITLE_KEY]: 'pageTitle.legal.imprint' } }],
  },
  { path: 'home', component: PageWithoutHeading, data: { [PAGE_TITLE_KEY]: 'pageTitle.home' } },
  { path: 'impressum', component: PageWithHeading, data: { [PAGE_TITLE_KEY]: 'pageTitle.legal.imprint' } },
  { path: 'settings', component: PageWithoutHeading, data: { [PAGE_TITLE_KEY]: 'pageTitle.settings' } },
  {
    path: 'konto',
    data: { [PAGE_TITLE_KEY]: 'pageTitle.settings' },
    children: [{ path: '', component: PageWithoutHeading, data: { [PAGE_TITLE_KEY]: 'pageTitle.account' } }],
  },
  { path: 'legacy', component: PageWithoutHeading },
  { path: 'kriterien', component: PageWithTitleParams, data: { [PAGE_TITLE_KEY]: 'pageTitle.criteria.step' } },
  { path: 'anmelden', component: LoginOutlet, outlet: 'login', data: { [PAGE_TITLE_KEY]: 'pageTitle.login' } },
  { path: 'register', component: PageWithoutHeading, outlet: 'login' },
];

describe('PageTitleStrategy', () => {
  let announced: string[];

  async function startOn(url: string) {
    document.title = 'ProcureAccess'; // the <title> of index.html
    announced = [];
    TestBed.configureTestingModule({
      providers: [
        provideRouter(ROUTES),
        provideTestTranslations(),
        { provide: TitleStrategy, useExisting: PageTitleStrategy },
      ],
    });
    vi.spyOn(TestBed.inject(A11yAnnouncerService), 'announcePageTitle').mockImplementation((title) => {
      announced.push(title);
      return Promise.resolve();
    });
    const fixture = TestBed.createComponent(Shell);
    await TestBed.inject(Router).navigateByUrl(url);
    return fixture;
  }

  /** Waits for the render after a navigation and for the translated title. */
  async function settle(fixture: { whenStable(): Promise<unknown> }) {
    await fixture.whenStable();
    await new Promise((resolve) => setTimeout(resolve));
  }

  afterEach(() => {
    (document.activeElement as HTMLElement | null)?.blur();
  });

  it('PageWithKey_Title_IsPageThenAppName', async () => {
    const fixture = await startOn('/impressum');
    await settle(fixture);

    expect(TestBed.inject(Title).getTitle()).toBe('Impressum – ProcureAccess');
  });

  it('StartPage_Title_UsesHomeFrameWithAppNameFirst', async () => {
    const fixture = await startOn('/home');
    await settle(fixture);

    expect(document.title).toBe('ProcureAccess – Barrierefreie Software beschaffen');
  });

  it('NestedRoutes_Title_TakesTheDeepestKey', async () => {
    const fixture = await startOn('/konto');
    await settle(fixture);

    expect(document.title).toBe('Konto – ProcureAccess');
  });

  it('PageWithoutKey_Title_IsTheAppName', async () => {
    const fixture = await startOn('/impressum');
    await settle(fixture);
    await TestBed.inject(Router).navigateByUrl('/legacy');
    await settle(fixture);

    expect(document.title).toBe('ProcureAccess');
  });

  it('FirstPageLoad_NoFocusMoveAndNoAnnouncement', async () => {
    const fixture = await startOn('/impressum');
    await settle(fixture);

    expect(document.activeElement).toBe(document.body);
    expect(announced).toEqual([]);
  });

  it('RouteChange_FocusOnH1AndTitleAnnounced INV:A11Y-03', async () => {
    const fixture = await startOn('/settings');
    await settle(fixture);

    await TestBed.inject(Router).navigateByUrl('/impressum');
    await settle(fixture);

    const heading = screen.getByRole('heading', { level: 1, name: 'Impressum' });
    expect(document.activeElement).toBe(heading);
    expect(heading.getAttribute('tabindex')).toBe('-1');
    expect(document.title).toBe('Impressum – ProcureAccess');
    await vi.waitFor(() => expect(announced).toEqual(['Impressum – ProcureAccess']));
  });

  it('AfterTitleAnnouncement_RouteChange_SettlesOnlyOnceTheNewTitleIsAnnounced INV:A11Y-03', async () => {
    const fixture = await startOn('/settings');
    await settle(fixture);
    const strategy = TestBed.inject(PageTitleStrategy);
    const order: string[] = [];

    await TestBed.inject(Router).navigateByUrl('/impressum');
    // S51 waits here after its navigation to S41, then announces its thanks (S8-16b)
    const waited = strategy.afterTitleAnnouncement().then(() => order.push('after the title'));
    expect(order).toEqual([]);
    await settle(fixture);
    await waited;

    expect(announced).toEqual(['Impressum – ProcureAccess']);
    expect(order).toEqual(['after the title']);
  });

  it('AfterTitleAnnouncement_FirstPageLoad_SettlesAtOnce', async () => {
    await startOn('/impressum');

    await expect(TestBed.inject(PageTitleStrategy).afterTitleAnnouncement()).resolves.toBeUndefined();
  });

  it('RouteChangeToPageWithFocusTarget_FocusOnItsTargetAndTitleAnnounced INV:A11Y-03', async () => {
    const fixture = await startOn('/settings');
    await settle(fixture);

    await TestBed.inject(Router).navigateByUrl('/pruefnachweis');
    await settle(fixture);

    expect(document.activeElement).toBe(screen.getByRole('textbox', { name: 'Feld' }));
    await vi.waitFor(() => expect(announced).toEqual(['Impressum – ProcureAccess']));
  });

  it('RouteChangeToNestedPageWithFocusTarget_CreatedByItsParentsRender_FocusOnItsTarget INV:A11Y-03', async () => {
    // S35 → S34a: S34 renders its outlet after the navigation, so S34a asks after `updateTitle` (S8-15b)
    const fixture = await startOn('/settings');
    await settle(fixture);

    await TestBed.inject(Router).navigateByUrl('/produkt/pruefnachweis');
    await settle(fixture);

    expect(document.activeElement).toBe(screen.getByRole('textbox', { name: 'Feld' }));
    await vi.waitFor(() => expect(announced).toEqual(['Impressum – ProcureAccess']));
  });

  it('FocusTargetOfAPageOpenedWithoutPageChange_ForgottenBeforeTheNextRouteChange', async () => {
    const fixture = await startOn('/settings');
    await settle(fixture);
    const strategy = TestBed.inject(PageTitleStrategy);

    // The same page again (no focus move): a target asked for during its render is not kept
    await TestBed.inject(Router).navigateByUrl('/settings?x=1');
    strategy.focusOnOpen(() => screen.getByRole('link', { name: 'Zum Inhalt springen' }));
    await settle(fixture);
    await TestBed.inject(Router).navigateByUrl('/impressum');
    await settle(fixture);

    expect(document.activeElement).toBe(screen.getByRole('heading', { level: 1, name: 'Impressum' }));
  });

  it('FocusTarget_UsedOnce_NextRouteChangeFocusesTheH1', async () => {
    const fixture = await startOn('/settings');
    await settle(fixture);
    const skipLink = screen.getByRole('link', { name: 'Zum Inhalt springen' });
    TestBed.inject(PageTitleStrategy).focusOnOpen(() => skipLink);

    await TestBed.inject(Router).navigateByUrl('/impressum');
    await settle(fixture);
    expect(document.activeElement).toBe(skipLink);

    await TestBed.inject(Router).navigateByUrl('/settings');
    await settle(fixture);
    await TestBed.inject(Router).navigateByUrl('/impressum');
    await settle(fixture);
    expect(document.activeElement).toBe(screen.getByRole('heading', { level: 1, name: 'Impressum' }));
  });

  it('RouteChangeToPageWithoutH1_FocusOnMainAndTitleAnnounced INV:A11Y-03', async () => {
    const fixture = await startOn('/impressum');
    await settle(fixture);

    await TestBed.inject(Router).navigateByUrl('/settings');
    await settle(fixture);

    expect(document.activeElement).toBe(screen.getByRole('main'));
    await vi.waitFor(() => expect(announced).toEqual(['Einstellungen – ProcureAccess']));
  });

  it('QueryParams_TitleFocusAndAnnouncementUnchanged', async () => {
    const fixture = await startOn('/settings');
    await settle(fixture);

    await TestBed.inject(Router).navigateByUrl('/settings?tab=2');
    await settle(fixture);

    expect(document.title).toBe('Einstellungen – ProcureAccess');
    expect(document.activeElement).toBe(document.body);
    expect(announced).toEqual([]);
  });

  it('LoginOutletOpened_ItsTitleSetFocusOnItsH1AndAnnounced INV:A11Y-03', async () => {
    const fixture = await startOn('/impressum');
    await settle(fixture);

    await TestBed.inject(Router).navigateByUrl('/impressum(login:anmelden)');
    await settle(fixture);

    // The page underneath is hidden, so its H1 is not the target although it comes first.
    const heading = screen.getByRole('heading', { level: 1, name: 'Anmelden' });
    expect(document.activeElement).toBe(heading);
    expect(document.title).toBe('Anmelden – ProcureAccess');
    await vi.waitFor(() => expect(announced).toEqual(['Anmelden – ProcureAccess']));
  });

  it('LoginOutletClosed_PageTitleBackFocusOnPageH1AndAnnounced INV:A11Y-03', async () => {
    const fixture = await startOn('/impressum(login:anmelden)');
    await settle(fixture);
    expect(document.title).toBe('Anmelden – ProcureAccess');

    await TestBed.inject(Router).navigate([{ outlets: { login: null } }]);
    await settle(fixture);

    expect(TestBed.inject(Router).url).toBe('/impressum');
    expect(document.activeElement).toBe(screen.getByRole('heading', { level: 1, name: 'Impressum' }));
    expect(document.title).toBe('Impressum – ProcureAccess');
    await vi.waitFor(() => expect(announced).toEqual(['Impressum – ProcureAccess']));
  });

  it('LoginOutletClosedOverPageWithParams_PageGetsItsTitleParamsBack INV:A11Y-03', async () => {
    const fixture = await startOn('/kriterien');
    await settle(fixture);
    expect(document.title).toBe('Kriterien zusammenstellen – Schritt 2 von 4 – ProcureAccess');

    await TestBed.inject(Router).navigateByUrl('/kriterien(login:anmelden)');
    await settle(fixture);
    expect(document.title).toBe('Anmelden – ProcureAccess');
    await TestBed.inject(Router).navigate([{ outlets: { login: null } }]);
    await settle(fixture);

    expect(document.title).toBe('Kriterien zusammenstellen – Schritt 2 von 4 – ProcureAccess');
  });

  it('LoginOutletWithoutKey_AppNameAsTitle', async () => {
    const fixture = await startOn('/impressum(login:anmelden)');
    await settle(fixture);

    await TestBed.inject(Router).navigateByUrl('/impressum(login:register)');
    await settle(fixture);

    expect(document.title).toBe('ProcureAccess');
    expect(document.activeElement).toBe(screen.getByRole('main'));
  });

  it('FocusPageHeading_FocusesTheH1WithoutRouteChange', async () => {
    const fixture = await startOn('/impressum');
    await settle(fixture);

    TestBed.inject(PageTitleStrategy).focusPageHeading();
    await settle(fixture);

    expect(document.activeElement).toBe(screen.getByRole('heading', { level: 1, name: 'Impressum' }));
    expect(announced).toEqual([]);
  });

  it('ChangePageInPlace_SetsTheNewTitleFocusesTheH1AndAnnouncesIt', async () => {
    const fixture = await startOn('/impressum');
    await settle(fixture);
    TestBed.inject(PageTitleStrategy).setPageTitleState({ error: true });

    TestBed.inject(PageTitleStrategy).changePageInPlace('pageTitle.reset.invalid');
    await settle(fixture);

    // The page's title state („Fehler:“) belongs to the page it replaced
    expect(document.title).toBe('Link nicht mehr gültig – ProcureAccess');
    expect(document.activeElement).toBe(screen.getByRole('heading', { level: 1, name: 'Impressum' }));
    expect(announced).toEqual(['Link nicht mehr gültig – ProcureAccess']);
  });

  it('DialogOpened_TitleUnchanged', async () => {
    const fixture = await startOn('/settings');
    await settle(fixture);

    TestBed.inject(MatDialog).open(SomeDialog);
    await settle(fixture);

    expect(document.title).toBe('Einstellungen – ProcureAccess');
    TestBed.inject(MatDialog).closeAll();
  });

  it('LanguageChanged_TitleTranslatedAgainWithoutAnnouncement', async () => {
    const fixture = await startOn('/settings');
    await settle(fixture);
    const translate = TestBed.inject(TranslateService);
    translate.setTranslation('en', { shell: { pageTitle: '{{page}} | ProcureAccess' }, pageTitle: { settings: 'Settings' } });

    translate.use('en');
    await settle(fixture);

    expect(document.title).toBe('Settings | ProcureAccess');
    expect(announced).toEqual([]);
  });

  it('RouteChangeToPageThatFillsItsParams_AnnouncesTheFilledTitle INV:A11Y-03', async () => {
    const fixture = await startOn('/settings');
    await settle(fixture);

    await TestBed.inject(Router).navigateByUrl('/kriterien');
    await settle(fixture);

    expect(document.title).toBe('Kriterien zusammenstellen – Schritt 2 von 4 – ProcureAccess');
    await vi.waitFor(() =>
      expect(announced).toEqual(['Kriterien zusammenstellen – Schritt 2 von 4 – ProcureAccess']),
    );
  });

  it('PageTitleState_ParamsAndErrorPrefix_FollowWithoutAnnouncement', async () => {
    const fixture = await startOn('/kriterien');
    await settle(fixture);
    const strategy = TestBed.inject(PageTitleStrategy);

    strategy.setPageTitleState({ params: { n: 3 }, error: true });
    await settle(fixture);
    expect(document.title).toBe('Fehler: Kriterien zusammenstellen – Schritt 3 von 4 – ProcureAccess');

    strategy.setPageTitleState({ params: { n: 3 } });
    await settle(fixture);
    expect(document.title).toBe('Kriterien zusammenstellen – Schritt 3 von 4 – ProcureAccess');
    expect(announced).toEqual([]);
  });

  it('RouteChange_ClearsThePageTitleStateOfThePreviousPage', async () => {
    const fixture = await startOn('/impressum');
    await settle(fixture);
    TestBed.inject(PageTitleStrategy).setPageTitleState({ error: true });
    await settle(fixture);
    expect(document.title).toBe('Fehler: Impressum – ProcureAccess');

    await TestBed.inject(Router).navigateByUrl('/settings');
    await settle(fixture);

    expect(document.title).toBe('Einstellungen – ProcureAccess');
  });
});
