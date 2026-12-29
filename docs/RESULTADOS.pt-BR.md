# Resultados da homologação de 29/12/2026

Testado em um notebook com Windows 11 (compilação 26300), uma tela 1920x1080 a 100%, com Wi-Fi.

## Testado no computador
| Item | Resultado |
| --- | --- |
| Ilha | Visual de vidro, ordem nova da pílula, painéis sem texto cortado, minimizada e expandida com o mouse. O preset *Original* traz o visual anterior |
| Botão direito | Menus na pílula e na central. As 24 páginas das Configurações abrem. A de dados móveis cai em Modo avião quando não há modem |
| Spotify na ilha, com conta real | Tocando agora, fila, acrescentar à fila, avançar na fila, playlists, músicas curtidas, curtir e descurtir, busca, artistas, álbuns, recentes, volume e aparelhos |
| Outros aplicativos | Uma fonte de mídia comum do Windows aparece na pílula, pausa e retoma |
| Dock escondida | Nenhuma faixa no Chrome e no Edge, com janela maximizada e em tela cheia |
| Vidro no Explorador | Visualização em detalhes, ícones grandes e a pasta Fontes, no modo escuro |
| Cursores | Coleções aplicadas no tamanho escolhido, confirmado na placa de vídeo, com efeitos de clique e volta aos cursores do Windows |
| Independência | Dock, ilha, animações e vidro desligados e religados, um de cada vez, sem afetar os outros |
| Consumo com música tocando | Ilha: 0,08% de um núcleo e 77 MB |

## Testado só com um servidor simulado
- Incluir e remover músicas de playlists. Na conta real falta a permissão nova, que o Spotify pede uma vez no navegador.

## Não testado
- Dois monitores, cabo de rede e brilho de monitor externo: não havia esse equipamento.
- Vídeo do YouTube nesta rodada, painel de detalhes e tema claro do Explorador.

## Limites das plataformas
- A API do Spotify não remove nem reordena a fila, e exige conta Premium.
- O YouTube não tem API oficial para fila ou reprodução: usa os controles comuns do Windows.
- Navegadores e aplicativos Chromium pintam o próprio fundo, então não há vidro atrás das páginas.
