"""Joins the four modules into one Windhawk mod: build/vitra/vitra.wh.cpp.

The files in mods/ stay the source, and are only read. Each module goes into a
namespace of its own; tools/unified/ has what is around them: the metadata, the
readme, and the part that starts the modules and shares hooks and options.
"""
import re, sys, pathlib
sys.stdout.reconfigure(encoding='utf-8')
ROOT = pathlib.Path(__file__).resolve().parent.parent
OWN = ROOT / 'tools' / 'unified'
OUT = ROOT / 'build' / 'vitra'
PARTS = [  # module, namespace, processor it is for
    ('dock', 'VitraDock', 'defined(_WIN64)'), ('animations', 'VitraAnimations', None),
    ('glass', 'VitraGlass', None), ('island', 'VitraIsland', None)]
CALLS = 'Wh_ModInit Wh_ModAfterInit Wh_ModBeforeUninit Wh_ModSettingsChanged Wh_ModUninit'.split()

def block(text, name):
    m = re.search(r'// ==%s==\n(.*?)// ==/%s==\n' % (name, name), text, re.S)
    return m.group(1), text[:m.start()] + text[m.end():]

def globals_out(body, ns):
    """What must be at global scope (interface ids, the ABI namespace) leaves the namespace."""
    out = lambda s: '}  // namespace %s\n%s\nnamespace %s {\n' % (ns, s.rstrip(), ns)
    def guid(m):
        s, name = m.group(0), m.group(1)
        if re.fullmatch(r'\w+', name):
            s = s.replace('guid_v<%s>' % name, 'guid_v<%s::%s>' % (ns, name))
        return out(s)
    body = re.sub(r'^template <>\s*(?:inline )?constexpr winrt::guid\s+winrt::impl::guid_v<\s*(\S.*?)>\s*\{.*?\};\n', guid, body, flags=re.S | re.M)
    # From the ABI namespace to the ids of its interfaces.
    return re.sub(r'^namespace ABI \{\n.*?^\} // namespace ABI\n|^namespace ABI \{\n.*?^\}\s*(?://.*)?\n(?=\n|})', lambda m: out(m.group(0)), body, flags=re.S | re.M)

def without(text, macro):
    out, stack = [], []
    for line in text.split('\n'):
        word = re.match(r'\s*#\s*(ifdef|ifndef|if|else|elif|endif)\b\s*(.*)', line)
        if word:
            kind = word.group(1)
            if kind in ('ifdef', 'ifndef', 'if'):
                stack.append('no' if kind == 'ifdef' and word.group(2).strip() == macro else '')
                if stack[-1]: continue
            elif kind == 'else' and stack[-1]: stack[-1] = 'yes'; continue
            elif kind == 'endif' and stack.pop(): continue
        if 'no' not in stack: out.append(line)
    return '\n'.join(out)

def start():
    names = lambda mod, key: ', '.join('L"%s"' % n for n in re.findall(r'^// @%s +(.*?)\s*$' % key, (ROOT / 'mods' / ('vitra-%s.wh.cpp' % mod)).read_text('utf-8-sig'), re.M))
    return (OWN / 'start.cpp').read_text('utf-8').replace('@DOCK_INCLUDE@', names('dock', 'include')).replace('@ANIMATIONS_EXCLUDE@', names('animations', 'exclude'))

def main():
    includes, lean, bodies, notices, settings, options = [], [], [], [], [], []
    for mod, ns, only in PARTS:
        text = (ROOT / 'mods' / ('vitra-%s.wh.cpp' % mod)).read_text('utf-8-sig').replace('\r\n', '\n')
        for name in ('WindhawkMod', 'WindhawkModReadme', 'WindhawkModSettings'):
            inside, text = block(text, name)
            if name == 'WindhawkModSettings':
                yml = inside.strip()[2:-2].strip('\n')
                options.append((mod, yml))
        # The includes go first, together.
        head = text[:max(m.end() for m in re.finditer(r'^#include.*\n', text, re.M))]
        notices.append((mod, '\n'.join(re.findall(r'^//.*', text[:text.index('#include')], re.M))))
        in_lean = False
        rest = []
        for line in text.split('\n'):
            if line == '#define WINRT_LEAN_AND_MEAN': in_lean = True; continue
            if line == '#undef WINRT_LEAN_AND_MEAN': in_lean = False; continue
            m = re.match(r'#include\s*([<"].*?[>"])', line)
            if m and m.group(1) != '<stdio.h>':
                (lean if in_lean or ('winrt/' in line and mod != 'island') else includes).append((m.group(1), only if mod == 'dock' else '_WIN64' if mod == 'glass' and ('winrt' in line or 'xamlom' in line) else None))
                continue
            if line in ('#undef GetCurrentTime', '#define NOMINMAX'): continue
            rest.append(line)
        text = '\n'.join(rest)
        # What is only for development stays behind.
        text = without(text, 'DEV_LOG')
        for c in CALLS:
            text = re.sub(r'\b%s\b' % c, c.replace('Wh_Mod', 'Part'), text)
        text = text.replace('WindhawkUtils::StringSetting::make(', 'MakeStringSetting(')
        text = text.replace('WindhawkUtils::SetFunctionHook(', 'SetSharedHook(').replace('WindhawkUtils::Wh_SetFunctionHookT', 'SetSharedHook')
        # (Its own copy of the tool mod's code, not Windhawk's header.)
        text = re.sub(r'\bWhTool_', 'Tool_', text)
        macros = [m for m in re.findall(r'^#\s*define\s+(\w+)', text, re.M) if m != 'Wh_Log' and not m.startswith(('DWMWA_', 'PW_', 'WS_EX', 'EVENT_', 'CREATE_', '__I', 'EWX', 'INTERFACE'))]
        text = globals_out(text, ns)
        shim = (OWN / 'part.h').read_text('utf-8').replace('@PREFIX@', mod + '.').replace('@PART@', 'k' + ns[5:])
        s = '\n' + '/' * 80 + '\n// %s\n\n' % ns + ('#if %s\n' % only if only else '')
        s += 'namespace %s {\n%s\n%s\n}  // namespace %s\n' % (ns, shim, text.strip('\n'), ns)
        s += ''.join('#undef %s\n' % m for m in dict.fromkeys(macros)) + ('#endif\n' if only else '')
        bodies.append(s)
    # C++/WinRT's lean mode only for what no module needs whole.
    # (Windhawk's compiler has little memory: it runs out of it otherwise.)
    whole = {i for i, _ in includes}
    lean = [x for x in lean if x[0] not in whole]
    def lines(which):
        seen, out = {}, []
        for i, c in which: seen[i] = c if i not in seen else (c if seen[i] == c else None)
        for i, c in seen.items(): out.append('#include %s' % i if not c else '#if %s\n#include %s\n#endif' % (c.replace('_WIN64', 'defined(_WIN64)') if c == '_WIN64' else c, i))
        return out
    plain = lines([x for x in includes if 'winrt/' not in x[0]]); cpp = lines([x for x in includes if 'winrt/' in x[0]])
    first = [x for x in plain if any(k in x for k in ('windhawk_utils', 'winsock2', 'ws2ipdef', 'initguid'))]
    plain = first + [x for x in plain if x not in first]
    yml = []
    names = {'dock': ('Dock', 'Dock'), 'island': ('Island', 'Ilha'), 'animations': ('Window animations', 'Animações de janelas'), 'glass': ('Window glass', 'Vidro das janelas')}
    yml.append((OWN / 'modules.yml').read_text('utf-8').rstrip('\n'))
    for mod, y in sorted(options, key=lambda o: ['dock', 'island', 'animations', 'glass'].index(o[0])):
        yml.append('- %s:' % mod); yml += ['  ' + l if l else l for l in y.split('\n')]
        yml += ['  $name: "%s"' % names[mod][0], '  $name:pt-BR: "%s"' % names[mod][1]]
    head = (OWN / 'head.txt').read_text('utf-8'); readme = (OWN / 'readme.md').read_text('utf-8')
    out = head + '\n// ==WindhawkModReadme==\n/*\n' + readme.strip() + '\n*/\n// ==/WindhawkModReadme==\n\n'
    out += '// ==WindhawkModSettings==\n/*\n' + '\n'.join(yml) + '\n*/\n// ==/WindhawkModSettings==\n\n'
    out += '\n'.join('// ---- vitra-%s ----\n%s\n' % n for n in notices if n[1])
    out += '\n#define NOMINMAX\n#include <windows.h>\n#include <knownfolders.h>\n' + '\n'.join(plain) + '\n\n#undef GetCurrentTime\n\n' + '\n'.join(cpp)
    out += '\n\n#define WINRT_LEAN_AND_MEAN\n' + '\n'.join(lines(lean)) + '\n#undef WINRT_LEAN_AND_MEAN\n\n'
    out += (OWN / 'shared.h').read_text('utf-8') + ''.join(bodies) + '\n' + start()
    OUT.mkdir(parents=True, exist_ok=True)
    (OUT / 'vitra.wh.cpp').write_text(out, 'utf-8', newline='\n')
    print('build/vitra/vitra.wh.cpp', len(out.encode()) // 1024, 'KB', out.count('\n'), 'lines')

main()
