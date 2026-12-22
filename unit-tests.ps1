# SPDX-License-Identifier: AGPL-3.0-only
param([string]$ResultsDirectory, [switch]$Offline)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
if($ResultsDirectory){
$out=$ResultsDirectory
}else{
$out=if($env:MOTIF_CHECK_ID){"artifacts/release-$env:MOTIF_CHECK_ID/timing"}else{"artifacts/$([guid]::NewGuid())"}
$extra=@()
if($Offline){$extra=@('--no-restore')}
dotnet test Tests/Motif.Tests.csproj -c Release @extra --collect "XPlat Code Coverage" --logger "trx;LogFileName=timing.trx" --results-directory $out
if($LASTEXITCODE){throw 'xUnit run failed'}
}
$trx=Get-Item -LiteralPath (Join-Path $out timing.trx)
# VSTest can copy the same attachment to a second directory for the TRX logger.
$files=@(Get-ChildItem -LiteralPath $out -File -Recurse -Filter coverage.cobertura.xml)
if(!$files.Count){throw 'Missing coverage'}
if(@($files | Get-FileHash | Select-Object -ExpandProperty Hash -Unique).Count -ne 1){throw 'Different coverage reports in one run. Inspect before merging.'}
$xml=$files[0]
$run=[xml](Get-Content $trx.FullName -Raw)
if([int]$run.TestRun.ResultSummary.Counters.passed -lt 1 -or [int]$run.TestRun.ResultSummary.Counters.failed){throw 'No passing tests or failures present'}
$coverage=([xml](Get-Content $xml.FullName -Raw)).coverage
if([int]$coverage.'lines-valid' -lt 1 -or 'Motif.Timing' -notin $coverage.packages.package.name){throw 'Missing timing assembly coverage'}
$summary="Motif.Timing only | $($run.TestRun.ResultSummary.Counters.passed) passed | lines $($coverage.'lines-covered')/$($coverage.'lines-valid') | branches $($coverage.'branches-covered')/$($coverage.'branches-valid')"
$summary
if($env:GITHUB_STEP_SUMMARY){Add-Content $env:GITHUB_STEP_SUMMARY $summary}
# Keep a shareable, path-free summary even if the optional HTML tool is unavailable.
$rows=foreach($class in $coverage.packages.package.classes.class){
 $lines=@($class.lines.line | Where-Object {$_})
 if(!$lines.Count){continue}
 $hits=@($lines | Where-Object {[int]$_.hits -gt 0}).Count
 $label=[Net.WebUtility]::HtmlEncode($class.name)
 "<tr><td>$label</td><td>$hits / $($lines.Count)</td><td>$($class.'branch-rate')</td></tr>"
}
$page=@"
<!doctype html><html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>Motif | Timing coverage</title><style>body{margin:7vh auto;padding:1rem;max-width:54rem;background:#1e1d26;color:#eee;font:1rem/1.6 system-ui}h1{color:#ccb4ff}strong{color:#7be4ce}table{width:100%;text-align:left;border-collapse:collapse}td,th{padding:.7rem;border-bottom:1px solid #50485c;overflow-wrap:anywhere}p{color:#c7bed6}</style>
<strong>MOTIF / ALPHA</strong><h1>Timing coverage</h1><strong>$summary</strong>
<p>Release build &middot; xUnit and Coverlet &middot; Timing.cs only. Branch rates range from 0 to 1. A rate of 1 can also mean a class has no branches.</p>
<table><tr><th>Class</th><th>Lines hit</th><th>Branch rate</th></tr>$($rows -join '')</table>
<p>This report excludes game integration, audio, the relay and the rest of the plugin.</p></html>
"@
$page | Set-Content -LiteralPath (Join-Path $out Motif-Timing-Coverage.html) -Encoding UTF8
if($Offline){return}
dotnet tool restore
if($LASTEXITCODE){throw 'ReportGenerator restore failed'}
$env:DOTNET_ROLL_FORWARD="Major"
dotnet reportgenerator "-reports:$($xml.FullName)" "-targetdir:$out/html" "-reporttypes:Html"
if($LASTEXITCODE){throw 'HTML report failed'}
