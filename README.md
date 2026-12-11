# MuteFlow (branch `personal`)

> Build de **uso local** para PCs com Smart App Control ativo e sem certificado de assinatura.
> O código do app é o mesmo da `main`; muda só a hospedagem: `MuteFlow.dll` carregada pelo PowerShell
> do Windows, iniciada sem janela por `wscript.exe MuteFlow.vbs`. Instale com `.\install.ps1`.
> Detalhes, custos e limitações em [docs/PERSONAL.md](docs/PERSONAL.md). Não é distribuída nas Releases.

Widgets flutuantes na área de trabalho do Windows que **permitem / não permitem** saídas de áudio.
Fazem o mesmo que *Configurações › Som › Permitir*: o dispositivo é desativado de fato, não só silenciado.
Por padrão o widget controla os alto-falantes internos. Os demais dispositivos (fones Bluetooth, P2 etc.)
só mudam quando você pede.

![Estados](docs/estados.png)

## Uso
- **Clique no símbolo**: ativa ou desativa. Num widget de grupo em estado *misto*, abre o painel.
- **Clique no nome**: abre o painel *Áudio*, com um toggle por dispositivo e *Ativar / Desativar todos*.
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

## Instalação
Baixe o `.zip` em [Releases](../../releases), extraia e execute `install.ps1` com o PowerShell.
Tudo é instalado por usuário, sem administrador:

| O quê | Local |
|---|---|
| Aplicativo | `%LOCALAPPDATA%\Programs\MuteFlow\MuteFlow.exe` |
| Configurações e log | `%LOCALAPPDATA%\MuteFlow\settings.ini`, `MuteFlow.log` |
| Início automático | `HKCU\Software\Microsoft\Windows\CurrentVersion\Run\MuteFlow` |
| Atalho | Menu Iniciar › MuteFlow |
| Desinstalar | Configurações › Aplicativos › Aplicativos instalados › MuteFlow |

> **Smart App Control:** as versões atuais ainda não são assinadas digitalmente. Com o Smart App Control
> ativado, o Windows bloqueia o `MuteFlow.exe`. Não desative a proteção por causa disso; a distribuição
> assinada está no roteiro abaixo.

## Tecnologia
- C# + WPF sobre o .NET Framework 4.8, que já vem com o Windows: não há runtime extra.
- A troca do dispositivo usa `IPolicyConfig::SetEndpointVisibility`, a mesma API do painel de Som do Windows.
- O símbolo é desenhado por código a partir de propriedades animáveis. As ondas se transformam no X por
  morph geométrico, com molas amortecidas.
- Em repouso o app não consome CPU de forma perceptível.

## Compilar
```powershell
.\build.ps1                  # bin\MuteFlow.exe (usa o csc.exe do Windows, sem SDK)
.\build.ps1 -Package 2.0.0   # também dist\MuteFlow-2.0.0-win-x64.zip
.\install.ps1                # instala a partir de bin\ e inicia
.\tests\shots.ps1            # renderizações de validação visual em tests\out\shots
```
Opções de linha de comando do `MuteFlow.exe`:
```
--diag <arquivo>       endpoints, dispositivos do painel e estado de cada widget
--set on|off [arq]     liga/desliga os alto-falantes internos
--shots <pasta>        renderiza widgets, estilos, quadros das animações, painel e personalização
--export-icon <ico>    gera o ícone
```

## Branches
- **`main`**: versão pública. Gera um `.exe` comum e é a base das Releases.
- **`personal`**: build de uso local para PCs com Smart App Control ativo e sem certificado de assinatura.
  O mesmo código é compilado como DLL e hospedado pelo PowerShell do Windows. É uma solução temporária
  de desenvolvimento, **não** é distribuída como instalador.

## Roteiro para uma distribuição pública limpa
1. Assinar o `.exe` com um certificado de assinatura de código confiável (OV/EV ou Azure Trusted Signing).
2. Empacotar em MSIX: instalação, atualização e remoção limpas, com início automático via `StartupTask`.
3. Migrar o build para o SDK .NET (`.csproj`), com CI (GitHub Actions) gerando e assinando as releases.
   Opcionalmente, ir para .NET 8 WPF.
