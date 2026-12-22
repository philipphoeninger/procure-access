// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { DOCUMENT, NgTemplateOutlet } from '@angular/common';
import { afterNextRender, ChangeDetectionStrategy, Component, computed, ElementRef, inject, Injector, input, OnInit, signal, viewChild } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { ErrorStateMatcher } from '@angular/material/core';
import { MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatRadioModule } from '@angular/material/radio';
import { MatSelectModule } from '@angular/material/select';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { ErrorSummaryItem, TextKey } from '@app/core/errors/error-summary-item';
import { EVIDENCE_LIMITS, TEST_PROCEDURES } from '@app/features/workspace/models/candidates';
import { EvidenceCard, EvidenceField, KindChoice } from '@app/features/workspace/pages/candidate-detail/evidence/evidence-card';
import { injectWideLayout } from '@app/layout/shell/wide-layout';
import { ConfirmDialog } from '@app/shared/components/confirm-dialog/confirm-dialog';
import { ErrorSummary } from '@app/shared/components/error-summary/error-summary';
import { formatGermanDate } from '@app/shared/date/german-date';
import { pluralKey } from '@app/shared/pipes/translate-plural.pipe';

import { TestedChoice, VendorDraft } from '../vendor-draft';

/** The fields of an S55 card, in the order of S34a without its private note (U56). */
type CardField = Exclude<EvidenceField, 'qualificationNote'>;
const CARD_FIELDS: readonly CardField[] = ['kind', 'otherName', 'testedBy', 'testDate', 'testedVersion', 'evidenceUrl'];

/** The labels of S55 (UX copy §5.13); the name of „Andere Prüfung“ is S34a's (`vendor.step2.testType` note). */
const LABELS: Readonly<Record<CardField, string>> = {
  kind: 'vendor.step2.testType',
  otherName: 'candidate.evidence.testType.otherName',
  testedBy: 'vendor.step2.testedBy',
  testDate: 'vendor.step2.date',
  testedVersion: 'vendor.step2.version',
  evidenceUrl: 'vendor.step2.url',
};

const LIMITS: Readonly<Partial<Record<CardField, number>>> = {
  otherName: EVIDENCE_LIMITS.otherTestTypeName,
  testedBy: EVIDENCE_LIMITS.testedBy,
  testedVersion: EVIDENCE_LIMITS.testedVersion,
  evidenceUrl: EVIDENCE_LIMITS.evidenceUrl,
};

/**
 * Step 2 „Prüfung“ of S55 (SPEC R-VEN-03; Handoff §5.1 S55; Figma S55-2 `2145:4312`):
 *
 * - „Wurde das Produkt auf Barrierefreiheit geprüft?“ with „Ja“ and „Nein“ in an outlined box —
 *   no „Nicht bekannt“ on the vendor side (SIG-03); required.
 * - With „Ja“ the rule `vendor.step2.rule`, then one card per evidence as in S34a (H3
 *   „Prüfnachweis n: Art“), whose form model and checks it shares (`EvidenceCard`): „Art der
 *   Prüfung“ (the catalog procedures, „Andere Prüfung“ with its name, „Eigene Prüfung ohne festes
 *   Verfahren“), „Prüfende Stelle“ with its hint, the date `TT.MM.JJJJ` with `common.date.hint`, not
 *   in the future (a text field as S34a, owner decision S6-17 D6 (a)), version and link
 *   optional. No private note. Each procedure once (`candidate.evidence.list.duplicate`).
 * - „Weiteren Prüfnachweis hinzufügen“ adds a card and moves the focus to its „Art der Prüfung“;
 *   „Prüfnachweis n entfernen“ shows while there is more than one card, so „Ja“ always keeps one.
 *   At the server's 🔧 limit of evidences (SPEC §7.2, 20) the add button is not offered until a
 *   card is removed (UX copy U271; S9-06, TD-122).
 * - Leaving „Ja“ with typed evidences asks first with S34a's dialog; „Abbrechen“ keeps „Ja“.
 *
 * Every card is checked on „Weiter“ ({@link check}); a blank card is not skipped as in S34a,
 * because „Ja“ needs at least one evidence (PUB-02).
 *
 * @spec docs/SPEC_v2.md R-VEN-03, §8.26; docs/design_handoff_procureaccess_v1.md §5.1 (S55)
 * @invariants SIG-03, API-02, A11Y-01
 */
@Component({
  selector: 'pa-vendor-test-step',
  imports: [ErrorSummary, MatButtonModule, NgTemplateOutlet, MatFormFieldModule, MatInputModule, MatRadioModule, MatSelectModule, ReactiveFormsModule, TranslatePipe],
  templateUrl: './vendor-test-step.html',
  styleUrl: './vendor-step.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class VendorTestStep implements OnInit {
  private readonly translate = inject(TranslateService);
  private readonly dialog = inject(MatDialog);
  private readonly announcer = inject(A11yAnnouncerService);
  private readonly document = inject(DOCUMENT);
  private readonly injector = inject(Injector);

  readonly draft = input.required<VendorDraft>();

  protected readonly choices: readonly { value: TestedChoice; key: string }[] = [
    { value: 'yes', key: 'common.yes' },
    { value: 'no', key: 'common.no' },
  ];
  /** Whether another evidence may be added: not at the server's limit (SPEC §7.2). */
  protected readonly canAdd = computed(() => {
    const max = this.draft().maxEvidences();
    return max === null || this.draft().cards().length < max;
  });
  protected readonly procedures = TEST_PROCEDURES;
  protected readonly labels = LABELS;
  /** From 600 px a long label floats in its field; below it stands above (#586). */
  protected readonly wideLayout = injectWideLayout();
  /** `common.date.hint`'s example: the server's today, the latest day the field accepts (TD-116). */
  protected readonly dateExample = computed(() => formatGermanDate(this.draft().today()));
  protected readonly summary = signal<ErrorSummaryItem[]>([]);
  protected readonly testedError = signal<TextKey | null>(null);
  /** The status the cards follow: „Nein“ only once the removal of typed evidences is confirmed. */
  protected readonly shownTested = signal<TestedChoice | null>(null);
  /** The cards the last „Weiter“ checked: a card added since shows no error until the next one. */
  private readonly checked = signal<ReadonlySet<EvidenceCard>>(new Set());
  private readonly addButton = viewChild<ElementRef<HTMLButtonElement>>('addButton');
  private readonly matchers = new WeakMap<EvidenceCard, ErrorStateMatcher>();

  protected readonly ids = {
    tested: 'pa-vendor-tested',
    testedError: 'pa-vendor-tested-error',
    rule: 'pa-vendor-rule',
  };

  ngOnInit(): void {
    this.shownTested.set(this.draft().tested.value);
  }

  protected testedId(choice: TestedChoice): string {
    return `${this.ids.tested}-${choice}`;
  }

  protected fieldId(card: EvidenceCard, field: CardField): string {
    return `pa-evidence-${card.key}-${field}`;
  }

  protected headingId(card: EvidenceCard): string {
    return `pa-evidence-${card.key}-title`;
  }

  /** H3 of a card: „Prüfnachweis n: Art“, or „Prüfnachweis n“ while no kind is chosen (as S34a). */
  protected heading(card: EvidenceCard, index: number): TextKey {
    const kind = card.kind.value;
    if (kind === '') return { key: 'candidate.evidence.list.item.untyped', params: { n: index + 1 } };
    const name = kind === 'other' && card.otherName.value.trim() !== '' ? card.otherName.value.trim() : (this.translate.instant(this.kindKey(kind)) as string);
    return { key: 'candidate.evidence.list.item', params: { n: index + 1, testType: name } };
  }

  protected kindKey(kind: KindChoice): string {
    return `testType.${kind}`;
  }

  /** Field errors once a „Weiter“ checked the card, a second evidence of a procedure at once. */
  protected matcher(card: EvidenceCard): ErrorStateMatcher {
    let matcher = this.matchers.get(card);
    if (matcher === undefined) {
      matcher = { isErrorState: (control) => !!control?.invalid && (this.checked().has(card) || control.hasError('duplicate')) };
      this.matchers.set(card, matcher);
    }
    return matcher;
  }

  /** The message the field shows: only in its error state, so the hint stays until then. */
  protected shownMessage(card: EvidenceCard, field: CardField): TextKey | null {
    return this.matcher(card).isErrorState(card.control(field), null) ? this.message(card, field) : null;
  }

  /** The message at a field, also its line of the error summary (E12). */
  protected message(card: EvidenceCard, field: CardField): TextKey | null {
    const control = card.control(field);
    if (control.hasError('duplicate')) return { key: 'candidate.evidence.list.duplicate' };
    if (control.hasError('required')) {
      return field === 'kind'
        ? { key: 'errors.field.requiredChoice' }
        : { key: 'errors.field.required', params: { field: this.translate.instant(LABELS[field]) as string } };
    }
    if (control.hasError('date')) return { key: 'errors.field.date' };
    if (control.hasError('dateFuture')) return { key: 'errors.field.dateFuture' };
    if (control.hasError('url')) return { key: 'errors.field.url' };
    if (control.hasError('maxlength')) return { key: 'errors.field.maxLength', params: { max: LIMITS[field], current: control.value.trim().length } };
    return null;
  }

  /** „Andere Prüfung“ makes its name required, another kind drops that rule; a duplicate shows at once. */
  protected kindChanged(card: EvidenceCard): void {
    card.otherName.updateValueAndValidity();
    this.markDuplicates();
  }

  /** „Ja“ shows a card; leaving „Ja“ with typed evidences asks first (S34a's dialog). */
  protected async testedChanged(next: TestedChoice): Promise<void> {
    const draft = this.draft();
    this.testedError.set(null);
    if (next === 'yes') {
      if (draft.cards().length === 0) draft.cards.set([draft.newCard()]);
      this.shownTested.set('yes');
      return;
    }
    const typed = draft.cards().filter((card) => !card.isBlank()).length;
    if (typed > 0 && !(await this.confirmRemoval(typed))) {
      draft.tested.setValue('yes');
      return;
    }
    draft.cards.set([]);
    this.shownTested.set('no');
  }

  protected add(): void {
    if (!this.canAdd()) return;
    const draft = this.draft();
    const card = draft.newCard();
    draft.cards.set([...draft.cards(), card]);
    afterNextRender(() => this.document.getElementById(this.fieldId(card, 'kind'))?.focus(), { injector: this.injector });
  }

  /** Removes a card; the focus goes to the heading of the card before it, or to the add button. */
  protected remove(index: number): void {
    const draft = this.draft();
    const card = draft.cards()[index];
    draft.cards.set(draft.cards().filter((other) => other !== card));
    this.markDuplicates();
    void this.announcer.announce('candidate.evidence.list.removed');
    const previous = draft.cards()[index - 1];
    afterNextRender(
      () => (previous ? this.document.getElementById(this.headingId(previous)) : this.addButton()?.nativeElement)?.focus(),
      { injector: this.injector },
    );
  }

  /** „Weiter“ of step 2: the test status and every card (R-VEN-03). Returns the lines of the error summary. */
  check(): Promise<ErrorSummaryItem[]> {
    const draft = this.draft();
    this.checked.set(new Set(draft.cards()));
    this.testedError.set(draft.tested.value === null ? { key: 'errors.field.requiredChoice' } : null);
    for (const card of draft.cards()) for (const field of CARD_FIELDS) card.control(field).updateValueAndValidity({ emitEvent: false });
    this.markDuplicates();
    const lines: ErrorSummaryItem[] = [];
    const tested = this.testedError();
    if (tested !== null) lines.push({ message: tested, field: { id: `${this.testedId('yes')}-input`, labelKey: 'vendor.step2.name' } });
    if (draft.tested.value === 'yes') {
      draft.cards().forEach((card, index) => {
        for (const field of CARD_FIELDS) {
          const message = this.message(card, field);
          if (message === null) continue;
          lines.push({
            message,
            field: { id: this.fieldId(card, field), labelKey: LABELS[field], group: { key: 'candidate.evidence.list.item.untyped', params: { n: index + 1 } } },
          });
        }
      });
    }
    this.summary.set(lines);
    return Promise.resolve(lines);
  }

  /** A catalog procedure a card above already names: the later card shows `candidate.evidence.list.duplicate`. */
  private markDuplicates(): void {
    const cards = this.draft().cards();
    for (const card of cards) card.kind.updateValueAndValidity({ emitEvent: false });
    const seen = new Set<string>();
    for (const card of cards) {
      const kind = card.kind.value;
      if (kind === '' || kind === 'other' || kind === 'own') continue;
      if (seen.has(kind)) card.kind.setErrors({ ...card.kind.errors, duplicate: true });
      seen.add(kind);
    }
  }

  private confirmRemoval(count: number): Promise<boolean> {
    return ConfirmDialog.confirm(this.dialog, {
      titleKey: 'candidate.evidence.list.statusChange.title',
      bodyKey: pluralKey(this.translate, 'candidate.evidence.list.statusChange', count),
      bodyParams: { count: String(count) },
      confirmKey: 'candidate.evidence.list.statusChange.confirm',
    });
  }
}
