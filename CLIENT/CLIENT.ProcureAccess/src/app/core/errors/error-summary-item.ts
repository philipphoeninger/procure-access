// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

/** A translated text: UX key and its parameters. */
export interface TextKey {
  key: string;
  params?: Record<string, unknown>;
}

/**
 * One line of the error summary (Handoff §6.4). `message` is the field error exactly as shown at
 * the field (E12); `field` links the line to the input with that id, labelled by `labelKey`.
 */
export interface ErrorSummaryItem {
  message: TextKey;
  /**
   * `group` names the part of the form a repeated label belongs to, e.g. „Prüfnachweis 2“ in S34a:
   * the line then reads „Prüfnachweis 2 – Wer hat geprüft?: …“. Without `labelKey` the line is the
   * message alone, linked to the field: a checkbox whose label is a whole sentence, such as the
   * consent of S51 (Figma S51-E `2039:1803`). `labelParams` fill a label with a placeholder, such
   * as the target search of S81 (`admin.merge.target`, S8-23).
   */
  field?: { id: string; labelKey?: string; labelParams?: Record<string, unknown>; group?: TextKey };
}
