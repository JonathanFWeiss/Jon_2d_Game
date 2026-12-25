# Execute only after Archive checkpoint and after verifying Unity is idle.
$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$utf=[Text.UTF8Encoding]::new($false)
$files=@('Assets/Resources/ConversationCatalog.json','Assets/Scripts/ConversationCatalog.cs','Assets/Scripts/PersistentConversation.cs','Assets/Scripts/StoryJournal.cs','Assets/Scripts/SceneMapSmokeTest.cs','Assets/Scripts/AdventureRegressionSuite.cs','Docs/Audit-FreshSaveProgression.ps1')
$backup='Backups/MillerWrapper-'+(Get-Date -Format 'yyyyMMdd-HHmmss')
if(Test-Path Assets/Scripts/MillerWrapperSmokeTest.cs){throw 'Refuse overwrite of an existing wrapper fixture'}
New-Item -ItemType Directory $backup|Out-Null
Copy-Item $files -Destination $backup
function ReplaceExact($path,$old,$new){
    $p=(Resolve-Path -LiteralPath $path).Path
    $s=[IO.File]::ReadAllText($p)
    if(!$s.Contains($old)){throw "Missing expected anchor in $path"}
    [IO.File]::WriteAllText($p,$s.Replace($old,$new),$utf)
}
$p=(Resolve-Path 'Assets/Resources/ConversationCatalog.json').Path
$s=[IO.File]::ReadAllText($p)
$before=$s|ConvertFrom-Json
$miller=@($before.tracks|Where-Object id -CEQ 'miller-equipment')
$beatText=[IO.File]::ReadAllText((Resolve-Path Docs/MillerWrapperBeat.json.stage)).Trim()
$beat=$beatText|ConvertFrom-Json
if($miller.Count-ne 1-or $miller[0].beats.Count-ne 1-or $miller[0].beats[0].id-ne 'miller-millhand' -or $beat.id-ne 'miller-wrapper' -or $beat.lines.Count-ne 7){throw 'Unexpected old catalog or invalid staged beat'}
$anchor=$s.IndexOf('"id": "miller-equipment"')
$next=$s.IndexOf('"id": "agnes-near-bank"',$anchor)
$at=$s.LastIndexOf(']',$next)
if($anchor-lt 0-or $next-lt 0-or $at-le $anchor){throw 'Cannot identify bounded Miller beat array'}
$changed=$s.Insert($at,","+[Environment]::NewLine+$beatText+[Environment]::NewLine)
$after=$changed|ConvertFrom-Json
if($before.tracks.Count-ne $after.tracks.Count){throw 'Track count changed unexpectedly'}
for($i=0;$i-lt $before.tracks.Count;$i++){
  $b=$before.tracks[$i];$a=$after.tracks[$i]
  if($b.id-ne $a.id){throw 'Track ID changed'}
  if($b.id-eq 'miller-equipment'){
    if($a.beats.Count-ne 2-or ($a.beats[0]|ConvertTo-Json -Depth 30 -Compress)-cne ($b.beats[0]|ConvertTo-Json -Depth 30 -Compress)){throw 'Old equipment changed'}
  }elseif(($a|ConvertTo-Json -Depth 30 -Compress)-cne ($b|ConvertTo-Json -Depth 30 -Compress)){throw "Unrelated track changed: $($b.id)"}
}
[IO.File]::WriteAllText($p,$changed,$utf)
ReplaceExact 'Assets/Scripts/ConversationCatalog.cs' 'public bool skipIfUnavailable;' 'public bool skipIfUnavailable, allowSameVisit;'
ReplaceExact 'Assets/Scripts/PersistentConversation.cs' 'if(activeBeat==null && !completedThisVisit && nextBeat!=null && (pressed||autoStartWhenNear))' 'if(activeBeat==null && CanBegin(nextBeat) && (pressed||(!completedThisVisit&&autoStartWhenNear)))'
ReplaceExact 'Assets/Scripts/PersistentConversation.cs' 'footerLabel.text=completedThisVisit?(!string.IsNullOrEmpty(completionMessage)?completionMessage:"Talk again on a later visit"):nextBeat!=null?"E / north button: talk":"No new conversation yet";' 'nextBeat=ConversationProgress.NextAvailable(track);
            footerLabel.text=completedThisVisit?(!string.IsNullOrEmpty(completionMessage)?completionMessage:CanBegin(nextBeat)?"There is more to discuss.":"Talk again on a later visit")+(CanBegin(nextBeat)?"\nE / north button: continue":""):nextBeat!=null?"E / north button: talk":"No new conversation yet";'
ReplaceExact 'Assets/Scripts/PersistentConversation.cs' '(npc.activeBeat!=null||(!npc.completedThisVisit&&ConversationProgress.NextAvailable(npc.track)!=null)))return true;' '(npc.activeBeat!=null||npc.CanBegin(ConversationProgress.NextAvailable(npc.track))))return true;'
ReplaceExact 'Assets/Scripts/PersistentConversation.cs' 'private bool Visible=>track!=null' 'private bool CanBegin(ConversationBeat beat)=>beat!=null&&(!completedThisVisit||beat.allowSameVisit);
    private bool Visible=>track!=null'
ReplaceExact 'Assets/Scripts/StoryJournal.cs' 'Find the miller and ask about the parcel.")' 'Find the miller and ask about the parcel."),
        new Entry("miller-wrapper-packing","The packing-house fork","First Stack Keep","Bess identifies the wrapper''s two holes as packing-house order marks. The wall was bricked up by her grandmother; when Bess removed a brick, someone on the other side put it back.")'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'new Test("Castle6","Tools/Scene Map/Smoke Test Millhand Progression","MILLHAND PROGRESSION SMOKE TEST",130)' 'new Test("Castle6","Tools/Scene Map/Smoke Test Millhand Progression","MILLHAND PROGRESSION SMOKE TEST",130),
        new Test("Castle3","Tools/Adventure QA/Smoke Test Miller Wrapper","MILLER WRAPPER SMOKE TEST",180)'
ReplaceExact 'Docs/Audit-FreshSaveProgression.ps1' "AddConversation 'Castle6' 'king-contract' 'the-employer'" "AddConversation 'Castle6' 'king-contract' 'the-employer'
AddConversation 'Castle3' 'miller-equipment' 'miller-wrapper' @('conversation:miller-equipment:miller-millhand:complete')"
ReplaceExact 'Docs/Audit-FreshSaveProgression.ps1' "'conversation:king-contract:the-employer:complete')" "'conversation:king-contract:the-employer:complete','story-journal:miller-wrapper-packing','conversation:miller-equipment:miller-wrapper:complete')"
# Preserve the original three navigation assertions and verify any added pages,
# not just a hard-coded wrap after the third page.
ReplaceExact 'Assets/Scripts/SceneMapSmokeTest.cs' 'private static int step;' 'private static int step, remainingEvidencePages;'
ReplaceExact 'Assets/Scripts/SceneMapSmokeTest.cs' 'foreach(var clue in StoryJournal.Entries)StoryJournal.Record(clue.id);' 'foreach(var clue in StoryJournal.Entries)StoryJournal.Record(clue.id);
                    remainingEvidencePages=StoryJournalOverlay.PageCount-3;'
ReplaceExact 'Assets/Scripts/SceneMapSmokeTest.cs' 'var first=document.rootVisualElement.Q<VisualElement>("StoryJournalOverlay");' 'if(remainingEvidencePages>0){
                        int pageIndex=StoryJournalOverlay.PageCount-remainingEvidencePages;
                        var extra=document.rootVisualElement.Q<VisualElement>("StoryJournalOverlay");
                        var expected=StoryJournal.Entries[pageIndex*5];
                        Check(extra!=null&&extra.Q<VisualElement>("clue-"+expected.id)!=null,"Journal controller reaches extra evidence page "+(pageIndex+1));
                        remainingEvidencePages--;InputSystem.QueueStateEvent(gamepad,new GamepadState());InputSystem.Update();step=17;Wait(.25);break;
                    }
                    var first=document.rootVisualElement.Q<VisualElement>("StoryJournalOverlay");'
Copy-Item Docs/MillerWrapperSmokeTest.cs.stage Assets/Scripts/MillerWrapperSmokeTest.cs
Write-Output "Verified prior conversation data unchanged; backed up $backup"

