Escribe un archivo HTML que se usará como "superposición" (overlay) de ThePen (un programa para dibujar sobre la pantalla de Windows).

## Cómo muestra ThePen este HTML
- Se abre con Microsoft Edge WebView2 (Chromium) dentro de una ventana transparente, siempre visible encima, que cubre todo el monitor en el que se dibuja. La página tiene el tamaño de ese monitor (píxeles CSS, con la escala de PPP aplicada).
- El archivo se abre con una dirección file://, por lo que:
  - las imágenes, el CSS y el JS se pueden referenciar con rutas relativas al archivo HTML (<img src="logo.png">) o con direcciones https.
  - fetch/XMLHttpRequest no pueden leer archivos locales, y no se pueden usar <script type="module"> ni import.
- Cada vez que se muestra la superposición, el archivo se vuelve a leer y la página empieza de nuevo. Al ocultarla, la página se cierra, así que los temporizadores no siguen funcionando mientras tanto.
- La superposición sigue visible mientras se dibuja y se muestra por encima del trazo. En el modo de dibujo no recibe clics: el lápiz también dibuja sobre ella.
- En el modo normal se puede hacer clic en los elementos visibles; un clic en una parte transparente pasa al programa que está debajo. La página recibe la entrada del teclado solo después de hacer clic en uno de sus elementos.
- El menú contextual y el zoom están desactivados.

## Reglas
1. Un solo archivo HTML con todo el CSS y el JavaScript dentro. Debe funcionar sin conexión: nada de bibliotecas de CDN ni fuentes web.
2. Deja transparente el fondo de html y body (html, body { margin: 0; background: transparent; overflow: hidden; }). Nunca pintes toda la pantalla.
   - Excepción: si se quiere un tablero que cubra toda la pantalla (p. ej., una pizarra virtual), pon <meta name="thepen-layer" content="background"> en <head>. ThePen dibuja entonces la página debajo de los trazos, así que puede pintar toda la pantalla.
3. Coloca los elementos visibles con position: fixed, pequeños, cerca de un borde o una esquina, y deja vacío el resto de la pantalla. En la parte inferior, usa bottom de 80px o más para no tapar la barra de tareas.
4. Hazlo legible en clases y al compartir pantalla: texto grande (números principales de 40px o más), alto contraste, un cuadro oscuro semitransparente (p. ej. rgba(20,20,30,0.65)), esquinas redondeadas y una sombra suave. Fuente: "Segoe UI", sans-serif.
5. Calcula el tiempo a partir de Date (no cuentes las llamadas del temporizador). Usa setInterval de 250ms o más y evita animaciones pesadas que redibujen toda la pantalla.
6. Los valores que deban conservarse al ocultar y volver a mostrar se guardan en localStorage, con un prefijo de clave único (todas las páginas file:// comparten el mismo almacenamiento).
7. Pon los valores que el usuario quizá quiera cambiar (textos, tiempos, colores, posiciones) como constantes en un bloque de "configuración" al principio del <script>, con comentarios en español.
8. Escribe en español el texto que se muestra en la pantalla.

## Respuesta
Da el HTML completo en un solo bloque de código y luego explica brevemente la configuración que se puede cambiar.

## La superposición que quiero
(Escribe aquí lo que quieres. Por ejemplo: mostrar en la esquina superior derecha el tiempo que falta para el final de la clase, y que se ponga naranja cuando queden 5 minutos)
