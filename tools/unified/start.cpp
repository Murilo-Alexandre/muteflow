////////////////////////////////////////////////////////////////////////////////
// Starts the parts, each one only in the processes it is for

namespace {

using VitraShared::kAnimations;
using VitraShared::kDock;
using VitraShared::kGlass;
using VitraShared::kIsland;
using VitraShared::kParts;

bool g_on[kParts];

constexpr PCWSTR kOptions[kParts] = {L"modules.dock", L"modules.animations", L"modules.glass", L"modules.island"};

bool OneOf(PCWSTR name, std::initializer_list<PCWSTR> names) {
    for (PCWSTR one : names) {
        if (_wcsicmp(name, one) == 0) {
            return true;
        }
    }
    return false;
}

bool IsFor(int part, PCWSTR exe) {
    switch (part) {
        case kDock:
#ifdef _WIN64
            return OneOf(exe, {@DOCK_INCLUDE@});
#else
            return false;
#endif
        case kAnimations:
            return !OneOf(exe, {@ANIMATIONS_EXCLUDE@});
        case kGlass:
            return _wcsicmp(exe, L"windhawk.exe") != 0;
        case kIsland:
            return OneOf(exe, {L"windhawk.exe", L"explorer.exe"});
    }
    return false;
}

}  // namespace

BOOL Wh_ModInit() {
    WCHAR path[MAX_PATH];
    const DWORD length = GetModuleFileName(nullptr, path, ARRAYSIZE(path));
    if (!length || length == ARRAYSIZE(path)) {
        return FALSE;
    }
    PCWSTR exe = wcsrchr(path, L'\\');
    exe = exe ? exe + 1 : path;

    bool any = false;
    for (int part = 0; part < kParts; part++) {
        if (!Wh_GetIntSetting(kOptions[part]) || !IsFor(part, exe)) {
            continue;
        }
        switch (part) {
#ifdef _WIN64
            case kDock:
                g_on[part] = VitraDock::PartInit();
                break;
#endif
            case kAnimations:
                g_on[part] = VitraAnimations::PartInit();
                break;
            case kGlass:
                g_on[part] = VitraGlass::PartInit();
                break;
            case kIsland:
                g_on[part] = VitraIsland::PartInit();
                break;
        }
        any = any || g_on[part];
    }
    if (any) {
        VitraShared::SetHooks(g_on);
    }
    return any;
}

void Wh_ModAfterInit() {
#ifdef _WIN64
    if (g_on[kDock]) {
        VitraDock::PartAfterInit();
    }
#endif
    if (g_on[kAnimations]) {
        VitraAnimations::PartAfterInit();
    }
    if (g_on[kGlass]) {
        VitraGlass::PartAfterInit();
    }
    if (g_on[kIsland]) {
        VitraIsland::PartAfterInit();
    }
}

void Wh_ModBeforeUninit() {
    if (g_on[kAnimations]) {
        VitraAnimations::PartBeforeUninit();
    }
    if (g_on[kIsland]) {
        VitraIsland::PartBeforeUninit();
    }
}

BOOL Wh_ModSettingsChanged(BOOL* reload) {
#ifdef _WIN64
    if (g_on[kDock]) {
        VitraDock::PartSettingsChanged();
    }
#endif
    if (g_on[kAnimations]) {
        VitraAnimations::PartSettingsChanged();
    }
    if (g_on[kGlass]) {
        VitraGlass::PartSettingsChanged(reload);
    }
    if (g_on[kIsland]) {
        VitraIsland::PartSettingsChanged();
    }
    return TRUE;
}

void Wh_ModUninit() {
#ifdef _WIN64
    if (g_on[kDock]) {
        VitraDock::PartUninit();
    }
#endif
    if (g_on[kAnimations]) {
        VitraAnimations::PartUninit();
    }
    if (g_on[kGlass]) {
        VitraGlass::PartUninit();
    }
    // Last: it ends the island's process.
    if (g_on[kIsland]) {
        VitraIsland::PartUninit();
    }
}
