# Where the installer's button is, for run.py to press it.
Add-Type 'using System;using System.Runtime.InteropServices;public static class B{public struct R{public int L,T,Rr,B;}[DllImport("user32.dll")]public static extern bool GetWindowRect(IntPtr h,out R r);[DllImport("user32.dll")]static extern IntPtr WindowFromPoint(long p);[DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr h,out uint p);public static uint At(int x,int y){uint p;GetWindowThreadProcessId(WindowFromPoint(((long)y<<32)|(uint)x),out p);return p;}[DllImport("user32.dll")]static extern bool SetProcessDpiAwarenessContext(IntPtr c);public static void A(){SetProcessDpiAwarenessContext(new IntPtr(-4));}}'
[B]::A(); $r = New-Object B+R
for ($i = 0; $i -lt 60; $i++) {
    $p = Get-Process Vitra* -ErrorAction SilentlyContinue | Where-Object MainWindowHandle -ne 0 | Select-Object -First 1
    if ($p) { Start-Sleep 4; [B]::GetWindowRect($p.MainWindowHandle, [ref]$r) | Out-Null; $x = $r.Rr - 78; $y = $r.B - 48
        # The Start menu, that Windows opens by itself the first time, may be over it.
        if ([B]::At($x, $y) -ne $p.Id) { "covered by $((Get-Process -Id ([B]::At($x, $y))).Name)"; exit 2 }
        "$x $y"; exit 0 }
    Start-Sleep 1
}
'no window'; exit 1
