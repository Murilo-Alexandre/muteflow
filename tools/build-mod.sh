#!/bin/bash
# Compiles a module with the compiler that comes with Windhawk.
#   tools/build-mod.sh <name> [64|32|both]   ->  build/<name>.64.dll [.32.dll]
# -static: Windhawk only puts libc++.whl and libunwind.whl in a computer when it compiles a mod there, so in any
# other one a mod that needs them doesn't load at all.
# DEVFLAGS=-DDEV_LOG writes a log to build/<name>.log
R="$(cd "$(dirname "$0")/.." && pwd)"; S="$R/mods/$1.wh.cpp"; mkdir -p "$R/build"
W="${WINDHAWK:-$(cygpath "$PROGRAMFILES")/Windhawk}"
E=$(ls -d "$W"/Engine/*/ | sort -V | tail -1)
meta() { grep -m1 "^// @$1 " "$S" | sed "s/^[^ ]* *@$1 *//" | tr -d '\r'; }
ver=$(meta version); opts=$(meta compilerOptions)
one() {
  "$W/Compiler/bin/clang++.exe" -std=c++23 -O2 -shared -DUNICODE -D_UNICODE -DWINVER=0x0A00 -D_WIN32_WINNT=0x0A00 \
    -D_WIN32_IE=0x0A00 -DNTDDI_VERSION=0x0A000008 -D__USE_MINGW_ANSI_STDIO=0 -DWH_MOD "-DWH_MOD_ID=L\"local@$1\"" \
    "-DWH_MOD_VERSION=L\"$ver\"" "-DDEV_DIR=L\"$(cygpath -m "$R/build")/\"" "$E$2/windhawk.lib" -x c++ "$S" -include windhawk_api.h \
    -target $3 -Wl,--export-all-symbols -static -o "$R/build/$1.$2.dll" $opts $DEVFLAGS
}
if [ "$2" = both ]; then one "$1" 32 i686-w64-mingw32 & p=$!; one "$1" 64 x86_64-w64-mingw32; r=$?; wait $p || r=1; exit $r; fi
if [ "$2" = 32 ]; then one "$1" 32 i686-w64-mingw32; else one "$1" 64 x86_64-w64-mingw32; fi
