# ThePen Privacy Policy

Last updated: 2026-12-01

ThePen is a program for drawing on the screen. It does not collect, store or send any personal information.

## What ThePen does on your computer
 * **Mouse, pen and keyboard input** : ThePen watches mouse and pen movement on the whole screen and listens to the shortcut keys you set. This is used only to draw, to show the mouse effects and to switch modes. The input is handled in memory and is never recorded or sent anywhere.
 * **Settings** : your pens, colors, shortcut keys and overlay files are saved in a file of your user account (`%APPDATA%\ThePen\settings.json`). Older versions kept them in the Windows registry (`HKEY_CURRENT_USER\SOFTWARE\ThePen`); ThePen reads them from there once and does not write to the registry any more.
 * **Your files** : ThePen reads background images and overlay scripts that you put in `Documents\ThePen`, and the `.html` overlay files you choose in the settings. It does not read other files.
 * **HTML overlays** : an `.html` overlay is shown with the Microsoft Edge WebView2 Runtime of Windows. Its browser data (for example what the page keeps in `localStorage`) is stored in `%LOCALAPPDATA%\ThePen\WebView2`. If the page you choose loads something from the internet, that connection is made by the page itself.
 * **Screen** : ThePen draws over the screen. It does not capture or save what is on the screen.

## What ThePen does not do
 * It does not connect to the internet by itself.
 * It has no account, advertisement, analytics or crash report.
 * It does not share anything with the developer or any third party.

## Contact
Questions and reports : https://github.com/ladofa/thepen/issues
