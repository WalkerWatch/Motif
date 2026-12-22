# Compile against the installed Dalamud runtime. Keep these references aligned with the target game client.
$ErrorActionPreference='Stop'
$d="$env:APPDATA\XIVLauncher\addon\Hooks\dev"
$r="$env:APPDATA\XIVLauncher\runtime\shared\Microsoft.NETCore.App\10.0.14"
Add-Type -AssemblyName Microsoft.CodeAnalysis.CSharp
$refs=[Collections.Generic.List[Microsoft.CodeAnalysis.MetadataReference]]::new()
foreach($f in @("$r\netstandard.dll")+@((Get-ChildItem NAudio*.dll).FullName)+@((Get-ChildItem "$r\System*.dll" -Exclude *.Native.dll).FullName)+@('Dalamud','Dalamud.Bindings.ImGui','FFXIVClientStructs','InteropGenerator.Runtime','Lumina','Lumina.Excel' | ForEach-Object {"$d\$_.dll"})){
try{$refs.Add([Microsoft.CodeAnalysis.MetadataReference]::CreateFromFile($f))}catch{}
}
$tree=[Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText([IO.File]::ReadAllText("$pwd\Motif.cs"))
$timing=[Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText([IO.File]::ReadAllText("$pwd/Core/Timing.cs"))
$o=[Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions]::new([Microsoft.CodeAnalysis.OutputKind]::DynamicallyLinkedLibrary).WithAllowUnsafe($true)
$c=[Microsoft.CodeAnalysis.CSharp.CSharpCompilation]::Create('Motif',[Microsoft.CodeAnalysis.SyntaxTree[]]@($tree,$timing),$refs,$o)
$m=[IO.MemoryStream]::new()
$result=$c.Emit($m)
$result.Diagnostics | Where-Object Severity -eq Error | Select-Object -First 12 | ForEach-Object ToString
if($result.Success){[IO.File]::WriteAllBytes("$pwd\Motif.dll",$m.ToArray());'Built'}else{throw 'Compilation failed'}





