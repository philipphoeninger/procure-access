<!--
SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.

SPDX-License-Identifier: MIT
-->

# ProcureAccess – Anleitung für die manuelle Barrierefreiheitsprüfung der Meilensteine M2 bis M5

> **Fassung:** v1 (3. Dezember 2026; Sprint 07, Aufgabe S7-17; Issues #311 und #102; TECH_DEBT TD-49, TD-41, TD-66).
> **Für:** die Prüferin oder den Prüfer mit Screenreader (TESTING §7.2). Ihr Urteil über einen Befund gilt; über den Schweregrad wird nicht gestritten, sondern der Fehler wird behoben.
> **Grundlage:** EN 301 549 / WCAG 2.1 AA, wie sie die BITV 2.0 einbezieht. Stand der Anwendung: `main` vom Tag der Prüfung; die Ansprechperson nennt den Commit im Anschreiben.
> **Bezug:** `TESTING` §7.2 (manuelle Prüfung), Invariante A11Y-07 (keine offene Blocker-Meldung vor einer Freigabe), `accessibility_review_procureaccess_v2.md` (Geräteprüfungen).

## Inhalt

1. Worum es geht
2. Zugang, Testkonten und Vorbereitung
3. Ihre Prüfumgebung festhalten
4. Was auf jeder Seite gilt
5. Teil A auf Staging: Konto, Organisation, Einstellungen und Sitzung
6. Teil B auf dem lokalen System: Kriterien, Export, Listen und Beschaffungsprojekte
7. Bekannte offene Punkte, für die wir Ihr Urteil brauchen
8. Einen Befund melden
9. Vorlage für Ihren Prüfbericht
10. Was nicht geprüft wird

## 1. Worum es geht

ProcureAccess hilft öffentlichen Stellen und Unternehmen, barrierefreie Software zu beschaffen. Gebaut sind bisher:

- **M2 bis M3:** Kriterien zusammenstellen (S10), die Kriterienliste (S11), Export als Excel- oder CSV-Datei (S13), Listen speichern, wiederfinden, teilen und löschen (S12, S14, S15, S16).
- **M4:** Konto und Anmeldung (S01 bis S03), Organisation mit Mitgliedern und Einladungen (S20, S21), Einstellungen (S60), Konto mit Datenexport und Löschen (S61), die Warnung vor dem Ende der Sitzung und die Anmeldung im Overlay.
- **M5:** Beschaffungsprojekte (S30 bis S34b), der Dialog bei einem Bearbeitungskonflikt (S37) und das Entfernen eines Produkts aus einem Projekt.

Automatische Tests (axe, Tastatur-Durchläufe in drei Browsern) laufen bei jeder Änderung. Sie finden aber nicht, ob eine Beschriftung verständlich ist, ob die Lesereihenfolge Sinn ergibt oder ob eine Ansage hilft oder stört. Genau das ist Ihre Prüfung. Erst danach gelten M2 bis M5 als pilotreif.

**Ergebnis:** ein Prüfbericht nach der Vorlage in Abschnitt 9 und je Befund ein Eintrag nach Abschnitt 8. Sie schicken beides an die Ansprechperson; diese legt die Issues an und legt den Bericht im Projekt ab (`docs/a11y-reports/`).

**Zeitbedarf (Schätzung):** Teil A etwa zwei Stunden, davon 25 Minuten Wartezeit für die Sitzungswarnung; Teil B etwa drei Stunden.

## 2. Zugang, Testkonten und Vorbereitung

Die Prüfung läuft an zwei Orten, weil auf Staging noch kein Kriterienkatalog freigeschaltet ist. Ohne Katalog öffnet „Kriterien zusammenstellen“ dort eine alte Filterseite, und Listen, Export und Einschätzungen lassen sich nicht anlegen.

### 2.1 Teil A: Staging

- **Adresse:** https://procureaccess.tech
- **Konto:** Sie registrieren sich selbst mit einer E-Mail-Adresse, die Sie lesen können (S02). Die Bestätigungs-E-Mail kommt wirklich an.
- **Zweites Konto:** Für Einladungen und Rollen in S21 brauchen Sie ein zweites Mitglied. Entweder lädt die Ansprechperson Sie in eine eigene Organisation ein, oder Sie nutzen eine zweite eigene Adresse. Bitte sprechen Sie das vorher ab.
- **Daten:** Was Sie auf Staging anlegen, bleibt dort, bis die Ansprechperson es löscht. Bitte geben Sie keine echten Daten Dritter ein.

### 2.2 Teil B: lokales System

- **Adresse:** [wird von der Ansprechperson mitgeteilt]
- **Was dort läuft:** dieselbe Anwendung mit dem Testkatalog „T.1“. Er enthält erfundene Kriterien („Testkriterium …“). Bitte beurteilen Sie Bedienung, Struktur und Ansagen, nicht den fachlichen Inhalt der Kriterien.
- **Konten:** Sie registrieren sich mit einer beliebigen Adresse, zum Beispiel `pruefung-1@example.invalid`. E-Mails verlassen das lokale System nicht; die Ansprechperson bestätigt die Adresse für Sie oder zeigt Ihnen das Postfach des Systems. Für die Leseansicht in J2 (Abschnitt 6.6) brauchen Sie ein zweites Konto mit der Rolle „Lesen“ in derselben Organisation.
- **Telefon:** Ein Telefon erreicht das lokale System nur, wenn die Ansprechperson es im Netz freigibt. Ohne Freigabe entfallen die Telefonprüfungen von Teil B (auch #102, Abschnitt 7.4).

### 2.3 Was die Ansprechperson vorbereitet

- Staging läuft auf dem Stand, der geprüft wird; der Commit steht im Anschreiben.
- Das lokale System läuft mit `docker-compose.dev.yml` (Testkatalog T.1 und Postfach Mailpit, `TECHNICAL` §2.2).
- Wenn die doppelte Warnung aus Abschnitt 7.2 geprüft werden soll: eine lokale API mit kurzen Sitzungszeiten (aus dem Quelltext gestartet, `TECHNICAL` §2.3, mit `Session__IdleTimeout=00:10:00` und `Session__AbsoluteTimeout=00:13:00`). Nur lokal; Staging behält die Standardwerte.

## 3. Ihre Prüfumgebung festhalten

Bitte notieren Sie im Bericht für jede Kombination, mit der Sie prüfen:

- Betriebssystem und Version
- Screenreader und Version (zum Beispiel NVDA, JAWS, VoiceOver, TalkBack)
- Browser und Version
- besondere Einstellungen (Vergrößerung, Systemschrift, Kontrast, reduzierte Bewegung)

Ihre Hauptkombination legen Sie fest. Weitere Kombinationen sind willkommen; TESTING §7.2 nennt als Beispiele NVDA mit Firefox, JAWS mit Edge oder Chrome und VoiceOver mit Safari. Die Kombinationen dieser ersten Prüfung bleiben für spätere Prüfungen dieselben, damit sich die Ergebnisse vergleichen lassen.

Für das Telefon (wenn möglich): Chrome mit TalkBack unter Android und Safari mit VoiceOver unter iOS, jeweils auch einmal mit der größten Systemschrift.

## 4. Was auf jeder Seite gilt

Bitte prüfen Sie diese Punkte auf jeder Seite nebenbei. Einen Befund melden Sie einmal mit allen Seiten, auf denen er auftritt.

- **Seitentitel:** Nach jedem Seitenwechsel wird der Titel angesagt, zum Beispiel „Kriterien zusammenstellen – Schritt 1 von 4 – ProcureAccess“. Er sagt, wo Sie sind.
- **Fokus nach dem Seitenwechsel:** Der Fokus steht auf der Hauptüberschrift (Ebene 1) der neuen Seite. In einem Ablauf mit Schritten (S10) steht er auf der Überschrift des Schritts.
- **Sprunglink:** Der erste Tabstopp ist „Zum Inhalt springen“. Er führt in den Hauptbereich.
- **Landmarks und Überschriften:** Kopfbereich, Navigation, Hauptbereich und Fußzeile sind als Landmarks erkennbar. Die Überschriftenebenen sind lückenlos und geben die Gliederung wieder.
- **Tastatur:** Alles ist mit Tab, Umschalt+Tab, Eingabe, Leertaste, Pfeiltasten und Escape bedienbar. Der Fokus ist immer sichtbar und springt nicht unerwartet. Dialoge halten den Fokus fest, Escape schließt sie, und danach steht der Fokus wieder auf dem Element, das den Dialog geöffnet hat.
- **Nicht verfügbare Bedienelemente:** Sie sind weiter mit Tab erreichbar, werden als „nicht verfügbar“ angesagt und nennen den Grund.
- **Formularfehler:** Nach dem Absenden mit Fehlern steht der Fokus auf einer Fehlerzusammenfassung oben im Formular. Jeder Eintrag führt zum Feld, und das Feld nennt seinen Fehler.
- **Ansagen:** Bestätigungen wie „Einstellungen gespeichert.“ werden einmal angesagt, ohne den Fokus zu bewegen. Bitte notieren Sie Ansagen, die fehlen, doppelt kommen oder stören.
- **Erscheinungsbild:** Prüfen Sie mindestens eine Seite jedes Teils in hellem und dunklem Erscheinungsbild (Einstellung in S60 oder im Betriebssystem) und mit „Hoher Kontrast“.
- **Vergrößerung:** Bei 400 % Zoom (entspricht 320 Pixel Breite) scrollt die Seite nicht waagerecht, außer bei Tabellen, die dafür vorgesehen sind. Die Lesereihenfolge entspricht der sichtbaren Reihenfolge, und auf schmalen Bildschirmen steht die Hauptaktion zuletzt.
- **Keine Gesamtwertung:** ProcureAccess zeigt für ein Produkt nie eine Note, Prozentzahl, Sterne oder Ampel, sondern immer alle Zählungen vollständig. Wenn Ihnen etwas wie eine Gesamtwertung vorkommt, melden Sie es bitte.

## 5. Teil A auf Staging: Konto, Organisation, Einstellungen und Sitzung

### 5.1 S02 Konto erstellen

**Weg:** Kopfbereich „Anmelden“, dann „Noch kein Konto? Jetzt registrieren“.

**Schritte:**

1. Einmal „Konto erstellen“ ohne Eingaben drücken.
2. Dann E-Mail-Adresse, Passwort und das Kontrollkästchen „Ich habe die Datenschutzhinweise gelesen.“ ausfüllen und „Konto erstellen“ drücken.
3. Den Link in der E-Mail öffnen.

**Prüfen:**

- Fehlerzusammenfassung nach Schritt 1: Fokus, Einträge, Sprung zum Feld, Fehlertext am Feld.
- Der Hinweis „Mindestens … Zeichen.“ wird beim Passwortfeld vorgelesen; „Passwort anzeigen“ ist bedienbar und sagt seinen Zustand.
- Nach dem Absenden: „E-Mail-Adresse bestätigen“ mit Ihrer Adresse.
- Nach dem Link: „E-Mail-Adresse bestätigt“. Den Link ein zweites Mal öffnen: „Link nicht mehr gültig“ ist verständlich.

### 5.2 S01 Anmelden

**Weg:** Kopfbereich „Anmelden“.

**Schritte:**

1. Mit Ihrem Konto anmelden.
2. Abmelden über das Menü „Konto“ im Kopfbereich, Eintrag „Abmelden“.
3. Einmal mit falschem Passwort anmelden.

**Prüfen:**

- Die Anmeldung öffnet sich über der aktuellen Seite. Nach der Anmeldung sind Sie wieder auf der Seite, von der Sie kamen.
- „Anmeldung nicht möglich. E-Mail-Adresse oder Passwort stimmen nicht. …“ wird angesagt und ist auffindbar.
- Das Menü „Konto“ (der Knopf heißt „Konto, angemeldet als …“; auf schmalen Bildschirmen stehen die Einträge im Dialog „Menü“): Öffnen mit Eingabe oder Leertaste, Pfeiltasten durch die Einträge „Konto“, „Organisation“, „Kriterienlisten“, „Einstellungen“, „Abmelden“; Escape schließt, und der Fokus kehrt zum Knopf zurück.
- Optional, nur mit Ihrem eigenen Konto: Nach fünf falschen Versuchen ist die Anmeldung 15 Minuten gesperrt, und die Meldung nennt das. Danach bitte 15 Minuten warten.

### 5.3 S03 Passwort vergessen

**Weg:** S01, Link „Passwort vergessen?“.

**Schritte:** E-Mail-Adresse eingeben, „Link anfordern“, den Link der E-Mail öffnen, ein neues Passwort eingeben, „Passwort speichern“, „Zur Anmeldung“.

**Prüfen:** Die Bestätigung „Falls ein Konto zu … existiert, ist der Link unterwegs …“ wird angesagt. Die Seite „Passwort geändert“ führt zur Anmeldung. Ein zweites Öffnen desselben Links zeigt „Link nicht mehr gültig“ mit „Neuen Link anfordern“.

### 5.4 S20 Organisation anlegen oder beitreten

**Weg:** Menü „Konto“, Eintrag „Organisation“.

**Schritte:** „Name der Organisation“ eingeben, bei „Art der Organisation“ eine Art wählen, „Organisation anlegen“. Wenn Sie es vor der Bestätigung Ihrer E-Mail-Adresse versuchen, erscheint zuerst der Hinweis „Bitte bestätigen Sie zuerst Ihre E-Mail-Adresse …“ mit „Bestätigungs-E-Mail erneut senden“; auch das bitte prüfen (der Hinweis erhält den Fokus, Ihre Eingabe bleibt).

**Prüfen:**

- Die Seite erklärt verständlich, wie man einer bestehenden Organisation beitritt (über eine Einladung).
- Die Auswahl „Art der Organisation“ ist als Gruppe mit Frage angesagt.
- Nach dem Anlegen öffnet sich S21 mit Fokus auf der Überschrift „Mitglieder von …“.

### 5.5 S21 Mitglieder und Einladungen, Seite des Einladungslinks

**Weg:** nach S20, oder Menü „Konto“, „Organisation“.

**Schritte:**

1. Im Formular „Mitglied einladen“ die zweite Adresse und eine Rolle wählen, „Einladung senden“.
2. Mit dem zweiten Konto den Link der Einladungs-E-Mail öffnen: Seite „Einladung in eine Organisation“, „Einladung annehmen“.
3. Mit dem ersten Konto die Rolle des neuen Mitglieds ändern (Auswahl „Rolle von …“).
4. Eine weitere Einladung senden und unter „Offene Einladungen“ mit „Einladung zurücknehmen“ zurücknehmen.
5. Das zweite Mitglied mit „Aus der Organisation entfernen“ entfernen; der Dialog „Mitglied entfernen?“ fragt nach.
6. Mit dem zweiten Konto, solange es noch Mitglied ist, einmal „Organisation verlassen“ ansehen (nicht ausführen, wenn Sie das Konto noch brauchen).

**Prüfen:**

- Die Mitgliedertabelle: Spaltenköpfe „Mitglied“, „Rolle“, „Aktionen“ werden beim Bewegen durch die Zellen angesagt; „(Sie)“ kennzeichnet das eigene Konto.
- Ansagen nach jeder Aktion: „Einladung an … gesendet. …“, „Rolle von … geändert: …“, „Einladung an … zurückgenommen.“, „… wurde aus der Organisation entfernt.“
- Die Rollen „Verwalten“, „Bearbeiten“, „Lesen“ sind verständlich.
- Versuch, dem letzten Mitglied mit „Verwalten“ diese Rolle zu nehmen: Der Hinweis „Jede Organisation braucht mindestens ein Mitglied mit der Rolle ‚Verwalten‘ …“ ist auffindbar.
- Die Einladungsseite mit dem falschen Konto (angemeldet mit einer anderen Adresse) sagt verständlich, was zu tun ist.
- Bekannter Punkt TD-66: siehe Abschnitt 7.3.

### 5.6 S60 Einstellungen

**Weg:** Menü „Konto“, Eintrag „Einstellungen“.

**Schritte:** Erscheinungsbild „Dunkel“, dann „Hell“, dann „Wie im Betriebssystem eingestellt“; „Hoher Kontrast“; „Bewegungen reduzieren“.

**Prüfen:**

- Jede Gruppe ist als Gruppe mit ihrer Frage angesagt; Pfeiltasten wechseln die Wahl.
- Jede Wahl wirkt sofort und wird mit „Einstellungen gespeichert.“ bestätigt, einmal.
- Nach dem Abmelden und erneuten Anmelden sind die Einstellungen noch da.

### 5.7 S61 Konto

**Weg:** Menü „Konto“, Eintrag „Konto“.

**Schritte:**

1. „Daten herunterladen“.
2. „Konto löschen“ öffnen; im Dialog „Konto endgültig löschen?“ zuerst nichts eingeben, dann eine falsche, dann die richtige Adresse; zum Schluss „Konto behalten“ (nur mit einem Wegwerfkonto „Konto endgültig löschen“).

**Prüfen:**

- Der Download wird so angekündigt, dass klar ist, dass er stattgefunden hat.
- „Konto endgültig löschen“ ist zuerst nicht verfügbar und nennt den Grund („Das Löschen ist erst möglich, wenn Sie Ihre E-Mail-Adresse genau so eingeben …“); mit der richtigen Adresse wird es verfügbar.
- Als einziges Mitglied mit „Verwalten“ einer Organisation mit weiteren Mitgliedern erklärt die Seite, warum das Löschen noch nicht geht.

### 5.8 Sitzungswarnung und Anmeldung im Overlay

Die Sitzung endet nach 30 Minuten ohne Aktion; 5 Minuten vorher kommt eine Warnung (Standardwerte).

**Schritte:**

1. Angemeldet S60 öffnen und 25 Minuten nichts tun. Die Warnung „Ihre Sitzung endet bald“ erscheint. „Angemeldet bleiben“ wählen.
2. Erneut 25 Minuten warten, die Warnung erscheint, nichts tun. Nach weiteren 5 Minuten ersetzt das Overlay „Sie wurden abgemeldet“ die Warnung. Im Overlay anmelden.
3. Noch einmal bis zum Overlay warten und dort „Schließen“ wählen.

**Prüfen:**

- Die Warnung wird sofort angesagt (Warndialog), auch wenn Sie gerade woanders auf der Seite sind; der Fokus steht auf „Angemeldet bleiben“. Die Minutenangabe ist verständlich.
- Nach „Angemeldet bleiben“: „Ihre Sitzung wurde verlängert.“, Fokus zurück, wo er war.
- Das Overlay wird angesagt; nach der Anmeldung: „Sie sind wieder angemeldet. Ihre Eingaben sind erhalten.“ Sie sind auf derselben Seite.
- Nach „Schließen“ bleiben Sie abgemeldet auf derselben Seite; im Kopfbereich steht wieder „Anmelden“.
- Bekannte Punkte TD-41 und die doppelte Warnung: siehe Abschnitte 7.1 und 7.2.

## 6. Teil B auf dem lokalen System: Kriterien, Export, Listen und Beschaffungsprojekte

Teil B folgt den Abläufen J1 (Kriterien ohne Konto, dann speichern) und J2 (Beschaffungsprojekt). Bitte beginnen Sie abgemeldet.

### 6.1 S04 Startseite und der Weg zu S10

**Schritte:** Die Startseite öffnen, „Zum Inhalt springen“, mit Tab zur Karte „Kriterien zusammenstellen“, Eingabe.

**Prüfen (offener Punkt S4-13 P6 aus #311):** Sprunglink, dann Karte, dann S10: Der Fokus landet auf der Überschrift „Kriterien zusammenstellen“, und der Titel nennt „Schritt 1 von 4“. Die vier Karten der Startseite sind als Liste mit Überschriften verständlich.

### 6.2 S10 Kriterien zusammenstellen (vier Schritte)

**Schritte:**

1. **Schritt 1 „Wofür setzen Sie das Produkt ein?“:** Im Feld „Verwendungszweck“ „HR“ tippen, „HR-Anwendung“ mit Pfeiltasten und Eingabe wählen. „Weiter“.
2. **Schritt 2 „Was möchten Sie beschaffen?“:** Zuerst ohne Auswahl „Weiter“ drücken. Dann „Website oder Webanwendung“ und „Software (offen)“ wählen. „Hardware“ ansteuern und Leertaste drücken. „Weiter“.
3. **Schritt 3 „Welche Funktionen hat das Produkt?“:** „Basisfunktionalität“ ist immer gewählt. „Audio“ wählen; „Video“ ansteuern und Leertaste drücken. „Erklärungen anzeigen“ einschalten. „Weiter“.
4. **Schritt 4 „Soll das Produkt nach einem bestimmten Verfahren geprüft sein? (optional)“:** „BIK BITV-Test (Web)“ wählen; „BIT inklusiv Software-Test“ und „BIT inklusiv App-Test“ ansteuern. Die „Bisherige Auswahl“ lesen.
5. **Zurücksetzen:** In der „Bisherigen Auswahl“ „Ändern“ beim Verwendungszweck wählen, das Feld leeren, „Report“ tippen und „Reporting-Anwendung“ wählen. Dann „Weiter“ und erneut „Website oder Webanwendung“ wählen.
6. Den Ablauf wieder bis Schritt 4 führen und „Kriterienliste anzeigen“.

**Prüfen:**

- Das Auswahlfeld „Verwendungszweck“: ein Tabstopp; Pfeiltasten durch die Liste, „Keiner davon passt“ steht zuletzt; die Zahl der Treffer wird angesagt, aber nicht bei jedem Tastendruck mehrfach; Escape schließt die Liste und behält den Wert.
- **Fehler in Schritt 2 (offener Punkt S4-11 P2 aus #311):** „Bitte wählen Sie mindestens einen Anwendungstyp.“ wird als Beschreibung der Gruppe angesagt, und der Fokus steht auf der ersten Option.
- **Ausgeschlossene Optionen (S4-11 P2):** „Hardware“, „Video“ und die zwei Prüfverfahren sind mit Tab erreichbar, werden als „nicht verfügbar“ angesagt und nennen den Grund, zum Beispiel „Passt nicht zum Verwendungszweck HR-Anwendung“. Die Leertaste ändert nichts.
- „Basisfunktionalität“ wird als gewählt und nicht änderbar angesagt, mit „Immer ausgewählt.“
- Nach „Weiter“ steht der Fokus auf der Überschrift des neuen Schritts, und der Titel nennt den Schritt.
- **Zurücksetzen (offener Punkt S4-12 P3 aus #311):** Der Hinweis „Auswahl zurückgesetzt. Sie haben den Verwendungszweck geändert …“ wird einmal angesagt, ohne dass der Fokus das Feld verlässt. „Ändern“ sagt, was es ändert (zum Beispiel „Verwendungszweck: HR-Anwendung“). Der Hinweis ist in Schritt 2 noch zu finden, bis Sie neu wählen.
- **„Wird geladen …“ (TD-41):** siehe Abschnitt 7.1, bitte hier in Schritt 2 und 3 beurteilen.

### 6.3 S11 Ihre Kriterienliste

**Schritte:**

1. Die Liste lesen: Zusammenfassung oben, Hinweis zu den Prioritäten, die Erklärung „Was bedeuten die Bewertungsstufen?“, die Karten.
2. Beim ersten Kriterium die Priorität ändern: Knopf „Priorität: A – Mindestanforderung“, im Menü „Hinweis“ wählen. Danach „Empfehlung wiederherstellen“ ansehen.
3. Beim ersten Kriterium „Details anzeigen“: Abschnitt „Warum diese Priorität?“.
4. Beim zweiten Kriterium „Notiz hinzufügen“, eine Notiz schreiben.
5. Ein Kriterium mit dem Kontrollkästchen „In Liste aufnehmen …“ aus der Liste nehmen.
6. Die Karte „Geprüft nach BIK BITV-Test (Web)“ lesen.
7. Optional: „Liste filtern“ und „In Kriterien suchen“ ausprobieren.

**Prüfen:**

- Jede Karte hat ihre Überschrift (Ebene 2) und ist mit der Überschriftennavigation gut zu durchlaufen.
- Die Priorität wird mit Begründung verständlich, auch gehört statt gesehen; die Quelle „Empfehlung des Projektteams“ ist auffindbar.
- Das Prioritätsmenü: Fokus auf der aktuellen Wahl, Pfeiltasten, Eingabe; danach steht der Fokus wieder auf dem Knopf, der die neue Priorität nennt.
- „Details anzeigen“ sagt seinen Zustand (reduziert oder erweitert) und heißt danach „Details ausblenden“; der Fokus bleibt auf dem Knopf.
- Nach dem Herausnehmen nennt die Seite den Stand („… von … Kriterien in Ihrer Liste“).
- Der Hinweis, dass die Auswahl ohne Anmeldung nicht gespeichert wird, ist auffindbar.
- Die Karte „Geprüft nach …“ ist verständlich als Kriterium, das sich aus einem Prüfnachweis ergibt.

### 6.4 S13 Exportieren und die Excel-Datei

**Schritte:**

1. „Liste exportieren“: Dialog „Kriterienliste exportieren“. „Excel-Datei (.xlsx) – für Vergabeunterlagen“ ist vorgewählt. „Datei herunterladen“.
2. Dasselbe einmal mit „CSV-Datei – für andere Programme“.
3. Die Excel-Datei mit Ihrem Screenreader in Excel (oder LibreOffice Calc) öffnen. Später (Abschnitt 6.5) dasselbe mit dem Export einer gespeicherten Liste.

**Prüfen im Dialog:** Fokus beim Öffnen auf der gewählten Option, Pfeiltasten wechseln das Format, Escape schließt, nach dem Download steht der Fokus wieder auf „Liste exportieren“.

**Prüfen in der Datei (Punkt X2 aus #311):** Exporte landen in Vergabeunterlagen und werden von anderen gelesen. Darum bitte genau:

- Die Datei hat zwei Tabellenblätter, „Kriterien“ und „Info“, und die Namen werden beim Wechsel angesagt.
- Auf „Kriterien“ ist die Liste eine Excel-Tabelle (Name „Kriterien“). Beim Bewegen durch die Zellen werden die Spaltenköpfe angesagt („Nr.“, „Kriterium“, „Nummer“, „Titel“, „Originaltitel“, „Kurzbeschreibung“, „Funktionsbereich“, „Priorität (empfohlen)“, „Priorität (Ihre Wahl)“, „Gewichtung“, „Begründung der Empfehlung“, „Ihre Notiz“, „Link zum Prüfschritt“).
- Lange Texte (Kurzbeschreibung, Begründung) lassen sich vollständig lesen.
- Ihre Änderungen aus S11 sind enthalten: die geänderte Priorität, die Notiz; das herausgenommene Kriterium fehlt.
- Der „Link zum Prüfschritt“ ist als Link erkennbar und lässt sich öffnen.
- „Info“ nennt Werkzeug, Adresse, „Erstellt am“, Katalogversion, die Kriterien je Priorität, Hinweise und die Quelle verständlich.
- Die CSV-Datei öffnet sich mit Umlauten korrekt.

### 6.5 S01 aus der Liste, S12 Speichern, S14 Gespeicherte Listen, S15 Freigabelink, S16 Geteilte Liste

Für diesen Abschnitt brauchen Sie ein Konto mit Organisation auf dem lokalen System (Abschnitte 5.1 und 5.4 gelten hier genauso).

**Schritte:**

1. Noch abgemeldet, in S11 „Liste speichern“: Die Anmeldung öffnet sich mit dem Grund „Melden Sie sich an, um Ihre Kriterienliste zu speichern. …“. Anmelden.
2. Zurück in S11: Der Hinweis „Sie sind angemeldet. Ihre Auswahl ist noch da …“; Ihre Änderungen sind noch da.
3. „Liste speichern“: Dialog „Kriterienliste speichern“, „Name der Liste“ eingeben, „Liste speichern“. Die gespeicherte Liste öffnet sich mit ihrem Namen als Überschrift.
4. „Liste exportieren“ und die Excel-Datei wie in 6.4 prüfen.
5. „Freigabelink erstellen“: Dialog mit „Gültig bis“ (Datum), „Link erstellen“, „Link kopieren“. Unter „Gültige Links“ steht der neue Link.
6. Den Link in einem privaten Browserfenster (abgemeldet) öffnen: „Geteilte Kriterienliste: …“.
7. Zurück im Dialog „Link ungültig machen“; den Link im privaten Fenster neu laden: „Link nicht mehr gültig“.
8. Menü „Konto“, „Kriterienlisten“: S14 „Gespeicherte Kriterienlisten“. „Sortieren nach“ auf „Name“ stellen.
9. Eine Liste mit „Liste löschen“ löschen; der Dialog „Kriterienliste löschen?“ fragt nach.

**Prüfen:**

- Nach der Anmeldung aus S11 sind Sie wieder in S11, Fokus auf der Überschrift, Hinweis hörbar.
- Der Dialog „Kriterienliste speichern“ nennt, dass die Liste für alle Mitglieder der Organisation sichtbar ist.
- Das Datumsfeld „Gültig bis“ ist ohne Kalender per Tastatur ausfüllbar; der Kalender selbst ist bedienbar; ein ungültiges Datum nennt den erlaubten Zeitraum.
- „Link kopieren“ bestätigt „Link kopiert.“; der Hinweis „Kopieren Sie den Link jetzt. Später können Sie ihn nicht mehr anzeigen lassen.“ ist hörbar, bevor man weitergeht.
- S16 ist ohne Konto verständlich und sagt, dass man nur lesen kann.
- S14: Die Liste der gespeicherten Listen nennt Name, letzte Änderung und Katalogversion; nach dem Sortieren wird „Sortiert nach: Name.“ angesagt; nach dem Löschen „Die Liste … wurde gelöscht.“, Fokus auf der Überschrift.

### 6.6 Beschaffungsprojekte: S30, S31, S32, S33, S34 mit S34a und S34b, Entfernen, S37

Voraussetzung: ein Konto mit der Rolle „Verwalten“ und eine gespeicherte Kriterienliste in der Organisation (aus 6.5, nicht gelöscht). Für Schritt 10 ein zweites Konto mit der Rolle „Lesen“.

**Schritte:**

1. **S30:** In der Hauptnavigation „Projekte“: Seite „Beschaffungsprojekte“. Leerzustand „Noch keine Beschaffungsprojekte.“
2. **S31:** „Projekt anlegen“: Dialog „Beschaffungsprojekt anlegen“, „Name des Projekts“, „Kriterienliste (optional)“ wählen, „Projekt anlegen“.
3. **S32 Projekt – Übersicht:** Die Seite lesen. „Kriterienliste anpassen“ öffnet die Kopie der Liste im Projekt; dort ein Kriterium herausnehmen. Über den Pfad „Sie sind hier“ zurück zum Projekt.
4. **S33:** „Produkt hinzufügen“, Eintrag „Neu erfassen“. „Produktname“ eingeben, „Speichern“.
5. **S34 Überblick:** Die Seite öffnet sich mit drei Registerkarten „Überblick“, „Prüfnachweis“, „Einschätzung nach Kriterien“. Den „Stand der Bewertung“ lesen („Auf Barrierefreiheit geprüft: Nicht bekannt“, „0 von … Kriterien eingeschätzt“).
6. **S34a Prüfnachweis:** Bei „Wurde das Produkt auf Barrierefreiheit geprüft?“ „Ja“ wählen; im Nachweis „Art der Prüfung“, „Wer hat geprüft?“ und „Datum der Prüfung“ ausfüllen, „Speichern“. Danach testweise „Nein“ wählen und den Dialog „Prüfnachweise entfernen?“ mit Escape abbrechen.
7. **S34b Einschätzung nach Kriterien:** Beim ersten Kriterium unter „Wie erfüllt das Produkt dieses Kriterium?“ eine Stufe wählen, „Begründung hinzufügen“, eine Begründung schreiben. „Nur noch nicht eingeschätzte anzeigen“ einschalten. „Was bedeuten die Bewertungsstufen?“ öffnen.
8. Zurück zum Überblick und zu S32: Der Nachweis und „1 von … Kriterien eingeschätzt“ stehen dort.
9. **Entfernen:** Ein zweites Produkt anlegen und im Überblick mit „Produkt aus dem Projekt entfernen“ entfernen; der Dialog „Produkt entfernen?“ fragt nach, „Produkt entfernen“.
10. **Leseansicht:** Mit dem Konto mit der Rolle „Lesen“ dasselbe Projekt, das Produkt und alle drei Registerkarten öffnen.
11. **S37 Bearbeitungskonflikt:** Das Projekt in zwei Browserfenstern öffnen (dasselbe Konto genügt; mit zwei Konten mit „Bearbeiten“ oder „Verwalten“ ist es näher an der Wirklichkeit). In beiden „Projekt bearbeiten“ öffnen. Im ersten den Namen ändern und „Speichern“. Im zweiten etwas ändern und „Speichern“: Dialog „Inzwischen geändert“. „Meine Änderungen kopieren“, dann Escape, dann erneut „Speichern“, dann „Neue Fassung laden“.

**Prüfen:**

- Nach „Projekt anlegen“: Ansage „Das Projekt „…“ wurde angelegt.“ und danach der Seitentitel; siehe Abschnitt 7.5.
- S32 ist mit Überschriften gut zu durchlaufen; die Hinweise zur Kopie der Liste („Dieses Projekt nutzt eine eigene Kopie der Liste …“) sind verständlich.
- Der Pfad „Sie sind hier“ ist als Navigation erkennbar, die aktuelle Seite ist gekennzeichnet.
- Das Menü „Produkt hinzufügen“ hat vorerst nur „Neu erfassen“; „Aus dem Produktverzeichnis übernehmen“ kommt mit dem Produktverzeichnis (Schritt 6). Ein Menü mit einem Eintrag ist also bekannt.
- **Registerkarten:** Die aktive Karte ist ein Tabstopp; Pfeil links und rechts wechseln; die gewählte Karte wird angesagt. Bei 320 Pixel Breite (400 % Zoom) und auf dem Telefon mit Wischgesten bleibt die Leiste bedienbar.
- „Auf Barrierefreiheit geprüft: Ja/Nein/Nicht bekannt“ ist immer hörbar, auch bei „Nein“.
- S34a: Die Frage ist eine Gruppe mit Hinweis; jeder Nachweis hat eine Überschrift („Prüfnachweis 1: …“); „Prüfnachweis gespeichert.“ wird angesagt; das Datumsfeld wie in 6.5.
- **S34b:** Jedes Kriterium ist eine Gruppe mit dem Titel als Beschriftung, die Stufen sind Optionsfelder (auf schmalen Bildschirmen ein Auswahlfeld „Einschätzung“). „Einschätzung gespeichert.“ wird nach jeder Wahl angesagt, ohne Fokuswechsel; bei schnellen Wechseln stört die Ansage nicht. Der Fortschritt „… von … Kriterien eingeschätzt“ ist auffindbar. Die Erklärung der Stufen ist verständlich.
- Die Zählung der Einschätzungen im Überblick („Ihre Einschätzung nach …“) nennt immer alle sieben Stufen in fester Reihenfolge, auch mit 0, und keine Gesamtnote.
- **Entfernen:** Der Dialog nennt das Produkt und die Folgen; nach dem Entfernen öffnet sich S32 mit Ansage „„…“ wurde aus dem Projekt entfernt.“; siehe Abschnitt 7.5.
- **Leseansicht:** Es gibt keine Bedienelemente zum Ändern; die gespeicherten Werte (Stufe, Begründung, Nachweis) sind als Text lesbar, nicht als nicht verfügbare Felder.
- **S37:** Der Dialog wird sofort angesagt (Warndialog) und nennt, wer geändert hat; Fokus auf „Meine Änderungen kopieren“; „Ihre Änderungen wurden kopiert.“ wird angesagt, der Dialog bleibt offen; der Hinweis, dass „Neue Fassung laden“ Ihre Änderungen verwirft, ist hörbar, bevor Sie es wählen; nach „Neue Fassung laden“ steht der Fokus auf der Überschrift des Projekts.

## 7. Bekannte offene Punkte, für die wir Ihr Urteil brauchen

Diese Punkte sind bekannt und bewusst noch nicht geändert, weil nur Ihre Prüfung zeigt, ob sie stören. Bitte geben Sie zu jedem ein kurzes Urteil im Bericht: „stört nicht“, „stört“ (mit Schweregrad nach Abschnitt 8) oder „nicht geprüft“.

### 7.1 „Wird geladen …“ (TD-41)

Die Ladeanzeige sagt „Wird geladen …“ jedes Mal an, wenn etwas geladen wird.

- **S10, Schritte 2 und 3:** Nach jedem Häkchen werden die Optionen der nächsten Schritte neu berechnet; das kann je Häkchen eine Ansage „Wird geladen …“ auslösen.
- **Nach der Anmeldung im Overlay (5.8):** Auf „Sie sind wieder angemeldet. Ihre Eingaben sind erhalten.“ folgt gleich „Wird geladen …“.

Frage: Überdeckt oder unterbricht die Ansage etwas, das Sie hören wollten, oder kommt sie so oft, dass sie stört?

### 7.2 Zwei Warndialoge gleichzeitig (S6-01 P3)

Wenn sich, während die Sitzungswarnung offen ist, die nächste Grenze ändert (von „ohne Aktion“ zur festen Höchstdauer von 8 Stunden), schließt sich die Warnung und öffnet sich neu. Für etwa 75 Millisekunden gibt es dann zwei Warndialoge.

Nur auf dem lokalen System mit den kurzen Zeiten aus 2.3 prüfbar: Anmelden, 5 Minuten nichts tun (die Warnung erscheint, Grenze „ohne Aktion“ nach 10 Minuten). In einem zweiten Fenster mit demselben Konto vor Minute 10 eine Seite neu laden. Im ersten Fenster nichts tun: Bei Minute 10 wechselt die Warnung zu „Ihre Sitzung endet in … Minuten und kann nicht mehr verlängert werden. …“ (feste Grenze nach 13 Minuten).

Frage: Hören Sie die Warnung doppelt, abgeschnitten oder gar nicht? Steht der Fokus danach auf „Schließen“?

### 7.3 Wechsel der Organisation wird nicht angesagt (TD-66)

Wer Mitglied in mehreren Organisationen ist, wechselt die aktive Organisation im Kopfbereich („Organisation wechseln“). Der Knopf ändert seinen Namen („Organisation: …“) und behält den Fokus; eine eigene Ansage gibt es nicht, weil der Text dafür noch fehlt.

Prüfbar, wenn Ihr Konto in zwei Organisationen ist (eine eigene und eine, in die Sie eingeladen wurden). Frage: Merken Sie, dass der Wechsel stattgefunden hat?

### 7.4 Auswahlfeld auf dem Telefon antippen (#102)

In automatischen Tests auf einem Telefonformat verdeckt die schwebende Beschriftung des Auswahlfelds die Eingabe; der Test öffnet die Liste darum über den Fokus und nicht durch Antippen. Ob echtes Antippen die Liste öffnet, hat noch niemand geprüft.

Mit Chrome unter Android und Safari unter iOS (wenn das lokale System für das Telefon erreichbar ist): In S10 das Feld „Verwendungszweck“ einmal auf der Beschriftung und einmal daneben antippen, mit und ohne Screenreader. Öffnet sich die Liste der Optionen? Erscheint sie bei offener Bildschirmtastatur vollständig?

Das Issue nennt die alte Filterseite (`/filters`, Feld „Produkt-Typen“). Auf Staging öffnet „Kriterien zusammenstellen“ diese Seite noch; wenn Sie Zeit haben, prüfen Sie dort dasselbe.

### 7.5 Ansage nach einem Seitenwechsel (S6-22a P4)

Nach „Projekt anlegen“ (6.6 Schritt 2) und nach „Produkt entfernen“ (6.6 Schritt 9) wechselt die Seite, und eine Bestätigung wird angesagt. Unmittelbar danach wird der Seitentitel der neuen Seite angesagt.

Frage: Hören Sie beides? Wird die Bestätigung vom Seitentitel abgeschnitten?

## 8. Einen Befund melden

### 8.1 Ein Befund je Problem

Bitte schreiben Sie jeden Befund nach dieser Vorlage, im Bericht oder in einer E-Mail an die Ansprechperson. Sie legt daraus ein Issue an, mit dem Label `a11y` und dem Label des Schweregrads.

```text
Titel: [Screen-ID] kurze Beschreibung, z. B. „[S34b] Speicherbestätigung unterbricht die Ansage der nächsten Stufe“

Schweregrad: blocker / major / minor
Screen und Schritt: z. B. S34b, Abschnitt 6.6 Schritt 7
Prüfumgebung: Betriebssystem, Screenreader, Browser (mit Versionen), Gerät
Erscheinungsbild / Zoom: hell / dunkel / hoher Kontrast; Zoomstufe oder Bildschirmbreite
Ort: Staging oder lokal; Adresse der Seite

Was ich getan habe:
1. …
2. …

Was ich erwartet habe:
…

Was passiert ist (wörtliche Ansage, wenn möglich):
…

WCAG-Kriterium (wenn bekannt): z. B. 4.1.3 Statusmeldungen
Vorschlag (optional):
…
```

### 8.2 Schweregrade

Die drei Stufen stammen aus TESTING §7.2. Die Beschreibungen sind eine Orientierung; im Zweifel entscheidet Ihr Urteil.

- **blocker:** Eine Aufgabe lässt sich mit Tastatur oder Screenreader nicht erledigen, oder eine Information fehlt oder ist falsch, sodass man falsch entscheidet. Mit einem offenen Blocker geht keine Fassung in den Betrieb (A11Y-07).
- **major:** Die Aufgabe gelingt, aber nur mit erheblichem Mehraufwand, über Umwege oder mit Rätselraten; ein Verstoß gegen WCAG 2.1 AA ohne vollständige Blockade. Ein Major braucht ein Issue und eine geplante Behebung, hält aber allein nichts auf.
- **minor:** Stört oder verwirrt, ohne die Aufgabe zu erschweren, etwa eine doppelte Ansage oder eine ungeschickte Formulierung.

### 8.3 Was sonst hilft

- Wörtliche Ansagen sind wertvoller als Beschreibungen.
- Ein Befund, der auf mehreren Seiten auftritt, ist ein Befund mit einer Liste der Seiten.
- Unklare Texte sind auch Befunde. Die Texte stehen in der UX-Copy und werden dort geändert; Ihr Vorschlag hilft.
- Bildschirmfotos oder Aufnahmen sind willkommen, aber nicht nötig.

## 9. Vorlage für Ihren Prüfbericht

Die Ansprechperson legt den Bericht als `docs/a11y-reports/JJJJ-MM-TT_m2-m5.md` im Projekt ab (TESTING §7.2).

```text
Prüfbericht ProcureAccess – Meilensteine M2 bis M5

Datum der Prüfung:
Prüfer/in:
Geprüfter Stand: Commit … (Staging), Commit … (lokal)

Prüfumgebung(en):
- Hauptkombination: Betriebssystem …, Screenreader …, Browser …
- weitere: …
- Telefon: …

Geprüft:
- Teil A (Abschnitt 5): 5.1 … 5.8 – jeweils geprüft / nicht geprüft / teilweise (Grund)
- Teil B (Abschnitt 6): 6.1 … 6.6 – ebenso
- Excel-Datei: anonymer Export / Export der gespeicherten Liste
- Erscheinungsbilder: hell / dunkel / hoher Kontrast
- Zoom 400 % bzw. 320 Pixel: welche Seiten

Urteil zu den offenen Punkten (Abschnitt 7):
- 7.1 „Wird geladen …“: stört nicht / stört (Schweregrad) / nicht geprüft
- 7.2 Zwei Warndialoge: …
- 7.3 Wechsel der Organisation: …
- 7.4 Antippen auf dem Telefon (#102): öffnet / öffnet nicht (Gerät, Browser)
- 7.5 Ansage nach Seitenwechsel: …

Befunde:
1. [Schweregrad] [Screen] Titel
2. …

Gesamteindruck (frei):
…
```

## 10. Was nicht geprüft wird

- **Produktverzeichnis, Beitragen und Veröffentlichen** (S35, S36, S40 bis S42, S50 bis S55): noch nicht gebaut (Migrationsschritt 6). „Produkte“ und „Beitragen“ in der Hauptnavigation und die Karten der Startseite dazu führen noch zu alten Seiten oder Platzhaltern.
- **Alte Seiten** (Produktliste, alte Filterseite `/filters`): werden ersetzt; nur die alte Filterseite für #102 (Abschnitt 7.4), wenn Sie Zeit haben.
- **Inhalt der Kriterien:** Auf dem lokalen System sind sie erfunden (T.1); der echte Katalog 2026.1 kommt später und wird dann eigens geprüft.
- **Rechtliche Seiten** (Impressum, Datenschutz, Erklärung zur Barrierefreiheit): Ihre Texte stehen noch aus.
