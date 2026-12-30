// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';

import { AppSettings } from '@app/core/settings/app-settings';

/** The note's text; its link is the key with `.link`. */
export type AdviceNoteKey = 'directory.empty.werteit' | 'projects.detail.noResults.werteit';

/**
 * pa-advice-note · the advice note of the project WERTE.IT (R-ADV-01; Handoff §5.3 „Step 7“, no
 * frame): one paragraph with its link, not a `pa-notice`. The screen shows it only below an empty
 * result — S40 and S32's dialog „Produkt aus dem Verzeichnis übernehmen“; the note itself renders
 * nothing while 🔧 `Contact:Advice` is empty. A web address opens in a new tab and says so
 * (`common.newTab`), a `mailto:` address opens the mail program.
 *
 * @spec docs/SPEC_v*.md R-ADV-01, §8.39; docs/design_handoff_procureaccess_v1.md §5.3
 */
@Component({
  selector: 'pa-advice-note',
  imports: [TranslatePipe],
  template: `
    @if (url(); as url) {
      <p class="pa-advice-note">
        {{ textKey() | translate }}
        @if (isWeb()) {
          <a class="pa-advice-note__link" [href]="url" target="_blank" rel="noopener noreferrer"
            >{{ linkKey() | translate }}&ngsp;<span class="cdk-visually-hidden">{{ 'common.newTab' | translate }}</span></a
          >
        } @else {
          <a class="pa-advice-note__link" [href]="url">{{ linkKey() | translate }}</a>
        }
      </p>
    }
  `,
  styles: `
    // No box of its own: hidden, it leaves no gap in the flex column around it
    :host {
      display: contents;
    }

    .pa-advice-note {
      margin: 0;
      font: var(--mat-sys-body-medium);
    }

    // A target of 48 px on its own line (Handoff §2.2)
    .pa-advice-note__link {
      display: flex;
      align-items: center;
      inline-size: fit-content;
      min-block-size: 3rem;
    }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AdviceNote {
  readonly textKey = input.required<AdviceNoteKey>();

  protected readonly url = inject(AppSettings).adviceUrl;
  protected readonly isWeb = computed(() => this.url()?.startsWith('mailto:') === false);
  protected readonly linkKey = computed(() => `${this.textKey()}.link`);
}
