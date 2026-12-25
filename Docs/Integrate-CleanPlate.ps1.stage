# Original Draft 3 optional story follow-up; execute in clean Edit Mode only.
$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$utf=[Text.UTF8Encoding]::new($false)
$files=@('Assets/Resources/ConversationCatalog.json','Assets/Scripts/StoryJournal.cs','Assets/Scripts/AdventureRegressionSuite.cs','Docs/Audit-FreshSaveProgression.ps1','Assets/Scenes/Castle6.unity','Assets/Scenes/GarrisonQuietAcre.unity')
$backup='Backups/CleanPlate-'+(Get-Date -Format 'yyyyMMdd-HHmmss')
$art=@(
 @{prefix='CleanPlateCollectorArt';count=4;length=980736;hash='B49DB3D2922462B7B5471BC2A225E9FCF61B22786851D7603EBEE2D45B13CF33';path='Assets/Art/CleanPlateCollector.png'},
 @{prefix='CleanPlateCartArt';count=7;length=1966652;hash='F42CBC1443A1BC61DA2EA922CE6CA2BBE870998946A10033E26332679EF16D31';path='Assets/Art/CleanPlateCart.png'},
 @{prefix='CleanPlateRingArt';count=6;length=1665572;hash='FC4E99C47C33B8C16BB82E971A28790B068B82743151351E13A06FF351435D66';path='Assets/Art/CleanPlateRing.png'}
)
$scripts=@('CleanPlateScene','KingSecondWageReveal','CleanPlateAuthoring','CleanPlateSmokeTest')
foreach($f in $scripts){if(Test-Path "Assets/Scripts/$f.cs"){throw "Do not overwrite $f"}}
foreach($a in $art){
 if(Test-Path -LiteralPath $a.path){throw "Original already present: $($a.path)"}
 $parts=@(Get-ChildItem ("Docs/"+$a.prefix+"-*.b64")|Sort Name);if($parts.Count-ne $a.count){throw "Wrong part count $($a.prefix)"}
 $b64=($parts|%{[IO.File]::ReadAllText($_.FullName).Trim()})-join '';if($b64.Length-ne $a.length){throw "Wrong encoded length $($a.prefix)"}
 $bytes=[Convert]::FromBase64String($b64);$sha=[BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash($bytes)).Replace('-','');if($sha-ne $a.hash){throw "Wrong image hash $($a.prefix)"};$a.bytes=$bytes
}
$path=(Resolve-Path Assets/Resources/ConversationCatalog.json).Path;$s=[IO.File]::ReadAllText($path);$prior=$s|ConvertFrom-Json
$collector=[IO.File]::ReadAllText((Resolve-Path Docs/CleanPlateTrack.json.stage)).Trim();$newTrack=$collector|ConvertFrom-Json
$wage=[IO.File]::ReadAllText((Resolve-Path Docs/KingSecondWageBeat.json.stage)).Trim();$newBeat=$wage|ConvertFrom-Json
if($newTrack.id-ne 'quiet-acre-collector'-or $newTrack.beats[0].lines.Count-ne 10-or $newBeat.id-ne 'the-second-wage'-or $newBeat.lines.Count-ne 16){throw 'Unexpected staged dialogue'}
$king=@($prior.tracks|Where id -eq 'king-contract');if($king.Count-ne 1-or $king[0].beats.Count-ne 1-or $king[0].beats[0].id-ne 'the-employer'-or @($prior.tracks|Where id -eq 'quiet-acre-collector').Count-ne 0){throw 'Unexpected old conversation catalog'}
$anchor='"grantClue": "king-contract-letter"';if(([regex]::Matches($s,[regex]::Escape($anchor))).Count-ne 1){throw 'Expected unique old King clue'}
$end=$s.IndexOf(']',$s.IndexOf($anchor));if($end-lt 0){throw 'Could not locate the King beat list'}
$changed=$s.Insert($end,","+[Environment]::NewLine+$wage+[Environment]::NewLine)
$changed=$changed.Insert($changed.LastIndexOf(']'),","+[Environment]::NewLine+$collector+[Environment]::NewLine)
$after=$changed|ConvertFrom-Json
if($after.tracks.Count-ne $prior.tracks.Count+1){throw 'Unexpected track count'}
for($i=0;$i-lt $prior.tracks.Count;$i++){
 if($prior.tracks[$i].id-eq 'king-contract'){
  if($after.tracks[$i].beats.Count-ne 2-or ($prior.tracks[$i].beats[0]|ConvertTo-Json -Depth 30 -Compress)-cne ($after.tracks[$i].beats[0]|ConvertTo-Json -Depth 30 -Compress)){throw 'Original employer beat changed'}
 }elseif(($prior.tracks[$i]|ConvertTo-Json -Depth 30 -Compress)-cne ($after.tracks[$i]|ConvertTo-Json -Depth 30 -Compress)){throw "Prior track changed: $($prior.tracks[$i].id)"}
}
if($after.tracks[-1].id-ne 'quiet-acre-collector'){throw 'Collector track not appended'}
New-Item -ItemType Directory $backup|Out-Null;Copy-Item $files -Destination $backup
function ReplaceExact($p,$old,$new){$file=(Resolve-Path -LiteralPath $p).Path;$t=[IO.File]::ReadAllText($file);if(([regex]::Matches($t,[regex]::Escape($old))).Count-ne 1){throw "Expected unique anchor $p"};[IO.File]::WriteAllText($file,$t.Replace($old,$new),$utf)}
[IO.File]::WriteAllText($path,$changed,$utf)
ReplaceExact 'Assets/Scripts/StoryJournal.cs' 'There is no trace of the soldier at the end of it.")' 'There is no trace of the soldier at the end of it."),
        new Entry("clean-plate-under-road","A clean plate","Quiet Acre","An anonymous Collector recognized the tune Robin remembers from his mother. The white-covered cart disappeared beneath the road, leaving a brass pull ring."),
        new Entry("julian-grave-warrant","Julian","Donut Garrison","The King paid upkeep for Julian''s grave for nine years; it has become a tennis court. He signed a warrant authorizing Robin to open one grave and asked him to keep looking for his boy.")'
ReplaceExact 'Docs/Audit-FreshSaveProgression.ps1' "AddConversation 'GarrisonQuietAcre' 'pip-quiet-acre' 'the-quiet-acre'" "AddConversation 'GarrisonQuietAcre' 'pip-quiet-acre' 'the-quiet-acre'
AddConversation 'GarrisonQuietAcre' 'quiet-acre-collector' 'a-clean-plate'
AddConversation 'Castle6' 'king-contract' 'the-second-wage' @('conversation:king-contract:the-employer:complete')
RequireComponent 'GarrisonQuietAcre' 'CleanPlateScene'
RequireComponent 'Castle6' 'KingSecondWageReveal'
RequireMarker 'Castle6' 'value: king-second-wage-coins'"
ReplaceExact 'Docs/Audit-FreshSaveProgression.ps1' "'story-journal:quiet-acre-missing-fallen'" "'story-journal:quiet-acre-missing-fallen','conversation:quiet-acre-collector:a-clean-plate:complete','clean-plate-road-seen','story-journal:clean-plate-under-road','conversation:king-contract:the-second-wage:complete','king-second-wage','JulianGraveWarrant','story-journal:julian-grave-warrant'"
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'static readonly Test[] QuietAcre={' 'static readonly Test[] CleanPlate={
        new Test("GarrisonQuietAcre","Tools/Adventure QA/Smoke Test Clean Plate Conversation","CLEAN PLATE COLLECTOR SMOKE TEST",240),
        new Test("Castle6","Tools/Adventure QA/Smoke Test King Second Wage","CLEAN PLATE SECOND WAGE SMOKE TEST",240)
    };
    static readonly Test[] QuietAcre={'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'Get("Mode")=="quiet-acre"?QuietAcre:' 'Get("Mode")=="clean-plate"?CleanPlate:Get("Mode")=="quiet-acre"?QuietAcre:'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' '[MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]' '[MenuItem("Tools/Adventure QA/Run Isolated Clean Plate Regression Suite")]
    static void StartCleanPlate()=>Start("clean-plate");
    [MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]'
foreach($a in $art){[IO.File]::WriteAllBytes((Join-Path (Get-Location) $a.path),$a.bytes)}
foreach($f in $scripts){Copy-Item ("Docs/$f.cs.stage") ("Assets/Scripts/$f.cs")}
Write-Output "Original Clean Plate and Second Wage assets/track/authoring imported, prior dialogue unchanged: backup $backup."
