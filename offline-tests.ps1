# SPDX-License-Identifier: AGPL-3.0-only
# Only supports equality facts. No xUnit discovery or coverage collection.
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$core=Get-Content Core/Timing.cs -Raw
$tests=Get-Content Tests/TimingTests.cs -Raw
$cases=[regex]::Matches($tests,'\[Fact\]\s+public void (\w+)\(\) => (?:Equal|True|False)\(')
if(!$cases.Count -or $cases.Count -ne ([regex]::Matches($tests,'\[Fact\]')).Count){throw 'Unsupported test shape. Use dotnet test.'}
$tests=$tests.Substring($tests.IndexOf('namespace Motif.Tests')).Replace('[Fact]','').Replace('=> True(', '=> Equal(true, ').Replace('=> False(', '=> Equal(false, ').Replace('namespace Motif.Tests;','namespace Motif.Tests { using static Motif.Plugin;')
$helper='private static void Equal<T>(T expected,T actual){if(!object.Equals(expected,actual)) throw new Exception($"Expected {expected}, got {actual}");}'
$src=$core.Replace('namespace Motif;', 'namespace Motif {')+"}"+$tests.TrimEnd().TrimEnd('}')+$helper+"} }"
Add-Type -TypeDefinition $src
$suite=[Motif.Tests.TimingTests]::new()
foreach($case in $cases){$name=$case.Groups[1].Value;$suite.$name();"PASS $name"}
"$($cases.Count) offline equality cases passed"
