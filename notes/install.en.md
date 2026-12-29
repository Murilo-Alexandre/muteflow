### Installing
Download **[Vitra-Setup.exe](https://github.com/Murilo-Alexandre/vitra/releases/latest/download/Vitra-Setup.exe)** and open it. Whoever already has Vitra or MuteFlow keeps every setting.

The installer has no publisher's certificate yet, so Windows may say "Windows protected your PC": click **More info** and **Run anyway**. With **Smart App Control** on, Windows doesn't open the `.exe`. In that case, paste this in PowerShell: it makes the same installation, and turns no protection off:

```powershell
irm https://github.com/Murilo-Alexandre/vitra/releases/latest/download/install.ps1 | iex
```

Requirements: 64-bit Windows 11 (Intel or AMD).
