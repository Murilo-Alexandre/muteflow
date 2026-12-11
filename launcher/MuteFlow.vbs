' Abre o MuteFlow sem nenhuma janela de console (atalho do Menu Iniciar e inicialização com o Windows).
Set fso = CreateObject("Scripting.FileSystemObject")
dir = fso.GetParentFolderName(WScript.ScriptFullName)
CreateObject("WScript.Shell").Run "powershell.exe -NoProfile -NonInteractive -STA -ExecutionPolicy Bypass -WindowStyle Hidden -File """ & dir & "\MuteFlow.ps1""", 0, False
