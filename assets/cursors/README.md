# Vitra · Estúdio de cursores

A galeria abre localmente em index.html. Escolha uma coleção e um estado, mova o ponteiro na área de teste e experimente os botões esquerdo e direito, o clique duplo, o rastro e os dois fundos. O controle altera o tamanho da simulação. O link do ZIP baixa a versão de 32 px após a geração.

## Gerar no diretório desta documentação

Com Node 22+ e Python 3, instale as dependências localmente. A geração não modifica o Windows.

```sh
npm install --no-save --no-package-lock sharp jszip
node build.cjs
python3 verify.py
```

Em out/ há um ZIP por coleção com 17 arquivos a 32 px. Use um ZIP por vez no importador do Vitra. Confira as atribuições antes de aplicar. O arquivo out/kit.zip contém os fontes gráficos, quadros PNG transparentes a 128 px, variantes Windows de 14 a 128 px, manifestos e cópias dos pacotes em import/. Não importe o kit inteiro. A pasta sizes de cada tema contém os outros tamanhos.

## Integração

- Mantenha IDs existentes. Para os novos use o prefixo studio- seguido do id do manifesto. Carregue as prévias sob demanda e anime apenas a selecionada.
- Os pontos de clique no manifesto são coordenadas em pixels desde o canto superior esquerdo. Os arquivos CUR e os quadros ANI já contêm essas coordenadas. Use o tamanho mais próximo do DPI efetivo. Os ANI usam 16 quadros de 4/60 s.
- Verifique Person e Pin separadamente. A página consultada oferece 15 papéis na prévia. Confirme a correspondência dos 17 nomes no importador e no Windows.
- O campo click indica o efeito visual reproduzido na galeria. O rastro, a reação a pressionar e os efeitos de botão direito e clique duplo são demonstrações da camada de interação em index.html. Integre-os aos eventos do Vitra separadamente. Um arquivo CUR ou ANI sozinho não recebe esses eventos.
- Antes de integrar, confira escala, animação, alinhamento, substituição e restauração no Windows. O verificador binário cobre estrutura e transparência no ponto ativo, sem instalar cursores.

As coleções originais da branch seguem os termos do projeto. Não inclua no instalador ou no repositório público os temas pessoais de franquias. O pacote pessoal é uma prévia independente, sem autorização de redistribuição presumida. Não publique uma versão por meio desta tarefa.
