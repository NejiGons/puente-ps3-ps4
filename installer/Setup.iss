[Setup]
AppId=NejiGons.Puente
AppName=Puente
AppVersion=0.3.1
AppPublisher=NejiGons
AppPublisherURL=https://github.com/NejiGons/puente-ps3-ps4
DefaultDirName={localappdata}\Programs\Puente
PrivilegesRequired=lowest
ArchitecturesAllowed=x64
MinVersion=10.0
WizardStyle=modern
DisableWelcomePage=no
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\Puente.exe
OutputDir=out
OutputBaseFilename=Puente-Setup-0.3.1-x64
Compression=none
SolidCompression=no
CloseApplications=yes
RestartApplications=no
SetupLogging=yes
[Languages]
Name: "es"; MessagesFile: "compiler:Languages\Spanish.isl"
[Messages]
es.WelcomeLabel1=Instalar Puente
es.WelcomeLabel2=Usa tu mando de PS3 como un DualShock 4 virtual en Windows.%n%nCierra Puente y desconecta los mandos antes de continuar. Elige los componentes según tu mando. Windows puede pedir permisos para cada controlador.%n%nLos controladores y .NET se comparten con otras aplicaciones y se conservan al desinstalar Puente.
[Tasks]
Name: "ds"; Description: "DualShock 3 original por USB · DsHidMini y .NET 10"; GroupDescription: "Tipo de mando (para genéricos, deja ambas casillas sin marcar)"; Flags: unchecked
Name: "ds\bt"; Description: "Añadir Bluetooth para el original · BthPS3"; Flags: unchecked
Name: "shortcut"; Description: "Crear un acceso directo en el escritorio"; GroupDescription: "Accesos directos"
[Files]
Source: "..\dist\Puente.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\dist\*.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\dist\Puente.*.json"; DestDir: "{app}"; Flags: ignoreversion
Source: "licenses\*.txt"; DestDir: "{app}\Licencias"; Flags: ignoreversion
Source: "vendor\*"; Flags: dontcopy
[Icons]
Name: "{userprograms}\Puente"; Filename: "{app}\Puente.exe"
Name: "{userdesktop}\Puente"; Filename: "{app}\Puente.exe"; Tasks: shortcut
[Run]
Filename: "{app}\Puente.exe"; Description: "Abrir Puente"; Flags: nowait postinstall skipifsilent
[Code]
var reboot: Boolean;
function RuntimeInstalled(major: String): Boolean;
var f: TFindRec; base: String;
begin
  Result := False;
  base := ExpandConstant('{commonpf64}\dotnet\shared\Microsoft.WindowsDesktop.App\');
  if FindFirst(base + major + '.0.*', f) then begin
    try
      repeat
        if (Pos('-', f.Name)=0) and FileExists(base + f.Name + '\System.Windows.Forms.dll') then begin
          Result := True; break;
        end;
      until not FindNext(f);
    finally FindClose(f); end;
  end;
end;
procedure UnpackChecked(name, digest: String);
var path: String;
begin
  path := ExpandConstant('{tmp}\') + name;
  if not FileExists(path) then ExtractTemporaryFile(name);
  if CompareText(GetSHA256OfFile(path),digest)<>0 then RaiseException('Archivo dañado: '+name);
end;
#include "checks.iss"
function InitializeSetup(): Boolean;
begin
  Result := True;
  if ExpandConstant('{param:VERIFYONLY|0}')='1' then begin
    Result := False;
    VerifyPackages;
    Log('PUENTE_PAYLOAD_OK');
    Log('Runtime 8: '+IntToStr(Ord(RuntimeInstalled('8'))));
    Log('Runtime 10: '+IntToStr(Ord(RuntimeInstalled('10'))));
  end;
end;
function UpdateReadyMemo(Space,NL,A,B,C,D,E,F: String): String;
begin
  Result := B+NL+NL+'Componentes necesarios si faltan:'+NL+Space+'.NET Desktop 8 y ViGEmBus 1.22 (sin mantenimiento).'+NL+NL+E;
  if WizardIsTaskSelected('ds') then Result := Result+NL+NL+'DsHidMini puede cambiar el emparejamiento y afectar a mandos genéricos con el mismo identificador.';
  if WizardIsTaskSelected('ds\bt') then Result := Result+NL+'BthPS3 modifica la pila Bluetooth. Puede ser necesario reiniciar.';
end;
procedure InstallPackage(name, title: String; msi: Boolean);
var code: Integer; path,cmd,args: String;
begin
  WizardForm.PreparingLabel.Caption := 'Preparando '+title+'...';
  CheckPackage(name);
  path := ExpandConstant('{tmp}\')+name;
  cmd := path; args := '/install /passive /norestart';
  if name='vigem.exe' then args := '/norestart';
  if msi then begin
    cmd := ExpandConstant('{sys}\msiexec.exe');
    args := '/i "'+path+'" /passive /norestart';
  end;
  if not ShellExec('runas',cmd,args,'',SW_SHOWNORMAL,ewWaitUntilTerminated,code) then
    RaiseException(title+' no pudo iniciarse. '+SysErrorMessage(code));
  Log(title+' exit '+IntToStr(code));
  if (code=3010) or (code=1641) then reboot := True
  else if code<>0 then RaiseException(title+' no se instaló (código '+IntToStr(code)+'). Comprueba los permisos y vuelve a intentarlo.');
end;
function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  Result := '';
  try
    if not RuntimeInstalled('8') then InstallPackage('desktop8.exe','.NET Desktop 8',False);
    if not RegKeyExists(HKLM64,'SYSTEM\CurrentControlSet\Services\ViGEmBus') then InstallPackage('vigem.exe','ViGEmBus',False);
    if not RegKeyExists(HKLM64,'SYSTEM\CurrentControlSet\Services\ViGEmBus') and not reboot then RaiseException('Termina la instalación de ViGEmBus y vuelve a intentarlo.');
    if WizardIsTaskSelected('ds') then begin
      if not RuntimeInstalled('10') then InstallPackage('desktop10.exe','.NET Desktop 10',False);
      if WizardIsTaskSelected('ds\bt') and not RegKeyExists(HKLM64,'SYSTEM\CurrentControlSet\Services\BthPS3') then InstallPackage('bth.msi','BthPS3',True);
      if not FileExists(ExpandConstant('{commonpf64}\Nefarius Software Solutions\DsHidMini\ControlApp.exe')) then InstallPackage('dshid.msi','DsHidMini',True);
    end;
  except Result := GetExceptionMessage; end;
end;
function NeedRestart(): Boolean;
begin Result := reboot; end;


