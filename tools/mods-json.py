"""mods.json: what the installer tells Windhawk about each mod. Usage: mods-json.py <folder with the built mods>"""
import json, os, re, subprocess, sys
here = os.path.dirname(os.path.abspath(__file__)); out = sys.argv[1]; mods = []
for name in ('vitra-dock', 'vitra-island', 'vitra-animations', 'vitra-glass'):
    source = os.path.join(here, '..', 'mods', name + '.wh.cpp')
    head = open(source, encoding='utf8').read().split('// ==/WindhawkMod==')[0]
    get = lambda k: [x.strip() for x in re.findall(r'^// @%s[ \t]+(.+)$' % k, head, re.M)]
    bits = [b for b in ('64', '32') if os.path.exists(os.path.join(out, f'{name}.{b}.dll'))]
    if bits != (['64'] if name == 'vitra-dock' else ['64', '32']): sys.exit(f'{name}: built for {bits}')
    settings = json.loads(subprocess.check_output([sys.executable, os.path.join(here, 'defaults.py'), source]))
    mods.append(dict(id='local@' + name, name=name, version=get('version')[0], include='|'.join(get('include')), exclude='|'.join(get('exclude')),
                     architecture='' if '32' in bits else 'x86-64', bits=bits, settings=settings))
json.dump(dict(mods=mods), open(os.path.join(out, 'mods.json'), 'w', encoding='utf8'), ensure_ascii=False, indent=1)
print(', '.join(f"{m['name']} {m['version']} ({'+'.join(m['bits'])}, {len(m['settings'])} options)" for m in mods))
