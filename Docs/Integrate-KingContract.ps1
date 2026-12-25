# Run only after the Yeast regional checkpoint is verified and Unity is in Edit Mode.
# Back up the catalog, runtime journal/conversation, Garrison scene, audit and Pip fixture before running.
$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
function ReplaceExact($path,$old,$new){
    $p=(Resolve-Path -LiteralPath $path).Path
    $s=[IO.File]::ReadAllText($p)
    if(!$s.Contains($old)){throw "Missing expected anchor in $path"}
    [IO.File]::WriteAllText($p,$s.Replace($old,$new))
}
$p=(Resolve-Path 'Assets/Resources/ConversationCatalog.json').Path
$s=[IO.File]::ReadAllText($p);$source=$s|ConvertFrom-Json
$trackText=[IO.File]::ReadAllText((Resolve-Path 'Docs/KingContractTrack.json.stage')).Trim()
$track=$trackText|ConvertFrom-Json
if($track.id-ne 'king-contract' -or $track.beats[0].lines.Count-ne 23 -or @($source.tracks|Where id -eq 'king-contract').Count-ne 0){throw 'New contract track invalid or already present'}
$at=$s.LastIndexOf(']');if($at-lt 0){throw 'Missing catalog tracks array'}
$s=$s.Insert($at,",`r`n"+$trackText+"`r`n");$result=$s|ConvertFrom-Json
if($result.tracks.Count-ne $source.tracks.Count+1){throw 'Catalog append validation failed'}
[IO.File]::WriteAllText($p,$s)
ReplaceExact 'Assets/Scripts/ConversationCatalog.cs' 'grantItem, grantFlag, grantMessage;' 'grantItem, grantFlag, grantMessage, grantClue;'
ReplaceExact 'Assets/Scripts/ConversationCatalog.cs' 'if(!string.IsNullOrWhiteSpace(beat.grantFlag))PlayerData.MarkDiscoverableVisibilityTriggered(beat.grantFlag);' ('if(!string.IsNullOrWhiteSpace(beat.grantFlag))PlayerData.MarkDiscoverableVisibilityTriggered(beat.grantFlag);'+"`r`n            "+'if(!string.IsNullOrWhiteSpace(beat.grantClue))StoryJournal.Record(beat.grantClue);')
ReplaceExact 'Assets/Scripts/StoryJournal.cs' '"The emergency bell stopped the sorting belts. A living worker was trapped in an incoming hamper.")' ('"The emergency bell stopped the sorting belts. A living worker was trapped in an incoming hamper."),'+"`r`n        "+'new Entry("king-contract-letter", "A familiar hand", "Donut Garrison", "Pip found wrapping paper at the East Mill in Robin''s mother''s handwriting: FOR THE LITTLE ONES. CUT LENGTHWAYS. The King wants Mistress Bess and her workers home. Find the miller and ask about the parcel.")')
ReplaceExact 'Assets/Scripts/PipConversationSmokeTest.cs' 'Pip()=>UnityEngine.Object.FindAnyObjectByType<PersistentConversation>();' 'Pip()=>GameObject.Find("Pip the archer")?.GetComponent<PersistentConversation>();'
ReplaceExact 'Assets/Scripts/CastleOpeningAuthoring.cs' 'Reach the Donut garrison\nMove: A / D or left stick' 'Find Pip in the Donut Garrison.\nMove: A / D or left stick'
ReplaceExact 'Assets/Scripts/CastleOpeningAuthoring.cs' 'A safe haven behind the lines</size>' 'Pip and the King are east.</size>'
ReplaceExact 'Docs/Audit-FreshSaveProgression.ps1' 'if ($b.grantFlag) { AddRule $scene $b.grantFlag @($complete) ''Flag from conversation'' }' ('if ($b.grantFlag) { AddRule $scene $b.grantFlag @($complete) ''Flag from conversation'' }' + "`r`n    " + 'if ($b.grantClue) { AddRule $scene "story-journal:$($b.grantClue)" @($complete) "Evidence from conversation" }')
ReplaceExact 'Docs/Audit-FreshSaveProgression.ps1' "AddConversation 'Castle3' 'miller-equipment' 'miller-millhand'" ("AddConversation 'Castle3' 'miller-equipment' 'miller-millhand'" + "`r`n" + "AddConversation 'Castle6' 'king-contract' 'the-employer'")
ReplaceExact 'Docs/Audit-FreshSaveProgression.ps1' "@('HarvestSwitchyardHighRail','HarvestSwitchyardReturn','YeastCarouselReturn')" "@('HarvestSwitchyardHighRail','HarvestSwitchyardReturn','YeastCarouselReturn','king-contract-signed','story-journal:king-contract-letter','conversation:king-contract:the-employer:complete')"
