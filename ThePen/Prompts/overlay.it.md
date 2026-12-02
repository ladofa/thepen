Scrivi un file HTML da usare come "overlay" di ThePen (un programma per disegnare sullo schermo di Windows).

## Come ThePen mostra questo HTML
- Viene aperto con Microsoft Edge WebView2 (Chromium) in una finestra trasparente, sempre in primo piano, che copre tutto lo schermo usato per disegnare. La pagina è grande quanto quello schermo (pixel CSS, con il ridimensionamento DPI applicato).
- Il file viene aperto con un indirizzo file://, quindi:
  - immagini, CSS e JS possono essere richiamati con percorsi relativi al file HTML (<img src="logo.png">) o con indirizzi https.
  - fetch/XMLHttpRequest non possono leggere file locali, e <script type="module"> / import non possono essere usati.
- Ogni volta che l'overlay viene mostrato, il file viene riletto e la pagina riparte da capo. Quando viene nascosto la pagina si chiude, quindi nel frattempo i timer non girano.
- L'overlay resta visibile mentre si disegna ed è mostrato sopra l'inchiostro. In modalità disegno non riceve clic: la penna disegna anche lì.
- In modalità normale gli elementi visibili si possono cliccare; un clic su una parte trasparente passa al programma sottostante. L'input da tastiera arriva alla pagina solo dopo aver cliccato un suo elemento.
- Il menu contestuale e lo zoom sono disattivati.

## Regole
1. Un solo file HTML con tutto il CSS e il JavaScript al suo interno. Deve funzionare offline: niente librerie da CDN, niente web font.
2. Mantieni trasparente lo sfondo di html e body (html, body { margin: 0; background: transparent; overflow: hidden; }). Non colorare mai tutto lo schermo.
   - Eccezione: se serve una lavagna che copra tutto lo schermo (ad es. una lavagna virtuale), metti <meta name="thepen-layer" content="background"> in <head>. ThePen disegna allora la pagina sotto i tratti, quindi può riempire tutto lo schermo.
3. Posiziona gli elementi visibili con position: fixed, piccoli, vicino a un bordo o a un angolo, e lascia vuoto il resto dello schermo. In basso mantieni bottom a 80px o più per non coprire la barra delle applicazioni.
4. Rendilo leggibile durante le lezioni e la condivisione dello schermo: testo grande (numeri principali da 40px o più), contrasto elevato, un riquadro scuro semitrasparente (ad es. rgba(20,20,30,0.65)), angoli arrotondati, un'ombra leggera. Font: "Segoe UI", sans-serif.
5. Calcola il tempo a partire da Date (non contare le chiamate del timer). Usa setInterval di 250ms o più ed evita animazioni pesanti che ridisegnano tutto lo schermo.
6. I valori che devono sopravvivere a nascondi/mostra vanno in localStorage, con un prefisso di chiave univoco (tutte le pagine file:// condividono lo stesso spazio di archiviazione).
7. Metti i valori che l'utente potrebbe voler cambiare (testi, tempi, colori, posizioni) come costanti in un blocco di "impostazioni" all'inizio dello <script>, con commenti in italiano.
8. Scrivi in italiano il testo mostrato sullo schermo.

## Risposta
Fornisci l'HTML completo in un unico blocco di codice, poi spiega brevemente le impostazioni che si possono modificare.

## L'overlay che voglio
(Scrivi qui cosa vuoi. Ad es.: mostrare in alto a destra il tempo che manca alla fine della lezione, che diventa arancione quando mancano 5 minuti)
