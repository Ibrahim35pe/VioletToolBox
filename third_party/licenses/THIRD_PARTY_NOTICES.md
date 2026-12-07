# Third-party software included in VioletToolBox Windows builds

This directory contains the full license texts for third-party tools downloaded by the Windows build workflow.

| Component | Pinned version | License | Source |
|---|---:|---|---|
| scrcpy | 5.0.1 | Apache-2.0 | https://github.com/Genymobile/scrcpy |
| aria2 | 1.37.0 | GPL-2.0-or-later | https://github.com/aria2/aria2 |
| magiskboot (Windows x86_64 build) | Magisk v27.0 canary 27002, build r1 | GPL-3.0 | https://github.com/deserthouse/magiskboot-build |

The build workflow verifies each downloaded archive or executable against a pinned SHA-256 digest before it is placed in the application package.

The Android SDK Platform-Tools package is intentionally **not redistributed** in this repository or the build artifact. Google’s SDK terms restrict redistribution. The application ships a user-run installer that downloads Platform-Tools directly from Google only after the user confirms review and acceptance of the applicable terms.

No shared AVB private key is distributed. AVB keys are generated locally per Windows user on first use. A generated key is not trusted by a device's locked boot chain unless that device's verification configuration has been deliberately updated to trust its corresponding public key.

## Source availability

- scrcpy source and release: https://github.com/Genymobile/scrcpy/tree/v5.0.1
- aria2 source and release: https://github.com/aria2/aria2/tree/release-1.37.0
- magiskboot binary and corresponding source archive: https://github.com/deserthouse/magiskboot-build/releases/tag/magiskboot-v27.0.27002-r1

The build artifact includes the exact aria2 1.37.0 source archive under `licenses/source/aria2-1.37.0.tar.gz`, verified against SHA-256 `8e7021c6d5e8f8240c9cc19482e0c8589540836747744724d86bf8af5a21f0e8`, and the corresponding magiskboot source archive under `licenses/source/`, along with the relevant license texts.

## Managed application dependencies

The application and Payload Dumper both reference SharpCompress 0.50.12. This is newer than the patched 0.48.0 release for GHSA-6c8g-7p36-r338 / CVE-2026-44788. The workflow restores and builds both projects together so API compatibility is checked on every run.

Advisory: https://github.com/advisories/GHSA-6c8g-7p36-r338
NuGet package: https://www.nuget.org/packages/SharpCompress/0.50.12
