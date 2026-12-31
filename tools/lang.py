"""The app's texts in other languages: app/lang/<code>.json, from each English text to its translation.
  lang.py            what is missing or left over in each language (1 if anything is missing)
  lang.py todo <code> <file>   the English texts (with the Brazilian ones, for the meaning) that a language still misses
  lang.py add <code> <file>    puts a file of translations in, and takes out the texts that no longer exist
The island's options come translated from its own tables, where it has the language."""
import glob, json, os, re, sys
root = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
read = lambda p: open(os.path.join(root, p), encoding='utf-8-sig').read().replace('\r\n', '\n')
LANGS = ['pt-PT', 'es', 'fr', 'de', 'it', 'ru', 'zh-CN', 'ja', 'ko']
TABLES = {'es': 'Spanish', 'fr': 'French', 'de': 'German', 'ru': 'Russian', 'zh-CN': 'Chinese', 'ja': 'Japanese', 'ko': 'Korean'}
LIT = r'"((?:[^"\\]|\\.)*)"'

def plain(s): return re.sub(r'\\(u[0-9a-fA-F]{4}|.)', lambda m: {'n': '\n', 'r': '\r', 't': '\t'}.get(m[1], chr(int(m[1][1:], 16)) if m[1][0] == 'u' and len(m[1]) == 5 else m[1]), s)

def texts():
    """English -> Brazilian Portuguese, of everything that the app shows."""
    all = {}
    # with something of theirs inside ({v}), and the ones that are put together in the code
    def put(en, pt):
        if en and re.search('[A-Za-z]', en): all.setdefault(en, pt)
    for f in sorted(glob.glob(root + '/app/src/**/*.cs', recursive=True)):
        s = read(os.path.relpath(f, root)); code = re.sub(r'(?m)^\s*//.*$', '', s)
        for m in re.finditer(r'(?:Lang\.T|new Words|SetupException|\bHead)\(\s*' + LIT + r'\s*,\s*(?:' + LIT + '|null)', code): put(plain(m[1]), plain(m[2] or m[1]))
        for m in re.finditer(r'Progress\.Say\([^,"]+,\s*' + LIT + r'\s*,\s*' + LIT, code): put(plain(m[1]), plain(m[2]))
        if f.endswith('Lang.cs'):
            for m in re.finditer(r'\{ ' + LIT + ', ' + LIT + r' \}', code): put(plain(m[2]), plain(m[1]))
        if f.endswith('Engine.cs'):
            for m in re.finditer(r'\bF\(' + LIT + r', FieldKind\.\w+, ' + LIT + r'((?:, ' + LIT + ')+)', code):
                t = [plain(x) for x in re.findall(LIT, m[3])]
                for i in range(0, len(t) - 1, 2): put(t[i], t[i + 1])
            for m in re.finditer(r'\b(?:C|Group)\(' + LIT + ', ' + LIT + ', ' + LIT, code): put(plain(m[2]), plain(m[3]))
            for m in re.finditer(r'\bN\(' + LIT + ', ' + LIT + r', [\d., ]+' + LIT + ', ' + LIT, code): put(plain(m[3]), plain(m[4]))
    blocks = [re.search(r'(?s)==WindhawkModSettings==\s*/\*\n(.*?)\*/', read(f'mods/vitra-{m}.wh.cpp'))[1] for m in ('dock', 'start', 'center', 'animations', 'glass', 'capture')] + [read('schema/Island.yml')]
    value = lambda v: (v := v.strip())[1:-1].replace('\\"', '"') if len(v) > 1 and v[0] == v[-1] == '"' else v[1:-1].replace("''", "'") if len(v) > 1 and v[0] == v[-1] == "'" else v
    for b in blocks:
        last, opts, pt = {}, [], False
        for l in b.split('\n'):
            t = l.strip()
            if m := re.match(r'(\$name|\$description)(:pt-BR)?: (.*)', t):
                if m[2]: put(last[m[1]], value(m[3]))
                else: last[m[1]] = value(m[3])
            elif t == '$options:': opts, pt = [], False
            elif t == '$options:pt-BR:': pt = True
            elif (m := re.match(r'- ([\w#.-]+|"[^"]*"): (.+)', t)) and opts is not None:
                if pt and opts: put(opts.pop(0), value(m[2]))
                elif not pt: opts.append(value(m[2]))
    for f in glob.glob(root + '/app/presets/*.vitra') + glob.glob(root + '/app/cursors/*/about.txt'):
        d = dict(l.split('=', 1) for l in read(os.path.relpath(f, root)).split('\n') if '=' in l and not l.startswith('['))
        for k in ('name', 'description', 'hint'):
            if k in d: put(d[k], d.get(k + ':pt-BR', d[k]))
    for en, pt in (('Vitra {v} is ready', 'O Vitra {v} está pronto'), ('A newer Vitra ({v}) is already installed.', 'Já existe um Vitra mais novo instalado ({v}).'), ('It stopped: {v}', 'Parou: {v}'), ('Imported by you. States: {v} of 17', 'Importada por você. Estados: {v} de 17')): put(en, pt)
    return all

def island(code):
    s = read('mods/vitra-island.wh.cpp'); i = s.index(f'constexpr WCHAR k{TABLES[code]}Texts[] ='); s = s[i:s.index('\n\n', i)]
    parts = [plain(''.join(re.findall(LIT, x))) for x in re.findall(r'(?:L"(?:[^"\\]|\\.)*?\\0"|L"(?:[^"\\]|\\.)*"\s*(?=L"))+', s)]
    flat = plain(''.join(re.findall(r'L' + LIT, s)).replace('\\0', '\x00')).split('\x00')
    return {a.replace('"', "'"): b.replace('"', "'") for a, b in zip(flat[::2], flat[1::2]) if a and b}

path = lambda c: os.path.join(root, 'app', 'lang', c + '.json')
def load(c): return json.load(open(path(c), encoding='utf-8')) if os.path.exists(path(c)) else {}
def save(c, d, all): json.dump({k: d[k] for k in all if k in d}, open(path(c), 'w', encoding='utf-8', newline='\n'), ensure_ascii=False, indent=0)
holes = lambda s: sorted(re.findall(r'\{(?:\d|v)[^}]*\}', s))

if __name__ == '__main__':
    all = texts(); a = sys.argv[1:]
    if a and a[0] == 'todo':
        d = load(a[1]); t = island(a[1]) if a[1] in TABLES else {}
        for k in all:
            if k not in d and k in t: d[k] = t[k]
        save(a[1], d, all)
        json.dump({k: v for k, v in all.items() if k not in d}, open(a[2], 'w', encoding='utf-8'), ensure_ascii=False, indent=0)
        print(a[1], len(all), 'texts,', sum(k not in d for k in all), 'to do'); sys.exit()
    if a and a[0] == 'add':
        new = json.load(open(a[2], encoding='utf-8')); d = load(a[1]); d.update({k: v for k, v in new.items() if k in all}); save(a[1], d, all)
    bad = 0
    for c in LANGS:
        d = load(c); miss = [k for k in all if k not in d]; odd = [k for k in d if k in all and (holes(k) != holes(d[k]) or not d[k].strip())]
        bad += len(miss) + len(odd); print(f'{c}: {len(d)} of {len(all)}', *(f'\n   missing: {k[:90]}' for k in miss[:5]), *(f'\n   other places for values: {k[:90]}' for k in odd))
    sys.exit(1 if bad else 0)
