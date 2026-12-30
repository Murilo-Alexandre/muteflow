"""Writes schema/Island.yml: the island's own options, taken from the tables in its source."""
import re, sys
root = __file__.replace('\\', '/').rsplit('/tools/', 1)[0]
s = open(root + '/mods/vitra-island.wh.cpp', encoding='utf8').read()
consts = {m[1]: m[2] for m in re.finditer(r'constexpr int (k\w+)\s*=\s*([^;]+);', s)}
for m in re.finditer(r'\benum\b[^{;()]*\{([^{}]*)\}', s):
    last, step = '0', 0
    for x in re.sub(r'//.*', '', m[1]).split(','):
        x = x.strip()
        if not re.match(r'k[A-Z]\w*', x): continue
        n, _, v = x.partition('=')
        if v: last, step = v.strip(), 0
        consts.setdefault(n.strip(), f'({last}) + {step}'); step += 1

def num(e, depth=0):
    e = re.sub(r'\(int\)', '', e.strip())
    m = re.match(r'std::size\((\w+)\)(.*)', e)
    if m:
        a = re.search(r'\b' + m[1] + r'\[\]\s*=\s*\{(.*?)\};', s, re.S)
        e = str(len([x for x in re.sub(r'//.*', '', a[1]).split(',') if x.strip()])) + m[2]
    def count(m):
        a = re.search(r'enum class ' + m[1] + r'\b[^{]*\{(.*?)\}', s, re.S)
        return str([x.strip() for x in re.sub(r'//.*', '', a[1]).split(',') if x.strip()].index(m[2]))
    e = re.sub(r'(\w+)::(\w+)', count, e)
    e = re.sub(r'\bk[A-Z]\w*', lambda m: str(num(consts[m[0]], depth + 1)), e)
    return int(eval(e, {}))

def block(start, end='\n};'):
    i = s.index(start)
    return re.sub(r'\n\s*//[^\n]*', '', s[i:s.index(end, i)])

def strs(t):
    """The two texts at the start of t, with adjacent literals joined."""
    return [''.join(re.findall(r'L"((?:[^"\\]|\\.)*)"', p)).replace('\\"', '"')
            for p in re.findall(r'(?:L"(?:[^"\\]|\\.)*"\s*)+', t)]

prefs = {}
for m in re.finditer(r'\{IslandPref::(\w+), L"(\w+)",\s*[^,]+,\s*(.*?)\}(?=,|\n)', block('const IslandPrefInfo kIslandPrefs[]'), re.S):
    t = strs(m[3]); prefs[m[1]] = dict(key=m[2], en=t[0], pt=t[1])
for m in re.finditer(r'\{IslandPref::(\w+),\s*&IslandSettings::\w+,\s*([^}]*)\}', block('constexpr PrefField kPrefFields[]')):
    a = [x.strip() for x in m[2].split(',') if x.strip()]
    prefs[m[1]]['usual'] = num(a[0])
    if len(a) > 1: prefs[m[1]]['color' if a[1] == 'kPrefColor' else 'max'] = True
extra = {'ActionNetwork': 1, 'MediaButtons': 1, 'MediaTitle': 1, 'Banner': 1, 'BannerMinimized': 0, 'ClockSeconds': 0}
for k, v in extra.items(): prefs[k].setdefault('usual', v)

sliders = [[num(x) for x in m.split(',')] for m in re.findall(r'\{(k[^{}]+)\}', block('constexpr IslandSlider kIslandSliders'))]
sliderText = [strs(m) for m in re.findall(r'\{(L"[^{}]+)\}', block('constexpr SliderText kSliderTexts'))]
sliderKey = {}
for m in re.finditer(r'\{L"(\w+)", &[\w.]+,\s*(\w+)', block('constexpr LookNumber kLookNumbers[]')): sliderKey[num(m[2])] = m[1]
for m in re.finditer(r'\{(kSlider\w+), IslandPref::(\w+)', s[s.index('PrefSlider kPrefSliders'):][:6000]): sliderKey[num(m[1])] = prefs[m[2]]['key']

choicePref = dict(re.findall(r'\{(kChoice\w+), IslandPref::(\w+)', block('static constexpr ChoicePref kChoicePrefs[]', '\n    };')))
choiceText = {m[1]: strs(m[2]) for m in re.finditer(r'\{(kChoice\w+),\s*(L".*?)\}', block('constexpr ChoiceText kChoiceTexts[]'), re.S)}
body = s[s.index('\nstd::wstring ChoiceOption(int id, int index) {'):]; body = body[:body.index('\n}\n')]
body = re.sub(r'//[^\n]*', '', body)
options = {}
for m in re.finditer(r'((?:\n        case kChoice\w+:)+)(.*?)(?=\n        case |\Z)', body, re.S):
    names = re.search(r'kNames\[\] = \{(.*?)\}', m[2], re.S)
    pairs = [strs(x)[:2] for x in re.findall(r'Tr\(((?:[^()]|\([^()]*\))*)\)', m[2].replace('(Android)', '[Android]').replace('(Samsung)', '[Samsung]'))]
    if names:
        raw = [x.strip() for x in names[1].split(',') if x.strip()]
        opts = [strs(x) * 2 if 'L"' in x and strs(x)[0] else (pairs[0] if pairs else ['?', '?']) for x in raw]
    elif re.search(r'index == 0', m[2]) and len(re.findall(r'index == \d', m[2])) + 1 == len(pairs):
        order = [int(x) for x in re.findall(r'index == (\d)', m[2])]
        opts = pairs if order == list(range(len(order))) else None
    else: opts = None
    for c in re.findall(r'kChoice\w+', m[1]): options[c] = opts
themes = re.search(r'\nPCWSTR ThemeName\(int index\) \{(.*?)\n\}', s, re.S)[1]
byName = {m[1] or 'Black': strs(m[2])[:2] for m in re.finditer(r'(?:case ThemeId::(\w+)|default):\s*return Tr\((.*?)\);', themes, re.S)}
options['kChoiceTheme'] = [byName[n] for n in 'Black Graphite Light Accent Glass Auto AutoInverted Custom Vice'.split()]
options['kChoiceHideWhen'] = options.get('kChoiceHideWhen')

titles = [strs(m) for m in re.findall(r'\{(L"[^{}]+)\}', block('PCWSTR SettingSectionTitle', '\n    };'))]
order = re.search(r'enum\s*\w*\s*(?::\s*\w+\s*)?\{[^{}]*kSectionProfiles[^{}]*\}', s)
names = re.findall(r'kSection\w+', re.sub(r'//[^\n]*', '', order[0]))
q = lambda t: '"' + t.replace('"', "'") + '"'
groups = {}
def add(section, key, default, en, pt, opts=None, rng=None):
    g = groups.setdefault(section, [])
    if any(x.startswith(f'  - {key}:') for x in g): return
    o = f'  - {key}: {default}\n    $name: {q(en)}\n    $name:pt-BR: {q(pt)}\n'
    if rng: o += f'    $range: {rng[0]} {rng[1]} {rng[2]}\n'
    if opts:
        o += '    $options:\n' + ''.join(f'    - {i}: {q(x[0])}\n' for i, x in enumerate(opts)) + '    $options:pt-BR:\n' + ''.join(f'    - {i}: {q(x[1])}\n' for i, x in enumerate(opts))
    g.append(o)
skipped = []
for m in re.finditer(r'\{\(int\)SettingKind::(\w+),\s*([^,]+),\s*(kSection\w+)', s[s.index('static const SettingSpec kSpecs[]'):][:60000]):
    kind, what, section = m[1], m[2].strip(), m[3]
    if section in ('kSectionSetup', 'kSectionDock', 'kSectionAbout', 'kSectionWhatsNew', 'kSectionLogs'): continue
    if kind == 'Pref':
        p = prefs.get(what.split('::')[1])
        if not p: skipped.append(what); continue
        if 'max' in p or 'color' in p: skipped.append(what); continue
        add(section, p['key'], 'true' if p.get('usual') else 'false', p['en'], p['pt'])
    elif kind == 'Size':
        i = num(what); a = sliders[i]
        add(section, sliderKey[i], a[2], *sliderText[i][:2], rng=(a[0], a[1], a[3])) if i in sliderKey else skipped.append(f'slider {i}')
    elif kind == 'Theme': add(section, 'islandTheme', 0, 'Colors', 'Cores', options['kChoiceTheme'])
    elif kind == 'Style': add(section, 'islandBar', 0, 'Style', 'Estilo', [['Pill', 'Pílula'], ['Bar', 'Barra'], ['Fixed: keeps its room', 'Fixa: reserva o espaço']])
    elif kind == 'Choice':
        p = prefs.get(choicePref.get(what)); o = options.get(what)
        if what == 'kChoiceHideWhen': o = None
        if p and o and what in choiceText or (p and o and what == 'kChoiceTheme'):
            add(section, p['key'], p.get('usual', 0), *choiceText[what][:2], opts=o)
        else: skipped.append(what)
# Where the island appears: a card of its own there, two switches here.
for k in ('AllMonitors', 'FollowMouse'): add('kSectionPlace', prefs[k]['key'], 'true' if prefs[k].get('usual') else 'false', prefs[k]['en'], prefs[k]['pt'])
# The control center's items and the actions on the pill come by themselves.
adj = s[s.index('- vitraGlass:'):]; adj = adj[:adj.index('  $name: "Liquid Glass"')].replace('- vitraGlass:\n', '').replace('  - ', '  - glass.')
adj = re.sub(r'(\$description: "From 0 to (\d+))', r'$range: 0 \2 5\n    \1', re.sub(r'(tint: 100\n.*\n.*\n)', r'\1    $range: 0 200 5\n', adj, count=1))
# The minimized line is Vitra's own group, with the opacity that the island already had.
own = ''.join(f'  - line.{k}: {d}\n    $name: {q(en)}\n    $name:pt-BR: {q(pt)}\n' + (f'    $range: {r}\n' if r else '') + (f'    $description: {q(h[0])}\n    $description:pt-BR: {q(h[1])}\n' if h else '') for k, d, en, pt, r, h in (
    ('length', 10, 'Length (%)', 'Comprimento (%)', '0 100 1', ('0: a dot; 100: as long as the open island', '0: um pontinho; 100: o tamanho da ilha aberta')),
    ('thickness', 5, 'Thickness (px)', 'Grossura (px)', '2 20 1', None),
    ('corners', 100, 'Roundness (%)', 'Arredondamento (%)', '0 100 1', ('0: square corners; 100: round ends', '0: cantos retos; 100: pontas redondas')),
    ('color', '""', 'Color', 'Cor', None, ('Hexadecimal, such as 2F6BFF. Empty: a light gray, seen over dark and light', 'Hexadecimal, como 2F6BFF. Vazio: um cinza claro, visível sobre o escuro e o claro'))))
seen = [x for g in groups.values() for x in g if x.startswith('  - islandLineOpacity:')]
opens = [x for g in groups.values() for x in g if x.startswith('  - islandLineClick:')]
for g in groups.values(): g[:] = [x for x in g if x not in seen + opens]
opens = opens[0]
for a, b in (('"Opens the line"', '"Opens the island"'), ('"Abre a linha"', '"Como a ilha abre"'), ('"With the mouse"', '"Passing the mouse over the line"'), ('"With a click"', '"Clicking the line"'), ('"Com o mouse"', '"Ao passar o mouse na listra"'), ('"Com um clique"', '"Ao clicar na listra"')):
    assert opens.count(a) == 1, a
    opens = opens.replace(a, b)
seen = seen[0].replace('"Line opacity"', '"Opacity (%)"')
seen = seen.replace('0 100 10', '0 100 1')
seen = re.sub(r'\$name:pt-BR: .*', '$name:pt-BR: "Opacidade (%)"', seen)
top = ['kSectionGlass', 'kSectionStyle', 'kSectionHide', 'kSectionColors', 'kSectionShape', 'kSectionLook', 'kSectionPlace']
out = ''
for sec in top + [n for n in names if n not in top]:
    if sec == 'kSectionStyle': out += f'- Line:\n{opens}{own}{seen}  $name: "Line of the hidden island"\n  $name:pt-BR: "Listra da ilha oculta"\n'
    if sec not in groups: continue
    t = titles[names.index(sec)]
    out += f'- {sec[8:]}:\n' + ''.join(groups[sec]) + (adj if sec == 'kSectionGlass' else '') + f'  $name: {q(t[0].split(" (")[0].split(":")[0])}\n  $name:pt-BR: {q(t[1].split(" (")[0].split(":")[0])}\n'
open(root + '/schema/Island.yml', 'w', encoding='utf8', newline='\n').write(out)
print(sum(len(g) for g in groups.values()), 'options in', len(groups), 'groups; left to the island itself:', len(skipped), skipped)
