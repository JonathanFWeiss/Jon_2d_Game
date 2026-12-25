# After a stable return to Unity Edit Mode, add a resume-only isolated suite.
# Runtime source, existing test conditions and scene assets remain unchanged.
$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$path=(Resolve-Path 'Assets/Scripts/AdventureRegressionSuite.cs').Path
$s=[IO.File]::ReadAllText($path)
function Once([string]$text,[string]$old,[string]$new){if(([regex]::Matches($text,[regex]::Escape($old))).Count-ne 1){throw "Expected one anchor: $old"};$text.Replace($old,$new)}
$s=Once $s 'Get("Mode")=="export"?Export:' 'Get("Mode")=="export"?Export:Get("Mode")=="export-tail"?Export.Skip(8).ToArray():'
$s=Once $s '    [MenuItem("Tools/Adventure QA/Capture Isolated Export Arrivals")]' @'
    [MenuItem("Tools/Adventure QA/Resume Isolated Export Tests at Kit Waited")]
    static void StartExportTail()=>Start("export-tail");
    [MenuItem("Tools/Adventure QA/Capture Isolated Export Arrivals")]
'@
$backup='Backups/ExportTailQA-'+(Get-Date -Format 'yyyyMMdd-HHmmss');New-Item -ItemType Directory -Path $backup|Out-Null
Copy-Item -LiteralPath $path -Destination $backup
[IO.File]::WriteAllText($path,$s,[Text.UTF8Encoding]::new($false))
Write-Output "Export resume-only suite staged into editor code; backup $backup. Run seven cases, starting with Kit Waited."
