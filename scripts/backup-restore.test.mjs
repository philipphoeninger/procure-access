// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

// Self-test of scripts/backup/*.sh (S6-29, R-ADM-04): the scripts run in a real shell against fake
// PostgreSQL tools, which record their calls. The real tools are exercised by the restore rehearsal
// (scripts/rehearse-restore.mjs), which needs Docker and does not run in CI.
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { chmodSync, existsSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync, utimesSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';

const scripts = join(dirname(fileURLToPath(import.meta.url)), 'backup');
const DAY_MS = 86_400_000;

/** The files of a folder without the hidden ones (the status file, a partial dump). */
const visible = (folder) => readdirSync(folder).filter((name) => !name.startsWith('.')).sort();

/** `20261123T020000Z` for a date, the stamp in a dump's file name. */
function stampOf(date) {
  return date.toISOString().replace(/[-:]/g, '').replace(/\.\d{3}Z$/, 'Z');
}

/**
 * A folder with fake tools and an empty backup folder. Each tool appends its arguments to calls.log.
 * `pg_dump` writes the file named by --file; a tool named in `failing` exits 1, and `pg_dump` then
 * leaves half a file behind, as a full disk would. `psql` answers the row query of backup.sh with
 * `histories` and `rows`. `curl` keeps its config file in curl-config.log and every mail in
 * mails.log; it answers the health check with the code in the file http-code (default 200) and exits
 * with the number in smtp-exit or https-exit (default 0).
 */
function sandbox(t, { failing = [], databaseExists = false, histories = 1, rows = 100 } = {}) {
  const root = mkdtempSync(join(tmpdir(), 'pa-backup-test-'));
  t.after(() => rmSync(root, { recursive: true, force: true }));
  const bin = join(root, 'bin');
  const backups = join(root, 'backups');
  const log = join(root, 'calls.log');
  mkdirSync(bin);
  mkdirSync(backups);

  const tool = (name, body) => {
    const file = join(bin, name);
    const fail = failing.includes(name) ? 'exit 1' : ':';
    writeFileSync(file, `#!/bin/sh\necho "${name} $*" >> "${log}"\n${body(fail)}\n`);
    chmodSync(file, 0o755);
  };
  tool('pg_dump', (fail) => `for a in "$@"; do case $a in --file=*) printf dump > "\${a#--file=}";; esac; done\n${fail}`);
  tool('pg_restore', (fail) => fail);
  tool('psql', (fail) => `${fail}\ncase "$*" in *__EFMigrationsHistory*) echo "${histories} ${rows}"; exit 0;; esac\n${databaseExists ? 'echo 1' : ':'}`);
  tool('curl', () => `
url=; for a in "$@"; do url=$a; done
config=; upload=; writeout=false
while [ $# -gt 0 ]; do
  case $1 in --config) config=$2; shift;; --upload-file) upload=$2; shift;; --write-out) writeout=true; shift;; esac
  shift
done
[ -n "$config" ] && cat "$config" >> "${root}/curl-config.log"
case $url in
  smtp://*) [ -f "${root}/smtp-exit" ] && exit "$(cat "${root}/smtp-exit")"; { cat "$upload"; echo =====; } >> "${root}/mails.log";;
  https://*) [ -f "${root}/https-exit" ] && exit "$(cat "${root}/https-exit")";;
esac
if [ "$writeout" = true ]; then
  code=$(cat "${root}/http-code" 2>/dev/null || echo 200)
  printf '%s' "$code"
  [ "$code" = 000 ] && exit 7
fi
exit 0`);
  tool('createdb', (fail) => fail);
  tool('dropdb', (fail) => fail);

  const run = (script, args = [], env = {}) =>
    spawnSync('sh', [join(scripts, script), ...args], {
      encoding: 'utf8',
      env: {
        PATH: `${bin}:${process.env.PATH}`,
        PGDATABASE: 'live',
        BACKUP_PATH: backups,
        BACKUP_RETENTION_DAYS: '14',
        BACKUP_OFFSITE: 'off',
        ...env,
      },
    });
  const calls = () => (existsSync(log) ? readFileSync(log, 'utf8').trim().split('\n') : []);
  const mails = () => (existsSync(join(root, 'mails.log')) ? readFileSync(join(root, 'mails.log'), 'utf8').split('=====\n').filter(Boolean) : []);
  const status = () => readFileSync(join(backups, '.procureaccess-status'), 'utf8').trim().split(' ')[0];
  return { backups, run, calls, root, mails, status };
}

test('backup: writes one readable dump of the whole database, for its owner only', (t) => {
  const { backups, run, calls } = sandbox(t);
  const result = run('backup.sh');
  assert.equal(result.status, 0, result.stderr);
  const files = visible(backups);
  assert.equal(files.length, 2);
  assert.match(files[0], /^procureaccess-\d{8}T\d{6}Z\.dump$/);
  assert.equal(files[1], `${files[0]}.rows`);
  assert.equal(readFileSync(join(backups, files[1]), 'utf8'), '100\n');
  assert.equal(statSync(join(backups, files[0])).mode & 0o777, 0o600);
  const dump = calls().find((call) => call.startsWith('pg_dump'));
  assert.match(dump, /--format=custom/);
  assert.doesNotMatch(dump, /--schema|--table|--exclude/, 'every schema is dumped');
  assert.ok(calls().some((call) => call.startsWith('pg_restore --list')));
});

test('backup: removes only dumps past the retention, and keeps foreign files', (t) => {
  const { backups, run } = sandbox(t);
  const now = Date.now();
  const expired = `procureaccess-${stampOf(new Date(now - 15 * DAY_MS))}.dump`;
  const kept = `procureaccess-${stampOf(new Date(now - 13 * DAY_MS))}.dump`;
  const foreign = ['procureaccess-manual.dump', 'notes.txt', `procureaccess-${stampOf(new Date(now - 15 * DAY_MS))}.txt`];
  for (const name of [expired, `${expired}.rows`, `${expired}.rejected`, kept, `${kept}.rows`, ...foreign]) {
    writeFileSync(join(backups, name), name.endsWith('.rows') ? '100\n' : 'x');
  }

  const result = run('backup.sh');

  assert.equal(result.status, 0, result.stderr);
  const files = readdirSync(backups);
  for (const name of [expired, `${expired}.rows`, `${expired}.rejected`]) {
    assert.ok(!files.includes(name), `${name} is older than 14 days`);
  }
  assert.ok(files.includes(kept) && files.includes(`${kept}.rows`), 'younger than 14 days');
  for (const name of foreign) {
    assert.ok(files.includes(name), `${name} is not a dump of this script`);
  }
});

for (const failing of ['pg_dump', 'pg_restore']) {
  test(`backup: when ${failing} fails, no new dump appears and no old dump is removed`, (t) => {
    const { backups, run } = sandbox(t, { failing: [failing] });
    const old = `procureaccess-${stampOf(new Date(Date.now() - 30 * DAY_MS))}.dump`;
    writeFileSync(join(backups, old), 'x');

    const result = run('backup.sh');

    assert.notEqual(result.status, 0);
    assert.deepEqual(visible(backups), [old]);
  });
}

for (const days of ['', '0', '014', '-1', 'abc', '10000']) {
  test(`backup: refuses the retention "${days}" before it dumps anything`, (t) => {
    const { run, calls } = sandbox(t);
    const result = run('backup.sh', [], { BACKUP_RETENTION_DAYS: days });
    assert.equal(result.status, 2);
    assert.deepEqual(calls(), []);
  });
}

/** A dump of a night before now, with the row count backup.sh wrote for it. */
function previousDump(backups, daysAgo, rows) {
  const name = `procureaccess-${stampOf(new Date(Date.now() - daysAgo * DAY_MS))}.dump`;
  writeFileSync(join(backups, name), 'x');
  writeFileSync(join(backups, `${name}.rows`), `${rows}\n`);
  return name;
}

test('backup: refuses a database without the tables of the application, writes nothing and removes nothing', (t) => {
  const { backups, run, calls, status } = sandbox(t, { histories: 0, rows: 0 });
  const old = previousDump(backups, 30, 1000);

  const result = run('backup.sh');

  assert.equal(result.status, 5);
  assert.match(result.stderr, /not migrated/);
  assert.ok(!calls().some((call) => call.startsWith('pg_dump')), 'no dump');
  assert.deepEqual(visible(backups), [old, `${old}.rows`]);
  assert.equal(status(), '5');
});

for (const [label, options, env] of [
  ['far fewer rows than the previous dump', { rows: 499 }, {}],
  ['no rows at all, also without a previous dump', { rows: 0 }, {}],
  ['fewer rows than a raised minimum', { rows: 899 }, { BACKUP_MIN_ROW_PERCENT: '90' }],
]) {
  test(`backup: refuses ${label}, keeps it apart and removes nothing`, (t) => {
    const { backups, run, status } = sandbox(t, options);
    const before = label.startsWith('no rows') ? [] : [previousDump(backups, 30, 1000)];

    const result = run('backup.sh', [], env);

    assert.equal(result.status, 4, result.stderr);
    assert.match(result.stderr, /Backup refused/);
    const files = visible(backups);
    const refused = files.filter((name) => name.endsWith('.dump.rejected'));
    assert.equal(refused.length, 1);
    assert.equal(statSync(join(backups, refused[0])).mode & 0o777, 0o600);
    for (const name of before) {
      assert.ok(files.includes(name), `${name} is past the retention, but a refused run removes nothing`);
    }
    assert.equal(files.filter((name) => name.endsWith('.dump')).length, before.length, 'the refused dump does not count');
    assert.equal(status(), '4');
  });
}

for (const [label, options, env] of [
  ['exactly half the rows of the previous dump', { rows: 500 }, {}],
  ['fewer rows with BACKUP_ACCEPT_SMALLER=yes', { rows: 10 }, { BACKUP_ACCEPT_SMALLER: 'yes' }],
  ['more rows than before', { rows: 5000 }, {}],
]) {
  test(`backup: accepts ${label}`, (t) => {
    const { backups, run, status } = sandbox(t, options);
    previousDump(backups, 1, 1000);

    const result = run('backup.sh', [], env);

    assert.equal(result.status, 0, result.stderr);
    assert.equal(visible(backups).filter((name) => name.endsWith('.dump')).length, 2);
    assert.equal(status(), '0');
  });
}

for (const [older, newer, expected] of [[100, 2000, 4], [2000, 1000, 0]]) {
  test(`backup: compares 600 rows with the newest dump (${older}, then ${newer}), not an older one`, (t) => {
    const { backups, run } = sandbox(t, { rows: 600 });
    previousDump(backups, 3, older);
    previousDump(backups, 1, newer);
    assert.equal(run('backup.sh').status, expected);
  });
}

for (const percent of ['0', '050', '101', 'abc', '5%']) {
  test(`backup: refuses the minimum row share "${percent}" before it reads the database`, (t) => {
    const { run, calls } = sandbox(t);
    const result = run('backup.sh', [], { BACKUP_MIN_ROW_PERCENT: percent });
    assert.equal(result.status, 2);
    assert.deepEqual(calls(), []);
  });
}

const OFFSITE = {
  BACKUP_OFFSITE: 's3',
  OFFSITE_S3_URL: 'https://fsn1.example.invalid/procureaccess-backups/staging/',
  OFFSITE_S3_REGION: 'fsn1',
  OFFSITE_S3_ACCESS_KEY: 'ACCESS1',
  OFFSITE_S3_SECRET_KEY: 'se"cr\\et/+1',
};

test('backup: copies the accepted dump off the host over https, with the key pair only in a private file', (t) => {
  const { backups, run, calls, root } = sandbox(t);

  const result = run('backup.sh', [], OFFSITE);

  assert.equal(result.status, 0, result.stderr);
  const dump = visible(backups).find((name) => name.endsWith('.dump'));
  const upload = calls().find((call) => call.startsWith('curl'));
  assert.ok(upload.endsWith(` https://fsn1.example.invalid/procureaccess-backups/staging/${dump}`), upload);
  assert.match(upload, /--proto =https/);
  assert.match(upload, /--aws-sigv4 aws:amz:fsn1:s3/);
  assert.match(upload, new RegExp(`--upload-file \\S+/${dump}`));
  assert.doesNotMatch(upload, /ACCESS1|se"cr/, 'no key on the command line');
  assert.equal(readFileSync(join(root, 'curl-config.log'), 'utf8'), 'user = "ACCESS1:se\\"cr\\\\et/+1"\n');
  assert.match(result.stdout, /Copied off the host/);
});

test('backup: when the copy fails, the dump stays, the retention runs and the run fails with 3', (t) => {
  const { backups, run, root, status } = sandbox(t);
  writeFileSync(join(root, 'https-exit'), '22');
  const expired = previousDump(backups, 15, 100);

  const result = run('backup.sh', [], OFFSITE);

  assert.equal(result.status, 3);
  assert.match(result.stderr, /off-host copy .* failed/);
  const files = visible(backups);
  assert.equal(files.filter((name) => name.endsWith('.dump')).length, 1);
  assert.ok(!files.includes(expired), 'the retention ran');
  assert.equal(status(), '3');
});

for (const [label, env] of [
  ['an http address', { OFFSITE_S3_URL: 'http://fsn1.example.invalid/bucket' }],
  ['an address without a bucket', { OFFSITE_S3_URL: 'https://fsn1.example.invalid' }],
  ['a missing secret', { OFFSITE_S3_SECRET_KEY: '' }],
  ['a region with a slash', { OFFSITE_S3_REGION: 'fsn1/x' }],
]) {
  test(`offsite: refuses ${label} and sends nothing`, (t) => {
    const { backups, run, calls } = sandbox(t);
    const dump = join(backups, 'procureaccess-20261123T020000Z.dump');
    writeFileSync(dump, 'x');
    const result = run('offsite.sh', [dump], { ...OFFSITE, ...env });
    assert.equal(result.status, 2);
    assert.ok(!calls().some((call) => call.startsWith('curl')));
  });
}

const MAIL = {
  ALERT_EMAIL_TO: 'ops@example.invalid,second@example.invalid',
  EMAIL_FROM: 'staging@example.invalid',
  SMTP_HOST: 'smtp.example.invalid',
  SMTP_PORT: '587',
  SMTP_USERNAME: 'relay',
  SMTP_PASSWORD: 'token-123',
  APP_BASE_URL: 'https://staging.example.invalid',
};

/** Runs a script with standard input. */
function runWithInput({ root, backups }, script, args, env, input) {
  return spawnSync('sh', [join(scripts, script), ...args], {
    encoding: 'utf8',
    input,
    env: { PATH: `${join(root, 'bin')}:${process.env.PATH}`, BACKUP_PATH: backups, ...env },
  });
}

test('alert: sends one mail with STARTTLS required, the sign-in only in a private file', (t) => {
  const box = sandbox(t);

  const result = runWithInput(box, 'alert.sh', ['Backup problem: refused'], MAIL, 'What happened.\n');

  assert.equal(result.status, 0, result.stderr);
  const send = box.calls().find((call) => call.startsWith('curl'));
  assert.match(send, /--ssl-reqd/);
  assert.match(send, /--proto =smtp/);
  assert.match(send, /--mail-from staging@example\.invalid/);
  assert.ok(send.endsWith(' smtp://smtp.example.invalid:587/example.invalid'), send);
  assert.doesNotMatch(send, /token-123|ops@/, 'no password and no recipient on the command line');
  assert.equal(
    readFileSync(join(box.root, 'curl-config.log'), 'utf8'),
    'user = "relay:token-123"\nmail-rcpt = "ops@example.invalid"\nmail-rcpt = "second@example.invalid"\n',
  );
  const [mail] = box.mails();
  assert.match(mail, /^From: ProcureAccess operations <staging@example\.invalid>$/m);
  assert.match(mail, /^To: ops@example\.invalid, second@example\.invalid$/m);
  assert.match(mail, /^Subject: \[https:\/\/staging\.example\.invalid\] Backup problem: refused$/m);
  assert.match(mail, /\n\nWhat happened\.\n/);
});

for (const [label, env] of [
  ['a recipient that is no address', { ALERT_EMAIL_TO: 'ops@example.invalid,nobody' }],
  ['a sender with a header of its own', { EMAIL_FROM: 'staging@example.invalid\nBcc: x@example.invalid' }],
  ['no recipient', { ALERT_EMAIL_TO: '' }],
  ['no password', { SMTP_PASSWORD: '' }],
  ['a host with a path', { SMTP_HOST: 'smtp.example.invalid/x' }],
]) {
  test(`alert: refuses ${label} and sends nothing`, (t) => {
    const box = sandbox(t);
    const result = runWithInput(box, 'alert.sh', ['Subject'], { ...MAIL, ...env }, 'Body\n');
    assert.equal(result.status, 2);
    assert.ok(!box.calls().some((call) => call.startsWith('curl')));
  });
}

test('alert: --check sends nothing and answers whether the settings are complete', (t) => {
  const box = sandbox(t);
  assert.equal(runWithInput(box, 'alert.sh', ['--check'], MAIL, '').status, 0);
  assert.equal(runWithInput(box, 'alert.sh', ['--check'], { ...MAIL, ALERT_EMAIL_TO: '' }, '').status, 2);
  assert.deepEqual(box.calls(), []);
});

/** One round of the watch; the state stays in the sandbox between rounds. Returns the subjects sent. */
function watchRound(box, { httpCode = '200', smtpExit, startedSecondsAgo = 7200 } = {}) {
  const state = join(box.root, 'watch-state');
  mkdirSync(state, { recursive: true });
  if (!existsSync(join(state, 'started'))) {
    writeFileSync(join(state, 'started'), `${Math.floor(Date.now() / 1000) - startedSecondsAgo}\n`);
  }
  writeFileSync(join(box.root, 'http-code'), httpCode);
  rmSync(join(box.root, 'smtp-exit'), { force: true });
  if (smtpExit !== undefined) writeFileSync(join(box.root, 'smtp-exit'), String(smtpExit));
  const result = runWithInput(box, 'watch.sh', ['once'], { ...MAIL, WATCH_STATE_DIR: state, WATCH_INTERVAL_SECONDS: '300' }, '');
  assert.equal(result.status, 0, result.stderr);
  return box.mails().map((mail) => /^Subject: \[[^\]]*\] (.*)$/m.exec(mail)[1]);
}

/** A sandbox whose backup is well: a fresh dump and a successful last run. */
function wellBackedUp(t) {
  const box = sandbox(t);
  previousDump(box.backups, 0, 100);
  writeFileSync(join(box.backups, '.procureaccess-status'), `0 ${Math.floor(Date.now() / 1000)}\n`);
  return box;
}

test('watch: alerts once after three failed readiness checks, and once when the API is ready again', (t) => {
  const box = wellBackedUp(t);
  assert.deepEqual(watchRound(box, { httpCode: '503' }), []);
  assert.deepEqual(watchRound(box, { httpCode: '000' }), []);
  assert.deepEqual(watchRound(box, { httpCode: '503' }), ['API not ready']);
  assert.deepEqual(watchRound(box, { httpCode: '503' }), ['API not ready'], 'no second mail while it stays down');
  assert.deepEqual(watchRound(box, { httpCode: '200' }), ['API not ready', 'API ready again']);
  assert.deepEqual(watchRound(box, { httpCode: '200' }), ['API not ready', 'API ready again']);
});

test('watch: a 429 neither counts as a failure nor ends a series of failures', (t) => {
  const box = wellBackedUp(t);
  watchRound(box, { httpCode: '503' });
  watchRound(box, { httpCode: '429' });
  assert.deepEqual(watchRound(box, { httpCode: '503' }), []);
  assert.deepEqual(watchRound(box, { httpCode: '503' }), ['API not ready']);
});

test('watch: a mail that could not be sent is sent in the next round', (t) => {
  const box = wellBackedUp(t);
  for (let i = 0; i < 3; i += 1) watchRound(box, { httpCode: '503', smtpExit: 67 });
  assert.deepEqual(box.mails(), []);
  assert.deepEqual(watchRound(box, { httpCode: '503' }), ['API not ready']);
});

for (const [code, reason] of [['3', 'copy-failed'], ['4', 'refused'], ['5', 'not-migrated'], ['1', 'failed-1']]) {
  test(`watch: reports a backup that ended with ${code} as "${reason}", and its recovery`, (t) => {
    const box = wellBackedUp(t);
    writeFileSync(join(box.backups, '.procureaccess-status'), `${code} 0\n`);
    assert.deepEqual(watchRound(box), [`Backup problem: ${reason}`]);
    assert.deepEqual(watchRound(box), [`Backup problem: ${reason}`], 'once');
    writeFileSync(join(box.backups, '.procureaccess-status'), '0 0\n');
    assert.deepEqual(watchRound(box), [`Backup problem: ${reason}`, 'Backup OK again']);
  });
}

test('watch: a missing dump is reported, but not in the first hour after the start', (t) => {
  const box = sandbox(t);
  const old = join(box.backups, previousDump(box.backups, 2, 100));
  utimesSync(old, new Date(Date.now() - 2 * DAY_MS), new Date(Date.now() - 2 * DAY_MS));
  assert.deepEqual(watchRound(box, { startedSecondsAgo: 600 }), [], 'still catching up');
  writeFileSync(join(box.root, 'watch-state', 'started'), `${Math.floor(Date.now() / 1000) - 7200}\n`);
  assert.deepEqual(watchRound(box), ['Backup problem: missing']);
  assert.match(box.mails()[0], /No dump is younger than 25 hours/);
});

test('watch: refuses to start without a complete mail setting', (t) => {
  const box = sandbox(t);
  const result = runWithInput(box, 'watch.sh', [], { ...MAIL, SMTP_USERNAME: '', WATCH_STATE_DIR: join(box.root, 's') }, '');
  assert.equal(result.status, 2);
  assert.match(result.stderr, /SMTP_USERNAME is not set/);
});

test('restore: creates the new database and restores into it', (t) => {
  const { backups, run, calls } = sandbox(t);
  const dump = join(backups, 'd.dump');
  writeFileSync(dump, 'x');

  const result = run('restore.sh', [dump, 'procureaccess_restored']);

  assert.equal(result.status, 0, result.stderr);
  assert.ok(calls().some((call) => call.startsWith('createdb') && call.endsWith('procureaccess_restored')));
  const restore = calls().find((call) => call.includes('--dbname=procureaccess_restored'));
  assert.match(restore, /--single-transaction/);
  assert.ok(!calls().some((call) => call.startsWith('dropdb')));
});

test('restore: refuses a database that exists and changes nothing', (t) => {
  const { backups, run, calls } = sandbox(t, { databaseExists: true });
  const dump = join(backups, 'd.dump');
  writeFileSync(dump, 'x');

  const result = run('restore.sh', [dump, 'live']);

  assert.equal(result.status, 1);
  assert.match(result.stderr, /already exists/);
  for (const tool of ['createdb', 'dropdb', 'pg_restore --dbname']) {
    assert.ok(!calls().some((call) => call.startsWith(tool)), `${tool} must not run`);
  }
});

for (const name of ['', 'Live', '1db', 'a-b', "x'; DROP DATABASE live; --", 'a'.repeat(64)]) {
  test(`restore: refuses the database name "${name.slice(0, 30)}"`, (t) => {
    const { backups, run, calls } = sandbox(t);
    const dump = join(backups, 'd.dump');
    writeFileSync(dump, 'x');
    const result = run('restore.sh', [dump, name]);
    assert.equal(result.status, 2);
    assert.deepEqual(calls(), []);
  });
}

test('restore: a failed restore removes only the database it created', (t) => {
  const { backups, run, calls, root } = sandbox(t);
  const dump = join(backups, 'd.dump');
  writeFileSync(dump, 'x');
  // pg_restore reads the dump (--list) and fails on the restore itself.
  const fake = join(root, 'bin', 'pg_restore');
  writeFileSync(fake, `${readFileSync(fake, 'utf8')}\ncase "$1" in --dbname=*) exit 1;; esac\n`);

  const result = run('restore.sh', [dump, 'procureaccess_restored']);

  assert.notEqual(result.status, 0);
  const drops = calls().filter((call) => call.startsWith('dropdb'));
  assert.equal(drops.length, 1);
  assert.ok(drops[0].endsWith('procureaccess_restored'));
});

test('restore: when createdb fails, it drops nothing', (t) => {
  const { backups, run, calls } = sandbox(t, { failing: ['createdb'] });
  const dump = join(backups, 'd.dump');
  writeFileSync(dump, 'x');

  const result = run('restore.sh', [dump, 'procureaccess_restored']);

  assert.notEqual(result.status, 0);
  assert.ok(!calls().some((call) => call.startsWith('dropdb')));
});

test('restore: refuses a missing dump', (t) => {
  const { backups, run, calls } = sandbox(t);
  const result = run('restore.sh', [join(backups, 'missing.dump'), 'procureaccess_restored']);
  assert.equal(result.status, 2);
  assert.deepEqual(calls(), []);
});

for (const [time, now, expected] of [
  ['02:00', Date.UTC(2026, 10, 23, 1, 0, 0) / 1000, 3600],
  ['02:00', Date.UTC(2026, 10, 23, 3, 0, 0) / 1000, 23 * 3600],
  ['02:00', Date.UTC(2026, 10, 23, 2, 0, 0) / 1000, 86400],
  ['00:00', Date.UTC(2026, 10, 23, 23, 59, 0) / 1000, 60],
  ['08:09', Date.UTC(2026, 10, 23, 8, 0, 0) / 1000, 540],
]) {
  test(`schedule: from ${new Date(now * 1000).toISOString()} to the next ${time} is ${expected} s`, (t) => {
    const { run } = sandbox(t);
    const result = run('schedule.sh', ['seconds-until', String(now)], { BACKUP_TIME_UTC: time });
    assert.equal(result.status, 0, result.stderr);
    assert.equal(result.stdout.trim(), String(expected));
  });
}

/** Runs the schedule for a moment, then stops it as `docker stop` does. */
function runScheduleBriefly({ backups, root, calls }, env = {}) {
  const result = spawnSync('sh', [join(scripts, 'schedule.sh')], {
    encoding: 'utf8',
    timeout: 1500,
    killSignal: 'SIGTERM',
    env: {
      PATH: `${join(root, 'bin')}:${process.env.PATH}`,
      PGDATABASE: 'live',
      BACKUP_PATH: backups,
      BACKUP_RETENTION_DAYS: '14',
      BACKUP_OFFSITE: 'off',
      ...env,
    },
  });
  return { result, dumps: calls().filter((call) => call.startsWith('pg_dump')).length };
}

test('schedule: catches up at the start when no dump is younger than a day, and stops on SIGTERM', (t) => {
  const box = sandbox(t);
  const old = join(box.backups, `procureaccess-${stampOf(new Date(Date.now() - 2 * DAY_MS))}.dump`);
  writeFileSync(old, 'x');
  utimesSync(old, new Date(Date.now() - 2 * DAY_MS), new Date(Date.now() - 2 * DAY_MS));

  const { result, dumps } = runScheduleBriefly(box);

  assert.equal(dumps, 1);
  assert.equal(result.status, 143);
});

test('schedule: a restart with a dump younger than a day does not dump again', (t) => {
  const box = sandbox(t);
  writeFileSync(join(box.backups, `procureaccess-${stampOf(new Date())}.dump`), 'x');

  const { result, dumps } = runScheduleBriefly(box);

  assert.equal(dumps, 0);
  assert.equal(result.status, 143);
});

test('schedule: at the start it tries again while the database is not migrated, at most six times', (t) => {
  const box = sandbox(t, { histories: 0, rows: 0 });

  const { result } = runScheduleBriefly(box, { BACKUP_CATCH_UP_RETRY_SECONDS: '0' });

  assert.equal(box.calls().filter((call) => call.startsWith('psql')).length, 6);
  assert.equal(result.status, 143, 'then it waits for the night');
});

test('schedule: a refused catch-up is not repeated before the night', (t) => {
  const box = sandbox(t, { rows: 0 });

  runScheduleBriefly(box, { BACKUP_CATCH_UP_RETRY_SECONDS: '0' });

  assert.equal(box.calls().filter((call) => call.startsWith('pg_dump')).length, 1);
});

test('schedule: refuses a retry interval that is not a number of seconds', (t) => {
  const { run } = sandbox(t);
  const result = run('schedule.sh', ['seconds-until', '0'], { BACKUP_CATCH_UP_RETRY_SECONDS: '10m' });
  assert.equal(result.status, 2);
});

for (const time of ['24:00', '2:00', '02:60', 'nachts']) {
  test(`schedule: refuses the time "${time}"`, (t) => {
    const { run } = sandbox(t);
    const result = run('schedule.sh', ['seconds-until', '0'], { BACKUP_TIME_UTC: time });
    assert.equal(result.status, 2);
  });
}
