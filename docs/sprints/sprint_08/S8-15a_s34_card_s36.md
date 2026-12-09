# S8-15a — The published state on S34, S35 updating, the withdrawal S36

> **Sprint:** 08 · **Task:** S8-15, part a (of 3 points) · **Issues:** none
> **Requirements / invariants:** R-CAN-04, R-CAN-09, R-PUB-05, R-PUB-07 – R-PUB-09 (UI); no invariant changes status — PUB-15 and WSP-04 gain their client cases, A11Y-01 and A11Y-09 the new states; WSP-04 is complete with it (server since TESTING v144, the note of the removal now)
> **Status:** done — pull request #547 open (2026-12-08)
> **Scope:** the card „Veröffentlichung“ of S34, „Eintrag aktualisieren“ in the title row, S35 in update mode, the withdrawal dialog S36 as one component for S34 and S53, the note of a removal of a published candidate; the reflow test of these states. **Client only:** no server change, no EF migration, no new package. **Not in part a:** J2 complete (keyboard only, five browser projects, A11Y-02) and the s40 search counts that J2's entry would change — S8-15b.
> **Owner decisions (2026-12-08, on the plan of S8-15):** „Go on with your recommendations“ — **D1 (a)** the profile on the card, new key `candidate.published.profile` · **D2 (a)** own texts for S35 updating (`publish.update.*`, `pageTitle.publish.update*`) and `publish.step3.fixed` · **D3 (a)** an error notice in S36, `publish.withdraw.error.title` · **D4 (a)** `candidate.published.changed` only together with „Eintrag aktualisieren“ · **D5 (a)** the row „Im Produktverzeichnis“ with the linked product and S8-14b P2 in S8-21; meanwhile the row is left out while the candidate has an entry · **D6 (a)** s40 compares its counts with the answer the page received (S8-15b) · **split** into S8-15a (this) and S8-15b (J2).

## 0. Plan (agreed)

- **Starting point:** `main` at e0967794 (S8-14b, S8-08 merged). The server is complete: the candidate's `publication` (S8-10b, SPEC §8.20), the withdrawal endpoint with its rights (S8-11, §8.21), the removed candidate's entry (WSP-04 on the server). The client showed `candidate.overview.publication.none` always, S35 always offered the chooser, S36 did not exist.
- **Build:** the card, the update mode, S36 in `features/directory/dialogs/` (S53 uses it too), the note of the removal, Vitest, reflow, the documents. **Invariants:** none flips. **Migration:** none. **Sessions:** two — this part a, J2 in part b.
- **E2E:** left to CI — another session used the local E2E stack (owner's instruction).

**Deviations from the plan.**
1. **„Eintrag aktualisieren“ is in the title row, not on the card.** The plan put it on the card. The Figma frame S34 desktop `2097:2627`, compared before building, already shows the published state: „Eintrag aktualisieren“ (outlined) in the place of „Im Produktverzeichnis veröffentlichen“, and the card with the status line only. The Handoff row S34 says the same („`candidate.published.otherProfile` replaces the button `candidate.published.republish`“). So the link is in the title row on all three tabs, and `candidate.published.changed` is its hint under it, in its `aria-describedby`, as `candidate.publish.cta.hint` is (UX copy U223 records it). The hint about another user's profile and the withdrawal stay on the card.
2. **`ConfirmDialog` gains an optional `note`.** It is the second paragraph of the removal's confirmation (`candidate.remove.publishedNote`); no other caller changes. Since CI round 2 it also scrolls as one panel with its actions (see §4).
3. **The assessment tab reads `publication` again when it is left** (review finding R1 below), not planned.
4. **The S34 route waits for `serverTimeZoneGuard`**, because the card names a day of the server (S8-07).
5. The UX copy keys are ten, not nine: `pageTitle.publish.update.step` comes with `pageTitle.publish.update` as the plan's „(plus `.step`)“ said.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | The server sends `publication` with `ownProfile`, `profileDisplayName` (null when the profile is gone), `contributorProfileId` (only with `ownProfile`) and `changedSince` (SPEC §8.20) | The client needs no new field |
| F2 | `EntrySourceAuthorizer` lets an Editor or Owner withdraw also in an archived project; the profile's user withdraws whatever the role (§8.21) | The withdrawal on the card follows the server: Editor/Owner of the organisation or `ownProfile`, archived or not |
| F3 | `ConfirmDialog` closes at once with `true`/`false`; S13 dialog rules ask for an error notice in the dialog | S36 is its own component that sends the request itself and stays open |
| F4 | S34 had no `serverTimeZoneGuard` | Added to the `:pid` route |
| F5 | Figma `2097:2627` shows S34 published: „Eintrag aktualisieren“ in the title row, the card with `candidate.published.status` only, the row „Im Produktverzeichnis“ as a link with the count | Deviation 1; the row with the count is S8-21 (D5 (a)) |
| F6 | `CandidateAssessment.leave()` read only `progress` and `fulfillment` again | `changedSince` stayed stale after an assessment; fixed (R1) |
| F7 | `e2e/support/directory.ts`: „Specs only read the directory: never publish into it“; s40 counts the seeded products | The reflow test routes the entry and the refused withdrawal; J2 and the s40 counts are S8-15b (D6 (a)) |
| F8 | No S36 frame (TD-80) | Handoff §5.3, S13 dialog rules |

## 2. Changes

**Client**
- `features/directory/dialogs/withdraw-dialog/` (new): `WithdrawDialog` — S36, `WithdrawDialog.withdraw(dialog, { entryId })` → `Promise<boolean>`; the request from inside the dialog, `busy` with spinner and `aria-disabled`, `disableClose` meanwhile, the error notice `publish.withdraw.error.title` (live assertive) with `publish.error.busy` / `errors.antiforgery` / `errors.server.body`.
- `DirectoryApiService.withdraw()` — `DELETE /api/v1/directory/entries/{id}`, `CALLER_SHOWS_FAILURES`.
- S34 title row (`candidate-detail.ts|html`): `updateLink`, `mayPublish`; „Eintrag aktualisieren“ with the changed-since hint. Route `:pid` with `serverTimeZoneGuard`.
- S34 Überblick (`candidate-overview.ts|html|scss`): `published()` — the card with date, profile, other-profile hint, withdrawal; after a withdrawal `publication: null` in `CandidateLoad`, focus on the card's H2, `publish.withdraw.done`; the row „Im Produktverzeichnis“ left out with an entry; the removal's note.
- `ConfirmDialog`: optional `note`.
- S34b (`candidate-assessment.ts`): `leave()` takes `publication` too.
- S35 (`publish.ts|html`, `publish-load.ts`): `updatesEntry`, `publishTitleKey`, `update`, `fixedProfile`, `otherProfile`, `fixedProfileOf`, `profileOf`; the update texts; step 3 without the chooser; the resolver's titles (`candidate-detail.routing.ts`).

**What S34 shows for a candidate with an entry**

| Who | Title row | Card „Veröffentlichung“ |
|---|---|---|
| The profile's user, Editor/Owner, project not archived | „Eintrag aktualisieren“ (+ `candidate.published.changed` while `changedSince`) | status, profile, „Veröffentlichung zurückziehen“ |
| Another Editor/Owner, project not archived | — | status, `candidate.published.otherProfile`, „Veröffentlichung zurückziehen“ |
| Editor/Owner, archived project | — | status, profile, „Veröffentlichung zurückziehen“ |
| The profile's user as Reader | — | status, profile, „Veröffentlichung zurückziehen“ |
| Another Reader | — | status, profile |
| Profile gone | as above | status without a profile line or hint |

**Tests:** `withdraw-dialog.spec.ts` (7), cases in `candidate-overview.spec.ts` (10), `candidate-detail.spec.ts` (5), `publish.spec.ts` (3), `candidate-assessment.spec.ts` (1 changed), `directory-api.service.spec.ts` (1); `e2e/shell/reflow.spec.ts` „S34 with its entry, S36 with its error notice and S35 updating need no horizontal scrolling“ (routed answers, axe in both appearances).

**Documents:** UX copy v58 (U222 – U227; v56 deleted), `TESTING_v150.md` (V574 – V580; v148 deleted — S8-13a took v148 and S8-13b v149 first, so this PR merged `main` twice and renumbered), `SPEC_v2.md` v2.93 (S8-13a and S8-13b took v2.91, v2.92), Handoff 1.60 (row „S34 with an entry, S35 updating and S36 as built“), `docs/codebase/` (§2.160 in `workspace-candidates.md` — §2.158 and §2.159 are S8-13a's and S8-13b's —, `README.md`, `layout.md`). Figma mapping unchanged (S36 has no frame, S34's tags stay). ARCHITECTURE unchanged (no architectural change). `TECHNICAL.md` unchanged: nothing an operator must know. CLAUDE.md unchanged: no rule across the codebase.

## 3. Self-review (CLAUDE §6.7, §6.8)

| Point | Result |
|---|---|
| Security | No token or id beyond SPEC §8.20/§8.21 in the client; the `DELETE` carries the antiforgery header as every change; the server decides who may withdraw (the client's rule only hides a button the server would refuse) |
| Privacy (PRV-04) | The profile's id is used only when the server gave it (`ownProfile`); the card shows the display name the directory shows to everyone |
| No verdict (SIG) | The card names a day and a profile name; nothing else |
| Accessibility | The update link is described by its hint; S36 opens on its title, keeps the focus inside while sending, announces its error notice; after the withdrawal the focus goes to the card's heading instead of the body, and the withdrawal is announced; axe in every spec state and in both appearances in the reflow test |
| Edge cases | Own/other profile, Reader, archived project, profile gone, a second click while the dialog is open, Escape while sending, the update form with a profile kept from an older form, another user's entry reached by its address |
| Figma | `2097:2627` compared before building (deviation 1) and the built structure compared after: same order in the title row and the card. No browser screenshot: the local E2E stack belonged to another session and no API ran locally; the reflow test renders the states in CI |

**Sorting of the review findings** (`/engineering:code-review` on the diff and an independent reviewer):

| # | Finding | Sorting |
|---|---|---|
| R1 | Leaving S34b read only progress and counts, so `changedSince` and the changed-since hint stayed stale after an assessment until the page was loaded again | **Fixed:** `leave()` takes `publication` too; spec case extended |
| R2 | In update mode for another user's entry, a profile id kept in an older form of the same candidate could still be sent (the server would refuse it with `profile-mismatch`) | **Fixed:** `profileOf()` — an update never takes a kept profile; spec case |
| R3 | A long line in the overview's doc comment | **Fixed** |
| R4 | The removal's note is left out when the profile is gone (independent reviewer, confidence ~45) | **Won't fix:** the text names the profile and no key without a name exists; a visible entry without a profile should not occur (account deletion withdraws the entries, R-AUTH-10). P4 |
| R5 | Without a profile name another Editor sees no hint why „Eintrag aktualisieren“ is missing (~35) | **Won't fix:** same reason as R4. P4 |
| R6 | `ownProfile` true with `contributorProfileId` null would show the mismatch notice (~30) | **Won't fix:** SPEC §8.20 gives the id with `ownProfile` always; the server refuses either way |
| R7 | Does the evidence tab keep `changedSince` current? (~30) | **No change needed:** it stores the whole candidate answer after each change (`candidate-evidence.ts`), and the test status answer carries `publication` |
| R8 | On S34b the title row's hint appears only when the tab is left, not after each autosave | **Follow-up** if wanted (P5): a read after each autosave would add a request per change |

## 4. Checks

| Check | Result |
|---|---|
| `npx ng test` | 1485 passed, 0 failed (137 files) |
| `npm run lint` (client) | clean |
| `npm run build:release` | complete, no warning |
| `e2e`: `npm run typecheck`, `npm run lint` | clean |
| E2E | **left to CI**: another session used the local E2E stack (owner's instruction). CI round 1: 198 of 199 passed on each of the five browser projects; the new reflow test failed at its first check on S34, because it counted the tab „Einschätzung“, which scrolls inside the tab bar at 320 px — the other S34 reflow tests pass `scrollingTabBars: true` (TESTING V356). Fixed in the test; no product change. CI round 2 (after merging `main` twice): again 1 failure per project, now axe `scrollable-region-focusable` on S36 with its error notice at 320 × 256 px: the dialog's content scrolled on its own and held nothing focusable. **Fixed in the product** as the session warning (O-S8-1, #502): one scroll for the whole panel, the actions inside it — in S36 and, because the note of a removal makes it longer, in `ConfirmDialog`; the reflow test now also checks the removal's confirmation with its note |
| .NET | no change; not run |
| `node scripts/check-invariants.mjs` | passed (TESTING v150) |
| `node scripts/check-figma-links.mjs` | 22 checked, 4 not built yet, 0 pending |
| `node scripts/check-i18n.mjs` | 0 errors (UX copy v58) |
| `node scripts/check-icons.mjs` | 0 errors |
| `reuse lint-file` on the new files (container; full `reuse lint` in CI) | compliant |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | **S8-15b:** J2 complete, keyboard only, on all five browser projects (blocked → status set → publish → the entry on S41 → update → withdraw), A11Y-02 for J2 complete; s40 compares its counts with the answer the page received and `e2e/support/directory.ts` says that J2 publishes (D6 (a)) | S8-15b |
| P2 | The row „Im Produktverzeichnis“ with the linked product and its count, and S35 step 1 after a withdrawal (S8-14b P2), need the linked product on the candidate answer | S8-21 (D5 (a)) |
| P3 | S32's row „Veröffentlichung“ still says „Nicht veröffentlicht“ for a published candidate: „Im Produktverzeichnis seit {{date}}“ has no key of its own (UX copy U178) and the project answer carries `firstPublishedAt` | A key for the owner, then a small task (or S8-21, which touches the candidate views) |
| P4 | A visible entry whose profile is gone: neither the removal's note nor the other-profile hint can name it (R4, R5) | Leave; if it can occur after the legal review (PRV-06), two keys without a name |
| P5 | The hint on the title row while S34b autosaves (R8) | Leave unless the tester asks |
| P6 | `CLAUDE.md` is at 40 169 characters on `main`, above its 40 000 (not changed here) | S8-09 (documentation session) |
| P7 | S36 for experience reports: `contribute.mine.withdraw.reportNote` | S8-18 adds it to the dialog |
| P8 | ARCHITECTURE v138's header still names TESTING v146 (S8-14b P6) | The next ARCHITECTURE version |
