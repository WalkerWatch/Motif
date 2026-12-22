$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$env:MOTIF_PORT='17893'
$env:MOTIF_HOST_KEY=[guid]::NewGuid().ToString('N')
$relay=Start-Process node -ArgumentList 'relay/relay.cjs' -WindowStyle Hidden -PassThru
try{
 Start-Sleep -Milliseconds 500
 if($relay.HasExited){throw 'Test relay failed'}
 . ./deps.ps1
 $d="$env:APPDATA\XIVLauncher\addon\Hooks\dev"
 foreach($name in 'Lumina','Lumina.Excel','InteropGenerator.Runtime','FFXIVClientStructs','HexaGen.Runtime','Dalamud.Bindings.ImGui','Dalamud'){[Reflection.Assembly]::LoadFrom("$d\$name.dll")|Out-Null}
 [Reflection.Assembly]::LoadFrom("$pwd\Smoke633.dll")|Out-Null
 [Motif.Plugin]::Live710('http://127.0.0.1:17893',$env:MOTIF_HOST_KEY)
 [Motif.Plugin]::Live720('http://127.0.0.1:17893',$env:MOTIF_HOST_KEY,(New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
}finally{if(!$relay.HasExited){$relay.Kill()}}
