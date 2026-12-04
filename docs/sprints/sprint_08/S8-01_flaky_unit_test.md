# S8-01 — The cause of the flaky unit test

> **Sprint:** 08 · **Task:** S8-01 (0.5 points) · **Issues:** #498 (TECH_DEBT_v7 §3.4)
> **Requirements / invariants:** R-MET-01 (the usage events never stop the API); every unit test stays green; no invariant flipped, no new TESTING version
> **Status:** done — pull request open (2026-12-04)
> **Scope:** exactly the row of S8-01. One test file changed; no product code, no EF migration, no new dependency, no lock-file change.
> **Owner decisions:** none

## 0. Plan (written before the code)

- **Starting point:** `main` at 2ad38e0 (sprint 08 prepared).
- **Cause found before the plan (§1):** the test double, not the writer. `FakeUsageEventStore.WriteAsync` announced a call to `NextCallAsync` before it had put the batch into `Stored`.
- **File:** `tests/ProcureAccess.Tests.Unit/Analytics/UsageEventTestDoubles.cs` only: the fake announces a call once its effect on the fake is complete. No test body and no line of `UsageEventBackgroundWriter` changes; no sleep, no retry, no skipped test.
- **Tests:** the widened race window (a diagnostic sleep, never committed) fails before the fix and passes after it; 20 consecutive runs of the unit suite.
- **Invariants:** none activated. **Migration:** none. **Figma:** no screen. **E2E:** not touched, left to CI.
- **One session:** yes.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | S7-16 (open point 2) recorded the symptom: `harness.Store.Stored` empty where `["next"]` was expected; 3 failures in 5 runs of the unit suite, never in CI | The failing assertion is the first one after the second `NextCallAsync()`; the `Error` log count and `ExecuteTask` were not involved |
| F2 | `FakeUsageEventStore.WriteAsync` wrote the call into its `_calls` channel first and filled `Stored` only after the outcome check (`UsageEventTestDoubles.cs`, lines 96 – 115 on `main`) | Between the two, a test woken by `NextCallAsync` sees a call whose batch is not stored yet |
| F3 | The queue's channel (`UsageEventQueue`, `BoundedChannelOptions` without `AllowSynchronousContinuations`) resumes the waiting loop on a pool thread when the test calls `Enqueue`. The `_calls` channel resumes the test on a pool thread as well | A store call started by `Enqueue` runs concurrently with the test's assertions: a real race, with a window of a few instructions |
| F4 | A store call started by `harness.Clock.Advance(…)` runs inline: `FakeTimeProvider` fires the timer on the test thread, and `Task.Delay` continues the loop there, so the call and its `Stored` entry are finished before `Advance` returns | `Write_DatabaseNotReached_TriesTheSameBatchAgainAfterRetryDelay` and `Write_QueueFullDuringOutage_…` never raced |
| F5 | Sibling with the same pattern: `Write_InsertSentAndFailed_DoesNotStoreTheBatchAgain`, whose second call is also started by `Enqueue` and asserts `Stored` right after it | Same race, so far without a reported failure |
| F6 | The first call's `LogError` (the dropped batch) runs on the loop thread before the loop takes the next event, so it is logged before the second call is announced | Not a race; the hypothesis "the error is logged after the first `NextCallAsync`" of #498 does not hold for the assertion that failed |
| F7 | Neither a shared static nor the test order is involved: every test builds its own harness (queue, fake clock, fake store, two logger substitutes); the writer has no static state. The fake clock only takes part through F4, which protects the other tests | The other hypotheses of the task are ruled out |
| F8 | No natural reproduction on this machine today (8 cores): 8 runs of the unit suite, 9 runs with three suites in parallel, 150 runs of the two writer test classes with 12 busy-loop processes beside them — all green | Why S7-16 saw 3 in 5 is not established (machine load during that session is likely); the cause rests on F1 – F3 and the widened window below |

**The widened window.** A temporary `Thread.Sleep(200)` right after the `TryWrite` in the fake (not committed), run on the two writer test classes (13 tests):

```
UsageEventBackgroundWriterTests.Write_StoreThrowsUnexpectedly_DropsThatBatchAndKeepsRunning [FAIL]
  Shouldly.ShouldAssertException : harness.Store.Stored.Select(e => e.Dimension1)
      should be
  ["next"]
      but was (case sensitive comparison)
  []
UsageEventBackgroundWriterTests.Write_InsertSentAndFailed_DoesNotStoreTheBatchAgain [FAIL]
  (same message)
Total: 13, Errors: 0, Failed: 2
```

The message is the one S7-16 recorded, and the two failing tests are exactly the ones F3 and F5 name.

**Verdict:** the test was wrong — more precisely its test double. The writer stores the batch correctly; the product has no defect, so there is no product test that fails before the fix.

## 2. Changes

`FakeUsageEventStore.WriteAsync` (`tests/ProcureAccess.Tests.Unit/Analytics/UsageEventTestDoubles.cs`) builds the call record first and writes it into `_calls` only when the call's effect on the fake is complete:

- **first call throws** (`FirstCallThrows`): announced, then thrown;
- **never answers** (`NeverAnswers`): announced, then waits until it is cancelled;
- **otherwise:** the outcome is taken, a `Written` batch is put into `Stored`, then the call is announced and the result returned.

The record keeps the clock's time at the start of the call, so `StoreCall.At` is unchanged. The summary of `NextCallAsync` says what it guarantees now and what it does not: what the writer does *after* the store call (the `Error` log of a `Failed` insert, the recovery `Warning`, the dropped count) is not covered, and the tests that assert it keep waiting for it with `WaitUntilAsync` (F6 and the existing tests). No test body changes.

**Documents:** `docs/codebase/quality.md` §2.144, and in `docs/codebase/README.md` the row of `quality.md`, the summary sentence and the row of §2.144. `TECH_DEBT` keeps its v7 entry for #498 until the review at the end of the sprint (process step 14). `layout.md`, `TECHNICAL.md` and `CLAUDE.md` are not affected (no new file, nothing an operator does, no rule across the codebase).

## 3. Self-review (CLAUDE §6.7, §6.8)

| Point | Result |
|---|---|
| Correctness | Each path of `WriteAsync` announces the call exactly once: the throwing path throws after it, the `NeverAnswers` path only ends with the cancellation's exception, the normal path announces just before its return. `CallCount` still counts at the start, so `CriteriaListShown_DatabaseNeverAnswers_ReturnsWithoutWaiting` and the `CallCount` checks after `Advance` see the same values as before |
| The fixed race, with the window widened again | `Thread.Sleep(200)` at the start of `WriteAsync` and right after each of the three announcements (not committed): 13 of 13 green |
| No sleep, retry or skip | None added. The existing `WaitUntilAsync` (polls a condition every 10 ms for a log entry written after the store call) is unchanged |
| Security, N+1, a11y | Not applicable (test double only) |
| Review (`/engineering:code-review` on the diff) | No correctness, security or performance finding: `Stored` is filled before the channel write, which orders it for the test thread that reads the call. One readability point: the second sentence of the new code comment was hard to read — reworded (fix; comment only, the writer test classes rerun green) |
| Sorting of the findings | Fix: the comment wording. Won't fix: none. Follow-up: none; see §5 for what stays open |

## 4. Checks

| Check | Result |
|---|---|
| Before the fix, widened window (§1) | 2 of 13 failed, with the S7-16 message |
| After the fix, widened windows (§3) | 13 of 13 passed |
| `dotnet build tests/ProcureAccess.Tests.Unit` | 0 warnings, 0 errors |
| `dotnet format … --verify-no-changes` on the changed file | clean |
| **20 consecutive runs of the unit suite** (`dotnet test --project tests/ProcureAccess.Tests.Unit --no-build`, one after the other) | **20 of 20 green**, each 1177 passed, 0 failed, 0 skipped (list below) |
| `node scripts/check-invariants.mjs` | Invariant gate passed |
| `node scripts/check-figma-links.mjs` | 21 checked, 5 not built yet, 0 pending |
| `node scripts/check-i18n.mjs` | 0 errors |
| `reuse lint` (Docker image `fsfe/reuse:latest`) | compliant, 2034 / 2034 files |
| Architecture, integration and E2E tests | not run: no product code changed; CI runs them |

The 20 consecutive runs after the fix (one build, then `dotnet test --project tests/ProcureAccess.Tests.Unit --no-build` 20 times in a row, 2026-12-04):

```
run 1: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
run 2: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
run 3: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
run 4: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
run 5: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
run 6: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
run 7: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
run 8: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
run 9: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
run 10: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
run 11: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
run 12: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
run 13: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
run 14: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
run 15: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
run 16: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
run 17: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
run 18: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
run 19: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
run 20: exit 0  total: 1177  failed: 0  succeeded: 1177  skipped: 0
```

Because the race did not show on this machine before the fix either (F8), these 20 runs show that nothing broke; the widened windows (§1, §3) show that the race is gone.

## 5. Open points

1. **Why S7-16 saw 3 failures in 5 and CI none** is not established. The window is a few instructions wide, and this machine did not hit it in about 170 loaded runs. The cause is shown by the symptom, the code and the widened window, not by a natural reproduction. Should the test fail again, the failing assertion now tells whether it is this race (it cannot be any more) or something new.
2. **#498 can be closed** with this pull request (the sprint row asks for it); its TECH_DEBT_v7 §3.4 row goes with `TECH_DEBT_v8` at the end of the sprint.
