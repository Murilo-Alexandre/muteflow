' Opens Vitra without a console window. With --startup: only the widgets, without the center.
Dim fso, dir, extra, a
Set fso = CreateObject("Scripting.FileSystemObject")
dir = fso.GetParentFolderName(WScript.ScriptFullName)
For Each a In WScript.Arguments
  extra = extra & " " & a
Next
CreateObject("WScript.Shell").Run "powershell.exe -NoProfile -NonInteractive -STA -ExecutionPolicy Bypass -WindowStyle Hidden -File """ & dir & "\Vitra.ps1""" & extra, 0, False
