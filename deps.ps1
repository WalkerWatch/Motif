Get-ChildItem NAudio*.dll|ForEach-Object {[Reflection.Assembly]::LoadFrom($_.FullName)|Out-Null}
