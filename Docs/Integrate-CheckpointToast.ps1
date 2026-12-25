# Cosmetic shared toast polish only, after current regional suite returns to Edit Mode.
$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$files=@('Assets/Scripts/Checkpoint.cs','Assets/Scripts/AdventureRegressionSuite.cs')
$backup='Backups/CheckpointToast-'+(Get-Date -Format 'yyyyMMdd-HHmmss')
if(Test-Path Assets/Scripts/CheckpointToastSmokeTest.cs){throw 'Refuse to overwrite prior test'}
New-Item -ItemType Directory $backup|Out-Null
Copy-Item $files -Destination $backup
$utf=[Text.UTF8Encoding]::new($false)
function ReplaceExact($p,$old,$new){$path=(Resolve-Path -LiteralPath $p).Path;$s=[IO.File]::ReadAllText($path);if(([regex]::Matches($s,[regex]::Escape($old))).Count-ne 1){throw "Expected unique anchor $p"};[IO.File]::WriteAllText($path,$s.Replace($old,$new),$utf)}
# Replace individual exact lines without assuming CRLF or LF.
ReplaceExact 'Assets/Scripts/Checkpoint.cs' 'checkpointMessage.style.top = 48f;' 'checkpointMessage.style.bottom = 26f;'
ReplaceExact 'Assets/Scripts/Checkpoint.cs' 'checkpointMessage.style.left = 0f;' 'checkpointMessage.style.maxWidth = Length.Percent(44);'
ReplaceExact 'Assets/Scripts/Checkpoint.cs' 'checkpointMessage.style.right = 0f;' 'checkpointMessage.style.right = 22f;'
ReplaceExact 'Assets/Scripts/Checkpoint.cs' 'checkpointMessage.style.marginLeft = StyleKeyword.Auto;' 'checkpointMessage.style.width = StyleKeyword.Auto;'
ReplaceExact 'Assets/Scripts/Checkpoint.cs' 'checkpointMessage.style.marginRight = StyleKeyword.Auto;' 'checkpointMessage.style.borderLeftWidth = 3f;'
ReplaceExact 'Assets/Scripts/Checkpoint.cs' 'checkpointMessage.style.fontSize = 22f;' 'checkpointMessage.style.fontSize = 18f;'
ReplaceExact 'Assets/Scripts/Checkpoint.cs' 'checkpointMessage.style.alignSelf = Align.Center;' 'checkpointMessage.style.borderLeftColor = restoreHealthOnActivate ? new Color(.94f,.71f,.34f) : new Color(.47f,.76f,.81f);'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'static readonly Test[] Core={' 'static readonly Test[] CheckpointToast={new Test("GarrisonQuietAcre","Tools/Adventure QA/Smoke Test Compact Checkpoint Toast","CHECKPOINT TOAST SMOKE TEST",35)};
    static readonly Test[] Core={'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'Get("Mode")=="recent"?Recent:' 'Get("Mode")=="checkpoint-toast"?CheckpointToast:Get("Mode")=="recent"?Recent:'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' '[MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]' '[MenuItem("Tools/Adventure QA/Run Isolated Checkpoint Toast Regression")]
    static void StartCheckpointToast()=>Start("checkpoint-toast");
    [MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]'
Copy-Item Docs/CheckpointToastSmokeTest.cs.stage Assets/Scripts/CheckpointToastSmokeTest.cs
Write-Output "Compact lower-right checkpoint notification and isolated test imported; backup $backup. All save/checkpoint mechanics unchanged."
