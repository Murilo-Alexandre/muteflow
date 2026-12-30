"""Nothing that a released Vitra had may be missing now: options, their choices, ready looks, cursor collections, the app's windows and
functions. Also says when a commit brought an old version of a file back over a newer one.
Usage: nothing-lost.py [version tag...] (all the released ones without it). What left on purpose is in tools/gone.json, with the reason."""
import json, os, re, subprocess, sys
os.chdir(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')); sys.stdout.reconfigure(encoding='utf-8')
def git(*a): return subprocess.run(['git', *a], capture_output=True, check=True).stdout
def files(rev): return git('ls-tree', '-r', '--name-only', '-z', rev).decode('utf-8').strip('\0').split('\0') if rev else [f for f in git('ls-files', '-co', '--exclude-standard', '-z').decode('utf-8').strip('\0').split('\0') if os.path.exists(f)]
def text(rev, f): return (git('show', f'{rev}:{f}') if rev else open(f, 'rb').read()).decode('utf-8', 'replace').replace('\r\n', '\n').lstrip('\ufeff')

# (The island's options have names of their own, whatever the group they are shown in.)
def name(where, path): return path[-1] if where == 'Island' else '.'.join(path)

def options(where, y, out):
    """Every option of a settings block, by its full name, and each one's choices."""
    path, inside = [], None
    for l in y.split('\n'):
        m = re.match(r'^( *)- ([\w.]+):(.*)$', l)
        if m and not (inside is not None and len(m[1]) > inside):
            inside = None; d = len(m[1]) // 2; path[d:] = [m[2]]; out.add(f'option {where}/{name(where, path)}'); continue
        if re.match(r'^ *\$options', l): inside = len(l) - len(l.lstrip()) - 1; continue
        if inside is not None and m: out.add(f'choice {where}/{name(where, path)}={m[2]}')
        elif inside is not None and l.strip() and not l.strip().startswith(('$', '#', '-')) and len(l) - len(l.lstrip()) <= inside: inside = None

def has(rev):
    out = set(); all = files(rev)
    for f in all:
        n = os.path.basename(f)
        if re.match(r'^mods/[\w-]+\.wh\.cpp$', f):
            s = text(rev, f); m = re.search(r'==WindhawkModSettings==(.*?)==/WindhawkModSettings==', s, re.S); out.add('mod ' + n)
            if m: options(n[6:-7].capitalize(), m[1], out)
            if 'island' in f: out |= {f'island option {k}' for k in re.findall(r'\{IslandPref::\w+,\s*L"(\w+)"', s)}
            for k in re.findall(r'^\s*\{L"([\w-]+)", *(?:Style|Theme|k)\w*', s, re.M): out.add(f'{n} {k}')
        elif re.match(r'^schema/\w+\.yml$', f): options(n[:-4], text(rev, f), out)
        elif f.startswith('app/presets/'): out.add('ready look ' + n)
        elif f.endswith('.cs') and f.startswith('app/src'):
            s = text(rev, f)
            for k in re.findall(r'\b(?:class|struct) (\w+)', s): out.add('part of the app ' + k)
            for k in re.findall(r'\bNavItem\("(\w+)"', s): out.add('page ' + k)
        elif re.search(r'cursors?/', f) and n.endswith(('.json', '.js')): out.add('cursors ' + n)
        if re.search(r'[Cc]ursors/(?:collections/)?[\w-]+/', f) and '/tests/' not in f: out.add('cursors folder ' + '/'.join(f.split('/')[:-1]))
    return out

if __name__ == '__main__':
    tags = sys.argv[1:] or git('tag', '-l', 'v3*').decode().split(); gone = json.load(open('tools/gone.json', encoding='utf-8')) if os.path.exists('tools/gone.json') else {}
    now = has(None); bad = {}
    for t in tags:
        h = has(t); print(f'{t}: {len(h)} things')
        for x in h - now: bad.setdefault(x, []).append(t)
    left = sorted(x for x in bad if not any(re.fullmatch(g, x) for g in gone))
    print(f'now: {len(now)} things; {len(bad) - len(left)} left on purpose; {len(left)} missing')
    for x in left: print('   missing:', x, '(' + bad[x][0] + '…' + bad[x][-1] + ')')
    # A file going back to what it was before, without its commit saying so.
    seen, back = {}, 0
    for l in git('log', '--first-parent', '--reverse', '--raw', '--no-renames', '--no-abbrev', '--format=C %h %s').decode('utf-8', 'replace').split('\n'):
        if l.startswith('C '): c = l[2:]; continue
        m = re.match(r'^:\d+ \d+ (\w+) (\w+) (\w)\t(.*)$', l)
        if not m or m[3] == 'D': continue
        if m[2] in seen.setdefault(m[4], []) and seen[m[4]][-1] != m[2]: back += 1; print('   went back:', m[4], 'in', c)
        seen[m[4]].append(m[2])
    print(f'{back} file(s) went back to an older version'); sys.exit(1 if left else 0)
