# SPDX-License-Identifier: AGPL-3.0-only
# Rebuild from the Markdown in this checkout. No remote scripts or assets.
$ErrorActionPreference='Stop'
$body=(ConvertFrom-Markdown -Path "$PSScriptRoot/Motif-Wiki.md").Html
$heads=[regex]::Matches($body,'<h2 id="([^"]+)">(.+?)</h2>')
$nav=for($i=0;$i -lt $heads.Count;$i++){
 '<a href="#{0}"><small>{1:00}</small>{2}</a>' -f $heads[$i].Groups[1].Value,($i+1),$heads[$i].Groups[2].Value
}
if(!$nav){throw 'Missing chapter titles'}
$body=$body.Replace('<h2 ', '</section><section><h2 ').Replace('<table>','<div class="table"><table>').Replace('</table>','</table></div>')
$html=[IO.File]::ReadAllText("$PSScriptRoot/wiki-template.html").Replace('%%NAV%%',($nav -join "`n")).Replace('%%BODY%%',$body)
$ids=[regex]::Matches($html,' id="([^"]+)"')|ForEach-Object {$_.Groups[1].Value}
if(($ids|Sort-Object -Unique).Count -ne $ids.Count){throw 'Duplicate anchor'}
foreach($link in [regex]::Matches($html,'href="#([^"]+)"')){
 if($link.Groups[1].Value -cnotin $ids){throw "Missing target $link"}
}
[IO.File]::WriteAllText("$PSScriptRoot/Motif-Wiki.html",$html)
Write-Host "$($nav.Count) chapters, $($ids.Count) anchors"