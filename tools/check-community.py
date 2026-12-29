"""Checks what people contribute without code: community/cursors/<collection> and app/presets/*.vitra.

    python tools/check-community.py

It says in plain words what is missing. The same check runs in every pull request."""
import os, re, struct, sys, glob

root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
if len(sys.argv) > 1: root = sys.argv[1]
STATES = 'Arrow Help AppStarting Wait Crosshair IBeam NWPen No SizeNS SizeWE SizeNWSE SizeNESW SizeAll UpArrow Hand Pin Person'.split()
LICENSES = ['CC0-1.0', 'CC-BY-4.0', 'CC-BY-SA-4.0', 'MIT', 'GPL-3.0']
bad = []

def say(where, what): bad.append(f'{where}: {what}')

def fields(path):
    try: text = open(path, encoding='utf-8-sig').read()
    except UnicodeDecodeError: say(os.path.relpath(path, root), 'save it as UTF-8'); return {}
    return {k.strip(): v.strip() for k, v in (l.split('=', 1) for l in text.splitlines() if '=' in l and not l.startswith(';'))}

folder = os.path.join(root, 'community', 'cursors')
for d in sorted(x for x in glob.glob(folder + '/*') if os.path.isdir(x)):
    name = 'community/cursors/' + os.path.basename(d); size = 0; found = set()
    if not re.fullmatch(r'[a-z0-9][a-z0-9-]{1,39}', os.path.basename(d)): say(name, 'the folder uses only small letters, numbers and "-"')
    if not os.path.isfile(d + '/about.txt'): say(name, 'about.txt is missing (copy the one in the guide)')
    else:
        a = fields(d + '/about.txt')
        for k in ('name', 'author', 'license'):
            if not a.get(k): say(name + '/about.txt', f'"{k}=" is missing')
        if a.get('license') and a['license'] not in LICENSES: say(name + '/about.txt', 'license must be one of ' + ', '.join(LICENSES))
    for f in sorted(os.listdir(d)):
        p = os.path.join(d, f); base, ext = os.path.splitext(f)
        if f in ('about.txt', 'LICENSE.txt'): continue
        if os.path.isdir(p) or base not in STATES or ext not in ('.png', '.cur', '.ani'):
            say(f'{name}/{f}', 'the files are named after the state, as in Arrow.png, Hand.cur or Wait.ani. The states: ' + ' '.join(STATES)); continue
        if base in found: say(f'{name}/{f}', 'this state has two files')
        found.add(base); b = open(p, 'rb').read(); size += len(b)
        ok = {'.png': b[:8] == b'\x89PNG\r\n\x1a\n', '.cur': b[:4] == b'\0\0\2\0', '.ani': b[:4] == b'RIFF' and b[8:12] == b'ACON'}[ext]
        if not ok: say(f'{name}/{f}', f'it is not really a {ext} file'); continue
        if ext == '.png':
            w, h = struct.unpack('>II', b[16:24])
            if w != h or not 32 <= w <= 512: say(f'{name}/{f}', f'it has {w} x {h}: make it square, from 32 to 512 pixels (128 is a good size)')
    for s in ('Arrow', 'Hand'):
        if s not in found: say(name, f'{s} is missing: every collection has at least Arrow and Hand')
    if size > 3_000_000: say(name, f'{size / 1e6:.1f} MB: keep it under 3 MB')

for p in sorted(glob.glob(os.path.join(root, 'app', 'presets', '*.vitra'))):
    a = fields(p); name = os.path.relpath(p, root).replace('\\', '/')
    for k in ('name', 'name:pt-BR', 'description', 'description:pt-BR', 'defaults'):
        if not a.get(k): say(name, f'"{k}=" is missing')
    if re.search(r'(?mi)^(rules|exceptions|monitors\.rules|comfort\.)\S*\[', open(p, encoding='utf-8-sig').read()): say(name, "take out rules, exceptions and app names: a preset is only the look")

print('\n'.join(bad) if bad else 'All good.'); sys.exit(1 if bad else 0)
