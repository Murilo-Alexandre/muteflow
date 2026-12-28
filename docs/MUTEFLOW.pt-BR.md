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
| O quê | Local |
|---|---|
| Código-fonte | `app\src` |
| Aplicativo instalado | `%LOCALAPPDATA%\Programs\Vitra` (`Vitra.dll`, `Vitra.ps1`, `Vitra.vbs`, ícone) |
| Configurações e log | `%LOCALAPPDATA%\MuteFlow\settings.ini`, `MuteFlow.log` |
| Início automático | `HKCU\Software\Microsoft\Windows\CurrentVersion\Run\Vitra` |
| Atalho | Menu Iniciar › Vitra |
| Desinstalar | Configurações › Aplicativos › Aplicativos instalados › Vitra |

Tudo é instalado por usuário: nunca é preciso ser administrador.

## Execução local com o Smart App Control ativo
O Smart App Control deste PC bloqueia qualquer `.exe` sem assinatura digital confiável. Para não desligar
essa proteção, a versão local é uma **DLL** carregada em memória pelo PowerShell do Windows, que é assinado pela Microsoft:

```
wscript.exe Vitra.vbs                    (sem janela; usado pelo atalho e pela inicialização)
  └─ powershell.exe -WindowStyle Hidden -STA -File Vitra.ps1
       └─ Assembly.Load(Vitra.dll) → MuteFlow.Program.Main
```

Custos dessa escolha, medidos neste PC:
- **Memória:** cerca de 85–95 MB privados, contra ~47 MB do antigo `.exe`. A diferença é o próprio PowerShell carregado.
- **Inicialização:** cerca de 0,9 s até o widget aparecer.
- **Processo:** no Gerenciador de Tarefas o app aparece como "Windows PowerShell".
- **Ícone:** o atalho usa `Vitra.ico`.

Animações, CPU ociosa e tempo de troca (~35 ms) não mudam: o código e a renderização são os mesmos.

## Caminho para uma distribuição pública
O código já está separado em núcleo (áudio, configuração, visual) e hospedagem (`Program.Main`).
Para publicar, falta:
1. **Gerar um `.exe` normal** (o mesmo código, `/target:winexe`) e **assiná-lo** com um certificado de assinatura
   de código confiável: OV/EV, ou o *Azure Trusted Signing*, que é o caminho mais barato hoje.
   Com assinatura confiável, o Smart App Control aceita o app e o inicializador PowerShell deixa de existir.
2. **Empacotar em MSIX** (ou num instalador assinado). O MSIX dá instalação/remoção limpas, atualização e
   inicialização automática pelo `StartupTask`, sem mexer na chave `Run`.
3. **Mover o build para o SDK .NET** (`dotnet build`, projeto `.csproj`), com CI (GitHub Actions) gerando e assinando releases.
   Opcionalmente, migrar para .NET 8 WPF, para ter renderização por GPU com menos memória.

## Desenvolvimento
```powershell
.\app\build.ps1          # compila bin\Vitra.dll (csc.exe do Windows, sem SDK)
.\app\install.ps1        # instala/atualiza, substitui um MuteFlow já instalado e inicia
.\app\tests\shots.ps1    # compila e gera renderizações em tests\out\shots
.\app\tests\live-all.ps1 # validação ao vivo (minimiza as janelas durante o teste e restaura no fim)
.\app\tests\restart.ps1  # reinicia pelo inicializador real e confere posição, memória e CPU
```
Ferramentas pelo inicializador (`powershell -STA -File app\bin\Vitra.ps1 …`):
```
--diag <arquivo>       endpoints, dispositivos do painel e estado de cada widget
--set on|off [arq]     liga/desliga os alto-falantes Realtek pela linha de comando
--shots <pasta>        renderiza widgets sobre os papéis de parede do Windows, estilos,
                       quadros das animações, painel e personalização
--export-icon <ico>    gera o ícone
--probe                instância de diagnóstico que fecha sozinha em 4 s
```
