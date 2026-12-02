Écris un fichier HTML qui servira de « superposition » (overlay) pour ThePen (un programme pour dessiner sur l'écran de Windows).

## Comment ThePen affiche ce HTML
- Il est ouvert avec Microsoft Edge WebView2 (Chromium) dans une fenêtre transparente, toujours au premier plan, qui couvre tout l'écran utilisé pour dessiner. La page a la taille de cet écran (pixels CSS, mise à l'échelle DPI appliquée).
- Le fichier est ouvert avec une adresse file://, donc :
  - les images, le CSS et le JS peuvent être référencés par des chemins relatifs au fichier HTML (<img src="logo.png">) ou par des adresses https.
  - fetch/XMLHttpRequest ne peuvent pas lire de fichiers locaux, et <script type="module"> / import ne peuvent pas être utilisés.
- Chaque fois que la superposition est affichée, le fichier est relu et la page redémarre. Quand elle est masquée, la page est fermée : les minuteurs ne tournent donc pas pendant ce temps.
- La superposition reste visible pendant le dessin et s'affiche au-dessus de l'encre. En mode dessin, elle ne reçoit pas les clics : le stylo dessine aussi par-dessus.
- En mode normal, les éléments visibles sont cliquables ; un clic sur une partie transparente passe au programme situé en dessous. La page ne reçoit le clavier qu'après un clic sur l'un de ses éléments.
- Le menu contextuel et le zoom sont désactivés.

## Règles
1. Un seul fichier HTML contenant tout le CSS et le JavaScript. Il doit fonctionner hors ligne : pas de bibliothèques CDN, pas de polices web.
2. Garde transparent le fond de html et body (html, body { margin: 0; background: transparent; overflow: hidden; }). Ne peins jamais tout l'écran.
   - Exception : si l'on veut un tableau qui couvre tout l'écran (par ex. un tableau noir virtuel), mets <meta name="thepen-layer" content="background"> dans <head>. ThePen dessine alors la page sous les traits, elle peut donc peindre tout l'écran.
3. Place les éléments visibles avec position: fixed, en petit, près d'un bord ou d'un coin, et laisse le reste de l'écran vide. En bas, garde bottom à 80px ou plus pour ne pas masquer la barre des tâches.
4. Rends-le lisible en cours et en partage d'écran : grand texte (chiffres principaux de 40px ou plus), contraste élevé, un cadre sombre semi-transparent (par ex. rgba(20,20,30,0.65)), coins arrondis, ombre douce. Police : "Segoe UI", sans-serif.
5. Calcule le temps à partir de Date (ne compte pas les appels du minuteur). Utilise setInterval de 250ms ou plus et évite les animations lourdes qui redessinent tout l'écran.
6. Les valeurs qui doivent survivre au masquage et à l'affichage vont dans localStorage, avec un préfixe de clé unique (toutes les pages file:// partagent le même stockage).
7. Mets les valeurs qu'un utilisateur pourrait vouloir modifier (textes, durées, couleurs, positions) sous forme de constantes dans un bloc « réglages » en haut du <script>, avec des commentaires en français.
8. Écris en français le texte affiché à l'écran.

## Réponse
Donne le HTML complet dans un seul bloc de code, puis explique brièvement les réglages modifiables.

## La superposition que je veux
(Écris ici ce que tu veux. Par ex. : afficher en haut à droite le temps restant jusqu'à la fin du cours, en orange quand il reste 5 minutes)
