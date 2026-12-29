### Instalar
Baixe o **[Vitra-Setup.exe](https://github.com/Murilo-Alexandre/vitra/releases/latest/download/Vitra-Setup.exe)** e abra. Quem já usa o Vitra ou o MuteFlow mantém todas as configurações.

O instalador ainda não tem certificado de editor, então o Windows pode avisar "O Windows protegeu o computador": clique em **Mais informações** e em **Executar assim mesmo**. Com o **Controle Inteligente de Aplicativos** ligado, o Windows não abre o `.exe`. Nesse caso, cole isto no PowerShell, que faz a mesma instalação e não desliga proteção nenhuma:

```powershell
irm https://github.com/Murilo-Alexandre/vitra/releases/latest/download/install.ps1 | iex
```

Requisitos: Windows 11 de 64 bits (Intel ou AMD).
