// Its options are under "@PREFIX@", and its hooks may share a function with
// another part's.
inline int Wh_GetIntSetting(PCWSTR name, ...) {
    va_list args;
    va_start(args, name);
    const VitraShared::Name full(L"@PREFIX@", name, args);
    va_end(args);
    return ::Wh_GetIntSetting(L"%s", full.text);
}
inline PCWSTR Wh_GetStringSetting(PCWSTR name, ...) {
    va_list args;
    va_start(args, name);
    const VitraShared::Name full(L"@PREFIX@", name, args);
    va_end(args);
    return ::Wh_GetStringSetting(L"%s", full.text);
}
template <typename... Args>
WindhawkUtils::StringSetting MakeStringSetting(PCWSTR name, Args... args) {
    return WindhawkUtils::StringSetting(Wh_GetStringSetting(name, args...));
}
inline BOOL Wh_SetFunctionHook(void* target, void* hook, void** original) {
    return VitraShared::Hook(VitraShared::@PART@, target, hook, original);
}
template <typename Function>
BOOL SetSharedHook(Function* target, Function* hook, Function** original) {
    return Wh_SetFunctionHook((void*)target, (void*)hook, (void**)original);
}
