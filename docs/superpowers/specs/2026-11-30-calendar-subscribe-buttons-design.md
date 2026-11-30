# Kalender-Abo per Klick (Google / Apple)

## Ziel
Mitglieder sollen ihren Einsatzkalender mit einem Klick in Google Calendar oder Apple Kalender abonnieren können. Bisher muss man dafür die ICS-URL kopieren und von Hand einfügen.

## Nicht-Ziele
- Kein Outlook-Button.
- Keine Änderung an API oder ICS-Feed.
- Keine Absicherung der Token-Endpunkte. Das ist ein eigenes Thema für alle Endpunkte.

## Ansätze
1. **Deep-Links im Frontend (gewählt):** Aus der vorhandenen `CalendarUrl` werden Links gebaut. Das kommt ohne Abhängigkeiten und ohne Backend-Änderung aus.
2. Herunterladbare `.ics`-Datei: Das wäre ein einmaliger Import, kein Abo, und Updates kämen nicht an. Deshalb verworfen.
3. Google Calendar API mit OAuth: zu viel Aufwand für denselben Effekt. Deshalb verworfen.

## Design
Die Änderung betrifft `Web/Pages/Settings/SettingsPage.razor` und `SettingsPageBase.cs`.

- Die Buttons erscheinen nur, wenn eine `CalendarUrl` existiert. Sie stehen zwischen dem URL-Feld und „URL neu erstellen / invalidieren“.
- Der Button **„Google Calendar“** führt auf `https://calendar.google.com/calendar/r?cid=` plus die URL-kodierte webcal-URL. Er öffnet sich in einem neuen Tab.
- Der Button **„Apple Kalender“** führt auf die `CalendarUrl`, bei der `https://` bzw. `http://` durch `webcal://` ersetzt ist.
- Neben „URL neu erstellen“ steht dieser Hinweis: „Wenn du die URL neu erstellst oder invalidierst, funktioniert ein bestehendes Kalender-Abo nicht mehr und muss neu hinzugefügt werden.“
- Das Kopierfeld bleibt für andere Kalender-Apps erhalten.

## Dem Umsetzer überlassen
- Icons und Button-Variante (MudBlazor, passend zum bestehenden Stil).
- Wo genau die beiden URLs berechnet werden, z. B. als Properties in `SettingsPageBase`.
