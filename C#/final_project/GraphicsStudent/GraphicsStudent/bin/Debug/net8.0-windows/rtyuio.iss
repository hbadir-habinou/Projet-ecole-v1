[Setup]
AppId={{09F60E76-0553-4BE5-8B51-CD56BE0A7441}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
DefaultDirName={autopf}\{#MyAppName}
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
ChangesAssociations=yes
DisableProgramGroupPage=yes
OutputBaseFilename=PalgManagementSetup
Compression=lzma
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "french"; MessagesFile: "compiler:Languages\French.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
; Copier GraphicsStudent.exe dans le sous-dossier bin\Debug\net8.0-windows
Source: "E:\KEYCE\BACHELOR2\C#\final_project\GraphicsStudent\GraphicsStudent\bin\Debug\net8.0-windows\{#MyAppExeName}"; DestDir: "{app}\bin\Debug\net8.0-windows"; Flags: ignoreversion
; Copier tous les fichiers restants
Source: "E:\KEYCE\BACHELOR2\C#\final_project\GraphicsStudent\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Registry]
Root: HKA; Subkey: "Software\Classes\{#MyAppAssocExt}\OpenWithProgids"; ValueType: string; ValueName: "{#MyAppAssocKey}"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\{#MyAppAssocKey}"; ValueType: string; ValueName: ""; ValueData: "{#MyAppAssocName}"; Flags: uninsdeletekey
Root: HKA; Subkey: "Software\Classes\{#MyAppAssocKey}\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\bin\Debug\net8.0-windows\{#MyAppExeName},0"
Root: HKA; Subkey: "Software\Classes\{#MyAppAssocKey}\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\bin\Debug\net8.0-windows\{#MyAppExeName}"" ""%1"""
Root: HKA; Subkey: "Software\Classes\Applications\{#MyAppExeName}\SupportedTypes"; ValueType: string; ValueName: ".myp"; ValueData: ""

[Icons]
; Raccourci pour le menu Démarrer
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\bin\Debug\net8.0-windows\{#MyAppExeName}"

; Raccourci pour le Bureau
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\bin\Debug\net8.0-windows\{#MyAppExeName}"; Tasks: desktopicon

[Run]
; Lancer l'application après l'installation
Filename: "{app}\bin\Debug\net8.0-windows\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent
