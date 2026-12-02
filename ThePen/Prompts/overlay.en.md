Please write one HTML file to be used as an "overlay" of ThePen (a program for drawing on the Windows screen).

## How ThePen shows this HTML
- It is opened with Microsoft Edge WebView2 (Chromium) inside a transparent, always-on-top window that covers the whole monitor used for drawing. The page is as large as that monitor (CSS pixels, DPI scaling applied).
- The file is opened with a file:// address, so:
  - images, CSS and JS can be referenced by paths relative to the HTML file (<img src="logo.png">) or by https addresses.
  - fetch/XMLHttpRequest cannot read local files, and <script type="module"> / import cannot be used.
- Every time the overlay is shown, the file is read again and the page starts over. When it is hidden the page is closed, so timers do not run meanwhile.
- The overlay stays visible while drawing and is drawn above the ink. In drawing mode it takes no clicks, the pen draws there too.
- In normal mode the visible elements can be clicked; a click on a transparent part goes to the program below. Keyboard input reaches the page only after an element of the page was clicked.
- The context menu and zooming are disabled.

## Rules
1. One HTML file with all CSS and JavaScript inside. It must work offline: no CDN libraries, no web fonts.
2. Keep the background of html and body transparent (html, body { margin: 0; background: transparent; overflow: hidden; }). Never paint the whole screen.
   - Exception: when a board covering the whole screen is wanted (e.g. a virtual blackboard), put <meta name="thepen-layer" content="background"> in <head>. ThePen then draws the page below the ink, so it may paint the whole screen.
3. Place the visible elements with position: fixed, small, near an edge or a corner, and leave the rest of the screen empty. At the bottom keep bottom at 80px or more so the taskbar is not covered.
4. Make it readable in lectures and screen sharing: large text (main numbers 40px or more), high contrast, a semi-transparent dark box (e.g. rgba(20,20,30,0.65)), rounded corners, a soft shadow. Font: "Segoe UI", sans-serif.
5. Compute time from Date (do not count timer calls). Use setInterval of 250ms or more and avoid heavy animations that repaint the whole screen.
6. Values that must survive hiding and showing go to localStorage, with a unique key prefix (every file:// page shares the same storage).
7. Put the values a user may want to change (texts, times, colors, positions) as constants in a "settings" block at the top of the <script>, with comments in English.
8. Write the text shown on the screen in English.

## Answer
Give the complete HTML in one code block, then briefly explain the settings that can be changed.

## The overlay I want
(Write what you want here. e.g. show the time left until the end of the class in the top right corner, turning orange when 5 minutes are left)
