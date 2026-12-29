# MuteFlow, o widget de áudio do Vitra

Widgets flutuantes na área de trabalho que **permitem / não permitem** saídas de áudio do Windows:
por padrão, os *Alto-falantes (Realtek(R) Audio)*. Fazem o mesmo que *Configurações › Som › Permitir* e
desativam de fato o dispositivo, em vez de só silenciar o volume. Os demais dispositivos só mudam quando você pede.

## Uso
- **Clique no símbolo**: ativa ou desativa. Num widget de grupo em estado *misto*, abre o painel.
- **Clique na cápsula** (o nome): abre o painel *Áudio*, com um toggle por dispositivo e *Ativar / Desativar todos*.
- **Arrastar**: move o widget. A posição fica gravada.
- **Botão direito**: *Painel de dispositivos*, *Personalizar…*, *Iniciar com o Windows*, *Configurações de som*, *Sair*.
- **Personalizar**:
  - estilo (Clean, Neon, Sofisticado, Minimal);
  - animação (Fluxo, Tesoura, Eco, Sutil) e velocidade;
  - tamanho, brilho e cores por estado, com prévia ao vivo;
  - widgets: nome livre, um dispositivo ou um grupo;
  - quais saídas aparecem no painel.

Estados:
- **ativo**: alto-falante branco com ondas em ciano;
- **desativado**: X em coral;
- **misto** (grupo com dispositivos em estados diferentes): uma onda em âmbar.

O visual sempre segue o estado real, inclusive quando ele muda pelo Windows: a notificação
`IMMNotificationClient` chega na hora, e uma conferência leve a cada 5 s serve de rede de segurança.

## Onde fica cada coisa
As configurações e o log ficam em `%LOCALAPPDATA%\MuteFlow` (`settings.ini` e `MuteFlow.log`). O nome vem de antes
do Vitra, e continua assim para que ninguém perca o que ajustou.

O aplicativo é uma DLL carregada pelo PowerShell do Windows, que é assinado pela Microsoft. Por isso ele funciona
com o Controle Inteligente de Aplicativos ligado, e aparece no Gerenciador de Tarefas como "Windows PowerShell".

## Pela linha de comando
Com `powershell -STA -File "C:\Program Files\Vitra\Vitra.ps1"` e uma destas opções:
```
--set on|off           liga ou desliga os alto-falantes
--diag <arquivo>       saídas de som, dispositivos do painel e estado de cada widget
--shots <pasta>        desenha os widgets, os estilos e os quadros das animações
```
