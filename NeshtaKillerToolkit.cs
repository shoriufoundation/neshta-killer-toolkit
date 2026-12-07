// ============================================================================
//  NESHTA KILLER & WINDOWS DEFENDER AGRESIF TEMIZLIK TOOLKIT v2.0 (Pure C#)
//  License: WTFPL v2 (DO WHAT THE FUCK YOU WANT TO PUBLIC LICENSE)
//  Copyright (C) 2026 Ender / Shoriu Foundation
//
//  0. You just DO WHAT THE FUCK YOU WANT TO.
// ============================================================================

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.Win32;
using System.Reflection;

[assembly: AssemblyTitle("Neshta Killer & Agresif Temizlik Toolkit")]
[assembly: AssemblyDescription("Neshta virüs temizleyici ve Windows Defender agresif tarama aracı")]
[assembly: AssemblyCompany("Shoriu Foundation")]
[assembly: AssemblyProduct("Neshta Killer Toolkit")]
[assembly: AssemblyCopyright("Copyright (C) 2026 Shoriu Foundation - WTFPL v2")]
[assembly: AssemblyVersion("2.0.0.0")]
[assembly: AssemblyFileVersion("2.0.0.0")]

namespace NeshtaKillerToolkit
{
    class Program
    {
        static readonly string[] TargetExtensions = new string[]
        {
            ".exe", ".com", ".scr", ".bat", ".cmd", ".ps1", ".vbs", ".msi", ".dll", ".pif", ".zip", ".rar", ".7z"
        };

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            if (!IsAdministrator())
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("[!] Yonetici (Admin) yetkisi gerekiyor, UAC ile yeniden baslatiliyor...");
                Console.ResetColor();
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo
                    {
                        FileName = Process.GetCurrentProcess().MainModule.FileName,
                        UseShellExecute = true,
                        Verb = "runas"
                    };
                    Process.Start(psi);
                }
                catch
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("[!] Yonetici izni reddedildi. Program kapatiliyor.");
                    Console.ResetColor();
                    Thread.Sleep(2000);
                }
                return;
            }

            Console.Title = "Neshta Killer & Agresif Temizlik Toolkit v2.0 [ADMIN - Pure C#]";

            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("============================================================================");
                Console.WriteLine("        NESHTA KILLER & WINDOWS AGRESIF TEMIZLIK TOOLKIT v2.0 (C#)");
                Console.WriteLine("               License: WTFPL v2 (Do What The Fuck You Want)");
                Console.WriteLine("============================================================================");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine("  [1] Hizli Neshta & Kayit Defteri Tamiri (HKLM/HKCU/HKCR + svchost.com)");
                Console.WriteLine("  [2] Agresif On-Access Tarama (Tum Diskler 64KB Zorla Okuma + Temizlik)");
                Console.WriteLine("  [3] ULTRA AGRESIF MOD (ZeroTolerance + 64KB Okuma + FullScan + Reg Kilit)");
                Console.WriteLine("  [4] Hedefli Klasor / Surucu Taramasi (Ozel Yol Secimi)");
                Console.WriteLine("  [5] Windows Defender Offline Tarama (PC Yeniden Baslar - En Derin Mod)");
                Console.WriteLine("  --------------------------------------------------------------------------");
                Console.WriteLine("  [6] Defender Dislama (Exclusion) Denetimi ve Temizligi");
                Console.WriteLine("  [7] Tehdit Gecmisi & Sistem Durum Raporu (Reg + Defender + Tehditler)");
                Console.WriteLine("  [8] Supheli Baslangic (Startup) & Zamanlanmis Gorev Denetimi");
                Console.WriteLine("  [9] Windows Sistem & Ag Onarimi (SFC + DISM + DNS/Winsock)");
                Console.WriteLine(" [10] Defender Ayarlarini Varsayilana Dondur (ZeroTolerance -> Default)");
                Console.WriteLine("  --------------------------------------------------------------------------");
                Console.WriteLine("  [0] Cikis");
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("============================================================================");
                Console.ResetColor();
                Console.Write("Seciminiz (0-10): ");

                string secim = (Console.ReadLine() ?? "").Trim();
                switch (secim)
                {
                    case "1": Option1_QuickFix(); break;
                    case "2": Option2_AggressiveOnAccess(); break;
                    case "3": Option3_UltraAggressive(); break;
                    case "4": Option4_TargetedScan(); break;
                    case "5": Option5_OfflineScan(); break;
                    case "6": Option6_Exclusions(); break;
                    case "7": Option7_StatusReport(); break;
                    case "8": Option8_StartupTasks(); break;
                    case "9": Option9_SystemNetworkRepair(); break;
                    case "10": Option10_ResetDefender(); break;
                    case "0": return;
                    default:
                        WriteLineColor("[!] Gecersiz secim yaptin, tekrar dene.", ConsoleColor.Red);
                        Thread.Sleep(1200);
                        break;
                }
            }
        }

        static bool IsAdministrator()
        {
            using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
            {
                WindowsPrincipal principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
        }

        static void WriteLineColor(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.Write("Ana menuye donmek icin bir tusa bas...");
            Console.ReadKey(true);
        }

        static void RunPowerShell(string psCommand)
        {
            byte[] bytes = Encoding.Unicode.GetBytes(psCommand);
            string encoded = Convert.ToBase64String(bytes);

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = "-NoProfile -ExecutionPolicy Bypass -EncodedCommand " + encoded,
                UseShellExecute = false
            };

            using (Process p = Process.Start(psi))
            {
                if (p != null) p.WaitForExit();
            }
        }

        static void RunCmd(string fileName, string arguments)
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = false
            };

            using (Process p = Process.Start(psi))
            {
                if (p != null) p.WaitForExit();
            }
        }

        static void RunNeshtaFix()
        {
            WriteLineColor("[*] Zararli svchost.com sureci WMI ile kontrol ediliyor...", ConsoleColor.Cyan);
            bool killedAny = false;
            try
            {
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT ProcessId, ExecutablePath FROM Win32_Process WHERE Name = 'svchost.com'"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        string exePath = obj["ExecutablePath"] != null ? obj["ExecutablePath"].ToString() : "";
                        int pid = Convert.ToInt32(obj["ProcessId"]);
                        if (exePath.EndsWith("svchost.com", StringComparison.OrdinalIgnoreCase))
                        {
                            WriteLineColor("[!] Zararli svchost.com bulundu ve olduruluyor (PID: " + pid + ")", ConsoleColor.Red);
                            try { Process.GetProcessById(pid).Kill(); killedAny = true; } catch { }
                        }
                    }
                }
            }
            catch { }

            if (!killedAny)
                WriteLineColor("[+] Calisan zararli svchost.com sureci yok.", ConsoleColor.Green);

            string winDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            string tempDir = Path.GetTempPath();
            string[] remnants = new string[]
            {
                Path.Combine(winDir, "svchost.com"),
                Path.Combine(winDir, "directx.sys"),
                Path.Combine(tempDir, "directx.sys")
            };

            foreach (string file in remnants)
            {
                try
                {
                    if (File.Exists(file))
                    {
                        WriteLineColor("[!] Neshta kalintisi siliniyor: " + file, ConsoleColor.Red);
                        File.SetAttributes(file, FileAttributes.Normal);
                        File.Delete(file);
                    }
                }
                catch (Exception ex)
                {
                    WriteLineColor("[!] Silinemedi (" + file + "): " + ex.Message, ConsoleColor.Yellow);
                }
            }

            WriteLineColor("[*] HKLM / HKCU / HKCR kayit defteri anahtarlari tamir ediliyor...", ConsoleColor.Cyan);
            try
            {
                using (RegistryKey exeExt = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Classes\.exe"))
                {
                    if (exeExt != null) exeExt.SetValue("", "exefile", RegistryValueKind.String);
                }

                string[] fileTypes = { "exefile", "comfile", "batfile", "cmdfile" };
                foreach (string ft in fileTypes)
                {
                    using (RegistryKey cmdKey = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Classes\" + ft + @"\shell\open\command"))
                    {
                        if (cmdKey != null) cmdKey.SetValue("", "\"%1\" %*", RegistryValueKind.String);
                    }
                }

                using (RegistryKey exeCmd = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Classes\exefile\shell\open\command"))
                {
                    if (exeCmd != null) exeCmd.SetValue("IsolatedCommand", "\"%1\" %*", RegistryValueKind.String);
                }

                using (RegistryKey scrCmd = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Classes\scrfile\shell\open\command", true))
                {
                    if (scrCmd != null) scrCmd.SetValue("", "\"%1\" /S", RegistryValueKind.String);
                }

                try { Registry.CurrentUser.DeleteSubKeyTree(@"Software\Classes\exefile\shell\open\command", false); } catch { }
                try { Registry.CurrentUser.DeleteSubKeyTree(@"Software\Classes\.exe", false); } catch { }

                using (RegistryKey verifyKey = Registry.ClassesRoot.OpenSubKey(@"exefile\shell\open\command"))
                {
                    string val = verifyKey != null ? (verifyKey.GetValue("") ?? "").ToString() : "BULUNAMADI";
                    WriteLineColor("[+] Guncel HKCR exefile komutu: " + val, ConsoleColor.Green);
                }
            }
            catch (Exception ex)
            {
                WriteLineColor("[!] Kayit defteri yazma hatasi: " + ex.Message, ConsoleColor.Red);
            }
        }

        static bool HasTargetExtension(string path)
        {
            string ext = Path.GetExtension(path);
            if (string.IsNullOrEmpty(ext)) return false;
            for (int i = 0; i < TargetExtensions.Length; i++)
            {
                if (ext.Equals(TargetExtensions[i], StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        static long ForceReadTree(string rootPath)
        {
            long count = 0;
            byte[] buffer = new byte[65536];
            Stack<string> dirs = new Stack<string>();
            dirs.Push(rootPath);

            while (dirs.Count > 0)
            {
                string currentDir = dirs.Pop();
                string[] files = null;
                try { files = Directory.GetFiles(currentDir); }
                catch { continue; }

                for (int i = 0; i < files.Length; i++)
                {
                    string f = files[i];
                    if (!HasTargetExtension(f)) continue;
                    try
                    {
                        using (FileStream fs = new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                        {
                            fs.Read(buffer, 0, buffer.Length);
                        }
                        count++;
                        if (count % 500 == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.WriteLine("    -> " + count + " dosya tetiklendi...");
                            Console.ResetColor();
                        }
                    }
                    catch { }
                }

                try
                {
                    string[] subDirs = Directory.GetDirectories(currentDir);
                    for (int i = 0; i < subDirs.Length; i++)
                    {
                        try
                        {
                            FileAttributes attr = File.GetAttributes(subDirs[i]);
                            if ((attr & FileAttributes.ReparsePoint) == 0)
                                dirs.Push(subDirs[i]);
                        }
                        catch { }
                    }
                }
                catch { }
            }

            return count;
        }

        static void Option1_QuickFix()
        {
            Console.Clear();
            WriteLineColor("============================================================================", ConsoleColor.Yellow);
            WriteLineColor(" [1] HIZLI NESHTA KALINTI INFAZI & KAYIT DEFTERI TAMIRI", ConsoleColor.Yellow);
            WriteLineColor("============================================================================", ConsoleColor.Yellow);
            Console.WriteLine();
            RunNeshtaFix();
            WriteLineColor("\n[+] Islem tamamlandi! Firefox / wt.exe gibi uygulamalari test edebilirsin.", ConsoleColor.Green);
            Pause();
        }

        static void Option2_AggressiveOnAccess()
        {
            Console.Clear();
            WriteLineColor("============================================================================", ConsoleColor.Red);
            WriteLineColor(" [2] AGRESIF ON-ACCESS TARAMA (TUM DISKLER + DEFENDER TETIKLEME)", ConsoleColor.Red);
            WriteLineColor("============================================================================", ConsoleColor.Red);
            Console.WriteLine();
            RunNeshtaFix();

            WriteLineColor("[*] Defender imzalari guncelleniyor ve agresif moda aliniyor (High / CPU 100)...", ConsoleColor.Cyan);
            RunPowerShell("$ErrorActionPreference='SilentlyContinue'; Update-MpSignature; Set-MpPreference -DisableRealtimeMonitoring $false -DisableArchiveScanning $false -DisableRemovableDriveScanning $false -DisableScriptScanning $false -DisableBehaviorMonitoring $false -DisableIOAVProtection $false -ScanAvgCPULoadFactor 100 -CloudBlockLevel High -PUAProtection Enabled");

            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (!drive.IsReady) continue;
                if (drive.DriveType != DriveType.Fixed && drive.DriveType != DriveType.Removable) continue;

                WriteLineColor("[>] Agresif Taraniyor: " + drive.Name, ConsoleColor.Yellow);
                long scanned = ForceReadTree(drive.Name);
                WriteLineColor("[+] " + drive.Name + " bitti. Okunan dosya: " + scanned, ConsoleColor.Green);
            }

            WriteLineColor("[*] Yakalanan tehditler temizleniyor ve CPU limiti %50'ye cekiliyor...", ConsoleColor.Cyan);
            RunPowerShell("$ErrorActionPreference='SilentlyContinue'; Remove-MpThreat; Set-MpPreference -ScanAvgCPULoadFactor 50");
            WriteLineColor("[+] Agresif On-Access tarama ve temizlik tamamlandi!", ConsoleColor.Green);
            Pause();
        }

        static void Option3_UltraAggressive()
        {
            Console.Clear();
            WriteLineColor("============================================================================", ConsoleColor.Red);
            WriteLineColor(" [3] ULTRA AGRESIF MOD (ZEROTOLERANCE + 64KB OKUMA + FULLSCAN + REG KILIT)", ConsoleColor.Red);
            WriteLineColor("============================================================================", ConsoleColor.Red);
            WriteLineColor("[!] UYARI: ZeroTolerance modu imzasiz mod, hile, crack veya kendi", ConsoleColor.Yellow);
            WriteLineColor("    derledigin .exe araclarini da karantinaya alabilir!", ConsoleColor.Yellow);
            WriteLineColor("[!] CPU %100 kullanilacak ve FullScan uzun surebilir.", ConsoleColor.Yellow);
            Console.WriteLine();
            Console.Write("Devam etmek istiyor musun? (E/H): ");
            if (!(Console.ReadLine() ?? "").Trim().Equals("E", StringComparison.OrdinalIgnoreCase))
                return;

            Console.WriteLine();
            RunNeshtaFix();

            WriteLineColor("[1/4] Defender ZEROTOLERANCE + %100 CPU moduna cekiliyor...", ConsoleColor.Cyan);
            RunPowerShell("$ErrorActionPreference='SilentlyContinue'; Update-MpSignature; Set-MpPreference -DisableRealtimeMonitoring $false -DisableArchiveScanning $false -DisableRemovableDriveScanning $false -DisableScriptScanning $false -DisableBehaviorMonitoring $false -DisableIOAVProtection $false -ScanAvgCPULoadFactor 100 -CloudBlockLevel ZeroTolerance -CloudExtendedTimeout 50 -PUAProtection Enabled");

            WriteLineColor("[2/4] Tum disklerde 64KB zorla okuma baslatiliyor...", ConsoleColor.Yellow);
            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (!drive.IsReady) continue;
                if (drive.DriveType != DriveType.Fixed && drive.DriveType != DriveType.Removable) continue;

                WriteLineColor("[>] Zorla Okunuyor: " + drive.Name, ConsoleColor.Yellow);
                long scanned = ForceReadTree(drive.Name);
                WriteLineColor("[+] " + drive.Name + " tamamlandi (" + scanned + " dosya).", ConsoleColor.Green);
            }

            WriteLineColor("[3/4] Defender Tam Tarama (FullScan) ve Tehdit Temizligi baslatiliyor...", ConsoleColor.Cyan);
            RunPowerShell("$ErrorActionPreference='SilentlyContinue'; Start-MpScan -ScanType FullScan; Remove-MpThreat; Set-MpPreference -ScanAvgCPULoadFactor 50");

            WriteLineColor("[4/4] Tarama sonrasi kayit defteri yeniden kilitleniyor...", ConsoleColor.Cyan);
            RunNeshtaFix();

            WriteLineColor("\n[+] ULTRA AGRESIF TEMIZLIK TAMAMLANDI!", ConsoleColor.Green);
            WriteLineColor("[!] ZeroTolerance ayarini normale cekmek icin menuden [10] secenegini kullanabilirsin.", ConsoleColor.Yellow);
            Pause();
        }

        static void Option4_TargetedScan()
        {
            Console.Clear();
            WriteLineColor("============================================================================", ConsoleColor.Yellow);
            WriteLineColor(" [4] HEDEFLI KLASOR / SURUCU AGRESIF TARAMASI", ConsoleColor.Yellow);
            WriteLineColor("============================================================================", ConsoleColor.Yellow);
            Console.WriteLine("Ornek: D:\\   veya   C:\\Users\\" + Environment.UserName + "\\Downloads");
            Console.WriteLine();
            Console.Write("Taranacak klasor veya surucu yolunu gir (iptal icin bos birak): ");
            string target = (Console.ReadLine() ?? "").Trim().Trim('"');
            if (string.IsNullOrEmpty(target)) return;

            if (!Directory.Exists(target) && !File.Exists(target))
            {
                WriteLineColor("[!] Belirtilen yol bulunamadi!", ConsoleColor.Red);
                Pause();
                return;
            }

            WriteLineColor("[*] Hedef yol zorla okunuyor: " + target, ConsoleColor.Cyan);
            long count = Directory.Exists(target) ? ForceReadTree(target) : 1;
            WriteLineColor("[*] " + count + " dosya tetiklendi. Defender CustomScan baslatiliyor...", ConsoleColor.Yellow);
            string escaped = target.Replace("'", "''");
            RunPowerShell("$ErrorActionPreference='SilentlyContinue'; Start-MpScan -ScanType CustomScan -ScanPath '" + escaped + "'; Remove-MpThreat");
            WriteLineColor("[+] Hedefli tarama tamamlandi!", ConsoleColor.Green);
            Pause();
        }

        static void Option5_OfflineScan()
        {
            Console.Clear();
            WriteLineColor("============================================================================", ConsoleColor.Red);
            WriteLineColor(" [5] WINDOWS DEFENDER OFFLINE TARAMA (DERIN TEMIZLIK - REBOOT)", ConsoleColor.Red);
            WriteLineColor("============================================================================", ConsoleColor.Red);
            WriteLineColor("[!] DIKKAT: Bu islem bilgisayari HEMEN YENIDEN BASLATIR ve Windows", ConsoleColor.Yellow);
            WriteLineColor("    acilmadan once Defender Offline ortamiyla derin temizlik yapar.", ConsoleColor.Yellow);
            Console.WriteLine();
            Console.Write("PC yeniden baslatilip Offline tarama baslasin mi? (E/H): ");
            if (!(Console.ReadLine() ?? "").Trim().Equals("E", StringComparison.OrdinalIgnoreCase))
                return;

            RunPowerShell("Start-MpWDOScan");
            Pause();
        }

        static void Option6_Exclusions()
        {
            Console.Clear();
            WriteLineColor("============================================================================", ConsoleColor.Cyan);
            WriteLineColor(" [6] WINDOWS DEFENDER DISLAMA (EXCLUSION) DENETIMI", ConsoleColor.Cyan);
            WriteLineColor("============================================================================", ConsoleColor.Cyan);
            Console.WriteLine();
            RunPowerShell("$p = Get-MpPreference; Write-Host '--- Dislanan Yollar (ExclusionPath) ---' -ForegroundColor Cyan; if ($p.ExclusionPath) { $p.ExclusionPath | ForEach-Object { Write-Host ('  - ' + $_) -ForegroundColor Yellow } } else { Write-Host '  (Yok)' -ForegroundColor Green }; Write-Host ''; Write-Host '--- Dislanan Uzantilar (ExclusionExtension) ---' -ForegroundColor Cyan; if ($p.ExclusionExtension) { $p.ExclusionExtension | ForEach-Object { Write-Host ('  - ' + $_) -ForegroundColor Yellow } } else { Write-Host '  (Yok)' -ForegroundColor Green }; Write-Host ''; Write-Host '--- Dislanan Islemler (ExclusionProcess) ---' -ForegroundColor Cyan; if ($p.ExclusionProcess) { $p.ExclusionProcess | ForEach-Object { Write-Host ('  - ' + $_) -ForegroundColor Yellow } } else { Write-Host '  (Yok)' -ForegroundColor Green }");
            Console.WriteLine();
            Console.Write("TUM Defender dislamalarini temizlemek ister misin? (E/H): ");
            if ((Console.ReadLine() ?? "").Trim().Equals("E", StringComparison.OrdinalIgnoreCase))
            {
                RunPowerShell("$p = Get-MpPreference; if ($p.ExclusionPath) { Remove-MpPreference -ExclusionPath $p.ExclusionPath -ErrorAction SilentlyContinue }; if ($p.ExclusionExtension) { Remove-MpPreference -ExclusionExtension $p.ExclusionExtension -ErrorAction SilentlyContinue }; if ($p.ExclusionProcess) { Remove-MpPreference -ExclusionProcess $p.ExclusionProcess -ErrorAction SilentlyContinue }; Write-Host '[+] Tum Defender dislamalari temizlendi!' -ForegroundColor Green");
            }
            Pause();
        }

        static void Option7_StatusReport()
        {
            Console.Clear();
            WriteLineColor("============================================================================", ConsoleColor.Green);
            WriteLineColor(" [7] TEHDIT GECMISI & SISTEM DURUM RAPORU", ConsoleColor.Green);
            WriteLineColor("============================================================================", ConsoleColor.Green);
            Console.WriteLine();
            RunPowerShell("Write-Host '=== 1. KAYIT DEFTERI (exefile) DURUMU ===' -ForegroundColor Cyan; $reg = Get-ItemProperty 'Registry::HKEY_CLASSES_ROOT\\exefile\\shell\\open\\command' -ErrorAction SilentlyContinue; Write-Host ('(Default)       : ' + $reg.'(default)'); Write-Host ('IsolatedCommand : ' + $reg.IsolatedCommand); Write-Host ('svchost.com var mi : ' + (Test-Path ($env:windir + '\\svchost.com'))); Write-Host ('directx.sys var mi : ' + (Test-Path ($env:TEMP + '\\directx.sys'))); Write-Host ''; Write-Host '=== 2. DEFENDER KORUMA DURUMU ===' -ForegroundColor Cyan; $st = Get-MpComputerStatus; $pr = Get-MpPreference; Write-Host ('RealTimeProtection : ' + $st.RealTimeProtectionEnabled); Write-Host ('TamperProtection   : ' + $st.IsTamperProtected); Write-Host ('Imza Guncelleme    : ' + $st.AntivirusSignatureLastUpdated); Write-Host ('CloudBlockLevel    : ' + $pr.CloudBlockLevel); Write-Host ('CPU Limit          : ' + $pr.ScanAvgCPULoadFactor + '%'); Write-Host ''; Write-Host '=== 3. SON TEHDIT TESPITLERI (Son 20) ===' -ForegroundColor Cyan; $det = Get-MpThreatDetection | Select-Object -First 20 InitialDetectionTime, ProcessName, Resources; if ($det) { $det | Format-Table -AutoSize -Wrap } else { Write-Host 'Kayitli tehdit tespiti bulunamadi.' -ForegroundColor Green }");
            Pause();
        }

        static void Option8_StartupTasks()
        {
            Console.Clear();
            WriteLineColor("============================================================================", ConsoleColor.Yellow);
            WriteLineColor(" [8] BASLANGIC (STARTUP) & ZAMANLANMIS GOREV DENETIMI", ConsoleColor.Yellow);
            WriteLineColor("============================================================================", ConsoleColor.Yellow);
            Console.WriteLine();
            RunPowerShell("Write-Host '=== HKLM Run ===' -ForegroundColor Cyan; Get-ItemProperty 'HKLM:\\Software\\Microsoft\\Windows\\CurrentVersion\\Run' -ErrorAction SilentlyContinue | Format-List; Write-Host '=== HKCU Run ===' -ForegroundColor Cyan; Get-ItemProperty 'HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\Run' -ErrorAction SilentlyContinue | Format-List; Write-Host '=== Startup Klasorleri ===' -ForegroundColor Cyan; Get-ChildItem ($env:APPDATA + '\\Microsoft\\Windows\\Start Menu\\Programs\\Startup'), ($env:ProgramData + '\\Microsoft\\Windows\\Start Menu\\Programs\\Startup') -ErrorAction SilentlyContinue | Select-Object Name, FullName | Format-Table -AutoSize; Write-Host '=== Microsoft Disi Aktif Zamanlanmis Gorevler ===' -ForegroundColor Cyan; Get-ScheduledTask | Where-Object { $_.State -ne 'Disabled' -and $_.TaskPath -notlike '\\Microsoft\\*' } | Select-Object TaskName, TaskPath, State | Format-Table -AutoSize");
            Pause();
        }

        static void Option9_SystemNetworkRepair()
        {
            Console.Clear();
            WriteLineColor("============================================================================", ConsoleColor.Cyan);
            WriteLineColor(" [9] WINDOWS SISTEM DOSYALARI & AG ONARIMI", ConsoleColor.Cyan);
            WriteLineColor("============================================================================", ConsoleColor.Cyan);
            Console.WriteLine();
            WriteLineColor("[1/4] DNS onbellegi temizleniyor...", ConsoleColor.Yellow);
            RunCmd("ipconfig.exe", "/flushdns");
            WriteLineColor("\n[2/4] Winsock katalogu sifirlaniyor...", ConsoleColor.Yellow);
            RunCmd("netsh.exe", "winsock reset");
            WriteLineColor("\n[3/4] DISM sistem imaji onariliyor...", ConsoleColor.Yellow);
            RunCmd("DISM.exe", "/Online /Cleanup-Image /RestoreHealth");
            WriteLineColor("\n[4/4] SFC sistem dosyalari taraniyor ve onariliyor...", ConsoleColor.Yellow);
            RunCmd("sfc.exe", "/scannow");
            WriteLineColor("\n[+] Sistem ve ag onarimi tamamlandi! PC'yi yeniden baslatman onerilir.", ConsoleColor.Green);
            Pause();
        }

        static void Option10_ResetDefender()
        {
            Console.Clear();
            WriteLineColor("============================================================================", ConsoleColor.Green);
            WriteLineColor(" [10] DEFENDER AYARLARINI VARSAYILANA (NORMAL) DONDUR", ConsoleColor.Green);
            WriteLineColor("============================================================================", ConsoleColor.Green);
            Console.WriteLine();
            RunPowerShell("Set-MpPreference -CloudBlockLevel Default -CloudExtendedTimeout 0 -ScanAvgCPULoadFactor 50 -DisableRealtimeMonitoring $false -ErrorAction SilentlyContinue; Write-Host '[+] CloudBlockLevel: Default | CPU Limit: 50% | RealTime: Acik' -ForegroundColor Green");
            Pause();
        }
    }
}