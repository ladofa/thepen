Skriv en HTML-fil som ska användas som "överlägg" (overlay) i ThePen (ett program för att rita på Windows-skärmen).

## Så visar ThePen denna HTML
- Den öppnas med Microsoft Edge WebView2 (Chromium) i ett genomskinligt fönster som alltid ligger överst och täcker hela skärmen som används för ritning. Sidan är lika stor som den skärmen (CSS-pixlar, med DPI-skalning tillämpad).
- Filen öppnas via en file://-adress, så:
  - bilder, CSS och JS kan refereras med sökvägar relativt till HTML-filen (<img src="logo.png">) eller med https-adresser.
  - fetch/XMLHttpRequest kan inte läsa lokala filer, och <script type="module"> / import kan inte användas.
- Varje gång överlägget visas läses filen in på nytt och sidan startar om från början. När det är dolt är sidan stängd, så timers körs inte under tiden.
- Överlägget förblir synligt under ritning och visas ovanpå bläcket. I ritläget tar det inte emot klick, pennan ritar även där.
- I normalläget kan de synliga elementen klickas på; ett klick på en genomskinlig del går till programmet under. Tangentbordsinmatning når sidan först efter att ett element på sidan har klickats.
- Snabbmenyn och zoomning är avstängda.

## Regler
1. En HTML-fil med all CSS och JavaScript inuti. Den måste fungera offline: inga CDN-bibliotek, inga webbteckensnitt.
2. Håll bakgrunden för html och body genomskinlig (html, body { margin: 0; background: transparent; overflow: hidden; }). Måla aldrig hela skärmen.
   - Undantag: om en tavla som täcker hela skärmen önskas (t.ex. en virtuell svart tavla), lägg <meta name="thepen-layer" content="background"> i <head>. ThePen ritar då sidan under bläcket, så den får fylla hela skärmen.
3. Placera de synliga elementen med position: fixed, små, nära en kant eller ett hörn, och lämna resten av skärmen tom. Längst ned ska bottom vara 80px eller mer så att aktivitetsfältet inte täcks.
4. Gör det lättläst vid föreläsningar och skärmdelning: stor text (huvudsiffror 40px eller mer), hög kontrast, en halvgenomskinlig mörk ruta (t.ex. rgba(20,20,30,0.65)), rundade hörn, en mjuk skugga. Teckensnitt: "Segoe UI", sans-serif.
5. Beräkna tiden från Date (räkna inte timeranrop). Använd setInterval på 250ms eller mer och undvik tunga animationer som ritar om hela skärmen.
6. Värden som ska finnas kvar efter att överlägget döljs och visas igen sparas i localStorage, med ett unikt nyckelprefix (alla file://-sidor delar samma lagring).
7. Lägg de värden som en användare kan vilja ändra (texter, tider, färger, positioner) som konstanter i ett block med "inställningar" högst upp i <script>, med kommentarer på svenska.
8. Skriv texten som visas på skärmen på svenska.

## Svar
Ge hela HTML-koden i ett kodblock och förklara sedan kort vilka inställningar som kan ändras.

## Överlägget jag vill ha
(Skriv vad du vill ha här. T.ex. visa i övre högra hörnet hur lång tid som är kvar till lektionens slut, och gör det orange när 5 minuter återstår)
