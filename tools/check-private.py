"""Looks for what should never be public in the files of the repository: keys, tokens, somebody's folders and addresses.

    python tools/check-private.py

GitHub's own secret scanning looks for the tokens of services too. This one also knows Vitra's key and Windows' paths.
"""
import re
import subprocess
import sys

LOOK = {
    'a private key': rb'-----BEGIN [A-Z ]*PRIVATE KEY-----|<D>[A-Za-z0-9+/=]{40}|<InverseQ>[A-Za-z0-9+/=]{40}',
    'a token': rb'gh[pousr]_[A-Za-z0-9]{30,}|github_pat_\w{30,}|AKIA[0-9A-Z]{16}|AIza[\w\-]{35}|xox[baprs]-[\w\-]{10,}|eyJ[\w\-]{15,}\.eyJ[\w\-]{15,}',
    "somebody's folder": rb'(?i)[a-z]:[\\/]+users[\\/]+(?!public\b|runneradmin\b|you\b|name\b)[a-z0-9._-]+[\\/]',
    # 10.0.2.2 is every QEMU machine's own way to its host (tools/vm).
    'an address of a private network': rb'(?<![\d.])(?!10\.0\.2\.2\b)(?:10\.\d{1,3}|192\.168|172\.(?:1[6-9]|2\d|3[01]))\.\d{1,3}\.\d{1,3}(?![\d.])',
    'an e-mail address': rb'[\w.+-]+@(?:gmail|hotmail|outlook|live|yahoo|icloud)\.[a-z.]{2,6}',
    'a Windows account or computer': rb'S-1-5-21-\d{6,}|\b(?:DESKTOP|LAPTOP)-[A-Z0-9]{6,}\b',
}

bad = 0
for name in subprocess.run(['git', 'ls-files', '-z'], capture_output=True, check=True).stdout.decode().split('\0'):
    if not name:
        continue
    try:
        data = open(name, 'rb').read()
    except FileNotFoundError:
        continue  # deleted, not committed yet
    if b'\0' in data:
        data += data.replace(b'\0', b'')  # UTF-16
    for what, pattern in LOOK.items():
        for m in re.finditer(pattern, data):
            bad += 1
            # The place and not the text: this is read in public logs.
            print(f'{name}:{data.count(chr(10).encode(), 0, m.start()) + 1}: looks like {what}')

print('Nothing private found.' if not bad else f'\n{bad} to look at. If it is an example, write it so that it is clearly one.')
sys.exit(1 if bad else 0)
