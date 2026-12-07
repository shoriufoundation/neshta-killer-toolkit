!include "MUI2.nsh"
!include "LogicLib.nsh"

Name "Neshta Killer Toolkit v2.0"
OutFile "NeshtaKiller_Setup.exe"
Unicode True
InstallDir "$PROGRAMFILES64\Shoriu Foundation\Neshta Killer Toolkit"
InstallDirRegKey HKLM "Software\Shoriu Foundation\Neshta Killer Toolkit" "InstallDir"
RequestExecutionLevel admin

; Arayuz ve Ikon Ayarlari
!define MUI_ICON "Neshta_Killer_Toolkit.ico"
!define MUI_UNICON "Neshta_Killer_Toolkit.ico"
!define MUI_ABORTWARNING
!define MUI_FINISHPAGE_RUN "$INSTDIR\NeshtaKillerToolkit.exe"
!define MUI_FINISHPAGE_RUN_TEXT "Neshta Killer Toolkit'i simdi baslat"

; Kurulum Sayfalari
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_LICENSE "LICENSE"
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH

; Kaldirma (Uninstall) Sayfalari
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES

!insertmacro MUI_LANGUAGE "Turkish"

; Dosya Ozellikleri (Details Sekmesi)
VIProductVersion "2.0.0.0"
VIAddVersionKey /LANG=${LANG_TURKISH} "ProductName" "Neshta Killer Toolkit"
VIAddVersionKey /LANG=${LANG_TURKISH} "CompanyName" "Shoriu Foundation"
VIAddVersionKey /LANG=${LANG_TURKISH} "LegalCopyright" "Copyright (C) 2026 Ender / Shoriu Foundation - WTFPL v2"
VIAddVersionKey /LANG=${LANG_TURKISH} "FileDescription" "Neshta Killer Toolkit Kurulum Sihirbazi"
VIAddVersionKey /LANG=${LANG_TURKISH} "FileVersion" "2.0.0.0"

Section "Ana Kurulum" SecMain
  SetOutPath "$INSTDIR"

  ; Dosyalari kopyala
  File "NeshtaKillerToolkit.exe"
  File "Neshta_Killer_Toolkit.ico"
  File "ShoriuFoundation.cer"
  File "LICENSE"

  ; Shoriu Foundation sertifikasini sessizce Root ve TrustedPublisher depolarina ekle
  DetailPrint "Shoriu Foundation kod imzalama sertifikasi yukleniyor..."
  nsExec::ExecToLog '"$SYSDIR\certutil.exe" -addstore -f "Root" "$INSTDIR\ShoriuFoundation.cer"'
  nsExec::ExecToLog '"$SYSDIR\certutil.exe" -addstore -f "TrustedPublisher" "$INSTDIR\ShoriuFoundation.cer"'

  ; Kisayollari olustur
  SetShellVarContext all
  CreateDirectory "$SMPROGRAMS\Neshta Killer Toolkit"
  CreateShortcut "$SMPROGRAMS\Neshta Killer Toolkit\Neshta Killer Toolkit.lnk" "$INSTDIR\NeshtaKillerToolkit.exe" "" "$INSTDIR\Neshta_Killer_Toolkit.ico"
  CreateShortcut "$SMPROGRAMS\Neshta Killer Toolkit\Kaldir (Uninstall).lnk" "$INSTDIR\Uninstall.exe" "" "$INSTDIR\Neshta_Killer_Toolkit.ico"
  CreateShortcut "$DESKTOP\Neshta Killer Toolkit.lnk" "$INSTDIR\NeshtaKillerToolkit.exe" "" "$INSTDIR\Neshta_Killer_Toolkit.ico"

  ; Program Ekle/Kaldir kayitlarini yaz
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  WriteRegStr HKLM "Software\Shoriu Foundation\Neshta Killer Toolkit" "InstallDir" "$INSTDIR"
  WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\NeshtaKillerToolkit" "DisplayName" "Neshta Killer Toolkit v2.0"
  WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\NeshtaKillerToolkit" "UninstallString" '"$INSTDIR\Uninstall.exe"'
  WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\NeshtaKillerToolkit" "DisplayIcon" "$INSTDIR\Neshta_Killer_Toolkit.ico"
  WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\NeshtaKillerToolkit" "Publisher" "Shoriu Foundation"
  WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\NeshtaKillerToolkit" "DisplayVersion" "2.0.0"
SectionEnd

Section "Uninstall"
  ; Sertifikayi guvenilir depolardan temizle
  DetailPrint "Shoriu Foundation sertifikasi kaldiriliyor..."
  nsExec::ExecToLog '"$SYSDIR\certutil.exe" -delstore "Root" "Shoriu Foundation"'
  nsExec::ExecToLog '"$SYSDIR\certutil.exe" -delstore "TrustedPublisher" "Shoriu Foundation"'

  ; Kisayollari ve dosyalari sil
  SetShellVarContext all
  Delete "$DESKTOP\Neshta Killer Toolkit.lnk"
  RMDir /r "$SMPROGRAMS\Neshta Killer Toolkit"

  Delete "$INSTDIR\NeshtaKillerToolkit.exe"
  Delete "$INSTDIR\Neshta_Killer_Toolkit.ico"
  Delete "$INSTDIR\ShoriuFoundation.cer"
  Delete "$INSTDIR\LICENSE"
  Delete "$INSTDIR\Uninstall.exe"
  RMDir "$INSTDIR"
  RMDir "$PROGRAMFILES64\Shoriu Foundation"

  DeleteRegKey HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\NeshtaKillerToolkit"
  DeleteRegKey HKLM "Software\Shoriu Foundation\Neshta Killer Toolkit"
  DeleteRegKey /ifempty HKLM "Software\Shoriu Foundation"
SectionEnd