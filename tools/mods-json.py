"""mods.json: what the installer tells Windhawk about each mod. Usage: mods-json.py <folder with the built mods>"""
import json, os, re, subprocess, sys
here = os.path.dirname(os.path.abspath(__file__)); out = sys.argv[1]; mods = []
for name in ('vitra-dock', 'vitra-island', 'vitra-animations', 'vitra-glass', 'vitra-start', 'vitra-center', 'vitra-capture'):
    source = os.path.join(here, '..', 'mods', name + '.wh.cpp')
    head = open(source, encoding='utf8').read().split('// ==/WindhawkMod==')[0]
    get = lambda k: [x.strip() for x in re.findall(r'^// @%s[ \t]+(.+)$' % k, head, re.M)]
    bits = [b for b in ('64', '32') if os.path.exists(os.path.join(out, f'{name}.{b}.dll'))]
    if bits != (['64'] if name in ('vitra-dock', 'vitra-start', 'vitra-center', 'vitra-capture') else ['64', '32']): sys.exit(f'{name}: built for {bits}')
    # What only exists where Windhawk has compiled something: in a clean Windows the mod wouldn't load.
    for b in bits:
        if b'.whl\0' in open(os.path.join(out, f'{name}.{b}.dll'), 'rb').read(): sys.exit(f'{name}.{b}.dll needs a .whl file: build it with tools/build-mod.sh')
    settings = json.loads(subprocess.check_output([sys.executable, os.path.join(here, 'defaults.py'), source]))
    mods.append(dict(id='local@' + name, name=name, version=get('version')[0], include='|'.join(get('include')), exclude='|'.join(get('exclude')),
                     architecture='' if '32' in bits else 'x86-64', bits=bits, settings=settings))
json.dump(dict(mods=mods), open(os.path.join(out, 'mods.json'), 'w', encoding='utf8'), ensure_ascii=False, indent=1)
print(', '.join(f"{m['name']} {m['version']} ({'+'.join(m['bits'])}, {len(m['settings'])} options)" for m in mods))
