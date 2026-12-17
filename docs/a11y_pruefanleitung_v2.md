<!--
SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.

SPDX-License-Identifier: MIT
-->

# ProcureAccess – Anleitung für die manuelle Barrierefreiheitsprüfung der Meilensteine M2 bis M6

> **Fassung:** v2 (17. Dezember 2026; Sprint 09, Aufgabe S9-09; Issues #311 und #102; TECH_DEBT TD-49, TD-41). v1 (S7-17) deckte M2 bis M5 ab; v2 ergänzt Teil C mit dem Produktverzeichnis, dem Beitragen und der Verwaltung (M6) und bringt die Teile A und B auf den heutigen Stand.
> **Für:** die Prüferin oder den Prüfer mit Screenreader (TESTING §7.2). Ihr Urteil über einen Befund gilt; über den Schweregrad wird nicht gestritten, sondern der Fehler wird behoben. Abschnitt 12 richtet sich an die Ansprechperson.
> **Grundlage:** EN 301 549 / WCAG 2.1 AA, wie sie die BITV 2.0 einbezieht. Stand der Anwendung: `main` vom Tag der Prüfung; die Ansprechperson nennt den Commit im Anschreiben.
> **Bezug:** `TESTING` §7.2 (manuelle Prüfung), Invariante A11Y-07 (keine offene Blocker-Meldung vor einer Freigabe), `accessibility_review_procureaccess_v2.md` (Geräteprüfungen).

## Inhalt

1. Worum es geht
2. Zugang, Testkonten und Vorbereitung
3. Ihre Prüfumgebung festhalten
4. Was auf jeder Seite gilt
5. Teil A auf Staging: Konto, Organisation, Einstellungen und Sitzung
6. Teil B auf dem lokalen System: Kriterien, Export, Listen und Beschaffungsprojekte
7. Teil C auf dem lokalen System: Produktverzeichnis, Beitragen und Verwaltung
8. Bekannte offene Punkte, für die wir Ihr Urteil brauchen
9. Einen Befund melden
10. Vorlage für Ihren Prüfbericht
11. Was nicht geprüft wird
12. Für die Ansprechperson: offene Punkte vor der Prüfung (TD-49)

## 1. Worum es geht

ProcureAccess hilft öffentlichen Stellen und Unternehmen, barrierefreie Software zu beschaffen. Gebaut sind bisher:

- **M2 bis M3:** Kriterien zusammenstellen (S10), die Kriterienliste (S11), Export als Excel- oder CSV-Datei (S13), Listen speichern, wiederfinden, teilen und löschen (S12, S14, S15, S16).
- **M4:** Konto und Anmeldung (S01 bis S03), Organisation mit Mitgliedern und Einladungen (S20, S21), Einstellungen (S60), Konto mit Datenexport und Löschen (S61), die Warnung vor dem Ende der Sitzung und die Anmeldung im Overlay.
- **M5:** Beschaffungsprojekte (S30 bis S34b), der Dialog bei einem Bearbeitungskonflikt (S37) und das Entfernen eines Produkts aus einem Projekt.
- **M6 (neu in dieser Fassung):** das Produktverzeichnis mit Suche (S40), Produktseite (S41) und Eintrag (S42); aus einem Beschaffungsprojekt veröffentlichen (S35) und zurückziehen (S36); Beitragsprofil (S50), Erfahrungsbericht (S51), Produkt vorschlagen (S52), „Meine Beiträge“ (S53), Prüfergebnis der Anbieterseite (S55); die Verwaltung der Produktvorschläge (S81). Dazu „Merken“: ein Produkt aus dem Verzeichnis in ein Projekt übernehmen.

Automatische Tests (axe, Tastatur-Durchläufe in drei Browsern) laufen bei jeder Änderung. Sie finden aber nicht, ob eine Beschriftung verständlich ist, ob die Lesereihenfolge Sinn ergibt oder ob eine Ansage hilft oder stört. Genau das ist Ihre Prüfung. Erst danach gelten M2 bis M6 als pilotreif.

**Ergebnis:** ein Prüfbericht nach der Vorlage in Abschnitt 10 und je Befund ein Eintrag nach Abschnitt 9. Sie schicken beides an die Ansprechperson; diese legt die Issues an und legt den Bericht im Projekt ab (`docs/a11y-reports/`).

**Zeitbedarf (Schätzung):** Teil A etwa zwei Stunden, davon 25 Minuten Wartezeit für die Sitzungswarnung; Teil B etwa drei Stunden; Teil C etwa vier Stunden. Teil C baut auf Konto, Organisation, Liste und Projekt aus Teil B auf; ein eigener Termin für Teil C ist sinnvoll.

**Wie verlässlich diese Anleitung ist:** Die Schritte, Beschriftungen und Ansagen stammen aus dem Quelltext und aus den Texten der UX-Copy (Stand 17. Dezember 2026), nicht aus einem Durchlauf im Browser. Wo auch der Quelltext nicht sicher sagt, was Sie hören werden (meist, weil es von Angular Material oder vom Screenreader abhängt), steht **(ungeprüft)**. Notieren Sie dort bitte einfach, was passiert. Weicht etwas anderes von dieser Anleitung ab, ist das entweder ein Befund oder ein Fehler der Anleitung; beides hilft uns.

## 2. Zugang, Testkonten und Vorbereitung

Die Prüfung läuft an zwei Orten, weil auf Staging noch kein Kriterienkatalog freigeschaltet ist. Ohne Katalog öffnet „Kriterien zusammenstellen“ dort eine alte Filterseite, Listen, Export und Einschätzungen lassen sich nicht anlegen, und das Produktverzeichnis ist leer.

### 2.1 Teil A: Staging

- **Adresse:** https://procureaccess.tech
- **Konto:** Sie registrieren sich selbst mit einer E-Mail-Adresse, die Sie lesen können (S02). Die Bestätigungs-E-Mail kommt wirklich an.
- **Zweites Konto:** Für Einladungen und Rollen in S21 brauchen Sie ein zweites Mitglied. Entweder lädt die Ansprechperson Sie in eine eigene Organisation ein, oder Sie nutzen eine zweite eigene Adresse. Bitte sprechen Sie das vorher ab.
- **Daten:** Was Sie auf Staging anlegen, bleibt dort, bis die Ansprechperson es löscht. Bitte geben Sie keine echten Daten Dritter ein.

### 2.2 Teile B und C: lokales System

- **Adresse:** [wird von der Ansprechperson mitgeteilt]
- **Was dort läuft:** dieselbe Anwendung mit dem Testkatalog „T.1“ und einem Test-Produktverzeichnis. Der Katalog enthält erfundene Kriterien („Testkriterium …“), das Verzeichnis 25 erfundene Produkte („Beispiel …“, „Muster …“, „Fiktiva …“) mit Einträgen beider Herkünfte und Erfahrungsberichten. Bitte beurteilen Sie Bedienung, Struktur und Ansagen, nicht den fachlichen Inhalt.
- **Konten:** Sie registrieren sich mit einer beliebigen Adresse, zum Beispiel `pruefung-1@example.invalid`. E-Mails verlassen das lokale System nicht; die Ansprechperson bestätigt die Adresse für Sie oder zeigt Ihnen das Postfach des Systems. Sie brauchen zwei Konten:
  - **Konto 1** mit der Rolle „Verwalten“ in Ihrer Organisation (aus Teil B). Die Ansprechperson gibt diesem Konto für Teil C zusätzlich die Rolle für die Verwaltung der Produktvorschläge (Abschnitt 7.13).
  - **Konto 2** mit der Rolle „Lesen“ in derselben Organisation (für die Leseansicht in 6.6 und in Teil C).
- **Beitragsprofile:** Die Einträge des Test-Verzeichnisses stammen von vier erfundenen Beitragsprofilen („Fiktive Stadtverwaltung Beispielstadt“, „Fiktive Testperson Muster“, „Fiktive Anbieterseite Beispiel“, „Fiktive Prüfstelle Muster“), die keinem Konto gehören. Was Sie selbst veröffentlichen oder zurückziehen wollen, legen Sie darum in Teil C unter eigenen Profilen an. Anzeigenamen gibt es nur einmal im ganzen System; wählen Sie Namen wie „Prüfprofil Einzelperson“ oder „Prüfprofil Anbieter“, nie Ihren echten Namen.
- **Telefon:** Ein Telefon erreicht das lokale System nur, wenn die Ansprechperson es im Netz freigibt (Abschnitt 12.2). Ohne Freigabe entfallen die Telefonprüfungen der Teile B und C (auch #102, Abschnitt 8.4).

### 2.3 Was die Ansprechperson vorbereitet

- Staging läuft auf dem Stand, der geprüft wird; der Commit steht im Anschreiben.
- Das lokale System läuft mit `docker-compose.dev.yml` (Testkatalog T.1, Test-Produktverzeichnis und Postfach Mailpit, `TECHNICAL` §2.2), frisch aufgesetzt und auf demselben Commit.
- Für Teil C: die Rolle für die Verwaltung der Produktvorschläge für Konto 1, nachdem Sie es registriert haben (Abschnitt 12.1).
- Wenn die doppelte Warnung aus Abschnitt 8.2 geprüft werden soll: eine lokale API mit kurzen Sitzungszeiten (aus dem Quelltext gestartet, `TECHNICAL` §2.3, mit `Session__IdleTimeout=00:10:00` und `Session__AbsoluteTimeout=00:13:00`). Nur lokal; Staging behält die Standardwerte.
- Alles Weitere, was vor der Prüfung zu entscheiden ist, steht in Abschnitt 12.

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

- **Seitentitel:** Nach jedem Seitenwechsel wird der Titel angesagt, zum Beispiel „Kriterien zusammenstellen – Schritt 1 von 4 – ProcureAccess“. Er sagt, wo Sie sind. Solange eine Fehlerzusammenfassung zu sehen ist, beginnt der Titel mit „Fehler:“.
- **Fokus nach dem Seitenwechsel:** Der Fokus steht auf der Hauptüberschrift (Ebene 1) der neuen Seite. In einem Ablauf mit Schritten (S10, S35, S55) steht er nach „Weiter“ auf der Überschrift des Schritts. Ändert sich nur die Suche oder ein Filter (S40), bleibt der Fokus, wo er ist, und der Titel wird nicht neu angesagt.
- **Sprunglink:** Der erste Tabstopp ist „Zum Inhalt springen“. Er führt in den Hauptbereich.
- **Landmarks und Überschriften:** Kopfbereich, Navigation, Hauptbereich und Fußzeile sind als Landmarks erkennbar. Die Überschriftenebenen sind lückenlos und geben die Gliederung wieder. Der Pfad „Sie sind hier“ ist eine eigene Navigation.
- **Tastatur:** Alles ist mit Tab, Umschalt+Tab, Eingabe, Leertaste, Pfeiltasten und Escape bedienbar. Der Fokus ist immer sichtbar und springt nicht unerwartet. Dialoge halten den Fokus fest, Escape schließt sie, und danach steht der Fokus wieder auf dem Element, das den Dialog geöffnet hat.
- **Nicht verfügbare Bedienelemente:** Sie sind weiter mit Tab erreichbar, werden als „nicht verfügbar“ angesagt und nennen den Grund. Während etwas gesendet wird, ist der Knopf kurz nicht verfügbar und zeigt einen Ladekreis; seine Beschriftung bleibt.
- **Formularfehler:** Nach dem Absenden mit Fehlern steht der Fokus auf einer Fehlerzusammenfassung oben im Formular („1 Angabe muss noch korrigiert werden“ oder „… Angaben müssen noch korrigiert werden“). Jeder Eintrag führt zum Feld, und das Feld nennt seinen Fehler.
- **Hinweiskästen:** Hinweise beginnen für den Screenreader mit einem unsichtbaren Vorsatz: „Hinweis:“, „Achtung:“ oder „Fehler:“. Bitte achten Sie darauf, ob er hilft oder stört.
- **Ansagen:** Bestätigungen wie „Einstellungen gespeichert.“ werden einmal angesagt, ohne den Fokus zu bewegen. Bitte notieren Sie Ansagen, die fehlen, doppelt kommen oder stören.
- **Erscheinungsbild:** Prüfen Sie mindestens eine Seite jedes Teils in hellem und dunklem Erscheinungsbild (Einstellung in S60 oder im Betriebssystem) und mit „Hoher Kontrast“.
- **Vergrößerung:** Bei 400 % Zoom (entspricht 320 Pixel Breite) scrollt die Seite nicht waagerecht, außer bei Tabellen, die dafür vorgesehen sind. Die Lesereihenfolge entspricht der sichtbaren Reihenfolge, und auf schmalen Bildschirmen steht die Hauptaktion zuletzt.
- **Keine Gesamtwertung:** ProcureAccess zeigt für ein Produkt nie eine Note, Prozentzahl, Sterne oder Ampel, sondern immer alle Zählungen vollständig. Wenn Ihnen etwas wie eine Gesamtwertung vorkommt, melden Sie es bitte.
- **Zwei Herkünfte (neu, Teil C):** Im Produktverzeichnis stehen „Angaben der Anbieterseite“ und „Unabhängige Angaben“ immer getrennt und sehen bis auf diese Bezeichnung gleich aus; keine Farbe unterscheidet sie. Bitte achten Sie darauf, ob Sie beim Hören jederzeit wissen, aus welcher Herkunft eine Angabe stammt.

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
- Das Menü „Konto“ (der Knopf heißt „Konto, angemeldet als …“; auf schmalen Bildschirmen stehen die Einträge im Dialog „Menü“): Öffnen mit Eingabe oder Leertaste, Pfeiltasten durch die Einträge „Konto“, „Organisation“, „Kriterienlisten“, „Einstellungen“, „Abmelden“; Escape schließt, und der Fokus kehrt zum Knopf zurück. (Ein Konto mit der Verwaltungsrolle hat zusätzlich „Produktvorschläge“, siehe 7.13.)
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
- Wechsel der Organisation (seit v1 geändert): siehe Abschnitt 8.3.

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
- Bekannte Punkte TD-41 und die doppelte Warnung: siehe Abschnitte 8.1 und 8.2.

## 6. Teil B auf dem lokalen System: Kriterien, Export, Listen und Beschaffungsprojekte

Teil B folgt den Abläufen J1 (Kriterien ohne Konto, dann speichern) und J2 (Beschaffungsprojekt). Bitte beginnen Sie abgemeldet. Konto, Organisation, Liste und Projekt aus Teil B brauchen Sie in Teil C wieder; bitte löschen Sie sie nicht.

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
- **„Wird geladen …“ (TD-41):** siehe Abschnitt 8.1, bitte hier in Schritt 2 und 3 beurteilen.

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
9. Eine Liste mit „Liste löschen“ löschen; der Dialog „Kriterienliste löschen?“ fragt nach. (Behalten Sie mindestens eine Liste für 6.6 und Teil C.)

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
4. **S33:** „Produkt hinzufügen“, Eintrag „Neu erfassen“. „Produktname“ eingeben, „Speichern“. (Das Menü hat inzwischen zwei Einträge; „Aus dem Produktverzeichnis übernehmen“ prüfen Sie in 7.5.)
5. **S34 Überblick:** Die Seite öffnet sich mit drei Registerkarten „Überblick“, „Prüfnachweis“, „Einschätzung nach Kriterien“. Den „Stand der Bewertung“ lesen („Auf Barrierefreiheit geprüft: Nicht bekannt“, „0 von … Kriterien eingeschätzt“).
6. **S34a Prüfnachweis:** Bei „Wurde das Produkt auf Barrierefreiheit geprüft?“ „Ja“ wählen; im Nachweis „Art der Prüfung“, „Wer hat geprüft?“ und „Datum der Prüfung“ ausfüllen, „Speichern“. Danach testweise „Nein“ wählen und den Dialog „Prüfnachweise entfernen?“ mit Escape abbrechen.
7. **S34b Einschätzung nach Kriterien:** Beim ersten Kriterium unter „Wie erfüllt das Produkt dieses Kriterium?“ eine Stufe wählen, „Begründung hinzufügen“, eine Begründung schreiben. „Nur noch nicht eingeschätzte anzeigen“ einschalten. „Was bedeuten die Bewertungsstufen?“ öffnen.
8. Zurück zum Überblick und zu S32: Der Nachweis und „1 von … Kriterien eingeschätzt“ stehen dort.
9. **Entfernen:** Ein zweites Produkt anlegen und im Überblick mit „Produkt aus dem Projekt entfernen“ entfernen; der Dialog „Produkt entfernen?“ fragt nach, „Produkt entfernen“.
10. **Leseansicht:** Mit dem Konto mit der Rolle „Lesen“ dasselbe Projekt, das Produkt und alle drei Registerkarten öffnen.
11. **S37 Bearbeitungskonflikt:** Das Projekt in zwei Browserfenstern öffnen (dasselbe Konto genügt; mit zwei Konten mit „Bearbeiten“ oder „Verwalten“ ist es näher an der Wirklichkeit). In beiden „Projekt bearbeiten“ öffnen. Im ersten den Namen ändern und „Speichern“. Im zweiten etwas ändern und „Speichern“: Dialog „Inzwischen geändert“. „Meine Änderungen kopieren“, dann Escape, dann erneut „Speichern“, dann „Neue Fassung laden“.

**Prüfen:**

- Nach „Projekt anlegen“: Ansage „Das Projekt „…“ wurde angelegt.“ und danach der Seitentitel; siehe Abschnitt 8.5.
- S32 ist mit Überschriften gut zu durchlaufen; die Hinweise zur Kopie der Liste („Dieses Projekt nutzt eine eigene Kopie der Liste …“) sind verständlich.
- Der Pfad „Sie sind hier“ ist als Navigation erkennbar, die aktuelle Seite ist gekennzeichnet.
- Das Menü „Produkt hinzufügen“ hat zwei Einträge, „Aus dem Produktverzeichnis übernehmen“ und „Neu erfassen“; beide sind mit den Pfeiltasten erreichbar.
- **Registerkarten:** Die aktive Karte ist ein Tabstopp; Pfeil links und rechts wechseln; die gewählte Karte wird angesagt. Bei 320 Pixel Breite (400 % Zoom) und auf dem Telefon mit Wischgesten bleibt die Leiste bedienbar.
- „Auf Barrierefreiheit geprüft: Ja/Nein/Nicht bekannt“ ist immer hörbar, auch bei „Nein“.
- S34a: Die Frage ist eine Gruppe mit Hinweis; jeder Nachweis hat eine Überschrift („Prüfnachweis 1: …“); „Prüfnachweis gespeichert.“ wird angesagt; das Datumsfeld wie in 6.5.
- **S34b:** Jedes Kriterium ist eine Gruppe mit dem Titel als Beschriftung, die Stufen sind Optionsfelder (auf schmalen Bildschirmen ein Auswahlfeld „Einschätzung“). „Einschätzung gespeichert.“ wird nach jeder Wahl angesagt, ohne Fokuswechsel; bei schnellen Wechseln stört die Ansage nicht. Der Fortschritt „… von … Kriterien eingeschätzt“ ist auffindbar. Die Erklärung der Stufen ist verständlich.
- Die Zählung der Einschätzungen im Überblick („Ihre Einschätzung nach …“) nennt immer alle sieben Stufen in fester Reihenfolge, auch mit 0, und keine Gesamtnote.
- **Entfernen:** Der Dialog nennt das Produkt und die Folgen; nach dem Entfernen öffnet sich S32 mit Ansage „„…“ wurde aus dem Projekt entfernt.“; siehe Abschnitt 8.5.
- **Leseansicht:** Es gibt keine Bedienelemente zum Ändern; die gespeicherten Werte (Stufe, Begründung, Nachweis) sind als Text lesbar, nicht als nicht verfügbare Felder.
- **S37:** Der Dialog wird sofort angesagt (Warndialog) und nennt, wer geändert hat; Fokus auf „Meine Änderungen kopieren“; „Ihre Änderungen wurden kopiert.“ wird angesagt, der Dialog bleibt offen; der Hinweis, dass „Neue Fassung laden“ Ihre Änderungen verwirft, ist hörbar, bevor Sie es wählen; nach „Neue Fassung laden“ steht der Fokus auf der Überschrift des Projekts.

## 7. Teil C auf dem lokalen System: Produktverzeichnis, Beitragen und Verwaltung

Teil C prüft das Produktverzeichnis (Abläufe J3, J4 und J7 und das Ende von J2). Die Reihenfolge ist wichtig: Erst lesen Sie das Verzeichnis, wie es angelegt wurde (7.2 bis 7.4); danach veröffentlichen Sie selbst, und die Zählungen einiger Produkte ändern sich.

### 7.1 Vorbereitung

- Konto 1 („Verwalten“) mit Organisation, mindestens einer gespeicherten Kriterienliste und dem Projekt aus 6.6, dessen Produkt einen Prüfnachweis mit „Ja“ und mindestens eine Einschätzung hat. Das Projekt hat den Stand „Laufend“.
- Konto 2 („Lesen“) in derselben Organisation.
- Die Ansprechperson hat Konto 1 die Verwaltungsrolle gegeben (für 7.13). Bis Sie die Seite neu laden, sieht ein geöffnetes Fenster davon nichts.
- Ein privates Browserfenster für die Sicht ohne Anmeldung.
- **Gut zu wissen:** Wer nicht angemeldet ist, kann eine Produktseite oder einen Eintrag bis zu fünf Minuten lang so sehen, wie er vorher war (Zwischenspeicher). Ziehen Sie etwas zurück und sehen es im privaten Fenster noch, warten Sie bitte fünf Minuten, bevor Sie es als Befund melden. Angemeldet sehen Sie immer den neuesten Stand.

### 7.2 S40 Produktverzeichnis (Suche)

**Weg:** In der Hauptnavigation „Produkte“, oder auf der Startseite „Produktverzeichnis öffnen“. Ohne Anmeldung beginnen.

**Schritte:**

1. Die Seite lesen: Überschrift „Produktverzeichnis“, Einleitung, Suchfeld, Filter, Trefferzahl, Hinweis zur Reihenfolge, Ergebnisliste.
2. Ins Feld „Produkt oder Anbieter suchen“ „Beispiel Office“ tippen und warten (es gibt keinen Suchknopf; Eingabe sucht sofort).
3. Das Feld leeren. Bei „Verwendungszweck“ „HR“ tippen und „HR-Anwendung“ wählen; dann mit „Eingabe löschen“ den Filter wieder entfernen.
4. Bei „Prüfverfahren“ „BIT inklusiv App-Test“ wählen, danach bei „Anwendungstyp“ „Website oder Webanwendung“.
5. Unter „Herkunft der Angaben“ das Kontrollkästchen „Unabhängige Angaben“ abwählen; dann wieder anwählen.
6. „Sortieren nach“ auf „Anzahl der Einträge“ stellen.
7. Mit den Knöpfen unter der Liste auf die zweite Seite wechseln („Nächste Seite“) und zurück.
8. „Quarkwerk“ suchen.
9. Das Fenster auf 320 Pixel Breite (400 % Zoom) bringen und dieselben Filter über den Knopf „Filter und Sortierung“ bedienen.

**Prüfen:**

- Nach jeder Suche und jeder Filteränderung wird die Trefferzahl angesagt: „3 Produkte gefunden.“ für „Beispiel Office“, „4 Produkte gefunden.“ für „HR-Anwendung“, „Kein Produkt gefunden.“ für „Quarkwerk“. Beim Tippen höchstens einmal je Sekunde, ohne den Fokus zu bewegen. Nach dem Sortieren kommt stattdessen „Sortiert nach: Anzahl der Einträge.“
- **Zwei Produkte gleichen Namens:** Bei „Beispiel Office“ gibt es zwei Ergebnisse mit demselben Link „Beispiel Office“; sie unterscheiden sich nur durch die folgende Zeile „Anbieter: Beispiel GmbH …“ und „Anbieter: Muster Software AG …“. Können Sie sie auseinanderhalten (siehe auch 8.7)?
- Jedes Ergebnis ist ein Listeneintrag mit dem Produktnamen als Überschrift (Ebene 2) und Link. Danach: Anbieter und Anwendungstypen, die Zählung (zum Beispiel „1 Eintrag der Anbieterseite · 1 unabhängiger Eintrag · 2 Erfahrungsberichte“), „Zuletzt veröffentlicht am …“. Die Zählung der Anbieterseite und der unabhängigen Einträge steht immer da, auch mit „Keine Einträge der Anbieterseite“ oder „keine unabhängigen Einträge“.
- Der Hinweis „Die Reihenfolge richtet sich nur nach Name, Aktualität oder Anzahl der Einträge. Sie sagt nichts darüber aus, wie barrierefrei ein Produkt ist. …“ ist vor den Ergebnissen auffindbar; mit Verwendungszweck steht davor „Gezeigt werden Produkte mit mindestens einem Eintrag für den Verwendungszweck „HR-Anwendung“. …“.
- **Auswahlfeld „Verwendungszweck“:** wie in S10 (6.2); der Hinweis „Tippen, um zu filtern“ erscheint, solange das Feld den Fokus hat; „Eingabe löschen“ lässt den Fokus im Feld.
- **Mehrfachauswahl „Anwendungstyp“ und „Prüfverfahren“:** Die Liste ist mit Pfeiltasten und Leertaste bedienbar; Escape schließt sie. Nicht passende Optionen nennen ihren Grund hinter dem Namen, zum Beispiel „Passt nicht zum Anwendungstyp …“. Ob der Screenreader solche Optionen beim Pfeilen überspringt und der Grund dann nie zu hören ist, ist **(ungeprüft)**.
- **Zurückgesetzter Filter (Schritt 4):** „Der Filter … wurde zurückgesetzt, weil er nicht zu … passt.“ wird angesagt.
- **„Herkunft der Angaben“** ist eine Gruppe mit zwei Kontrollkästchen, beide anfangs gewählt. Sind beide abgewählt, zeigt die Liste wieder alle Produkte; ist das verständlich?
- **Seitenwechsel:** Die Knöpfe heißen „Erste Seite“, „Vorherige Seite“, „Nächste Seite“, „Letzte Seite“; der Bereich lautet „21 – 25 von 25“. Die Seite selbst sagt nichts an; ob die Knopfleiste ihren Bereich ansagt, ist **(ungeprüft)**. Auf der letzten Seite werden „Nächste Seite“ und „Letzte Seite“ nicht verfügbar, während der Fokus darauf steht: Wohin geht der Fokus?
- **Kein Ergebnis (Schritt 8):** Statt der Trefferzahl steht „Kein Produkt gefunden. Prüfen Sie die Schreibweise oder entfernen Sie Filter. …“ mit dem Link „Produkt vorschlagen“ (weiter in 7.10).
- **Schmale Ansicht (Schritt 9):** Unter 840 Pixel Breite stehen Filter und Sortierung hinter dem Knopf „Filter und Sortierung“ (mit aktiven Filtern „Filter und Sortierung (… aktiv)“), der seinen Zustand (erweitert oder reduziert) ansagt. Unter 600 Pixel steht darin „Anwendungstyp und Prüfverfahren: Mehrfachauswahl. Filter wirken sofort; die Trefferzahl unten wird angesagt.“
- Die Adresse merkt sich Suche, Filter und Seite: „Zurück“ im Browser nimmt die letzte Filteränderung zurück. Ist das für Sie erwartbar?

### 7.3 S41 Produktseite

**Weg:** In S40 „Beispiel Office“ suchen und das Ergebnis mit „Anbieter: Beispiel GmbH“ öffnen.

**Schritte (zuerst ohne Anmeldung):**

1. Die Seite mit der Überschriftennavigation durchgehen: Pfad „Sie sind hier“ mit „Produkte“ und „Beispiel Office“ (das Trennzeichen › wird nicht vorgelesen; der letzte Eintrag ist als aktuelle Seite gekennzeichnet), Überschrift „Beispiel Office“, „Anbieter: Beispiel GmbH“, „Webseite des Anbieters“, „Link zur Produktseite kopieren“, der Hinweis „Melden Sie sich an, um die Einträge mit Ihrer eigenen Kriterienliste abzugleichen.“, „Sortieren nach“, die Bereiche „Angaben der Anbieterseite“ und „Unabhängige Angaben“.
2. „Link zur Produktseite kopieren“.
3. Im Bereich „Angaben der Anbieterseite“ beim Eintrag „Details anzeigen“; in der aufgeklappten Karte „Was bedeutet das?“ und „Was sagt ein Konformitätsbericht aus?“ öffnen.
4. Im Bereich „Unabhängige Angaben“ den Eintrag und die zwei Erfahrungsberichte lesen; bei einem Bericht „Eingeschätzte Kriterien anzeigen (…)“.
5. „Sortieren nach“ auf „Name“ stellen.
6. Zum Vergleich: „Zeiterfassung Kontor“ (keine Angaben der Anbieterseite, ein Eintrag mit „geprüft: Nein“), „Berichtsstudio Beispiel“ (Anbieterseite mit „Nein“) und „Beispiel Office Pro“ (ohne Anbieter, nur ein Bericht) öffnen.

**Schritte (dann mit Konto 1 angemeldet, Kopfbereich „Anmelden“ auf derselben Seite):**

7. Bei „Mit welcher Kriterienliste vergleichen?“ Ihre gespeicherte Liste wählen; dann „Kriterienliste des Projekts „…““; zum Schluss wieder „Keine – Angaben so anzeigen, wie sie veröffentlicht wurden“.
8. „Zu einem Projekt hinzufügen“: Im Dialog „Zu welchem Projekt hinzufügen?“ zuerst ohne Wahl „Hinzufügen“, dann Ihr Projekt wählen und „Hinzufügen“. Danach dasselbe noch einmal (das Produkt ist dann schon im Projekt).
9. Mit Konto 2 („Lesen“) dieselbe Seite öffnen.

**Prüfen:**

- Nach der Anmeldung sind Sie wieder auf S41, Fokus auf der Überschrift.
- **Zwei Bereiche:** „Angaben der Anbieterseite“ und „Unabhängige Angaben“ sind eigene Bereiche (Landmarks) mit Überschrift (Ebene 2), immer beide da, auch leer: „Die Anbieterseite hat zu diesem Produkt noch keine Angaben veröffentlicht.“ bei „Zeiterfassung Kontor“. Ist beim Hören immer klar, in welchem Bereich Sie sind?
- **Eintragszeile:** Jede Zeile hat eine Überschrift (Ebene 3) mit Herkunft und Profil, zum Beispiel „Angaben der Anbieterseite, Fiktive Anbieterseite Beispiel · Anbieter“. Darunter „Geprüft: Ja“ oder „Nein“, „Nachweise: Kein Konformitätsbericht angegeben“ und unter „Eingeschätzte Kriterien“ **immer acht Zählungen in fester Reihenfolge, auch mit 0**: „Erfüllt: …“, „Leichte Einschränkung: …“, „Einschränkung: …“, „Barriere: …“, „Blockade: …“, „Nicht anwendbar: …“, „Nicht eingeschätzt: …“, „Damals nicht im Katalog: …“. Nie eine Note oder Summe.
- „Details anzeigen“ sagt seinen Zustand und heißt danach „Details ausblenden“; der Fokus bleibt. Die aufgeklappte Karte folgt direkt darauf.
- **Karte eines Eintrags:** „veröffentlicht von … · …“, „Veröffentlicht am … · Katalogversion …“, die Angaben zu Anwendungstyp und Verwendungszweck mit ihrer Herkunft (zum Beispiel „(vom Anbieter angegeben)“), dann **immer** „Auf Barrierefreiheit geprüft: Ja“ mit den Nachweisen oder „Auf Barrierefreiheit geprüft: Nein“ mit „Zu diesem Eintrag wurde keine Prüfung angegeben.“ Danach zwei getrennte Bereiche mit Überschrift (Ebene 4): „Welche Nachweise gibt es?“ und „Eingeschätzte Kriterien“. Die beiden Signale (Nachweise und Erfüllung) dürfen nicht ineinanderlaufen.
- „Was bedeutet das?“ erklärt die Herkunft, „Was sagt ein Konformitätsbericht aus?“ die Nachweise; beide sagen ihren Zustand.
- **Erfahrungsberichte:** Überschrift „Erfahrungsberichte“ (Ebene 3) mit „Jeder Bericht gibt die Erfahrung einer einzelnen Person wieder. Die Berichte werden nicht zusammengefasst.“ Jeder Bericht nennt „Erfahrungsbericht – beschreibt die eigene Nutzung, keine Prüfung auf Barrierefreiheit.“, hat **kein** „Auf Barrierefreiheit geprüft“ und keine Zählung. Die Überschrift jedes Berichts lautet gleich, „Unabhängige Angaben“ (siehe 8.7). Am Ende des Bereichs steht der Link „Erfahrungsbericht schreiben“.
- Nach dem Kopieren: „Link kopiert.“
- Nach dem Sortieren: „Sortiert nach: Name.“; sortiert wird innerhalb jedes Bereichs, nie über beide.
- **Abgleich (Schritt 7):** Die Auswahl behält den Fokus; angesagt wird „Abgleich aktualisiert: ….“ beziehungsweise „Abgleich ausgeschaltet.“. Danach heißen die Zählungen „Abgleich mit „…““ und in der Karte „Abgleich mit Ihrer Kriterienliste „…““. Erfahrungsberichte ändern sich nicht. Gibt es zwei Listen gleichen Namens, steht das Datum der letzten Änderung dahinter.
- **„Zu einem Projekt hinzufügen“ (Schritt 8):** Der Dialog nimmt den Fokus auf die erste Option (ohne Vorauswahl); ohne Wahl erscheint „Bitte wählen Sie eine Option.“ und der Fokus geht auf die erste Option. Nach dem Hinzufügen: Ansage „„Beispiel Office“ wurde zum Projekt „…“ hinzugefügt.“; ob der Fokus danach wieder auf dem Knopf steht, ist **(ungeprüft)**. Beim zweiten Mal: Fehlerhinweis „Das Produkt wurde nicht hinzugefügt.“ mit „Dieses Produkt ist schon in diesem Projekt.“, angesagt; Ihre Wahl bleibt.
- **Leseansicht (Schritt 9):** Konto 2 sieht den Abgleich, aber nicht „Zu einem Projekt hinzufügen“.
- Bitte einmal bei 320 Pixel Breite: Bereiche, Zeilen und Karten bleiben ohne waagerechtes Scrollen lesbar.

### 7.4 S42 Eintrag

**Weg:** In S41 („Beispiel Office“, Anbieter Beispiel GmbH) beim Eintrag der Anbieterseite „Details anzeigen“, dann „Eintrag ansehen“. Ein zweiter Weg: in der Karte „Einschätzung je Kriterium anzeigen“.

**Schritte:**

1. Die Seite lesen: Pfad „Sie sind hier“ mit „Produkte“, „Beispiel Office“ und „Eintrag von …“, Überschrift „Eintrag von Fiktive Anbieterseite Beispiel zu Beispiel Office“, die Karte, der Abschnitt „Einschätzung je Kriterium“.
2. In der Tabelle mit den Tabellenbefehlen des Screenreaders durch Zeilen und Spalten gehen.
3. „Anzeigen“ auf eine Stufe stellen, dann auf eine Stufe ohne Treffer, dann zurück auf „Alle Einschätzungen“.
4. „Frühere Fassung vom 15.06.2026 ansehen“, dann „Aktuelle Fassung ansehen“.
5. Zurück in S41 über „Einschätzung je Kriterium anzeigen“ hierher kommen.
6. Mit dem Abgleich aus 7.3 (Konto 1, Liste gewählt) die Seite noch einmal öffnen.
7. Bei weniger als 600 Pixel Breite noch einmal lesen.

**Prüfen:**

- Die Karte: Herkunft als Überschrift (Ebene 2), die Bereiche „Welche Nachweise gibt es?“ und „Eingeschätzte Kriterien“ als Ebene 3; „Auf Barrierefreiheit geprüft: …“ immer da.
- Die Tabelle hat einen Namen („Einschätzung je Kriterium“) und die Spaltenköpfe „Kriterium“, „Einschätzung“, „Begründung“, die beim Bewegen angesagt werden. Die Zeilen stehen in der Reihenfolge des Katalogs, nicht nach Stufe sortiert.
- Nach jeder Änderung von „Anzeigen“: „… Kriterien angezeigt.“, „1 Kriterium angezeigt.“ oder „Keine Kriterien angezeigt.“; der Fokus bleibt; ohne Treffer steht „Keine Kriterien passen zu Ihrem Filter.“ da.
- **Frühere Fassung:** Danach steht der Fokus auf der Überschrift, und der Hinweis „Sie sehen eine frühere Fassung vom 15.06.2026. Die aktuelle Fassung ist vom 01.10.2026.“ mit „Aktuelle Fassung ansehen“ ist auffindbar. Angesagt wird nichts weiter; reicht Ihnen das, um zu merken, dass Sie eine alte Fassung lesen?
- **Schritt 5:** Der Fokus steht nach dem Laden auf der Überschrift „Einschätzung je Kriterium“.
- **Abgleich (Schritt 6):** Unter der Einleitung steht „Abgleich mit Ihrer Kriterienliste „…““, die Tabelle zeigt nur die Kriterien Ihrer Liste; „Anzeigen“ bietet zusätzlich „Damals nicht im Katalog“.
- **Schmale Ansicht:** Unter 600 Pixel wird aus der Tabelle eine Liste mit einer Überschrift je Kriterium; ist sie gut zu durchlaufen?

### 7.5 „Merken“: ein Produkt aus dem Verzeichnis ins Projekt übernehmen (S32, S33)

**Schritte:**

1. Mit Konto 1 in Ihrem Projekt (S32) „Produkt hinzufügen“, Eintrag „Aus dem Produktverzeichnis übernehmen“: Dialog „Produkt aus dem Verzeichnis übernehmen“.
2. „Lernwelt“ tippen; beim Ergebnis „„Lernwelt Beispiel“ übernehmen“ wählen. Die Produktseite S34 des neuen Produkts öffnet sich.
3. Den Dialog noch einmal öffnen und dasselbe Produkt noch einmal übernehmen.
4. „Produkt hinzufügen“, „Neu erfassen“ (S33): als „Produktname“ „Urlaubsplaner Beispiel“, als Anbieter „Beispiel GmbH“ eingeben und mit Tab weitergehen. Den Hinweis lesen, **nicht** verknüpfen, „Speichern“.

**Prüfen:**

- Der Fokus steht beim Öffnen im Suchfeld „Produkt oder Anbieter suchen“; die Trefferzahl wird angesagt („1 Produkt gefunden.“); jedes Ergebnis nennt Namen und Anbieter, keine Zählung.
- Beim zweiten Übernehmen: „Das Produkt wurde nicht übernommen.“ mit „Dieses Produkt ist schon in diesem Projekt.“, angesagt.
- **Hinweis in S33:** Nach dem Verlassen der Felder wird „Dieses Produkt gibt es bereits im Produktverzeichnis. Möchten Sie es verknüpfen? …“ angesagt, mit dem Knopf „Mit „Urlaubsplaner Beispiel“ verknüpfen“. Stört die Ansage beim Ausfüllen?
- Behalten Sie beide Produkte; Sie brauchen sie in 7.7.

### 7.6 S53 Meine Beiträge (leer) und S50 Beitragsprofil anlegen

**Weg:** Hauptnavigation „Beitragen“. Ohne Anmeldung öffnet sich zuerst die Anmeldung; danach sind Sie auf „Meine Beiträge“.

**Schritte:**

1. Mit Konto 1 die Seite lesen: Überschrift „Beitragen“, Einleitung, Abschnitt „Meine Beiträge“ mit „Sie haben noch nichts veröffentlicht. …“ und „Produkt suchen“; darunter die Links „Sie bieten Software an oder prüfen sie im Auftrag? Prüfergebnis veröffentlichen“ und „Neues Beitragsprofil anlegen“.
2. „Neues Beitragsprofil anlegen“: Seite „Beitragsprofil anlegen“. Zuerst ohne Eingaben „Profil anlegen“.
3. Als „Anzeigename“ „Fiktive Testperson Muster“ eingeben, bei „Als wer schreiben Sie?“ „Als Einzelperson“ wählen, „Profil anlegen“.
4. Den Namen auf „Prüfprofil Einzelperson“ ändern, „Profil anlegen“.

**Prüfen:**

- Der Seitentitel heißt „Meine Beiträge“, die Überschrift „Beitragen“: Passt das für Sie zusammen?
- Die Erklärung „Unter diesem Profil erscheinen Ihre Beiträge. Ihre E-Mail-Adresse, Ihr Name und Ihre Organisation werden nie angezeigt.“ und der Hinweis zum Anzeigenamen („Wenn Sie nicht erkannt werden möchten, …“) werden mit dem Feld vorgelesen.
- Fehlerzusammenfassung nach Schritt 2 mit „Anzeigename: Bitte geben Sie Anzeigename an.“ und „Als wer schreiben Sie?: Bitte wählen Sie eine Option.“; der zweite Eintrag führt zur ersten Option. Der Seitentitel beginnt mit „Fehler:“.
- Schritt 3: „Diesen Anzeigenamen gibt es schon. Bitte wählen Sie einen anderen.“ am Feld und in der Zusammenfassung (der Name gehört einem Profil des Test-Verzeichnisses).
- Nach Schritt 4: Sie sind wieder auf „Meine Beiträge“; erst der Seitentitel, dann „Das Beitragsprofil „Prüfprofil Einzelperson“ wurde angelegt.“ (siehe 8.5).

### 7.7 S35 Eintrag veröffentlichen, mit den gesperrten Zuständen

S35 veröffentlicht die Angaben eines Produkts aus einem Beschaffungsprojekt als „Unabhängige Angaben“. Der Weg führt über S34.

**Vorbereitung der gesperrten Zustände:**

- „Urlaubsplaner Beispiel“ aus 7.5 hat noch „Auf Barrierefreiheit geprüft: Nicht bekannt“.
- Legen Sie ein zweites Projekt **ohne** Kriterienliste an und darin ein Produkt mit „Neu erfassen“ (beliebiger Name, zum Beispiel „Prüfprodukt ohne Liste“).

**Schritte:**

1. **Gesperrt, Prüfstatus:** In „Urlaubsplaner Beispiel“ (S34, Überblick) den Link „Im Produktverzeichnis veröffentlichen“ ansteuern und lesen, dann öffnen.
2. Auf der gesperrten Seite „Zum Prüfnachweis“ wählen; in S34a „Ja“ wählen, einen Nachweis anlegen, „Speichern“; in S34b ein Kriterium einschätzen, mit Begründung.
3. **Gesperrt, beides:** Im Projekt ohne Liste beim Produkt „Im Produktverzeichnis veröffentlichen“ öffnen. Dann „Kriterienliste zuordnen“ wählen und eine Liste zuordnen.
4. **Veröffentlichen:** In „Urlaubsplaner Beispiel“ „Im Produktverzeichnis veröffentlichen“.
   - **Schritt 1 „Produkt zuordnen“:** zuerst ohne Wahl „Weiter“; dann „Urlaubsplaner Beispiel“ mit „Anbieter: Beispiel GmbH“ wählen, „Weiter“.
   - **Schritt 2 „Inhalt prüfen“:** lesen; „Einschätzungen und Begründungen bearbeiten“ öffnen, in S34b „Zurück zum Veröffentlichen“; „Weiter“.
   - **Schritt 3 „Unter welchem Namen?“:** zuerst ohne Wahl „Weiter“; dann „Prüfprofil Einzelperson · Einzelperson“ wählen. Einmal „Neues Beitragsprofil anlegen“ öffnen und mit „Abbrechen“ schließen. „Weiter“.
   - **Schritt 4 „Bestätigen“:** zuerst ohne Häkchen „Eintrag veröffentlichen“; dann „Ich bestätige, dass meine Angaben nach bestem Wissen zutreffen.“ ankreuzen und „Eintrag veröffentlichen“.
5. Auf der Erfolgsseite „Eintrag ansehen“ (S42 Ihres Eintrags), dann zurück zu S41 von „Urlaubsplaner Beispiel“.
6. **Ohne Schritt 1:** „Lernwelt Beispiel“ aus 7.5 (aus dem Verzeichnis übernommen) bekommt „Nein“ als Prüfstatus und eine Einschätzung; dann „Im Produktverzeichnis veröffentlichen“ öffnen und nur bis Schritt 2 lesen, nicht veröffentlichen.
7. **Leseansicht:** Mit Konto 2 („Lesen“) die Adresse der Veröffentlichungsseite von Schritt 4 öffnen (aus der Adresszeile von Konto 1 kopieren).
8. Optional, zum Prüfstatus während des Veröffentlichens: S35 von „Lernwelt Beispiel“ in einem Fenster bis Schritt 4 führen; in einem zweiten Fenster in S34a „Nicht bekannt“ wählen und speichern; im ersten Fenster „Eintrag veröffentlichen“.

**Prüfen:**

- **Schritt 1 der Prüfung (Link in S34):** Solange der Prüfstatus „Nicht bekannt“ ist, nennt der Link als Beschreibung „Erst möglich, wenn angegeben ist, ob das Produkt geprüft wurde.“; er ist trotzdem verfügbar.
- **Gesperrte Seite:** Überschrift „Eintrag veröffentlichen“, dann der Hinweis „Achtung: Prüfstatus fehlt noch“ mit „Bevor Sie veröffentlichen, geben Sie bitte an, ob das Produkt auf Barrierefreiheit geprüft wurde. …“ und „Zum Prüfnachweis“; „Danach folgen: Produkt zuordnen, Inhalt prüfen, Namen wählen, bestätigen.“; „Zurück zum Produkt“. Es gibt noch keine Schritte. Ist verständlich, was zu tun ist?
- „Zum Prüfnachweis“ öffnet S34a mit dem Fokus auf der gewählten Option der Frage nach der Prüfung.
- **Beide Sperren (Schritt 3):** zuerst „Prüfstatus fehlt noch“, dann „Kriterienliste fehlt noch“ mit „Bevor Sie veröffentlichen, ordnen Sie dem Projekt eine Kriterienliste zu. …“ und „Kriterienliste zuordnen“. Nach dem Zuordnen: Ansage „Das Projekt nutzt jetzt eine Kopie der Liste „…“.“, dann der neue Seitentitel; die Sperre „Prüfstatus fehlt noch“ bleibt.
- **Schritte:** Ab 600 Pixel Breite eine Liste der vier Schritte, der aktuelle ist als aktueller Schritt gekennzeichnet, erledigte mit „erledigt“; darunter eine Zeile „Schritt … von 4: …“. Nach „Weiter“ wird „Schritt 2 von 4: Inhalt prüfen“ angesagt, der Fokus steht auf der Überschrift des Schritts (Ebene 2), und der Seitentitel lautet „Schritt 2 von 4: Inhalt prüfen – Eintrag veröffentlichen – Urlaubsplaner Beispiel“.
- **Schritt 1:** Die Frage „Welches Produkt im Verzeichnis ist gemeint?“ ist eine Gruppe; „Diese Produkte im Verzeichnis haben einen ähnlichen Namen:“; jede Option nennt Name, „Anbieter: …“ und Webseite; die letzte heißt „Keines davon – „Urlaubsplaner Beispiel“ neu ins Verzeichnis aufnehmen“. Ohne Wahl: „Bitte wählen Sie eine Option.“ an der Gruppe, Fokus auf der ersten Option; hier gibt es keine Fehlerzusammenfassung.
- **Schritt 2:** „Das wird veröffentlicht“ und „Das wird nicht veröffentlicht“ sind Überschriften (Ebene 3) mit echten Listen; der Hinweis „Achtung: Bitte prüfen Sie die Begründungen Ihrer Einschätzungen: Sie werden veröffentlicht. …“ ist hörbar. Nach „Zurück zum Veröffentlichen“ sind Sie wieder in Schritt 2, Ihre Wahl aus Schritt 1 ist noch da.
- **Schritt 3:** Die Gruppe „Unter welchem Beitragsprofil soll der Eintrag erscheinen?“ mit dem Hinweis „Angezeigt wird nur der Anzeigename des Profils, nicht Ihr Name und nicht Ihre Organisation.“; der Hinweis „Ihr Eintrag wird als „Unabhängige Angaben“ gekennzeichnet.“ Der Dialog „Beitragsprofil anlegen“ setzt den Fokus ins Feld „Anzeigename“, Escape und „Abbrechen“ schließen ihn, der Fokus kehrt zu „Neues Beitragsprofil anlegen“ zurück.
- **Schritt 4 ohne Häkchen:** Fehlerzusammenfassung mit „Bestätigen: Bitte bestätigen Sie, dass Ihre Angaben nach bestem Wissen zutreffen.“, Fokus darauf, der Seitentitel beginnt mit „Fehler:“; der Eintrag führt zum Kontrollkästchen. Der Hinweis „Veröffentlicht wird der jetzige Stand. …“ ist vor dem Knopf hörbar.
- **Erfolg:** Überschrift „Eintrag veröffentlicht“, „Vielen Dank. Ihr Eintrag ist jetzt im Produktverzeichnis sichtbar.“, angesagt wird der neue Seitentitel („Eintrag veröffentlicht – Urlaubsplaner Beispiel“); „Eintrag ansehen“ und „Zurück zum Produkt“.
- **In S41 und S42:** Ihr Eintrag steht unter „Unabhängige Angaben“ mit „veröffentlicht von Prüfprofil Einzelperson · Einzelperson“ und „(aus der Kriterienliste des Beschaffungsprojekts)“; Ihr Name und Ihre Organisation erscheinen nirgends.
- **Ohne Schritt 1 (Schritt 6):** Die Schritte beginnen bei Schritt 2, Schritt 1 ist „erledigt“, und in Schritt 2 gibt es kein „Zurück“. Ist das verständlich?
- **Leseansicht (Schritt 7):** „Kein Zugriff“ an Ort und Stelle, mit verständlichem Text.
- **Optional (Schritt 8):** Statt einer Fehlermeldung lädt die Seite neu und zeigt wieder die Sperre „Prüfstatus fehlt noch“; angesagt wird nur der Seitentitel. Merken Sie, warum? (Die UX-Copy sieht hier eigentlich den Feldfehler „Bitte wählen Sie Ja oder Nein. „Nicht bekannt“ kann nicht veröffentlicht werden.“ in S34a vor; die Anwendung macht es anders. Ihr Urteil hilft bei der Entscheidung.)

### 7.8 Veröffentlicht in S34, aktualisieren und zurückziehen (S36)

**Schritte:**

1. In „Urlaubsplaner Beispiel“ (S34, Überblick) die Karte „Veröffentlichung“ lesen.
2. In S34b eine weitere Einschätzung ändern; zurück zum Überblick.
3. „Eintrag aktualisieren“: bis Schritt 4 durchgehen, ankreuzen, „Eintrag aktualisieren“.
4. Zurück in S34: „Veröffentlichung zurückziehen“; im Dialog zuerst „Eintrag behalten“, dann noch einmal öffnen und „Veröffentlichung zurückziehen“.
5. S41 von „Urlaubsplaner Beispiel“ angemeldet neu laden.
6. Mit Konto 2 („Lesen“) die Karte „Veröffentlichung“ eines veröffentlichten Produkts lesen (dafür vor Schritt 4 einmal nachsehen oder den Eintrag später noch einmal veröffentlichen).

**Prüfen:**

- Die Karte nennt „Veröffentlicht am …. Spätere Änderungen hier werden nicht automatisch übernommen.“ und „Veröffentlicht unter dem Beitragsprofil „Prüfprofil Einzelperson“.“
- Nach Schritt 2 hat „Eintrag aktualisieren“ die Beschreibung „Sie haben seit der Veröffentlichung Änderungen vorgenommen. Möchten Sie den Eintrag aktualisieren?“
- **Aktualisieren:** Überschrift und Titel heißen „Eintrag aktualisieren“; es gibt keinen Schritt 1; in Schritt 3 steht statt der Auswahl „Der Eintrag wird weiter unter dem Beitragsprofil „Prüfprofil Einzelperson“ veröffentlicht. Beim Aktualisieren lässt sich das Profil nicht ändern.“; danach „Eintrag aktualisiert“.
- **Dialog „Veröffentlichung zurückziehen?“:** Er wird als Dialog angesagt, der Fokus steht auf seiner Überschrift; „Der Eintrag ist danach im Produktverzeichnis nicht mehr sichtbar. Ihre Angaben im Projekt bleiben erhalten.“; Knöpfe „Eintrag behalten“ und „Veröffentlichung zurückziehen“. „Eintrag behalten“ und Escape schließen ihn, Fokus zurück auf den Knopf. Ist ein normaler Dialog hier richtig, oder erwarten Sie für eine solche Entscheidung einen Warndialog?
- **Nach dem Zurückziehen:** Ansage „Die Veröffentlichung wurde zurückgezogen.“, Fokus auf der Überschrift „Veröffentlichung“; die Karte sagt „Noch nicht im Produktverzeichnis veröffentlicht.“
- In S41 ist der Eintrag weg (zum Zwischenspeicher siehe 7.1).
- **Leseansicht:** Konto 2 hört den Stand der Veröffentlichung, aber keine Knöpfe.

### 7.9 S51 Erfahrungsbericht, mit der Einwilligung

**Weg:** S41 eines Produkts, am Ende des Bereichs „Unabhängige Angaben“ „Erfahrungsbericht schreiben“. Nehmen Sie „Urlaubsplaner Beispiel“. Ohne Anmeldung öffnet sich zuerst die Anmeldung, danach das Formular.

**Schritte:**

1. Mit Konto 1 das Formular lesen: Pfad „Sie sind hier“ mit „Produkte“, „Urlaubsplaner Beispiel“ und „Erfahrungsbericht“, Überschrift „Erfahrungsbericht zu Urlaubsplaner Beispiel“, Einleitung, „Veröffentlichen als“, „Ihre Erfahrung“, die drei optionalen Fragen, „Zusätzlich einzelne Kriterien einschätzen“, die Einwilligung.
2. Ohne Eingaben „Erfahrungsbericht veröffentlichen“.
3. „Prüfprofil Einzelperson · Einzelperson“ wählen, zwei Sätze schreiben, bei „Mit welchen Hilfsmitteln haben Sie die Software genutzt? (optional)“ Ihr Hilfsmittel eintragen; bei „Wie haben Sie die Software genutzt? (optional)“ „Website oder Webanwendung“ wählen.
4. „Zusätzlich einzelne Kriterien einschätzen“ öffnen; „In Kriterien suchen“ ausprobieren; bei einem Kriterium eine Stufe wählen. Danach bei „Wie haben Sie die Software genutzt?“ einen weiteren Anwendungstyp wählen.
5. Die Einwilligung **nicht** ankreuzen, „Erfahrungsbericht veröffentlichen“. Dann ankreuzen und noch einmal.
6. Optional, Begrenzung: Innerhalb einer Stunde fünf weitere Berichte senden (kurzer Text genügt); beim sechsten sollte die Meldung erscheinen.

**Prüfen:**

- Die drei optionalen Fragen sind als ganze Fragen beschriftet, sichtbar steht nur das Kurzwort („Hilfsmittel“, „Version“, „Anwendungstyp“). Wie der Screenreader die Mehrfachauswahl „Anwendungstyp“ genau benennt, ist **(ungeprüft)**.
- Der Hinweis zu „Ihre Erfahrung“ („Was hat gut funktioniert, was nicht? …“) und zu den Hilfsmitteln („Zum Beispiel Screenreader, Bildschirmlupe, …“) wird mit dem Feld vorgelesen.
- **Fehlerzusammenfassung (Schritt 2):** Einträge zu „Veröffentlichen als“, „Ihre Erfahrung“ („Bitte beschreiben Sie Ihre Erfahrung. Ein oder zwei Sätze genügen.“) und zur Einwilligung; jeder führt zum Feld; Titel mit „Fehler:“.
- **Einwilligung:** Es ist ein Kontrollkästchen, kein eigener Schritt. Sein Text „Ich willige ein, dass mein Bericht mit allen Angaben veröffentlicht wird. Ich weiß, dass daraus Rückschlüsse auf meine Gesundheit möglich sind, …“ und die Beschreibung „Ihr Bericht ist öffentlich sichtbar. Sie können die Einwilligung jederzeit widerrufen, indem Sie den Bericht unter „Meine Beiträge“ zurückziehen. Text und Angaben zu Hilfsmitteln werden dann gelöscht.“ sind beide hörbar. Ohne Häkchen: „Bitte willigen Sie in die Veröffentlichung ein. Ohne Einwilligung können wir den Bericht nicht veröffentlichen.“ Ist Ihnen vor dem Ankreuzen klar, wozu Sie einwilligen?
- **Kriterien (Schritt 4):** „Zusätzlich einzelne Kriterien einschätzen“ sagt seinen Zustand, der Fokus bleibt; der Hinweis „Ihre Einschätzungen erscheinen als Liste bei Ihrem Bericht. Sie werden nicht gezählt …“; jedes Kriterium ist eine Gruppe wie in S34b. Nach dem weiteren Anwendungstyp wird die neue Zahl angesagt („… Kriterien angezeigt.“).
- **Erfolg:** Sie sind auf S41; erst der Seitentitel, dann „Vielen Dank für Ihren Bericht. Er ist jetzt beim Produkt Urlaubsplaner Beispiel sichtbar.“ (siehe 8.5); derselbe Text steht als Hinweis unter der Überschrift. Ihr Bericht steht unter „Erfahrungsberichte“ mit „Genutzte Hilfsmittel: …“.
- **Begrenzung (Schritt 6):** „Bericht nicht veröffentlicht“ mit „Sie haben in kurzer Zeit sehr viele Beiträge veröffentlicht. Bitte warten Sie … Minuten und versuchen Sie es dann erneut.“, der Hinweis erhält den Fokus.

### 7.10 S52 Produkt vorschlagen

**Weg:** S40, „Quarkwerk“ suchen, „Produkt vorschlagen“. Ohne Anmeldung zuerst die Anmeldung. Für 7.13 senden Sie die Vorschläge mit **Konto 2**.

**Schritte:**

1. Ohne Eingaben „Vorschlag senden“.
2. „Produktname“: „Prüfprodukt Vorschlag eins“, „Anbieter“: „Fiktiva IT GmbH“, „Webseite des Produkts (optional)“: `http://pruefprodukt.example`; „Vorschlag senden“.
3. Die Webseite auf `https://pruefprodukt.example` ändern, „Vorschlag senden“.
4. Die Seite neu aufrufen (über S40) und einen zweiten Vorschlag senden: „Prüfprodukt Vorschlag zwei“, „Fiktiva IT GmbH“, ohne Webseite.
5. Optional, Begrenzung: Mehr als fünf Vorschläge am selben Tag senden.

**Prüfen:**

- Überschrift „Produkt zur Aufnahme vorschlagen“ und die Einleitung „Das Produkt, zu dem Sie schreiben möchten, ist noch nicht im Verzeichnis? …“.
- Fehlerzusammenfassung nach Schritt 1 („Bitte geben Sie Produktname an.“ und für den Anbieter); nach Schritt 2 „Bitte geben Sie eine vollständige Webadresse ein, die mit https:// beginnt.“ Der Eintrag zur Webseite nennt ihr Feld mit „(optional)“; stört das in einer Fehlermeldung?
- **Erfolg:** Das Formular verschwindet; der Fokus steht auf dem Hinweis „Danke. Wir prüfen Ihren Vorschlag, in der Regel innerhalb von 5 Werktagen.“ Wird er vollständig vorgelesen?
- **Begrenzung (Schritt 5):** Laut UX-Copy erscheint „Sie haben diese Aktion in kurzer Zeit sehr oft ausgeführt. Bitte warten Sie … Minuten und versuchen Sie es dann erneut.“ Nach dem Quelltext erscheint stattdessen wahrscheinlich die allgemeine Meldung „Ein Fehler ist aufgetreten. …“ **(ungeprüft)**. Bitte notieren Sie, was Sie hören.

### 7.11 S55 Prüfergebnis veröffentlichen (fünf Schritte, mit Vorschau)

S55 ist der Weg für Anbieter und Prüfstellen; ihre Einträge erscheinen als „Angaben der Anbieterseite“. Sie brauchen dafür weder Organisation noch Projekt.

**Weg:** „Beitragen“, Link „Sie bieten Software an oder prüfen sie im Auftrag? Prüfergebnis veröffentlichen“.

**Schritte:**

1. **Ohne passendes Profil:** Mit Konto 1 (bisher nur ein Profil als Einzelperson) die Seite lesen; „Neues Beitragsprofil anlegen“; im Dialog „Prüfprofil Anbieter“ und „Für einen Anbieter“; „Profil anlegen“.
2. **Schritt 1 „Produkt“:** zuerst ohne Eingaben „Weiter“. Dann bei „Produktname“ „Beispiel Office“ tippen und kurz warten; „Beispiel Office“ mit „Anbieter: Muster Software AG“ wählen. Bei „Für welche Verwendungszwecke ist das Produkt gedacht? (optional)“ „HR-Anwendung“ wählen und mit „HR-Anwendung entfernen“ wieder entfernen, dann noch einmal wählen. Bei „Für welche Anwendungstypen gilt das Prüfergebnis?“ „Website oder Webanwendung“ ankreuzen. „Weiter“.
3. **Schritt 2 „Prüfung“:** „Ja“; „Weiter“ ohne Nachweisangaben. Dann „Art der Prüfung“ „BIK BITV-Test (Web)“, „Prüfende Stelle“, „Datum der Prüfung“ (einmal ein Datum in der Zukunft). „Weiteren Prüfnachweis hinzufügen“, beim zweiten dieselbe Art wählen, „Weiter“; dann „Prüfnachweis 2 entfernen“. Einmal „Nein“ wählen: Dialog „Prüfnachweise entfernen?“, „Abbrechen“. „Weiter“.
4. **Schritt 3 „Kriterien (optional)“:** Die Frage nach den Funktionen lesen; ein Kriterium einschätzen, oder „Ohne Kriterien weiter“.
5. **Schritt 4 „Zustimmung“:** zuerst ohne Eingaben „Weiter“; dann „Zustimmung erteilt von“, „für (auftraggebende Stelle)“, „Datum der Zustimmung“ ausfüllen und „Ich bestätige, dass die auftraggebende Stelle der Veröffentlichung zugestimmt hat …“ ankreuzen. „Weiter“.
6. **Schritt 5 „Vorschau und Veröffentlichen“:** zuerst ohne Profil „Prüfergebnis veröffentlichen“; dann „Prüfprofil Anbieter · Anbieter“ wählen; die Vorschau lesen; „Prüfergebnis veröffentlichen“.
7. Auf der Erfolgsseite „Eintrag ansehen“.
8. **Neue Fassung:** „Beitragen“, bei Ihrem Prüfergebnis „Neues Prüfergebnis veröffentlichen“; alle fünf Schritte durchgehen und veröffentlichen.

**Prüfen:**

- **Ohne Profil:** Der Hinweis „Um ein Prüfergebnis zu veröffentlichen, legen Sie zuerst ein Beitragsprofil für einen Anbieter oder eine Prüfstelle an.“ und nur „Neues Beitragsprofil anlegen“. Der Dialog bietet nur „Für einen Anbieter“ und „Für eine Prüfstelle“. Danach: „Das Beitragsprofil „Prüfprofil Anbieter“ wurde angelegt.“, Schritt 1 erscheint, Fokus auf seiner Überschrift.
- Die Einleitung nennt „Ihr Eintrag wird als „Angaben der Anbieterseite“ gekennzeichnet und getrennt von unabhängigen Angaben angezeigt.“
- **Schritte wie in S35:** „Schritt … von 5: …“ wird angesagt, Fokus auf der Überschrift des Schritts; Seitentitel „Schritt 2 von 5: Prüfung – Prüfergebnis veröffentlichen“.
- **Schritt 1:** Die ähnlichen Produkte erscheinen nach einer kurzen Pause unter „Diese Produkte im Verzeichnis haben einen ähnlichen Namen:“, werden aber **nicht angesagt** (siehe 8.6). „Anbieter“ und „Webseite des Produkts“ sind bei einem gewählten Produkt nur lesbar. Der entfernte Verwendungszweck: Fokus zurück ins Feld. Ohne Anwendungstyp: „Bitte wählen Sie mindestens einen Anwendungstyp.“
- **Schritt 2:** Fehlerzusammenfassung mit Einträgen wie „Prüfnachweis 1 – Prüfende Stelle: …“; „Das Datum liegt in der Zukunft. Bitte prüfen Sie es.“; dieselbe Art zweimal: „Für dieses Prüfverfahren gibt es schon einen Prüfnachweis.“ Ein neuer Nachweis setzt den Fokus auf seine „Art der Prüfung“; nach dem Entfernen „Prüfnachweis entfernt.“ Der Dialog „Prüfnachweise entfernen?“: Fokus auf der Überschrift, „Abbrechen“ behält „Ja“.
- **Schritt 3:** Nicht passende Funktionsbereiche sind erreichbar, als nicht verfügbar angesagt und nennen ihren Grund; „Basisfunktionalität“ ist immer gewählt.
- **Schritt 4 (die Zustimmung):** Fehlerzusammenfassung, unter anderem „Bitte bestätigen Sie die Zustimmung der auftraggebenden Stelle.“; der Hinweis „Die Angaben zur Zustimmung werden nicht öffentlich angezeigt. …“ ist hörbar.
- **Schritt 5 ohne Profil:** „Bitte wählen Sie eine Option.“ in der Zusammenfassung.
- **Vorschau:** Sie erscheint erst nach der Wahl des Profils, als Bereich „So erscheint Ihr Eintrag“ (Überschrift Ebene 3), und wird bei jedem Profilwechsel neu gelesen. Darin: Produktname, „Anbieter: …“, die Karte mit „Angaben der Anbieterseite“ (hier kein Überschrift, sondern Text), „veröffentlicht von Prüfprofil Anbieter · Anbieter“, „Was bedeutet das?“, „Veröffentlicht am … · Katalogversion …“, Anwendungstyp und Verwendungszweck „(vom Anbieter angegeben)“, „Auf Barrierefreiheit geprüft: Ja“ mit Ihrem Nachweis, die Bereiche „Welche Nachweise gibt es?“ und „Eingeschätzte Kriterien“ (Ebene 4) mit allen acht Zählungen oder „Keine Einschätzungen einzelner Kriterien veröffentlicht.“. Die Vorschau hat keine Links. Ist klar, dass Sie eine Vorschau hören und noch nichts veröffentlicht ist? Ist die Stelle gut zu finden, ohne dass eine Ansage auf sie hinweist?
- **Erfolg:** Überschrift „Prüfergebnis veröffentlicht“ und „Ihr Prüfergebnis ist veröffentlicht. Sie finden es unter „Meine Beiträge“. …“; der Seitentitel wird angesagt.
- **Neue Fassung (Schritt 8):** Überschrift „Neues Prüfergebnis für Beispiel Office“ mit „Ihre bisherigen Angaben sind vorausgefüllt. …“; das Produkt steht als Text da; in Schritt 4 steht zuerst „Für jede neue Fassung brauchen wir die Zustimmung der auftraggebenden Stelle erneut. Die Angaben aus der letzten Fassung sind nicht vorausgefüllt.“, und die Felder sind leer; in Schritt 5 steht statt der Profilwahl „Der Eintrag wird weiter unter dem Beitragsprofil „Prüfprofil Anbieter“ veröffentlicht. …“. In S42 Ihres Eintrags gibt es danach „Frühere Fassung vom … ansehen“.

### 7.12 S53 Meine Beiträge mit Einträgen; Zurückziehen eines Berichts (Inhalte werden gelöscht)

**Weg:** Hauptnavigation „Beitragen“ mit Konto 1.

**Schritte:**

1. Die Liste lesen: Ihr Erfahrungsbericht, Ihr Prüfergebnis (Version 2) und Ihr zurückgezogener Eintrag aus dem Projekt.
2. Beim Erfahrungsbericht „Veröffentlichung zurückziehen“: den Text im Dialog lesen, „Veröffentlichung zurückziehen“.
3. Beim Prüfergebnis „Veröffentlichung zurückziehen“ öffnen, den Text lesen, „Eintrag behalten“.
4. S41 von „Urlaubsplaner Beispiel“ angemeldet neu laden.

**Prüfen:**

- Jeder Beitrag ist ein Listeneintrag mit Überschrift (Ebene 3) „Produkt – Art“, zum Beispiel „Urlaubsplaner Beispiel – Erfahrungsbericht“, „Beispiel Office – Prüfergebnis“, „Urlaubsplaner Beispiel – Eintrag aus einem Beschaffungsprojekt“. Darunter „Status: Sichtbar“ oder „Status: Zurückgezogen“ und „Veröffentlicht am … unter „…““, beim Prüfergebnis „(Anbieter) · Version 2“, beim zurückgezogenen „· zurückgezogen am …“.
- Die Knöpfe „Neues Prüfergebnis veröffentlichen“ und „Veröffentlichung zurückziehen“ nennen als Beschreibung den Beitrag, zu dem sie gehören; „Eintrag ansehen“ hat den Beitrag in seinem Namen. Ein zurückgezogener Beitrag hat keine Knöpfe.
- **Zurückziehen eines Berichts:** Der Dialog sagt „Ihr Bericht ist danach im Produktverzeichnis nicht mehr sichtbar. Damit widerrufen Sie auch Ihre Einwilligung zur Veröffentlichung. Ihr Text und Ihre Angaben zu Hilfsmitteln werden gelöscht. Ihr Beitragsprofil bleibt bestehen.“ Ist die Folge – endgültiges Löschen des Textes – klar genug, bevor Sie bestätigen?
- **Beim Prüfergebnis** steht stattdessen „Der Eintrag ist danach im Produktverzeichnis nicht mehr sichtbar. Ihr Beitragsprofil bleibt bestehen.“
- **Danach:** Ansage „Die Veröffentlichung wurde zurückgezogen.“, der Fokus steht auf „Status: Zurückgezogen“ des Berichts. Verstehen Sie, wo Sie sind?
- In S41 ist der Bericht nicht mehr da.

### 7.13 S81 Produktvorschläge (Verwaltung)

Diese Seite sehen nur Konten mit der Verwaltungsrolle. Bitte lesen Sie den Hinweis zu Schritt 6, bevor Sie zusammenführen.

**Weg:** Menü „Konto“, Eintrag „Produktvorschläge“ (Konto 1, nachdem die Ansprechperson die Rolle vergeben hat und Sie die Seite neu geladen haben).

**Schritte:**

1. Mit Konto 2 die Adresse der Seite öffnen (aus der Adresszeile von Konto 1 kopieren).
2. Mit Konto 1 die Seite lesen: Überschrift „Produktvorschläge“, je Vorschlag eine Überschrift „„Prüfprodukt Vorschlag eins“ von Fiktiva IT GmbH · vorgeschlagen am …“, darunter Webseite, „Ähnliche Produkte im Verzeichnis: …“ (wenn es welche gibt), „Ins Verzeichnis aufnehmen“, „Ablehnen“.
3. Beim ersten Vorschlag „Ins Verzeichnis aufnehmen“.
4. Beim zweiten „Ablehnen“: im Dialog zuerst ohne Begründung „Ablehnen“, dann eine Begründung schreiben und „Ablehnen“.
5. Im Postfach (Mailpit) die zwei E-Mails an Konto 2 ansehen.
6. Optional, **verändert die Testdaten bis zum Zurücksetzen durch die Ansprechperson:** Mit Konto 2 über den Link der Annahme-E-Mail einen Erfahrungsbericht zu „Prüfprodukt Vorschlag eins“ schreiben; die Adresse seiner Produktseite notieren. Dann mit Konto 1 unter „Produkte zusammenführen“ bei „Welches Produkt ist doppelt?“ „Prüfprodukt“ tippen und „Prüfprodukt Vorschlag eins“ wählen; bei „In welches Produkt soll „Prüfprodukt Vorschlag eins“ aufgehen?“ „Aktenplan“ tippen und „Aktenplan Muster“ wählen; „Zusammenführen“; den Bestätigungsdialog lesen und bestätigen. Danach die notierte Adresse neu laden.

**Prüfen:**

- **Ohne Rolle (Schritt 1):** „Kein Zugriff“ mit „Für diese Seite fehlen Ihnen die Rechte. Wenn Sie glauben, dass das ein Fehler ist, wenden Sie sich an ein Mitglied Ihrer Organisation mit der Rolle „Verwalten“.“ Der Text spricht von einer Rolle in der Organisation, obwohl es hier um eine andere Rolle geht; führt er Sie in die Irre?
- Die Knöpfe „Ins Verzeichnis aufnehmen“ und „Ablehnen“ nennen den Vorschlag, zu dem sie gehören, als Beschreibung.
- **Nach jeder Entscheidung:** Ansage „Erledigt.“; der Fokus geht auf die Überschrift des nächsten Vorschlags; nach dem letzten auf „Es gibt keine offenen Produktvorschläge.“ Ob beim Ablehnen der Fokus kurz auf „Ablehnen“ zurückspringt, bevor er zum nächsten Vorschlag geht, ist **(ungeprüft)**.
- **Dialog „Vorschlag „Prüfprodukt Vorschlag zwei“ ablehnen“:** Der Fokus steht im Feld „Begründung für die vorschlagende Person“; ohne Begründung eine Fehlerzusammenfassung im Dialog; Escape schließt ihn, solange nichts gesendet wird.
- Konnte die E-Mail nicht gesendet werden, sagt die Seite „Die E-Mail an die vorschlagende Person konnte nicht gesendet werden.“ (auf dem lokalen System normalerweise nicht zu sehen).
- **Zusammenführen (Schritt 6):** Nach drei Zeichen erscheinen die Treffer als Gruppe „Gefundene Produkte“, ihre Zahl wird angesagt („1 Produkt gefunden.“). Das zweite Feld erscheint erst nach der ersten Wahl und bietet das doppelte Produkt nicht an. Der Bestätigungsdialog „Produkte zusammenführen“ nimmt den Fokus auf seine Überschrift und sagt „„Prüfprodukt Vorschlag eins“ geht in „Aktenplan Muster“ auf.“ mit „Achtung: Alle Einträge werden danach beim gewählten Produkt angezeigt. Das lässt sich nicht rückgängig machen.“ Ist die Endgültigkeit deutlich genug? Danach „Erledigt.“, der Fokus kehrt zu „Zusammenführen“ zurück.
- **Die alte Adresse** führt zur Produktseite „Aktenplan Muster“; Ihr Bericht steht dort unter „Unabhängige Angaben“. Merken Sie, dass Sie auf einer anderen Seite gelandet sind (es gibt keine eigene Ansage, nur den Seitentitel)?

## 8. Bekannte offene Punkte, für die wir Ihr Urteil brauchen

Diese Punkte sind bekannt und bewusst noch nicht geändert, weil nur Ihre Prüfung zeigt, ob sie stören. Bitte geben Sie zu jedem ein kurzes Urteil im Bericht: „stört nicht“, „stört“ (mit Schweregrad nach Abschnitt 9) oder „nicht geprüft“.

### 8.1 „Wird geladen …“ (TD-41)

Die Ladeanzeige sagt „Wird geladen …“ jedes Mal an, wenn etwas geladen wird.

- **S10, Schritte 2 und 3:** Nach jedem Häkchen werden die Optionen der nächsten Schritte neu berechnet; das kann je Häkchen eine Ansage „Wird geladen …“ auslösen.
- **Nach der Anmeldung im Overlay (5.8):** Auf „Sie sind wieder angemeldet. Ihre Eingaben sind erhalten.“ folgt gleich „Wird geladen …“.
- **Teil C:** S41 und S42 laden ihre Daten, bevor die Seite erscheint; S40 lädt bei jeder Suche.

Frage: Überdeckt oder unterbricht die Ansage etwas, das Sie hören wollten, oder kommt sie so oft, dass sie stört?

### 8.2 Zwei Warndialoge gleichzeitig (S6-01 P3)

Wenn sich, während die Sitzungswarnung offen ist, die nächste Grenze ändert (von „ohne Aktion“ zur festen Höchstdauer von 8 Stunden), schließt sich die Warnung und öffnet sich neu. Für etwa 75 Millisekunden gibt es dann zwei Warndialoge.

Nur auf dem lokalen System mit den kurzen Zeiten aus 2.3 prüfbar: Anmelden, 5 Minuten nichts tun (die Warnung erscheint, Grenze „ohne Aktion“ nach 10 Minuten). In einem zweiten Fenster mit demselben Konto vor Minute 10 eine Seite neu laden. Im ersten Fenster nichts tun: Bei Minute 10 wechselt die Warnung zu „Ihre Sitzung endet in … Minuten und kann nicht mehr verlängert werden. …“ (feste Grenze nach 13 Minuten).

Frage: Hören Sie die Warnung doppelt, abgeschnitten oder gar nicht? Steht der Fokus danach auf „Schließen“?

### 8.3 Wechsel der Organisation (TD-66, seit v1 behoben)

Wer Mitglied in mehreren Organisationen ist, wechselt die aktive Organisation im Kopfbereich („Organisation wechseln“). Seit Sprint 08 wird der Wechsel angesagt: „Organisation gewechselt: …“; der Knopf heißt danach „Organisation: …“ und behält den Fokus. Wer gerade auf der Mitgliederseite S21 ist, kommt stattdessen auf die Mitgliederseite der neuen Organisation, ohne diese Ansage.

Prüfbar, wenn Ihr Konto in zwei Organisationen ist (eine eigene und eine, in die Sie eingeladen wurden). Frage: Hören Sie die Ansage einmal, und merken Sie, dass der Wechsel stattgefunden hat? In Teil C endet dabei auch ein Abgleich in S41 und S42.

### 8.4 Auswahlfeld auf dem Telefon antippen (#102)

In automatischen Tests auf einem Telefonformat verdeckt die schwebende Beschriftung des Auswahlfelds die Eingabe; der Test öffnet die Liste darum über den Fokus und nicht durch Antippen. Ob echtes Antippen die Liste öffnet, hat noch niemand geprüft.

Mit Chrome unter Android und Safari unter iOS (wenn das lokale System für das Telefon erreichbar ist, Abschnitt 12.2): In S10 das Feld „Verwendungszweck“ einmal auf der Beschriftung und einmal daneben antippen, mit und ohne Screenreader. Öffnet sich die Liste der Optionen? Erscheint sie bei offener Bildschirmtastatur vollständig? Wenn Zeit ist, dasselbe in S40 (Feld „Verwendungszweck“ hinter „Filter und Sortierung“) und in S55 Schritt 1 (Verwendungszwecke).

Das Issue nennt die alte Filterseite (`/filters`, Feld „Produkt-Typen“). Auf Staging öffnet „Kriterien zusammenstellen“ diese Seite noch; wenn Sie Zeit haben, prüfen Sie dort dasselbe.

### 8.5 Ansage nach einem Seitenwechsel (S6-22a P4)

An diesen Stellen wechselt die Seite, und eine Bestätigung wird angesagt; unmittelbar davor oder danach kommt der Seitentitel der neuen Seite:

- nach „Projekt anlegen“ (6.6 Schritt 2) und nach „Produkt entfernen“ (6.6 Schritt 9);
- nach „Profil anlegen“ auf S50 (7.6): erst „Meine Beiträge – ProcureAccess“, dann „Das Beitragsprofil „…“ wurde angelegt.“;
- nach „Erfahrungsbericht veröffentlichen“ (7.9): erst der Titel von S41, dann „Vielen Dank für Ihren Bericht. …“.

Frage: Hören Sie beides? Wird die Bestätigung vom Seitentitel abgeschnitten?

### 8.6 Ähnliche Produkte erscheinen ohne Ansage (S55 Schritt 1)

In S55 Schritt 1 erscheinen beim Tippen des Produktnamens nach einer kurzen Pause die ähnlichen Produkte als Gruppe von Optionen unter dem Feld. Das wird nicht angesagt. (In S33 dagegen wird der Hinweis auf ein vorhandenes Produkt angesagt, 7.5; in S81 die Trefferzahl, 7.13.)

Frage: Merken Sie, dass die Auswahl erschienen ist? Brauchen Sie eine Ansage?

### 8.7 Gleich benannte Stellen im Verzeichnis

- In S40 haben zwei verschiedene Produkte denselben Link „Beispiel Office“; nur die Zeile danach nennt den Anbieter.
- In S41 trägt jede aufgeklappte Karte eines Bereichs denselben Namen (die Herkunft, zum Beispiel „Angaben der Anbieterseite“), und jeder Erfahrungsbericht hat die Überschrift „Unabhängige Angaben“.

Frage: Finden Sie sich mit Überschriften- und Bereichsnavigation zurecht, oder brauchen Sie unterscheidbare Namen?

## 9. Einen Befund melden

### 9.1 Ein Befund je Problem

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

### 9.2 Schweregrade

Die drei Stufen stammen aus TESTING §7.2. Die Beschreibungen sind eine Orientierung; im Zweifel entscheidet Ihr Urteil.

- **blocker:** Eine Aufgabe lässt sich mit Tastatur oder Screenreader nicht erledigen, oder eine Information fehlt oder ist falsch, sodass man falsch entscheidet. Mit einem offenen Blocker geht keine Fassung in den Betrieb (A11Y-07).
- **major:** Die Aufgabe gelingt, aber nur mit erheblichem Mehraufwand, über Umwege oder mit Rätselraten; ein Verstoß gegen WCAG 2.1 AA ohne vollständige Blockade. Ein Major braucht ein Issue und eine geplante Behebung, hält aber allein nichts auf.
- **minor:** Stört oder verwirrt, ohne die Aufgabe zu erschweren, etwa eine doppelte Ansage oder eine ungeschickte Formulierung.

Im Produktverzeichnis gilt als „Information, die fehlt oder falsch ist“ besonders: eine Angabe, deren Herkunft (Anbieterseite oder unabhängig) beim Hören nicht klar ist, eine fehlende Angabe „Auf Barrierefreiheit geprüft“ oder eine unvollständige Zählung.

### 9.3 Was sonst hilft

- Wörtliche Ansagen sind wertvoller als Beschreibungen.
- Ein Befund, der auf mehreren Seiten auftritt, ist ein Befund mit einer Liste der Seiten.
- Unklare Texte sind auch Befunde. Die Texte stehen in der UX-Copy und werden dort geändert; Ihr Vorschlag hilft.
- Bildschirmfotos oder Aufnahmen sind willkommen, aber nicht nötig.

## 10. Vorlage für Ihren Prüfbericht

Die Ansprechperson legt den Bericht als `docs/a11y-reports/JJJJ-MM-TT_m2-m6.md` im Projekt ab (TESTING §7.2). Prüfen Sie Teil C an einem eigenen Tag, kann es auch ein zweiter Bericht sein.

```text
Prüfbericht ProcureAccess – Meilensteine M2 bis M6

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
- Teil C (Abschnitt 7): 7.2 … 7.13 – ebenso
- Excel-Datei: anonymer Export / Export der gespeicherten Liste
- Erscheinungsbilder: hell / dunkel / hoher Kontrast
- Zoom 400 % bzw. 320 Pixel: welche Seiten

Urteil zu den offenen Punkten (Abschnitt 8):
- 8.1 „Wird geladen …“: stört nicht / stört (Schweregrad) / nicht geprüft
- 8.2 Zwei Warndialoge: …
- 8.3 Wechsel der Organisation: …
- 8.4 Antippen auf dem Telefon (#102): öffnet / öffnet nicht (Gerät, Browser, Seite)
- 8.5 Ansage nach Seitenwechsel: …
- 8.6 Ähnliche Produkte ohne Ansage: …
- 8.7 Gleich benannte Stellen: …

Fragen aus Teil C (kurz):
- 7.7 Prüfstatus während des Veröffentlichens geändert (Schritt 8): …
- 7.8 Dialog oder Warndialog beim Zurückziehen: …
- 7.10 Meldung bei zu vielen Vorschlägen (wörtlich): …
- 7.13 Text „Kein Zugriff“ auf S81: …

Befunde:
1. [Schweregrad] [Screen] Titel
2. …

Gesamteindruck (frei):
…
```

## 11. Was nicht geprüft wird

- **Inhalt der Kriterien und Produkte:** Auf dem lokalen System sind Kriterien (T.1) und Produkte erfunden; der echte Katalog 2026.1 kommt später und wird dann eigens geprüft.
- **Was die Testdaten nicht zeigen:**
  - „Damals nicht im Katalog“ steht in jeder Zählung, ist aber auf dem lokalen System immer 0: Dafür bräuchte es Einträge und Listen aus zwei verschiedenen Katalogversionen. Die Erklärung „Das Kriterium kam nach der Veröffentlichung in den Katalog. Das ist kein Mangel des Produkts.“ erscheint darum nicht.
  - Der Hinweis auf einen alten Eintrag („Dieser Eintrag ist … Monate alt. …“) erscheint erst nach 18 Monaten; alle Einträge sind jünger.
  - Konformitätsberichte und ihr Hochladen gibt es noch nicht; überall steht „Kein Konformitätsbericht angegeben“.
- **Melden und Moderation** von Einträgen (Meilenstein M7) sind noch nicht gebaut.
- **Alte Seiten** (Produktliste, alte Filterseite `/filters`): werden ersetzt; nur die alte Filterseite für #102 (Abschnitt 8.4), wenn Sie Zeit haben.
- **Rechtliche Seiten** (Impressum, Datenschutz, Erklärung zur Barrierefreiheit): Ihre Texte stehen noch aus.
- **Fehler, die sich von Hand kaum erzeugen lassen:** gleichzeitige Änderungen an einem Eintrag („Der Eintrag wird gerade an anderer Stelle geändert. …“), doppelt gesendete Anfragen und die meisten Begrenzungen außer denen in 7.9 und 7.10.

## 12. Für die Ansprechperson: offene Punkte vor der Prüfung (TD-49)

Dieser Abschnitt ist nicht für die Prüferin oder den Prüfer. Er sammelt, was TD-49 (#311) vor dem Termin offen lässt, jeweils mit einer Empfehlung; entscheiden müssen Sie.

### 12.1 Termin und Vorbereitung

- **Termin:** Noch keiner. Die Prüfung ist Teil des Tors G-P (GP.5); ihre Befunde behebt S7-18. Vorschlag: drei Termine, Teil A (Staging, etwa 2 Stunden), Teil B (lokal, etwa 3 Stunden), Teil C (lokal, etwa 4 Stunden); B und C auf derselben lokalen Datenbank, weil C Konto, Organisation, Liste und Projekt aus B nutzt.
- **Stand:** Ein Commit für alle Teile; Staging darauf ausrollen, das lokale System auf demselben Commit vor Teil B frisch aufsetzen (`docker compose -f docker-compose.yml -f docker-compose.dev.yml down -v`, dann `up --build`; `TECHNICAL` §2.2).
- **Die API nicht neu starten, solange die Prüfung läuft:** Im Modus `Development` baut die API bei jedem Start die Beispieldaten neu auf und löscht dabei die Benutzerkonten (`TECHNICAL` §2.2). Konten und Profile der Prüferin oder des Prüfers wären weg.
- **Verwaltungsrolle für Teil C:** nachdem Konto 1 registriert ist, `docker compose -f docker-compose.yml -f docker-compose.dev.yml run --rm api roles grant <Adresse von Konto 1> PlatformAdmin` (`TECHNICAL` §5.2). Der Befehl startet die API nicht als Server, berührt also die Konten nicht. Ob er mit den Dateien des Entwicklungsstacks so läuft, ist **(ungeprüft)**; `docs/codebase/commands.md` nennt `docker compose run --rm api roles …`.
- **Nach der Prüfung:** Das Zusammenführen in 7.13 lässt sich nicht rückgängig machen, und die Veröffentlichungen der Prüfung bleiben im lokalen Verzeichnis. Das lokale System danach mit `down -v` zurücksetzen.
- **Ablage:** Bericht nach `docs/a11y-reports/`; je Befund ein Issue mit `a11y` und `blocker`, `major` oder `minor`. Erst mit dem Bericht kann A11Y-07 aktiv werden und #311 schließen.

### 12.2 Telefonprüfungen

Seit S7-09 hören die Ports des lokalen Systems nur auf `127.0.0.1`; ein Telefon erreicht es nicht. Betroffen sind die Telefonprüfungen der Teile B und C, die Geräteprüfungen aus TESTING §7.2 und #102 (8.4).

- **(a) Ohne Telefon im lokalen Teil:** Telefonprüfungen nur auf Staging (Teil A und die alte Filterseite für #102). S10, S11 und das Verzeichnis bleiben auf dem Telefon ungeprüft.
- **(b) Freigabe im lokalen Netz für den Prüftag (Empfehlung):** eine nicht eingecheckte Zusatzdatei, die dem Dienst `client` eine zweite Bindung `"<LAN-Adresse>:4200:80"` gibt (die API erreicht der Client über sein nginx, ein zweiter Port ist nicht nötig), nur in einem vertrauenswürdigen Netz, am Ende des Tages wieder entfernen. Folgen: Über eine LAN-Adresse mit `http` ist die Seite kein „sicherer Kontext“; „Link kopieren“ (S15, S41) scheitert dort und zeigt seinen Ersatzhinweis. Anmelden geht, weil die Cookies in `Development` nur bei HTTPS `Secure` sind. Links in E-Mails zeigen auf `http://localhost:4200` und funktionieren nur am Rechner. **(ungeprüft:** ob die Anwendung über die LAN-Adresse sonst vollständig läuft.)
- **(c) Ein Tunnel über einen fremden Dienst:** macht das lokale System öffentlich erreichbar und wäre ein neues Werkzeug mit eigener Lizenz- und Datenschutzfrage. Nicht empfohlen.

### 12.3 Die doppelte Warnung mit kurzen Sitzungszeiten (S6-01 P3)

Unverändert seit v1: Nur eine API aus dem Quelltext (`TECHNICAL` §2.3) mit `Session__IdleTimeout=00:10:00` und `Session__AbsoluteTimeout=00:13:00` macht 8.2 prüfbar, weil `docker-compose.yml` keine `Session:*`-Werte an die API weitergibt. Sie läuft auf denselben Ports wie das lokale System, also nicht gleichzeitig mit Teil B oder C. Vorschlag: am Ende des Termins von Teil B, etwa 20 Minuten; oder auslassen, dann „nicht geprüft“ im Bericht und der Punkt bleibt bei TD-41.

### 12.4 #102

Das Issue nennt die alte Filterseite, die mit der Freischaltung von 2026.1 verschwindet. Vorschlag (wie S7-17): nach der Prüfung #102 auf das Feld „Verwendungszweck“ in S10 umbenennen und, wenn das Antippen funktioniert, den Kommentar in `e2e/configurator/s10-step1.spec.ts` ergänzen, den das Issue verlangt. Ohne Telefon (12.2 (a)) bleibt #102 offen.
