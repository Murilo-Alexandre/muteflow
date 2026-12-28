"""Lê o bloco de configurações de um mod e imprime {chave: valor padrão}."""
import json, re, sys, yaml
s = open(sys.argv[1], encoding='utf8').read()
s = re.search(r'// ==WindhawkModSettings==\s*/\*(.*?)\*/', s, re.S).group(1)
out = {}
def item(prefix, d):
    k = next(x for x in d if not x.startswith('$'))
    put(prefix + k, d[k])
def put(k, v):
    if isinstance(v, list):
        if v and isinstance(v[0], dict):
            for x in v: item(k + '.', x)
        else:
            for i, x in enumerate(v):
                if isinstance(x, list):
                    for y in x: item(f'{k}[{i}].', y)
                else: put(f'{k}[{i}]', x)
    elif isinstance(v, bool): out[k] = int(v)
    else: out[k] = v
for x in yaml.safe_load(s): item('', x)
print(json.dumps(out, ensure_ascii=True))
