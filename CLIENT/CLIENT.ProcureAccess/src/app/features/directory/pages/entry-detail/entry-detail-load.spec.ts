// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { HttpErrorResponse } from '@angular/common/http';
import { firstValueFrom, throwError } from 'rxjs';

import { DirectoryApiService } from '../../services/api/directory-api.service';
import { entryDetail } from '../../testing/product-page-fixtures';
import { loadEntryDetail, versionParam } from './entry-detail-load';

describe('versionParam (S42 `?fassung=`)', () => {
  it('is null without the parameter and a whole number from 1 with it', () => {
    expect(versionParam(null)).toBeNull();
    expect(versionParam('1')).toBe(1);
    expect(versionParam('12')).toBe(12);
  });

  it('is invalid for anything else, which the server would refuse (400)', () => {
    for (const value of ['', '0', '01', '-1', '1.5', 'abc', ' 1', '1e3', '9999999999']) {
      expect(versionParam(value)).toBe('invalid');
    }
  });
});

describe('loadEntryDetail (S42 resolver)', () => {
  const detail = entryDetail();

  it('reads the version asked for, public without a list', async () => {
    const entry = vi.fn().mockResolvedValue(detail);
    const view = await loadEntryDetail({ entry } as unknown as DirectoryApiService, 'e-1', 2, null, vi.fn());

    expect(view).toEqual({ kind: 'entry', detail });
    expect(entry).toHaveBeenCalledWith('e-1', 2, null, true, false);
  });

  it('reads the public view past the browser cache when signed in, also after a failed comparison (TD-117)', async () => {
    const entry = vi.fn((_: string, __: number | null, list?: string | null) =>
      list ? firstValueFrom(throwError(() => new HttpErrorResponse({ status: 404 }))) : Promise.resolve(detail),
    );

    await loadEntryDetail({ entry } as unknown as DirectoryApiService, 'e-1', null, null, vi.fn(), true);
    await loadEntryDetail({ entry } as unknown as DirectoryApiService, 'e-1', null, 'list-1', vi.fn(), true);

    expect(entry.mock.calls).toEqual([
      ['e-1', null, null, true, true],
      ['e-1', null, 'list-1'],
      ['e-1', null, null, true, true],
    ]);
  });

  it('is „not found“ for 404 and 400, the server’s failure for anything else', async () => {
    for (const [status, kind] of [
      [404, 'notFound'],
      [400, 'notFound'],
      [503, 'server'],
      [0, 'server'],
    ] as const) {
      const entry = vi.fn().mockRejectedValue(new HttpErrorResponse({ status }));
      await expect(loadEntryDetail({ entry } as unknown as DirectoryApiService, 'e-1', null, null, vi.fn())).resolves.toEqual({ kind });
    }
  });

  it('falls back to the public view when the comparison fails and forgets the list only then', async () => {
    const entry = vi.fn((_: string, __: number | null, list?: string | null) =>
      list ? firstValueFrom(throwError(() => new HttpErrorResponse({ status: 404 }))) : Promise.resolve(detail),
    );
    const forget = vi.fn();

    await expect(loadEntryDetail({ entry } as unknown as DirectoryApiService, 'e-1', null, 'list-1', forget)).resolves.toEqual({
      kind: 'entry',
      detail,
    });
    expect(forget).toHaveBeenCalledOnce();
  });
});
