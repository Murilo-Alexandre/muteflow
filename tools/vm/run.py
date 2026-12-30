#!/usr/bin/env python3
"""Vitra-Setup.exe in a Windows 11 that was just installed, used as a person uses it.

Installs Windows 11 Home or Pro from Microsoft's own image (image.sh) in a virtual machine with secure boot and TPM,
changes nothing in it, opens the installer, presses Install, says yes to Windows' question, and then tries each part
with the mouse, restarts and looks again (tools/check-working.ps1). For Linux with KVM, as in GitHub Actions.

    run.py install --edition Home --iso windows.iso --base folder       only Windows; the others start from a copy of it
    run.py <scenario> --base folder --setup Vitra-Setup.exe [--feed folder] [--out folder]

    clean       nothing else in it
    unused      Windhawk installed, and never used
    mods        Windhawk with another mod, working, that has to go on working
    incomplete  the published 3.0.2, with only the cursors working: the automatic update has to put it right (--feed: the signed files, before
                they are public; without it, from GitHub)
"""
import argparse, http.server, json, os, pathlib, queue, shutil, socket, subprocess, sys, threading, time, urllib.request

HERE = pathlib.Path(__file__).resolve().parent; REPO = HERE.parent.parent
# Microsoft's public keys to install each edition. They activate nothing.
KEYS = {'Home': 'YTMG3-N6DKC-DKB77-7M9GH-8HVX7', 'Pro': 'VK7JG-NPHTM-C97JM-9MPGT-3V66T'}
WIDTH, HEIGHT = 1600, 900
p = argparse.ArgumentParser(); p.add_argument('scenario', choices=['install', 'clean', 'unused', 'mods', 'incomplete']); p.add_argument('--setup'); p.add_argument('--edition', choices=list(KEYS), default='Home'); p.add_argument('--iso'); p.add_argument('--base', required=True); p.add_argument('--memory', default='8G'); p.add_argument('--cpu'); p.add_argument('--port', type=int, default=8000); p.add_argument('--feed'); p.add_argument('--out', default='vm-out'); p.add_argument('--work', default='vm-work'); p.add_argument('--version')
A = p.parse_args(); OUT = pathlib.Path(A.out).resolve(); WORK = pathlib.Path(A.work).resolve()
for d in (OUT, WORK, WORK / 'files'): d.mkdir(parents=True, exist_ok=True)
T0 = time.monotonic(); bad = []
def say(*a): print(f'[{int(time.monotonic() - T0) // 60:02}:{int(time.monotonic() - T0) % 60:02}]', *a, flush=True)
def check(what, ok, more=''):
    say(('  ok    ' if ok else '  FAIL  ') + what, '' if ok else more)
    if not ok: bad.append(what)

# ---------------------------------------------------------------- what the Windows inside asks and sends
jobs = {'person': queue.Queue(), 'admin': queue.Queue()}; done = {'person': queue.Queue(), 'admin': queue.Queue()}; hello = {'person': 0, 'admin': 0}
class Web(http.server.BaseHTTPRequestHandler):
    def log_message(self, *a): pass
    def answer(self, code, data=b''):
        self.send_response(code); self.send_header('Content-Length', str(len(data))); self.send_header('Content-Type', 'application/octet-stream'); self.end_headers(); self.wfile.write(data)
    def do_GET(self):
        path = self.path.strip('/').split('/')
        if path == ['agent.ps1']: return self.answer(200, (HERE / 'agent.ps1').read_bytes().replace(b':8000', b':%d' % A.port))
        if path[0] == 'hello': hello[path[1]] += 1; return self.answer(200)
        if path[0] == 'job':
            try: return self.answer(200, jobs[path[1]].get_nowait().encode())
            except queue.Empty: return self.answer(204)
        if path[0] == 'files' and len(path) == 2 and (WORK / 'files' / path[1]).is_file():
            f = WORK / 'files' / path[1]; self.send_response(200); self.send_header('Content-Length', str(f.stat().st_size)); self.end_headers()
            with f.open('rb') as s: shutil.copyfileobj(s, self.wfile)
            return
        self.answer(404)
    def do_POST(self):
        data = self.rfile.read(int(self.headers['Content-Length'])); path = self.path.strip('/').split('/')
        if path[0] == 'done': done[path[1]].put(data.decode('utf-8', 'replace'))
        elif path[0] == 'shot': (OUT / os.path.basename(path[1])).write_bytes(data)
        self.answer(200)
server = http.server.ThreadingHTTPServer(('127.0.0.1', A.port), Web); threading.Thread(target=server.serve_forever, daemon=True).start()

def start(script, who='person'): jobs[who].put(script)
def end(who='person', wait=300):
    try: code, _, text = done[who].get(timeout=wait).partition('\n')
    except queue.Empty: screen('stuck'); raise SystemExit(f'No answer from {who}')
    return int(code or 0), text.replace('\r', '')
def run(script, who='person', wait=300): start(script, who); return end(who, wait)

# ---------------------------------------------------------------- the machine
class Qmp:
    def __init__(self, path):
        for _ in range(100):
            try: self.s = socket.socket(socket.AF_UNIX); self.s.connect(path); break
            except OSError: time.sleep(.1)
        self.f = self.s.makefile('rw'); self.f.readline(); self('qmp_capabilities')
    resets = 0
    def __call__(self, name, **a):
        self.f.write(json.dumps({'execute': name, 'arguments': a}) + '\n'); self.f.flush()
        while True:
            r = json.loads(self.f.readline())
            if 'return' in r: return r['return']
            if 'error' in r: raise RuntimeError(r['error'])
            if r.get('event') == 'RESET': self.resets += 1
    def keys(self, *k): self('send-key', keys=[{'type': 'qcode', 'data': x} for x in k])
    def click(self, x, y):
        self('input-send-event', events=[{'type': 'abs', 'data': {'axis': a, 'value': int(v * 32767 / m)}} for a, v, m in (('x', x, WIDTH), ('y', y, HEIGHT))]); time.sleep(.3)
        for down in (True, False): self('input-send-event', events=[{'type': 'btn', 'data': {'down': down, 'button': 'left'}}]); time.sleep(.12)
def screen(name):
    try: vm('screendump', filename=str(OUT / f'{name}.png'), format='png')
    except Exception as e: say('screen:', e)

# Windows refuses some of the servers' processors as they are (UNSUPPORTED_PROCESSOR, over and over): then, one that it knows.
CPUS = ['host', *(['EPYC-v3,-svm', 'Skylake-Client-v3,-vmx'] if 'AuthenticAMD' in open('/proc/cpuinfo').read() else ['Skylake-Client-v3,-vmx', 'EPYC-v3,-svm']), 'Nehalem-v2']
class Refused(Exception): pass

def boot(first=False):
    global machine, vm
    tpm = WORK / 'tpm'; tpm.mkdir(exist_ok=True)
    subprocess.Popen(['swtpm', 'socket', '--tpm2', '--tpmstate', f'dir={tpm}', '--ctrl', f'type=unixio,path={WORK}/tpm.sock', '--terminate'])
    cmd = ['qemu-system-x86_64', '-enable-kvm', '-machine', 'q35,smm=on', '-global', 'driver=cfi.pflash01,property=secure,value=on', '-cpu', (A.cpu or (BASE / 'cpu').read_text()) + ',hv_relaxed,hv_vapic,hv_spinlocks=0x1fff,hv_time', '-smp', '4,cores=4', '-m', A.memory,
           '-drive', 'if=pflash,format=raw,unit=0,readonly=on,file=/usr/share/OVMF/OVMF_CODE_4M.ms.fd', '-drive', f'if=pflash,format=raw,unit=1,file={WORK}/vars.fd',
           '-chardev', f'socket,id=tpm,path={WORK}/tpm.sock', '-tpmdev', 'emulator,id=tpm0,chardev=tpm', '-device', 'tpm-crb,tpmdev=tpm0',
           '-drive', f'file={WORK}/disk.qcow2,if=none,id=d,cache=unsafe,discard=unmap', '-device', 'ide-hd,drive=d,bus=ide.0,bootindex=0',
           '-netdev', 'user,id=n', '-device', 'e1000e,netdev=n', '-device', f'VGA,edid=on,xres={WIDTH},yres={HEIGHT},vgamem_mb=64', '-device', 'qemu-xhci', '-device', 'usb-tablet',
           '-audiodev', 'none,id=a', '-device', 'ich9-intel-hda', '-device', 'hda-output,audiodev=a', '-rtc', 'base=localtime', '-display', 'none', '-qmp', f'unix:{WORK}/qmp.sock,server,nowait', '-boot', 'menu=off']
    if first: cmd += ['-drive', f'file={pathlib.Path(A.iso).resolve()},if=none,id=c,media=cdrom,readonly=on', '-device', 'ide-cd,drive=c,bus=ide.1,bootindex=1', '-drive', f'file={WORK}/answers.iso,if=none,id=u,media=cdrom,readonly=on', '-device', 'ide-cd,drive=u,bus=ide.2']
    machine = subprocess.Popen(cmd); vm = Qmp(f'{WORK}/qmp.sock')

def arrived(n, wait, tag):
    # Never waits for a machine that stopped: without using the disk for some minutes, it isn't getting anywhere.
    last = 0; t0 = moved = time.monotonic(); before = 0; n_shot = 0
    while time.monotonic() - t0 < wait:
        if hello['person'] >= n and hello['admin'] >= n: return
        if machine.poll() is not None: raise SystemExit('The machine stopped')
        if time.monotonic() - last > 30:
            last = time.monotonic(); used = sum(b['stats']['wr_bytes'] + b['stats']['rd_bytes'] for b in vm('query-blockstats')); n_shot += 1
            if used - before > 8e6: moved = time.monotonic()
            before = used
            if tag == 'installing' and vm.resets > 5 and time.monotonic() - t0 < 300: screen(f'{tag}-refused'); raise Refused()
            if n_shot % 4 == 1: say(f'    {tag}: {used / 1e9:.1f} GB read and written, {hello}'); screen(f'{tag}-{int(time.monotonic() - t0):04}')
            if time.monotonic() - moved > 300: screen(f'{tag}-stopped'); raise SystemExit(f'{tag}: Windows stopped getting anywhere; the picture shows where')
        time.sleep(1)
    screen(tag); raise SystemExit(f'{tag}: Windows did not get there')

def install_windows():
    (WORK / 'answers').mkdir(exist_ok=True); (WORK / 'answers' / 'autounattend.xml').write_text((HERE / 'autounattend.xml').read_text(encoding='utf-8').replace('PRODUCT-KEY', KEYS[A.edition]).replace(':8000', f':{A.port}'), encoding='utf-8')
    subprocess.run(['genisoimage', '-quiet', '-J', '-r', '-o', WORK / 'answers.iso', WORK / 'answers'], check=True)
    shutil.copy('/usr/share/OVMF/OVMF_VARS_4M.ms.fd', WORK / 'vars.fd'); subprocess.run(['qemu-img', 'create', '-q', '-f', 'qcow2', WORK / 'disk.qcow2', '64G'], check=True)
    BASE.mkdir(parents=True, exist_ok=True); say(next((l.partition(':')[2].strip() for l in open('/proc/cpuinfo') if l.startswith('model name')), ''))
    for cpu in [A.cpu] if A.cpu else CPUS:
        (BASE / 'cpu').write_text(cpu); say(f'Installing Windows 11 {A.edition}, on {cpu}'); boot(True)
        try: arrived(1, 2100, 'installing'); break
        except Refused:
            say('Windows refuses this processor'); machine.kill(); machine.wait(); time.sleep(2)
            shutil.copy('/usr/share/OVMF/OVMF_VARS_4M.ms.fd', WORK / 'vars.fd'); subprocess.run(['qemu-img', 'create', '-q', '-f', 'qcow2', WORK / 'disk.qcow2', '64G'], check=True)
    else: raise SystemExit('Windows refuses every processor'); say('Windows is installed'); time.sleep(40)

def restart():
    n = hello['person'] + 1; start('shutdown.exe /r /t 1', 'admin'); arrived(n, 600, 'restarting'); time.sleep(5)
    for q in done.values():
        while not q.empty(): q.get()

# ---------------------------------------------------------------- steps
def fetch(*names): return "$ProgressPreference = 'SilentlyContinue'; New-Item -ItemType Directory -Force C:\\test | Out-Null; " + ' '.join(f"Invoke-WebRequest http://10.0.2.2:{A.port}/files/{n} -OutFile C:\\test\\{n} -UseBasicParsing;" for n in names) + '\n'
def put(path, name=None): shutil.copy(path, WORK / 'files' / (name or os.path.basename(path)))
SEND = f"\nGet-ChildItem C:\\test\\shots -ErrorAction SilentlyContinue | ForEach-Object {{ Invoke-WebRequest \"http://10.0.2.2:{A.port}/shot/$TAG-$($_.Name)\" -Method Post -InFile $_.FullName -UseBasicParsing | Out-Null }}; Remove-Item C:\\test\\shots -Recurse -ErrorAction SilentlyContinue; exit $code"
def working(tag, quick=False):
    put(REPO / 'tools' / 'check-working.ps1'); say(f'-- each part, seen and used ({tag})')
    code, text = run(fetch('check-working.ps1') + f"& powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File C:\\test\\check-working.ps1 -Shots C:\\test\\shots {'-Quick' if quick else ''}; $code = $LASTEXITCODE; $TAG = '{tag}'" + SEND, wait=1200)
    print(text, flush=True); screen(f'{tag}-screen')
    if code: bad.append(f'{tag}: {code} part(s)')

def install_vitra(exe):
    """Opened by the person, without being an administrator; the button and Windows' question, with the mouse and the keyboard."""
    say(f'-- {exe}: opened, Install, and yes to Windows'); put(HERE.parent / 'vm' / 'window.ps1')
    code, text = run(fetch(exe, 'window.ps1') + f"Start-Process C:\\test\\{exe}; & C:\\test\\window.ps1", wait=90)
    if code == 2:
        say('   ', text.strip()); vm.keys('esc'); time.sleep(2); code, text = run('& C:\\test\\window.ps1', wait=90)
    screen(f'setup-1-window'); print(text)
    if code: check('the installer opens', False, text); raise SystemExit(1)
    x, y = map(int, text.split()[-2:]); vm.click(x, y)
    # Windows' question is on its own desktop, where only a real keyboard gets.
    for i in range(60):
        time.sleep(1)
        if '1' in run("if (Get-Process consent -ErrorAction SilentlyContinue) { '1' }", 'admin')[1]: break
    else: screen('no-question'); check('Windows asks for permission', False); raise SystemExit(1)
    time.sleep(3); screen('setup-2-question'); vm.keys('left'); time.sleep(.5); vm.keys('ret'); t = time.monotonic()
    while time.monotonic() - t < 900:
        time.sleep(4); code, text = run("$v = (Get-ItemProperty HKLM:\\SOFTWARE\\Vitra -ErrorAction SilentlyContinue).Version; if ($v -and -not (Test-Path 'C:\\Program Files\\Vitra\\data\\journal.json') -and (Get-Process powershell | Where-Object MainWindowTitle -eq 'Vitra')) { \"ready $v\" }")
        if 'ready' in text: break
    say(f'installed in {int(time.monotonic() - t)} s: {text.strip()}'); screen('setup-3-done'); check('it was installed', 'ready' in text, run("Get-Content 'C:\\Program Files\\Vitra\\data\\setup.log', \"$env:LOCALAPPDATA\\MuteFlow\\MuteFlow.log\" -Tail 40 -ErrorAction SilentlyContinue", 'admin')[1])
    time.sleep(15); screen('setup-4-after')

def windhawk():
    w = json.loads((REPO / 'tools' / 'windhawk.json').read_text()); urllib.request.urlretrieve(w['url'], WORK / 'files' / 'windhawk_setup.exe')
    code, text = run(fetch('windhawk_setup.exe') + "Start-Process C:\\test\\windhawk_setup.exe '/S', '/STANDARD' -Wait; Start-Sleep 12; Get-Process | Where-Object { $_.Path -like '*\\Windhawk\\UI\\*' } | Stop-Process -Force; (Get-Service Windhawk).Status", 'admin')
    check('Windhawk is there', 'Running' in text, text)

OTHER = 'taskbar-clock-customization'
def other_mod():
    """A mod of somebody else, from Windhawk's own catalogue, as Windhawk itself puts it in."""
    base = f'https://mods.windhawk.net/mods/{OTHER}'
    v = json.loads(urllib.request.urlopen(urllib.request.Request('https://mods.windhawk.net/catalog.json', headers={'User-Agent': 'Mozilla/5.0'})).read())['mods'][OTHER]['metadata']['version']
    for b in ('64',):
        with urllib.request.urlopen(urllib.request.Request(f'{base}/{v}_{b}.dll', headers={'User-Agent': 'Mozilla/5.0'})) as r: (WORK / 'files' / 'other.dll').write_bytes(r.read())
    code, text = run(fetch('other.dll') + f"""$d = 'C:\\ProgramData\\Windhawk\\Engine\\Mods\\64'; New-Item -ItemType Directory -Force $d | Out-Null; Copy-Item C:\\test\\other.dll "$d\\{OTHER}_{v}_123456.dll"
Copy-Item 'C:\\Program Files\\Windhawk\\Compiler\\x86_64-w64-mingw32\\bin\\libc++.dll' "$d\\libc++.whl"; Copy-Item 'C:\\Program Files\\Windhawk\\Compiler\\x86_64-w64-mingw32\\bin\\libunwind.dll' "$d\\libunwind.whl"
$k = 'HKLM:\\SOFTWARE\\Windhawk\\Engine\\Mods\\{OTHER}'; New-Item "$k\\Settings" -Force | Out-Null
foreach ($x in @{{ Include = 'explorer.exe'; Exclude = ''; Architecture = ''; Version = '{v}'; LibraryFileName = '{OTHER}_{v}_123456.dll' }}.GetEnumerator()) {{ Set-ItemProperty $k $x.Key $x.Value }}
Set-ItemProperty "$k\\Settings" TopLine 'MINE %time%'; Set-ItemProperty $k SettingsChangeTime 1 -Type DWord; Set-ItemProperty $k Disabled 0 -Type DWord; """ + OTHER_OK, 'admin', 480)
    print(text); check('the other mod works', 'other: True' in text, text); screen('other-mod')
OTHER_OK = f"""
for ($i = 0; $i -lt 60; $i++) {{ $on = [bool](Get-Process explorer | ForEach-Object {{ $_.Modules }} | Where-Object ModuleName -like '{OTHER}*'); if ($on) {{ break }}; Start-Sleep 5 }}
Start-Sleep 5; $k = Get-ItemProperty 'HKLM:\\SOFTWARE\\Windhawk\\Engine\\Mods\\{OTHER}'
"other: $($on -and $k.Disabled -eq 0 -and (Get-ItemProperty 'HKLM:\\SOFTWARE\\Windhawk\\Engine\\Mods\\{OTHER}\\Settings').TopLine -eq 'MINE %time%')" """

LOADED = "$m = @(Get-Process explorer | ForEach-Object { $_.Modules } | ForEach-Object ModuleName | Where-Object { $_ -like 'local@vitra-*' } | Sort-Object -Unique); \"loaded: $($m.Count)\""

BASE = pathlib.Path(A.base).resolve(); KEEP = ('disk.qcow2', 'vars.fd', 'tpm')
machine = None
if A.scenario == 'install':
    try:
        install_windows()
        # There is no graphics card here, and without one Windows turns its transparency off. This has it drawn as in a computer with one.
        print(run("New-ItemProperty HKLM:\\SOFTWARE\\Microsoft\\Windows\\Dwm ForceEffectMode -Value 2 -PropertyType DWord -Force | Out-Null; (Get-ItemProperty HKLM:\\SOFTWARE\\Microsoft\\Windows\\Dwm).ForceEffectMode", 'admin')[1])
        time.sleep(60); start('shutdown.exe /s /t 1', 'admin')
        try: machine.wait(300)
        except subprocess.TimeoutExpired: screen('off'); raise SystemExit('Windows did not turn off')
        BASE.mkdir(parents=True, exist_ok=True)
        for n in KEEP: shutil.move(WORK / n, BASE / n)
        say('Windows is ready to be copied'); sys.exit(0)
    finally:
        if machine and machine.poll() is None: screen('last'); machine.kill()
shutil.copy(A.setup, WORK / 'files' / 'Vitra-Setup.exe'); shutil.copy(BASE / 'vars.fd', WORK / 'vars.fd'); shutil.copytree(BASE / 'tpm', WORK / 'tpm', dirs_exist_ok=True)
subprocess.run(['qemu-img', 'create', '-q', '-f', 'qcow2', '-F', 'qcow2', '-b', BASE / 'disk.qcow2', WORK / 'disk.qcow2'], check=True)
try:
    boot(); arrived(1, 600, 'starting'); time.sleep(40); print(run("Get-ComputerInfo | Select-Object OsName, OsVersion, OsBuildNumber, WindowsEditionId, BiosFirmwareType | Format-List; \"Windhawk here: $(Test-Path 'C:\\Program Files\\Windhawk')\"; \"secure boot: $(Confirm-SecureBootUEFI)\"", 'admin')[1]); screen('windows')
    if A.scenario == 'incomplete':
        urllib.request.urlretrieve('https://github.com/Murilo-Alexandre/vitra/releases/download/v3.0.2/Vitra-Setup.exe', WORK / 'files' / 'Vitra-3.0.2.exe'); install_vitra('Vitra-3.0.2.exe'); time.sleep(30)
        text = run(LOADED)[1]; check('3.0.2 is as in the report: installed, and no mod working', 'loaded: 0' in text, text); screen('incomplete-before')
        # (A newer version may have come out since: the one that is public is the right one.)
        there = lambda x: len(x) == 2 and x[1] == 'False' and (x[0] == A.version or not A.feed and [int(n) for n in x[0].split('.')] > [int(n) for n in A.version.split('.')])
        t = time.monotonic()
        if A.feed:
            # Before it is public: the signed files where the app would have downloaded them, and the same task.
            names = [f.name for f in pathlib.Path(A.feed).iterdir() if f.suffix in ('.zip', '.json', '.sig')]
            for n in names: put(pathlib.Path(A.feed) / n)
            say('-- the update, as the scheduled task puts it in'); run(fetch(*names) + "Copy-Item C:\\test\\*.zip, C:\\test\\*.json, C:\\test\\*.sig C:\\ProgramData\\Vitra\\inbox; Start-ScheduledTask -TaskPath '\\Vitra\\' -TaskName Update")
        else: say('-- the scheduled task finds the update on GitHub, waits until nobody is using the computer, and installs it'); run("Start-ScheduledTask -TaskPath '\\Vitra\\' -TaskName Check", 'admin') # (only the scheduler and an administrator may)
        while time.monotonic() - t < 900:
            time.sleep(10); text = run("(Get-ItemProperty HKLM:\\SOFTWARE\\Vitra).Version; Test-Path 'C:\\Program Files\\Vitra\\data\\journal.json'")[1].split()
            if there(text): break
        check(f'updated by itself to {A.version}, in {int(time.monotonic() - t)} s', there(text), str(text)); time.sleep(20)
        if A.feed: run("Remove-Item C:\\ProgramData\\Vitra\\inbox\\*; $e = [Threading.EventWaitHandle]::OpenExisting('Local\\Vitra-restart'); $e.Set() | Out-Null; Start-Sleep 12")
        check('Windhawk\'s icon left the desktop', 'False' in run("Test-Path C:\\Users\\Public\\Desktop\\Windhawk.lnk")[1])
    else:
        if A.scenario != 'clean': windhawk()
        if A.scenario == 'mods': other_mod()
        install_vitra('Vitra-Setup.exe'); v = run("(Get-ItemProperty HKLM:\\SOFTWARE\\Vitra).Version")[1].strip(); check(f'version {A.version}', v == A.version, v)
        if A.scenario == 'clean': check('nothing of Windhawk on the desktop', 'False' in run("Test-Path C:\\Users\\Public\\Desktop\\Windhawk.lnk")[1])
    if A.scenario == 'mods': text = run(OTHER_OK, 'admin', 480)[1]; check('the other mod still works, with its settings', 'other: True' in text, text)
    working('installed')
    if A.scenario == 'clean':
        put(REPO / 'app' / 'tests' / 'window.ps1', 'window-test.ps1'); say('-- the center\'s window, with the mouse')
        code, text = run(fetch('window-test.ps1') + "$d = \"C:\\Program Files\\Vitra\\versions\\$((Get-Content 'C:\\Program Files\\Vitra\\current.txt').Trim())\\Vitra.dll\"; Get-Process powershell | Where-Object MainWindowTitle -eq 'Vitra' | ForEach-Object { $_.CloseMainWindow() | Out-Null }; & powershell.exe -NoProfile -ExecutionPolicy Bypass -File C:\\test\\window-test.ps1 -Dll $d -Shots C:\\test\\shots; $code = $LASTEXITCODE; $TAG = 'center'" + SEND, wait=300)
        print(text); check('the center\'s window behaves as any other', code == 0, str(code))
        say('-- something breaks it: it puts itself right'); run("$k = 'HKLM:\\SOFTWARE\\Windhawk\\Engine\\Mods\\local@vitra-dock'; $n = (Get-ItemProperty $k).LibraryFileName; Set-ItemProperty $k Disabled 1; Start-Sleep 5; Remove-Item \"C:\\ProgramData\\Windhawk\\Engine\\Mods\\64\\$n\" -Force; Set-ItemProperty $k Disabled 0; Start-Sleep 5", 'admin')
        text = run(LOADED)[1]; check('the dock is broken', 'loaded: 3' in text, text); code, said = run("Start-ScheduledTask -TaskPath '\\Vitra\\' -TaskName Check", 'admin'); check('the look for what is wrong starts', not said.strip(), said); t = time.monotonic()
        while time.monotonic() - t < 200 and 'loaded: 4' not in text: time.sleep(5); text = run(LOADED)[1]
        check(f'repaired in {int(time.monotonic() - t)} s', 'loaded: 4' in text, text + run("Get-Content 'C:\\Program Files\\Vitra\\data\\setup.log', \"$env:LOCALAPPDATA\\MuteFlow\\MuteFlow.log\" -Tail 25 -ErrorAction SilentlyContinue", 'admin')[1])
    say('-- Windows restarts'); restart(); time.sleep(30); working('restarted', quick=True)
    if A.scenario == 'mods': text = run(OTHER_OK, 'admin', 480)[1]; check('the other mod too', 'other: True' in text, text)
finally:
    if machine and machine.poll() is None: screen('last'); machine.kill()
say('Everything works.' if not bad else 'NOT WORKING: ' + '; '.join(bad)); sys.exit(1 if bad else 0)
