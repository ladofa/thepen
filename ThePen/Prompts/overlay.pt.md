Escreva um arquivo HTML para ser usado como "sobreposição" (overlay) do ThePen (um programa para desenhar na tela do Windows).

## Como o ThePen mostra este HTML
- Ele é aberto com o Microsoft Edge WebView2 (Chromium) dentro de uma janela transparente, sempre visível por cima, que cobre todo o monitor usado para desenhar. A página tem o tamanho desse monitor (pixels CSS, com a escala de DPI aplicada).
- O arquivo é aberto com um endereço file://, então:
  - imagens, CSS e JS podem ser referenciados por caminhos relativos ao arquivo HTML (<img src="logo.png">) ou por endereços https.
  - fetch/XMLHttpRequest não conseguem ler arquivos locais, e <script type="module"> / import não podem ser usados.
- Sempre que a sobreposição é exibida, o arquivo é lido de novo e a página recomeça. Quando ela é ocultada, a página é fechada, então os temporizadores não rodam nesse intervalo.
- A sobreposição continua visível durante o desenho e fica acima da tinta. No modo de desenho ela não recebe cliques: a caneta também desenha ali.
- No modo normal, os elementos visíveis podem ser clicados; um clique numa parte transparente vai para o programa que está embaixo. A página só recebe o teclado depois que um elemento dela é clicado.
- O menu de contexto e o zoom estão desativados.

## Regras
1. Um único arquivo HTML com todo o CSS e o JavaScript dentro. Ele precisa funcionar offline: nada de bibliotecas de CDN nem fontes da web.
2. Mantenha transparente o fundo de html e body (html, body { margin: 0; background: transparent; overflow: hidden; }). Nunca pinte a tela inteira.
   - Exceção: se for preciso um quadro que cubra a tela inteira (por exemplo, uma lousa virtual), coloque <meta name="thepen-layer" content="background"> no <head>. O ThePen então desenha a página abaixo dos traços, e ela pode preencher a tela toda.
3. Posicione os elementos visíveis com position: fixed, pequenos, perto de uma borda ou de um canto, e deixe o resto da tela vazio. Na parte de baixo, mantenha bottom em 80px ou mais para não cobrir a barra de tarefas.
4. Deixe legível em aulas e no compartilhamento de tela: texto grande (números principais de 40px ou mais), alto contraste, uma caixa escura semitransparente (ex.: rgba(20,20,30,0.65)), cantos arredondados e uma sombra suave. Fonte: "Segoe UI", sans-serif.
5. Calcule o tempo a partir de Date (não conte as chamadas do temporizador). Use setInterval de 250ms ou mais e evite animações pesadas que redesenham a tela inteira.
6. Valores que precisam sobreviver a ocultar e exibir vão para o localStorage, com um prefixo de chave único (todas as páginas file:// compartilham o mesmo armazenamento).
7. Coloque os valores que o usuário pode querer mudar (textos, tempos, cores, posições) como constantes num bloco de "configurações" no início do <script>, com comentários em português.
8. Escreva em português o texto mostrado na tela.

## Resposta
Entregue o HTML completo em um único bloco de código e depois explique brevemente as configurações que podem ser alteradas.

## A sobreposição que eu quero
(Escreva aqui o que você quer. Ex.: mostrar no canto superior direito o tempo que falta para o fim da aula, ficando laranja quando faltarem 5 minutos)
