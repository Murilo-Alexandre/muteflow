"""Makes the collections in app/cursors from a package with one file for each size.

    python tools/pack-cursors.py Vitra-14.zip app/cursors/<folder>=<collection in the package> [...]

The package has <collection>/sizes/<pixels>/<State>.cur or .ani, uncompressed. Here every state is one file with eight
of those sizes, each picture as a PNG: the same pixels in a fraction of the space. The hotspots don't change. A folder's
about.txt is written by hand and stays."""
import concurrent.futures, io, os, struct, sys, zipfile
from PIL import Image

SIZES = 14, 16, 20, 24, 32, 48, 64, 128

def picture(b):
    """The one picture of a .cur: (pixels wide, hot x, hot y, PNG)."""
    _, kind, n = struct.unpack('<HHH', b[:6]); assert kind == 2 and n == 1
    w, _, _, _, x, y, size, at = struct.unpack('<BBBBHHII', b[6:22]); w = w or 256; d = b[at:at + size]
    if d[:4] == b'\x89PNG': im = Image.open(io.BytesIO(d)).convert('RGBA')
    else:
        head, bits = struct.unpack('<I', d[:4])[0], struct.unpack('<H', d[14:16])[0]; assert bits == 32
        im = Image.frombytes('RGBA', (w, w), d[head:head + w * w * 4], 'raw', 'BGRA', 0, -1)
    assert im.size == (w, w); o = io.BytesIO(); im.save(o, 'PNG', optimize=True)
    return w, x, y, o.getvalue()

def cur(pictures):
    at = 6 + 16 * len(pictures); head = struct.pack('<HHH', 0, 2, len(pictures)); body = b''
    for w, x, y, png in pictures:
        head += struct.pack('<BBBBHHII', w % 256, w % 256, 0, 0, x, y, len(png), at + len(body)); body += png
    return head + body

def frames(b):
    assert b[:4] == b'RIFF' and b[8:12] == b'ACON'; at = 12; icons = []; pace = 0
    while at + 8 <= len(b):
        name, n = b[at:at + 4], struct.unpack('<I', b[at + 4:at + 8])[0]
        if name == b'LIST': at += 12; continue
        if name == b'anih': pace = struct.unpack('<I', b[at + 36:at + 40])[0]
        assert name not in (b'rate', b'seq '), 'every frame lasts the same here'
        if name == b'icon': icons.append(b[at + 8:at + 8 + n])
        at += 8 + n + (n & 1)
    return icons, pace

def ani(icons, pace):
    chunk = lambda name, d: name + struct.pack('<I', len(d)) + d + b'\0' * (len(d) & 1)
    body = b'ACON' + chunk(b'anih', struct.pack('<9I', 36, len(icons), len(icons), 0, 0, 0, 0, pace, 1)) + chunk(b'LIST', b'fram' + b''.join(chunk(b'icon', i) for i in icons))
    return b'RIFF' + struct.pack('<I', len(body)) + body

def pack(package, to, name):
    os.makedirs(to, exist_ok=True); total = 0
    with zipfile.ZipFile(package) as z:
        for f in [n for n in z.namelist() if n.startswith(f'{name}/sizes/32/') and n[-4:] in ('.cur', '.ani')]:
            every = [z.read(f.replace('/32/', f'/{s}/')) for s in SIZES]; file = os.path.basename(f)
            if f.endswith('.ani'):
                sets = [frames(b) for b in every]; assert len({(len(i), p) for i, p in sets}) == 1
                b = ani([cur([picture(i[k]) for i, _ in sets]) for k in range(len(sets[0][0]))], sets[0][1])
            else: b = cur([picture(b) for b in every])
            open(os.path.join(to, file), 'wb').write(b); total += len(b)
    return f'{to}: {total / 1e6:.2f} MB'

if __name__ == '__main__':
    with concurrent.futures.ProcessPoolExecutor(6) as p:
        for l in p.map(pack, *zip(*[(sys.argv[1], *a.split('=')) for a in sys.argv[2:]])): print(l)
