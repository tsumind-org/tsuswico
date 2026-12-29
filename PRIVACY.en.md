# Privacy statement

**Applies to:** `TsuSwico` (the `swico.exe` CLI), from the release that removed accounts and TsuMIND Pro (GP1).
**Updated:** 30/12/2026 · [Tiếng Việt](PRIVACY.md) (the Vietnamese text is authoritative)

## Summary

- **No account, no sign-in:** the software **sends no data about your computer anywhere**. It makes exactly **one**
  network connection - asking GitHub whether a newer version exists - and offline
  computers still scan normally. It creates no files besides the reports you ask for (except the log when you pass `--log-file`).
- **It opens no web page on your behalf:** the tool never opens a browser at an Internet address. Only the local HTML
  report it just wrote is opened with the default application (unless you use `--silent`/`--json-only`).

> **Change from earlier releases:** releases from `26.11.2201` up to the one before GP1 had `swico login` / `account` /
> `logout` (account + paid entitlements). Those commands are **gone**: no connection to `tsudev.com`, no stored
> token, no installation ID.

## Data that is read

Licensing state (Windows/Office activation, partial product keys, licensing channel), hardware (system, board, CPU,
RAM, disks, serial numbers), installed software, Defender state and detections, DISM/SFC results (only on request),
and the computer, domain and signed-in user names. None of it is used as a device identifier or sent anywhere.

## Network - exactly one connection

On start-up the tool sends **one** GET request to the host `api.github.com` (run by GitHub, port 443) to ask for the
latest TsuSwico version number. Sent: the public IP address (unavoidable for any
HTTP request) and `User-Agent: TsuSwico/<version>`. **Not sent:** anything the tool collects. The tool only
reports the new version and how to update. It **never downloads or runs** an installer itself.
Offline computers still run every scan; to prevent the connection altogether, block `swico.exe` in the firewall. After
version 26.11.2201 the `--no-update-check` switch no longer has any effect: a newer version must be installed.

## Data left by older releases

If you ever ran `swico login` in an older release, `%LOCALAPPDATA%\TsuMIND\TsuSwico\` (or `%LOCALAPPDATA%\tsudev\tsuswico\` <!-- TMNC-EXCEPTION -->
from before the TsuMIND rename) may still hold a DPAPI-encrypted token file and old entitlements. This release
**neither reads nor sends** them; you can delete that folder by hand. The server session expires after 30 days without
use.

## Where scan data goes

**Only to the disk of that computer**, in the folder you choose (by default next to the executable), as HTML, JSON,
XLSX and CSV. Scan results **never** leave the computer. A **log file** is only created when you add
`--log-file <file>`; it holds the lines printed on screen (including the computer name and output folder), step names
and durations, the exit code and error details - **no** scan results. The tool never sends it
anywhere.

## Verify it yourself

The source is public. All code that touches the network lives in **one file**:
`src/TsuMind.Audit.Windows/UpdateAdapters.cs` (update check). A test guards against any route that opens a
URL outside the app. Threat model: [`docs/THREAT_MODEL.md`](docs/THREAT_MODEL.md).
