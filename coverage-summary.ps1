# Produce a path-free gap inventory from a Windows integration run.
param([Parameter(Mandatory)][string]$Report)
$ErrorActionPreference='Stop'
$c=([xml](Get-Content -LiteralPath $Report -Raw)).coverage
$linePercent=(100*[double]$c.'lines-covered'/[double]$c.'lines-valid').ToString('F2')
$branchPercent=(100*[double]$c.'branches-covered'/[double]$c.'branches-valid').ToString('F2')
$gaps=foreach($type in $c.packages.package.classes.class){
 foreach($m in $type.methods.method){
  $lines=@($m.lines.line|Where-Object {$_})
  if(!$lines.Count){continue}
  $miss=@($lines|Where-Object {[int]$_.hits -eq 0})
  $branches=@($lines|Where-Object {$_.'condition-coverage' -and $_.'condition-coverage' -notmatch '^100%'})
  if(!$miss.Count -and !$branches.Count){continue}
  $outcomes=0
  foreach($line in $branches){
   if($line.'condition-coverage' -match '\((\d+)/(\d+)\)'){$outcomes+=([int]$Matches[2]-[int]$Matches[1])}
  }
  [pscustomobject]@{Outcomes=$outcomes;Name=$type.name+'.'+$m.name;File=($type.filename -split '[\\/]')[-1].Replace('Instrumented.cs','Motif.cs');Start=$lines[0].number;Missing=$miss.Count;Branches=$branches.Count;Locations=(@($branches|ForEach-Object {"$($_.number) $($_.'condition-coverage')"}) -join ', ')}
 }
}
# Cobertura can omit branch-only offsets from the line table. Use raw hits
# only after verifying that they reconcile with this run's release metrics.
$json=Join-Path (Split-Path -Parent (Resolve-Path -LiteralPath $Report).Path) 'coverage.json'
if(Test-Path -LiteralPath $json){
 $raw=Get-Content -LiteralPath $json -Raw|ConvertFrom-Json -AsHashtable -Depth 100
 $total=0
 $covered=0
 $details=foreach($module in $raw.Values){
  foreach($document in $module.GetEnumerator()){
   $filename=[IO.Path]::GetFileName($document.Key).Replace('Instrumented.cs','Motif.cs')
   foreach($type in $document.Value.Values){
    foreach($entry in $type.GetEnumerator()){
     $method=$entry.Value
     $total+=$method.Branches.Count
     $unhit=@($method.Branches.Where({$_.Hits -eq 0}))
     $covered+=$method.Branches.Count-$unhit.Count
     $empty=@($method.Lines.GetEnumerator()|Where-Object Value -eq 0)
     if(!$unhit.Count -and !$empty.Count){continue}
     $locations=@(foreach($b in $unhit){"Line $($b.Line), IL $($b.Offset) to $($b.EndOffset), path $($b.Path)"})
     $locations+=@(foreach($line in $empty){"Line $($line.Key) unhit"})
     $start=(@($unhit.Line)+@($empty.Key)|Where-Object {$_}|Measure-Object -Minimum).Minimum
     [pscustomobject]@{Outcomes=$unhit.Count;Name=($entry.Key -split '\(')[0];File=$filename;Start=$start;Missing=$empty.Count;Locations=($locations -join ' | ')}
    }
   }
  }
 }
 if($total -ne [int]$c.'branches-valid' -or $covered -ne [int]$c.'branches-covered'){throw 'Raw coverage and XML totals differ. Use reports from the same run.'}
 $gaps=$details
}
$missingOutcomes=[int]$c.'branches-valid'-[int]$c.'branches-covered'
$detailTotal=[int]($gaps|Measure-Object Outcomes -Sum).Sum
$detailNote=if($missingOutcomes -ne $detailTotal){"<p>The report total counts $missingOutcomes missed outcomes. The method rows account for $detailTotal. The release check uses the overall total from Coverlet.</p>"}else{""}
$rows=foreach($g in $gaps|Sort-Object Missing,Outcomes -Descending){
 $name=[Net.WebUtility]::HtmlEncode($g.Name)
 "<tr><td>$name</td><td><details><summary>$($g.File) $($g.Start)</summary>$([Net.WebUtility]::HtmlEncode($g.Locations))</details></td><td>$($g.Missing)</td><td>$($g.Outcomes)</td></tr>"
}
@"
<!doctype html><html lang="en"><meta charset="utf-8"><title>Motif | Windows integration gaps</title>
<style>summary{cursor:pointer;color:#86ead5}body{max-width:1050px;margin:4% auto;padding:1rem;background:#1e1e29;color:#ececf0;font:16px/1.55 system-ui}h1{color:#cfaaff}b{color:#86ead5}button{padding:.6rem 1rem;background:#cfaaff;color:#20192c;border:none;border-radius:.45rem;font:inherit;cursor:pointer}table,input{font:inherit;width:100%;text-align:left}input{padding:.6rem;box-sizing:border-box}th,td{padding:.45rem;border-bottom:1px solid #403e54;overflow-wrap:anywhere}th{position:sticky;top:0;background:#383449}td:first-child{max-width:24rem}</style>
<b>MOTIF / ALPHA</b><h1>Windows integration coverage</h1>
<p><b>$linePercent% &nbsp; $($c.'lines-covered') / $($c.'lines-valid') lines</b> &nbsp; $branchPercent% &nbsp; $($c.'branches-covered') / $($c.'branches-valid') branches</p>
<p>Remaining for the default release check &nbsp; $([int]$c.'lines-valid'-[int]$c.'lines-covered') lines and $([int]$c.'branches-valid'-[int]$c.'branches-covered') branch outcomes.</p>
<p>Includes the shared timing file. Measured with simulated game interactions and a real local relay. The harness is excluded. The test build uses simulated emote rows, animation slots, pose and playback hooks, and simulated file dialogs. File protection tests simulate the Windows reparse-point flag on temporary files. Real junction behavior still needs verification. The actual operating system picker and live game services need separate checks. Editor tests send mouse events to ImGui controls using their recorded positions. Live game behavior still needs verification.</p>
$detailNote
<p>Search by class or method. Expand a location to see the branch lines and their covered outcomes. The summary shows the first measured line. The final column counts untested branch outcomes. Use the sort buttons to prioritize the next pass. Generated methods may overlap.</p>
<input aria-label="Filter methods" placeholder="Find a method, e.g. WatchTick" oninput="for(const row of document.querySelectorAll('tbody tr'))row.hidden=!row.textContent.toLowerCase().includes(this.value.toLowerCase())">
<p><button onclick="rank(2)">Most unhit lines</button> <button onclick="rank(3)">Most missed branches</button></p>
<script>function rank(i){const b=document.querySelector('tbody');b.append(...Array.from(b.rows).sort((a,c)=>Number(c.cells[i].textContent)-Number(a.cells[i].textContent)))}</script>
<table><thead><tr><th>Method</th><th>Location</th><th>Unhit lines</th><th>Missed branches</th></tr></thead><tbody>
$($rows -join "`n")
</tbody></table></html>
"@|Set-Content -Encoding utf8 "$PSScriptRoot/Motif-Coverage-Gaps.html"