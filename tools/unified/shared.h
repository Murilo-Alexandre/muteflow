////////////////////////////////////////////////////////////////////////////////
// What the parts share

namespace VitraShared {

enum Part { kDock, kAnimations, kGlass, kIsland, kParts };

// An option's name, with the part's prefix.
struct Name {
    WCHAR text[512];
    Name(PCWSTR prefix, PCWSTR name, va_list args) {
        wcscpy_s(text, prefix);
        const size_t length = wcslen(text);
        _vsnwprintf_s(text + length, ARRAYSIZE(text) - length, _TRUNCATE, name, args);
    }
};

// A function can be hooked once by a mod, and two parts may want the same one:
// they are asked for here, and set together once every part has started. The
// last one runs first, and its "original" is the one before it.
struct Asked {
    Part part;
    void* target;
    void* hook;
    void** original;
};
[[clang::no_destroy]] std::vector<Asked> g_asked;
bool g_asking = true;

inline BOOL Hook(Part part, void* target, void* hook, void** original) {
    if (!g_asking) {
        return ::Wh_SetFunctionHook(target, hook, original);
    }
    if (!target) {
        return FALSE;
    }
    g_asked.push_back({part, target, hook, original});
    return TRUE;
}

inline void SetHooks(const bool (&on)[kParts]) {
    g_asking = false;
    for (size_t i = 0; i < g_asked.size(); i++) {
        if (!on[g_asked[i].part] || !g_asked[i].target) {
            continue;
        }
        void* const target = g_asked[i].target;
        void* top = g_asked[i].hook;
        for (size_t j = i + 1; j < g_asked.size(); j++) {
            if (g_asked[j].target != target || !on[g_asked[j].part]) {
                continue;
            }
            if (g_asked[j].original) {
                *g_asked[j].original = top;
            }
            top = g_asked[j].hook;
            g_asked[j].target = nullptr;
        }
        ::Wh_SetFunctionHook(target, top, g_asked[i].original);
    }
    g_asked.clear();
    g_asked.shrink_to_fit();
}

}  // namespace VitraShared
