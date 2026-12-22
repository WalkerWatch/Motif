# These literal substitutions instrument a temporary copy. Update them when renaming the matching methods.
. .\deps.ps1
$ErrorActionPreference='Stop'
$s=(Get-Content Motif.cs -Raw).Replace(' void Panel()', (Get-Content harness.txt -Raw)+' void Panel()')
$s.Replace("void WritePose(Bridge b,int goal){","void WritePose(Bridge b,int goal){if(testPose!=null){testPose(goal);b.Last=goal;return;}").Replace("picker.Draw();","").Replace("float target=run.Speed.Value(head);","float target=run.Speed.Value(head);if(testRateOutput!=null){testRateOutput(target);return;}").Replace("speedEdit=false;PreviewSet(from);if(hearing)sequence=plan;","speedEdit=false;if(PairMode)hearing=true;else PreviewSet(from);if(hearing)sequence=plan;")|Set-Content Smoke.cs
$build=(Get-Content build.ps1 -Raw).Replace('Motif.cs','Smoke.cs').Replace('Motif.dll','Smoke633.dll').Replace("'Motif'","'Smoke'").Replace("'Lumina.Excel'","'Lumina.Excel','HexaGen.Runtime'")
& ([scriptblock]::Create($build))
$d="$env:APPDATA\XIVLauncher\addon\Hooks\dev"
foreach($name in 'Lumina','Lumina.Excel','InteropGenerator.Runtime','FFXIVClientStructs','HexaGen.Runtime','Dalamud.Bindings.ImGui','Dalamud'){[Reflection.Assembly]::LoadFrom("$d\$name.dll")|Out-Null}
[Reflection.Assembly]::LoadFrom("$pwd\Smoke633.dll")|Out-Null
foreach($test in 'Expanded','SlotTests','PairTests'){[Motif.Plugin]::$test((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)}
[Motif.Plugin]::TestSequence()























[Motif.Plugin]::Mixed((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
[Motif.Plugin]::Recovery664()
[Motif.Plugin]::Timing64()
[Motif.Plugin]::KeysTest()
[Motif.Plugin]::SetTests((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
[Motif.Plugin]::Choreo670((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
[Motif.Plugin]::EditorSmoke($d,(New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
[Motif.Plugin]::TrimSelection((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
[Motif.Plugin]::Range673((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
[Motif.Plugin]::Formats674()
[Motif.Plugin]::Expanded675()
[Motif.Plugin]::Pose676($d,(New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
[Motif.Plugin]::Mini677((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
[Motif.Plugin]::Length678((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
[Motif.Plugin]::Usability679((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
foreach($name in "TreeTest26","LibraryTests"){[Motif.Plugin]::$name((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)}
[Motif.Plugin]::Test6710((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
[Motif.Plugin]::Test6711((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
[Motif.Plugin]::Layout680((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
[Motif.Plugin]::Demo682((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
[Motif.Plugin]::Mini684((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
[Motif.Plugin]::Mini685((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
[Motif.Plugin]::Startup686((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
[Motif.Plugin]::Audio687((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
[Motif.Plugin]::Timing712((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
[Motif.Plugin]::Sync700()
[Motif.Plugin]::Calendar690((New-Item -ItemType Directory -Path ([guid]::NewGuid().ToString())).FullName)
