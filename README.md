# Neshta Killer & Windows Aggressive Cleanup Toolkit v2.0

A lightweight, dependency-free **Win32/Neshta** malware remover, registry repair utility, and aggressive Windows Defender on-access scanner written in pure C# (.NET Framework 4.x) with an NSIS installer.

## Features

1. **Quick Neshta & Registry Repair:** Terminates malicious svchost.com processes via WMI, removes remnants (svchost.com, directx.sys), and restores exefile, comfile, batfile, cmdfile, and scrfile registry associations across HKLM, HKCU, and HKCR.
2. **Aggressive On-Access Scan:** Forces 64 KB sequential file reads across all fixed and removable drives while Windows Defender real-time protection is boosted to High cloud blocking and 100% CPU scan load.
3. **Ultra Aggressive Mode:** Combines ZeroTolerance cloud blocking, 64 KB forced reads, a full Defender scan (FullScan), threat removal, and post-scan registry locking.
4. **Targeted Folder / Drive Scan:** Runs forced on-access reads and a Defender CustomScan on a specific directory or drive.
5. **Windows Defender Offline Scan:** Reboots into Windows Defender Offline (Start-MpWDOScan) for pre-boot deep removal.
6. **Defender Exclusion Audit & Cleanup:** Lists and optionally clears all ExclusionPath, ExclusionExtension, and ExclusionProcess entries.
7. **Threat History & System Status Report:** Displays current exefile registry handlers, Defender protection states, and the last 20 threat detections.
8. **Startup & Scheduled Task Audit:** Inspects HKLM/HKCU Run keys, Startup folders, and non-Microsoft active scheduled tasks.
9. **System & Network Repair:** Runs ipconfig /flushdns, netsh winsock reset, DISM /RestoreHealth, and sfc /scannow.
10. **Reset Defender Preferences:** Restores CloudBlockLevel to Default and CPU load limit to 50%.

## Installation

Download **NeshtaKiller_Setup.exe** from the Releases page and run it as Administrator.

- Installs to C:\Program Files\Shoriu Foundation\Neshta Killer Toolkit
- Registers the **Shoriu Foundation** public code-signing certificate (ShoriuFoundation.cer) into LocalMachine\Root and TrustedPublisher so UAC displays **Verified publisher: Shoriu Foundation**
- Fully removable via **Apps & Features / Control Panel** (automatically cleans up installed files, shortcuts, and the local certificate)

## License

Licensed under the **WTFPL v2** (Do What The Fuck You Want To Public License) — Copyright (C) 2026 / Shoriu Foundation.
