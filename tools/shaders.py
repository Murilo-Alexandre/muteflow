"""Compiles the shaders of the window animations ahead of time.

They never change, and compiling them again in every program that opens a window
costs it about a second of processor. The HLSL in the mod stays the source: this
writes the block between the "Compiled shaders" marks. --check only compares.
"""
import ctypes as c, pathlib, re, sys
FILE = pathlib.Path(__file__).resolve().parent.parent / 'mods' / 'vitra-animations.wh.cpp'
BEGIN, END = '// Compiled shaders: tools/shaders.py writes them from the HLSL above.\n', '// End of the compiled shaders.\n'
LIST = [('Quad', 'VSMain'), ('Quad', 'PSMain'), ('Genie', 'VSMain'), ('Genie', 'PSMain'), ('Inplace', 'VSMain'), ('Inplace', 'PSMain'),
        ('Field', 'VSMain'), ('Field', 'PSMain'), ('Close', 'VSMain'), ('Close', 'PSMain'), ('Shatter', 'VSMain'), ('Shatter', 'VSPointMain'), ('Shatter', 'PSMain')]
dll = c.WinDLL('d3dcompiler_47.dll')
def method(blob, i, result): return c.WINFUNCTYPE(result, c.c_void_p)(c.cast(c.cast(blob, c.POINTER(c.c_void_p))[0], c.POINTER(c.c_void_p))[i])(blob)
def data(blob): return c.string_at(method(blob, 3, c.c_void_p), method(blob, 4, c.c_size_t))
def build(source, entry):
    out, errors = c.c_void_p(), c.c_void_p()
    # D3DCOMPILE_ENABLE_STRICTNESS | D3DCOMPILE_OPTIMIZATION_LEVEL3
    hr = dll.D3DCompile(source, c.c_size_t(len(source)), None, None, None, entry.encode(), b'vs_4_0' if entry.startswith('VS') else b'ps_4_0', (1 << 11) | (1 << 15), 0, c.byref(out), c.byref(errors))
    if hr: sys.exit('%s: %s' % (entry, data(errors).decode() if errors else hr))
    code = data(out); small = c.c_void_p()
    # Without reflection, debug and test data: Direct3D doesn't read them.
    if dll.D3DStripShader(code, c.c_size_t(len(code)), 7, c.byref(small)): sys.exit('strip')
    return data(small)
text = FILE.read_text('utf-8'); block = BEGIN; total = 0
for name, entry in LIST:
    source = re.search(r'kGpu%sShader\[\] = R"hlsl\((.*?)\)hlsl"' % name, text, re.S).group(1)
    code = build(source.encode(), entry); total += len(code)
    words = ['0x%08X' % int.from_bytes(code[i:i + 4], 'little') for i in range(0, len(code), 4)]
    block += 'static constexpr DWORD kGpu%s%s[] = {\n' % (name, entry) + ''.join('    %s,\n' % ', '.join(words[i:i + 6]) for i in range(0, len(words), 6)) + '};\n'
block += END
i, j = text.find(BEGIN), text.find(END)
if '--check' in sys.argv:
    same = i >= 0 and text[i:j + len(END)] == block
    print('shaders: ' + ('up to date' if same else 'OUT OF DATE')); sys.exit(not same)
if i < 0:
    i = text.index(')hlsl";\n', text.index('kGpuShatterShader[]')) + len(')hlsl";\n'); text = text[:i] + '\n' + block + text[i:]
else: text = text[:i] + block + text[j + len(END):]
FILE.write_text(text, 'utf-8', newline='\n'); print(len(LIST), 'shaders,', total, 'bytes')
