# Security
**Found a vulnerability?** Please don't open a public issue. Send a [private report](https://github.com/Murilo-Alexandre/vitra/security/advisories/new), in English or Portuguese. You will have an answer as soon as possible, normally within a week, and credit if you want it.

Only the latest version gets fixes: Vitra updates by itself.

## What protects you
- **Signed updates.** Each release has a description signed with Vitra's key (RSA 3072, SHA-256). The public key is in the app. An installed copy refuses a package with a wrong signature or hash, and a version older than its own.
- **Little privilege.** The app runs as you. Only the installer, and a scheduled task that installs updates, run with more. Users can start that task but not change it, and it reads what it receives only as data.
- **Built in public.** GitHub builds the releases from this code and attests them. Windhawk is downloaded from its official release, at a fixed version and hash.
- **No protection turned off.** Not SmartScreen, Smart App Control, UAC or the antivirus.
- **Spotify** is optional, uses its official API and signs in through your browser. The token is encrypted for your Windows user.

## What you should know
- The installer has no publisher's certificate yet, so Windows can't show who made it. Download it only from this repository. To check it: `gh attestation verify Vitra-Setup.exe -R Murilo-Alexandre/vitra`.
- The dock, the island and the windows' effects are Windhawk mods: code that runs inside Explorer and other programs, as that is how they change them.
