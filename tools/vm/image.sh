#!/usr/bin/env bash
# Makes windows.iso, for Home or Pro, from Microsoft's own image: the one that its Media Creation Tool downloads.
#   image.sh <Home|Pro> <folder>
set -euo pipefail
edition=$1; mkdir -p "$2"; cd "$2"
if [ ! -s windows.esd ]; then
    # Microsoft's catalogue says where the image is, and its hash.
    curl -sSfL --retry 5 -o products.cab 'https://go.microsoft.com/fwlink/?LinkId=2156292'
    python3 - > image.txt <<'P'
import re, subprocess
s = subprocess.run(['cabextract', '-q', '-p', 'products.cab'], capture_output=True, check=True).stdout.decode('utf-8-sig')
for f in re.findall(r'<File\b.*?</File>', s, re.S):
    g = lambda t: re.search(f'<{t}>(.*?)</{t}>', f)[1]
    if (g('LanguageCode'), g('Architecture'), g('Edition')) == ('en-us', 'x64', 'Professional'): print(g('FilePath'), g('Sha1')); break
P
    read -r url sha1 < image.txt; echo "$url"
    aria2c -q -x 8 -s 8 --max-tries=5 --allow-overwrite=true -o windows.part "$url"
    echo "$sha1  windows.part" | sha1sum -c; mv windows.part windows.esd
fi
name="Windows 11 $edition"
index() { wimlib-imagex info windows.esd | awk -v n="$1" '/^Index:/ {i=$2} /^Name:/ {sub(/^Name: +/, ""); if ($0 == n) print i}'; }
i=$(index "$name"); [ -n "$i" ] || { echo "No $name in the image"; exit 1; }
rm -rf disc windows.iso; mkdir disc
wimlib-imagex apply windows.esd 1 disc --no-acls >/dev/null 2>&1       # what is on the disc besides the images
rm -f disc/sources/boot.wim disc/sources/install.*
wimlib-imagex export windows.esd 2 disc/sources/boot.wim --compress=LZX >/dev/null
wimlib-imagex export windows.esd 3 disc/sources/boot.wim --compress=LZX --boot >/dev/null
wimlib-imagex export windows.esd "$i" disc/sources/install.wim --compress=XPRESS >/dev/null
# Without "Press any key": efisys_noprompt.
genisoimage -quiet -allow-limited-size -udf -iso-level 3 -J -joliet-long -D -N -relaxed-filenames -V WINDOWS -no-emul-boot -eltorito-platform efi -b efi/microsoft/boot/efisys_noprompt.bin -o windows.iso disc \
  || genisoimage -quiet -allow-limited-size -udf -iso-level 4 -D -N -V WINDOWS -no-emul-boot -b efi/microsoft/boot/efisys_noprompt.bin -o windows.iso disc
rm -rf disc; ls -l windows.iso; echo "$name"
