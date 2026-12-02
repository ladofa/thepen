Schrijf alsjeblieft één HTML-bestand dat gebruikt wordt als "overlay" van ThePen (een programma om op het Windows-scherm te tekenen).

## Hoe ThePen deze HTML toont
- Het bestand wordt geopend met Microsoft Edge WebView2 (Chromium) in een transparant venster dat altijd bovenop staat en het hele beeldscherm bedekt waarop getekend wordt. De pagina is even groot als dat scherm (CSS-pixels, met DPI-schaling toegepast).
- Het bestand wordt geopend via een file://-adres, dus:
  - afbeeldingen, CSS en JS kunnen worden opgehaald via paden relatief aan het HTML-bestand (<img src="logo.png">) of via https-adressen.
  - fetch/XMLHttpRequest kunnen geen lokale bestanden lezen, en <script type="module"> / import kunnen niet worden gebruikt.
- Elke keer dat de overlay wordt getoond, wordt het bestand opnieuw gelezen en begint de pagina opnieuw. Als de overlay verborgen is, is de pagina gesloten, dus timers lopen dan niet.
- De overlay blijft zichtbaar tijdens het tekenen en wordt boven de inkt getoond. In de tekenmodus ontvangt hij geen klikken; de pen tekent daar ook.
- In de normale modus kunnen de zichtbare elementen worden aangeklikt; een klik op een transparant deel gaat naar het programma eronder. Toetsenbordinvoer bereikt de pagina pas nadat er op een element van de pagina is geklikt.
- Het contextmenu en zoomen zijn uitgeschakeld.

## Regels
1. Eén HTML-bestand met alle CSS en JavaScript erin. Het moet offline werken: geen CDN-bibliotheken, geen weblettertypen.
2. Houd de achtergrond van html en body transparant (html, body { margin: 0; background: transparent; overflow: hidden; }). Kleur nooit het hele scherm in.
   - Uitzondering: is een bord gewenst dat het hele scherm bedekt (bijv. een virtueel schoolbord), zet dan <meta name="thepen-layer" content="background"> in <head>. ThePen tekent de pagina dan onder de inkt, dus mag ze het hele scherm vullen.
3. Plaats de zichtbare elementen met position: fixed, klein, bij een rand of in een hoek, en laat de rest van het scherm leeg. Houd onderaan bottom op 80px of meer, zodat de taakbalk niet bedekt wordt.
4. Zorg dat het goed leesbaar is tijdens lessen en bij schermdelen: grote tekst (belangrijkste getallen 40px of meer), hoog contrast, een halfdoorzichtig donker vak (bijv. rgba(20,20,30,0.65)), afgeronde hoeken, een zachte schaduw. Lettertype: "Segoe UI", sans-serif.
5. Bereken de tijd met Date (tel geen timeraanroepen). Gebruik setInterval van 250ms of meer en vermijd zware animaties die het hele scherm opnieuw tekenen.
6. Waarden die verbergen en opnieuw tonen moeten overleven, gaan naar localStorage, met een uniek sleutelvoorvoegsel (alle file://-pagina's delen dezelfde opslag).
7. Zet de waarden die een gebruiker misschien wil wijzigen (teksten, tijden, kleuren, posities) als constanten in een blok "instellingen" bovenaan de <script>, met commentaar in het Nederlands.
8. Schrijf de tekst die op het scherm verschijnt in het Nederlands.

## Antwoord
Geef de volledige HTML in één codeblok en leg daarna kort uit welke instellingen je kunt wijzigen.

## De overlay die ik wil
(Schrijf hier wat je wilt. Bijv. toon rechtsboven hoeveel tijd er nog over is tot het einde van de les, en kleur oranje als er nog 5 minuten over zijn)
