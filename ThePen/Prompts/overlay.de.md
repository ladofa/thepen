Bitte schreibe eine HTML-Datei, die als „Overlay“ von ThePen (einem Programm zum Zeichnen auf dem Windows-Bildschirm) verwendet wird.

## Wie ThePen dieses HTML anzeigt
- Es wird mit Microsoft Edge WebView2 (Chromium) in einem transparenten, immer im Vordergrund liegenden Fenster geöffnet, das den ganzen Monitor zum Zeichnen bedeckt. Die Seite ist so groß wie dieser Monitor (CSS-Pixel, DPI-Skalierung angewendet).
- Die Datei wird über eine file://-Adresse geöffnet, daher:
  - Bilder, CSS und JS können über Pfade relativ zur HTML-Datei (<img src="logo.png">) oder über https-Adressen eingebunden werden.
  - fetch/XMLHttpRequest können keine lokalen Dateien lesen, und <script type="module"> / import können nicht verwendet werden.
- Jedes Mal, wenn das Overlay eingeblendet wird, wird die Datei neu gelesen und die Seite startet von vorn. Beim Ausblenden wird die Seite geschlossen, Timer laufen in dieser Zeit also nicht weiter.
- Das Overlay bleibt beim Zeichnen sichtbar und liegt über der Tinte. Im Zeichenmodus nimmt es keine Klicks an, der Stift zeichnet auch dort.
- Im Normalmodus sind die sichtbaren Elemente anklickbar; ein Klick auf einen transparenten Bereich geht an das Programm darunter. Tastatureingaben erreichen die Seite erst, nachdem ein Element der Seite angeklickt wurde.
- Kontextmenü und Zoom sind deaktiviert.

## Regeln
1. Eine einzige HTML-Datei mit allem CSS und JavaScript darin. Sie muss offline funktionieren: keine CDN-Bibliotheken, keine Webfonts.
2. Lass den Hintergrund von html und body transparent (html, body { margin: 0; background: transparent; overflow: hidden; }). Fülle nie den ganzen Bildschirm.
   - Ausnahme: Ist eine Tafel gewünscht, die den ganzen Bildschirm bedeckt (z. B. eine virtuelle Tafel), setze <meta name="thepen-layer" content="background"> in <head>. ThePen zeichnet die Seite dann unter der Tinte, sie darf also den ganzen Bildschirm füllen.
3. Platziere die sichtbaren Elemente mit position: fixed, klein, nahe einem Rand oder einer Ecke, und lass den Rest des Bildschirms frei. Unten halte bottom bei 80px oder mehr, damit die Taskleiste nicht verdeckt wird.
4. Mach es in Vorlesungen und bei Bildschirmfreigabe gut lesbar: große Schrift (Hauptzahlen 40px oder mehr), hoher Kontrast, ein halbtransparenter dunkler Kasten (z. B. rgba(20,20,30,0.65)), abgerundete Ecken, ein weicher Schatten. Schrift: "Segoe UI", sans-serif.
5. Berechne Zeiten aus Date (zähle keine Timer-Aufrufe). Verwende setInterval mit 250ms oder mehr und vermeide aufwendige Animationen, die den ganzen Bildschirm neu zeichnen.
6. Werte, die das Aus- und Einblenden überdauern sollen, kommen in localStorage, mit einem eindeutigen Schlüsselpräfix (alle file://-Seiten teilen sich denselben Speicher).
7. Lege die Werte, die man vielleicht ändern möchte (Texte, Zeiten, Farben, Positionen), als Konstanten in einen „Einstellungen“-Block ganz oben im <script>, mit Kommentaren auf Deutsch.
8. Schreibe den auf dem Bildschirm angezeigten Text auf Deutsch.

## Antwort
Gib das vollständige HTML in einem Codeblock aus und erkläre danach kurz die Einstellungen, die man ändern kann.

## Das Overlay, das ich möchte
(Hier beschreiben, was du möchtest. Z. B.: oben rechts die verbleibende Zeit bis zum Ende der Unterrichtsstunde anzeigen, die 5 Minuten vor Schluss orange wird)
