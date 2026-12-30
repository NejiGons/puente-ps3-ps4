param([string]$Compiler="ISCC.exe")
$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$packages=Get-Content packages.json -Raw | ConvertFrom-Json
New-Item -ItemType Directory -Force vendor | Out-Null
$checks=@("procedure CheckPackage(name: String);","begin")
$verify=@("procedure VerifyPackages;","begin")
foreach($pkg in $packages){
  $name=$pkg.name
  $file="vendor/$name"
  if(!(Test-Path $file)){ Invoke-WebRequest $pkg.url -OutFile $file }
  if((Get-FileHash $file).Hash -ne $pkg.sha256 -or (Get-AuthenticodeSignature $file).Status -ne 'Valid'){throw $name}
  $checks+="  if name='$name' then begin UnpackChecked(name,'$($pkg.sha256)'); exit; end;"
  $verify+="  CheckPackage('$name');"
}
($checks+"  RaiseException(name);"+"end;"+$verify+"end;") | Set-Content checks.iss -Encoding ASCII
if(!(Test-Path ../dist/Puente.exe)){throw 'Run dotnet publish first'}
& $Compiler /Q Setup.iss
if($LASTEXITCODE){throw 'ISCC'}

