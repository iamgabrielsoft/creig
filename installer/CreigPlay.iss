; ============================================================================
;  CreigPlay — Inno Setup script
;
;  Offline build (self-contained payload, no network required):
;     ISCC.exe /DAppVersion=1.0.0 CreigPlay.iss
;
;  Online build (framework-dependent payload, downloads runtime if missing):
;     ISCC.exe /DAppVersion=1.0.0 /DONLINE CreigPlay.iss
;
;  Payloads are built by build\build-release.ps1 into artifacts\publish\.
;  Requires Inno Setup 6 (online build uses DownloadTemporaryFile).
;  Verified to compile with Inno Setup 6.7.3.
; ============================================================================

#ifndef AppVersion
  #define AppVersion "0.0.0"
#endif

#define AppName       "CreigPlay"
#define AppExeName    "CreigPlay.exe"
#define AppPublisher  "CreigPlay"
#define AppUrl        "https://github.com/iamgabrielsoft/creigplay"
#define AppMutex      "Local\CreigPlay"

; Artifact naming: {ProductName}-{Arch}-v{Version}-{variant}.{ext}
; Example: CreigPlay-x86_64-v1.0.0-setup-offline.exe
#define ProductName   "CreigPlay"
#define Arch          "x86_64"

#ifdef ONLINE
  #define PayloadDir  "..\artifacts\publish\framework-dependent"
  #define Variant     "setup-online"
  #define RuntimeUrl  "https://aka.ms/dotnet/8.0/windowsdesktop-runtime-win-x64.exe"
#else
  #define PayloadDir  "..\artifacts\publish\self-contained"
  #define Variant     "setup-offline"
#endif

[Setup]
; AppId is the permanent installer identifier used for upgrades; do not change it.
AppId={{AFFEE62A-0BF7-4762-827E-456F361D8FC5}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher={#AppPublisher}
AppPublisherURL={#AppUrl}
AppSupportURL={#AppUrl}/issues
AppUpdatesURL={#AppUrl}/releases
VersionInfoVersion={#AppVersion}
VersionInfoProductName={#AppName}
VersionInfoProductVersion={#AppVersion}
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
UninstallDisplayName={#AppName}
UninstallDisplayIcon={app}\{#AppExeName}
; Installer icon shared with the main application (path relative to this script).
SetupIconFile=..\src\CreigPlay\Assets\app.ico
OutputDir=Output
OutputBaseFilename={#ProductName}-{#Arch}-v{#AppVersion}-{#Variant}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
MinVersion=10.0.17763
AllowNoIcons=yes

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#PayloadDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExeName}"
Name: "{group}\{cm:UninstallProgram,{#AppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(AppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]

const
  RuntimeRegKey =
    'SOFTWARE\dotnet\Setup\InstalledVersions\x64\sharedfx\Microsoft.WindowsDesktop.App';

{ Force-close a running instance. Settings are flushed immediately on change,
  so termination does not lose data. taskkill returns 128 when not running. }
procedure KillApp();
var
  ResultCode: Integer;
begin
  Exec(ExpandConstant('{sys}\taskkill.exe'),
       '/IM {#AppExeName} /F',
       '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
end;

{ Prompt the user before closing a running instance during install/uninstall. }
function CloseRunningApp(): Boolean;
begin
  Result := True;
  if CheckForMutexes('{#AppMutex}') then
  begin
    if MsgBox('CreigPlay is still running and must be closed before setup can continue.' + #13#10 + #13#10 +
              'Close it now?', mbConfirmation, MB_YESNO) = IDYES then
      KillApp()
    else
      Result := False;
  end;
end;

#ifdef ONLINE
{ Check whether the .NET 8 Desktop Runtime is installed via registry first,
  falling back to the default installation directory. }
function HasDotNet8DesktopRuntime(): Boolean;
var
  Names: TArrayOfString;
  I: Integer;
  FindRec: TFindRec;
begin
  Result := False;

  if RegGetValueNames(HKLM, RuntimeRegKey, Names) then
  begin
    for I := 0 to GetArrayLength(Names) - 1 do
    begin
      if Pos('8.', Names[I]) = 1 then
      begin
        Result := True;
        Exit;
      end;
    end;
  end;

  if FindFirst(ExpandConstant('{pf64}\dotnet\shared\Microsoft.WindowsDesktop.App\8.*'), FindRec) then
  begin
    try
      repeat
        if (FindRec.Attributes and FILE_ATTRIBUTE_DIRECTORY) <> 0 then
        begin
          Result := True;
          Exit;
        end;
      until not FindNext(FindRec);
    finally
      FindClose(FindRec);
    end;
  end;
end;

{ Download and silently install the .NET 8 Desktop Runtime. Exit code 3010 means success requiring restart. }
function InstallDotNet8DesktopRuntime(): Boolean;
var
  FileName: String;
  ResultCode: Integer;
begin
  Result := False;
  FileName := 'windowsdesktop-runtime-8-x64.exe';

  { Returns Int64: downloaded byte count on success, <= 0 on failure. }
  if DownloadTemporaryFile('{#RuntimeUrl}', FileName, '', nil) <= 0 then
    Exit;

  if not Exec(ExpandConstant('{tmp}\' + FileName),
              '/install /quiet /norestart',
              '', SW_HIDE, ewWaitUntilTerminated, ResultCode) then
    Exit;

  Result := (ResultCode = 0) or (ResultCode = 3010);
end;
#endif

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  Result := '';

  if not CloseRunningApp() then
  begin
    Result := 'Installation cancelled: please exit CreigPlay first and try again.';
    Exit;
  end;

#ifdef ONLINE
  if not HasDotNet8DesktopRuntime() then
  begin
    if not InstallDotNet8DesktopRuntime() then
      Result := 'Failed to install the .NET 8 Desktop Runtime. Setup cannot continue.' + #13#10 + #13#10 +
                'Please install it manually and run this installer again:' + #13#10 + '{#RuntimeUrl}';
  end;
#endif
end;

{ Close the running app before uninstall; user data in %LocalAppData%\CreigPlay
  is preserved so reinstalling does not require re-authorizing Spotify. }
function InitializeUninstall(): Boolean;
begin
  Result := CloseRunningApp();
  if Result then
    KillApp();
end;
