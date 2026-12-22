// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse, HttpInterceptorFn, HttpResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { API_URL } from '@app/app.config';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { catchError, from, switchMap, tap, throwError } from 'rxjs';
import { PageTitleStrategy } from '../a11y/page-title.strategy';
import { SnackbarService } from '../services/snackbar.service';
import {
  BACKGROUND_REQUEST,
  CALLER_HANDLES_PROBLEMS,
  CALLER_SHOWS_FAILURES,
  FORM_SHOWS_FIELD_ERRORS,
  PROBLEM_TYPE_KEYS,
  problemTypeName,
  withProblemBody,
} from '../errors/problem-details';
import { ConnectionStatus, SERVER_ERROR_PATH, SERVER_ERROR_TITLE_KEY } from '../errors/system-errors';
import { SESSION_CHANGED_PROBLEM } from '../session/session-marker';

/**
 * The general notice for an error whose problem type has no text of its own yet (UX copy §6.3: „Bis
 * der Screen eines Problemtyps umgebaut ist, zeigt der Client dafür den allgemeinen Hinweis“).
 */
const GENERAL_ERROR_KEY = 'ERROR.GENERIC';

/**
 * System states of Handoff §6.5 for every request (R-SHL-08): no answer at all (status 0) shows
 * the offline notice, and only an answer of the API (`API_URL`) hides it again, because static
 * files such as `i18n/de.json` come from the web server even when the API is down (#171); a 5xx
 * answer shows the S80 page „Etwas ist schiefgelaufen“ in place of the current page without
 * changing the URL (owner decision S2-17, 3A). Neither gets a snackbar. Other errors keep the snackbar until their screen is rebuilt.
 * While S80 already shows, the router drops that navigation as the same address, so S80 then gets
 * what a route change gives through `PageTitleStrategy.changePageInPlace`: the title, the focus on
 * its H1 and the announcement (R-SHL-04, A11Y-03, #467).
 *
 * A request for a file (`responseType: 'blob'`) gets its error body as a `Blob`; a JSON body is read
 * first, so its problem type counts like any other (S4-21b). A request marked
 * `CALLER_SHOWS_FAILURES` gets neither snackbar nor server page: its caller shows the failure.
 * A 409 `session-changed` gets no snackbar here: `OtherSessionWatch` shows its notice (S9-06).
 */
export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const translate = inject(TranslateService);
  const snackbar = inject(SnackbarService);
  const connection = inject(ConnectionStatus);
  const router = inject(Router);
  const pageTitle = inject(PageTitleStrategy);
  const apiUrl = inject(API_URL);
  const isApiRequest = req.url === apiUrl || req.url.startsWith(`${apiUrl}/`);
  const answered = () => {
    if (isApiRequest) connection.answered();
  };

  return next(req).pipe(
    tap((event) => {
      if (event instanceof HttpResponse) answered();
    }),
    // A JSON error body of a file request arrives as a Blob: read it, then fail with the result.
    catchError((failure: HttpErrorResponse) =>
      from(withProblemBody(failure)).pipe(switchMap((read) => throwError(() => read))),
    ),
    catchError((error: HttpErrorResponse) => {
      // The user did not ask for it, so its failure changes nothing on screen (S4-18b).
      if (req.context.get(BACKGROUND_REQUEST)) {
        if (error.status !== 0) answered();
        return throwError(() => error);
      }
      if (error.status === 0) {
        connection.noAnswer();
        return throwError(() => error);
      }
      answered();
      // The session ended: the authInterceptor opens the login overlay and retries (SEC-03, S5-08).
      if (error.status === 401) {
        return throwError(() => error);
      }
      // The caller shows every failure in place, e.g. the export dialog S13 (O-S4-74).
      if (req.context.get(CALLER_SHOWS_FAILURES)) {
        return throwError(() => error);
      }
      if (error.status >= 500) {
        showServerError(router, pageTitle);
        return throwError(() => error);
      }

      const problemType = problemTypeName(error);

      // The tab's session is no longer the browser's (S9-06, #543): `OtherSessionWatch` asks the
      // probe and shows the notice that fits — another account, or the same one signed in again.
      if (problemType === SESSION_CHANGED_PROBLEM) {
        return throwError(() => error);
      }

      // The form shows these at its fields and in its error summary (API-02).
      if (problemType === 'validation' && req.context.get(FORM_SHOWS_FIELD_ERRORS)) {
        return throwError(() => error);
      }

      // The caller explains these itself, e.g. the configurator's „no active release“.
      if (problemType && req.context.get(CALLER_HANDLES_PROBLEMS).includes(problemType)) {
        return throwError(() => error);
      }

      // Problem Details name a type (SPEC §8.6); the last `{ code, message }` bodies went with S5-10.
      const key = (problemType && PROBLEM_TYPE_KEYS[problemType]) || GENERAL_ERROR_KEY;

      return translate.get(key).pipe(
        switchMap((message: string) => {
          snackbar.showError(message);

          return throwError(() => error); // keep error flow
        })
      );
    })
  );
};

/**
 * S80 in place of the current page. The navigation also cancels one that is still running, e.g.
 * the click whose resolver failed. While S80 already shows, the router drops it as the same address
 * (`onSameUrlNavigation: 'ignore'`): the focus would stay on the link the user activated and
 * nothing would be announced (#467), so the page gets what a route change gives.
 */
function showServerError(router: Router, pageTitle: PageTitleStrategy): void {
  const alreadyShown = router.url === `/${SERVER_ERROR_PATH}`;
  void router.navigate([SERVER_ERROR_PATH], { skipLocationChange: true });
  if (alreadyShown) pageTitle.changePageInPlace(SERVER_ERROR_TITLE_KEY);
}
