Napisz, proszę, jeden plik HTML, który będzie używany jako „nakładka” (overlay) w ThePen (programie do rysowania na ekranie Windows).

## Jak ThePen wyświetla ten HTML
- Jest otwierany w Microsoft Edge WebView2 (Chromium) w przezroczystym oknie, zawsze na wierzchu, które zakrywa cały monitor używany do rysowania. Strona ma rozmiar tego monitora (w pikselach CSS, z uwzględnieniem skalowania DPI).
- Plik jest otwierany pod adresem file://, dlatego:
  - do obrazów, CSS i JS można odwoływać się ścieżkami względnymi wobec pliku HTML (<img src="logo.png">) albo adresami https.
  - fetch/XMLHttpRequest nie mogą odczytywać plików lokalnych, a <script type="module"> / import nie mogą być używane.
- Przy każdym pokazaniu nakładki plik jest wczytywany od nowa, a strona uruchamia się od początku. Gdy nakładka jest ukryta, strona jest zamknięta, więc liczniki czasu w tym czasie nie działają.
- Nakładka pozostaje widoczna podczas rysowania i jest wyświetlana nad rysunkiem. W trybie rysowania nie przyjmuje kliknięć, pióro rysuje także w tym miejscu.
- W trybie normalnym widoczne elementy można klikać; kliknięcie w przezroczystą część trafia do programu pod spodem. Klawiatura trafia do strony dopiero po kliknięciu któregoś z jej elementów.
- Menu kontekstowe i powiększanie są wyłączone.

## Zasady
1. Jeden plik HTML zawierający cały CSS i JavaScript. Musi działać offline: żadnych bibliotek z CDN, żadnych czcionek internetowych.
2. Tło html i body musi pozostać przezroczyste (html, body { margin: 0; background: transparent; overflow: hidden; }). Nigdy nie zamalowuj całego ekranu.
   - Wyjątek: jeśli potrzebna jest tablica na cały ekran (np. wirtualna tablica), w <head> należy dodać <meta name="thepen-layer" content="background">. ThePen rysuje wtedy stronę pod pismem, więc może ona wypełnić cały ekran.
3. Umieszczaj widoczne elementy za pomocą position: fixed, małe, przy krawędzi lub w rogu, a resztę ekranu zostaw pustą. Na dole ustaw bottom na 80px lub więcej, aby nie zasłaniać paska zadań.
4. Zadbaj o czytelność na zajęciach i podczas udostępniania ekranu: duży tekst (główne liczby 40px lub więcej), wysoki kontrast, półprzezroczyste ciemne pole (np. rgba(20,20,30,0.65)), zaokrąglone rogi, delikatny cień. Czcionka: "Segoe UI", sans-serif.
5. Obliczaj czas na podstawie Date (nie zliczaj wywołań timera). Używaj setInterval co 250ms lub rzadziej i unikaj ciężkich animacji, które przerysowują cały ekran.
6. Wartości, które mają przetrwać ukrycie i ponowne pokazanie, zapisuj w localStorage z unikalnym prefiksem klucza (wszystkie strony file:// współdzielą ten sam magazyn).
7. Wartości, które użytkownik może chcieć zmienić (teksty, czasy, kolory, położenie), umieść jako stałe w bloku „ustawienia” na początku <script>, z komentarzami po polsku.
8. Tekst wyświetlany na ekranie pisz po polsku.

## Odpowiedź
Podaj cały HTML w jednym bloku kodu, a potem krótko wyjaśnij, które ustawienia można zmienić.

## Nakładka, której potrzebuję
(Napisz tutaj, czego potrzebujesz. Np. pokazuj w prawym górnym rogu, ile czasu zostało do końca zajęć, i zmieniaj kolor na pomarańczowy, gdy zostanie 5 minut)
