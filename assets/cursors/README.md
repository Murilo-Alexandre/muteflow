# Vitra · 15 coleções adicionais

Abra index.html localmente para experimentar os 17 estados. Em out/ há um ZIP de 32 px por coleção. catalog.json relaciona nomes, estados, animações e pontos de clique. Os WebP são prévias da galeria. Use os cursores CUR e ANI dos ZIPs no aplicativo.

Preserve todas as coleções existentes e as preferências de quem já usa o Vitra. Seixo • nanquim é uma opção adicional. O novo Ruído digital anima também a seta e o link. Os cliques e rastros da galeria dependem dos efeitos do aplicativo. Confira os 17 estados no Windows, incluindo Person e Pin.

## Grupos

- Originais adicionais — Ruído digital, Seixo • nanquim, Abismo • Nori, Bola oito, Fósforo, Nebulosa • Pip, Herbário e Mercúrio.
- Temas de franquias — Marvel • Arsenal, Marvel • Heróis, Loki, Hollow Knight, Minecraft, Mortal Kombat e Red Dead. A seleção não inclui licenças de terceiros.

## Fontes dos oito originais

Com Node, sharp e jszip instalados, execute `node build.cjs art.js gerados`. O gerador recria apenas os oito originais. O pacote de integração Vitra-14.zip entregue separadamente traz as 14 coleções em nove tamanhos, fontes e quadros PNG. Valide o pacote com `python3 verify.py caminho/para/Vitra-14.zip`.

## Marvel • Heróis

Coleção adicional com a arte fornecida pelo usuário. Preserve Marvel • Arsenal, Seixo Noturno e as preferências salvas. O ID é marvel-heroes. Use out/marvel-heroes.zip para 32 px e sizes/marvel-heroes/{tamanho}.zip para 14, 16, 20, 24, 48, 64, 96 e 128 px. Cada ZIP contém os 17 estados na raiz. O escudo gira em Wait e as esferas do Hulk pulsam em AppStarting. Use o efeito stars e o rastro do Vitra conforme as preferências do usuário.

A autorização para distribuição de elementos de franquias não foi verificada. Mantenha este tema fora do instalador público enquanto essa questão estiver pendente. Valide a aplicação e a restauração no Windows antes de integrar. Para testes que assumam o mouse, apresente a duração estimada e aguarde confirmação explícita. Se o usuário adiar, prossiga com as demais tarefas. Inatividade não é autorização.

### Atualização para quem já importou 19c76b8

Na coleção marvel-heroes, substitua somente Arrow.cur e Hand.cur nos nove tamanhos e atualize os respectivos hotspots do catálogo e a prévia. A ponta do A inclinado e a ponta da alça do Mjölnir invertido ficam no canto superior esquerdo. Use as coordenadas gravadas em cada CUR antes de aplicar qualquer correção de transparência. Teste no Windows a passagem de ponteiro para link sem deslocar a mira. Os outros 15 estados continuam idênticos.
