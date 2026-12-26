$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$root=(Get-Location).Path;$catalog='Assets/Resources/ConversationCatalog.json'
$batch2='Assets/Art/HubResidentsBatch2.png';$batch3='Assets/Art/HubResidentsBatch3.png'
if((Test-Path $batch2) -or (Test-Path $batch3)){throw 'Remaining sheets already imported; inspect existing project.'}
$source2='Docs/HubResidentsBatch2.png.stage';$source3='Docs/HubResidentsBatch3.png.stage'
if((Get-FileHash $source2 -Algorithm SHA256).Hash -ne 'D627007391413DDB44CF2C8096503341A8EE270E66DD3872EA68B1C804CA984A' -or (Get-FileHash $source3 -Algorithm SHA256).Hash -ne '0D166C861F1B5CBDB7FE4AAEA254E78438A853802D5155B382524B718279037A'){throw 'Original sheet hash mismatch.'}
$raw=[IO.File]::ReadAllText((Join-Path $root $catalog));$existing=ConvertFrom-Json $raw
$defs=@(
 @{name='Sedge';id='sedge-airmail-stitcher';head='Dispatch Landing';batch=2;beats=@('the-blue-bag','one-object')},
 @{name='Hollis';id='hollis-lookout';head='Watch Post';batch=2;beats=@('the-scarf','a-friend')},
 @{name='Nib';id='nib-inspection-clerk';head='Harvestworks Inspection Office';batch=2;beats=@('wobbly-chair','no-irregularity')},
 @{name='Rollin';id='rollin-maintenance-porter';head='Harvestworks Service Outlet';batch=2;beats=@('the-clean-line','stopped-raining')},
 @{name='Tally';id='tally-cargo-clerk';head='Harvestworks Freight Junction';batch=3;beats=@('correct-number','new-column')},
 @{name='Mneme';id='mneme-forgotten-shelves';head='Waffle Archive Erased Annex';batch=3;beats=@('dust-index','a-name')},
 @{name='Parch';id='parch-student-reader';head="Quill's Reading Court";batch=3;beats=@('the-preface','good-parts')},
 @{name='Vera';id='vera-relief-volunteer';head='Export Gate Yard';batch=3;beats=@('blankets','good-work')}
)
$tracks=@();foreach($d in $defs){
 if($existing.tracks.id -contains $d.id){throw "Duplicate resident track $($d.id)"}
 $draft=Get-Content -LiteralPath ('Docs/HUB_RESIDENTS_BATCH_'+$d.batch+'.md') -Raw
 $section=[regex]::Match($draft,'(?ms)^## '+[regex]::Escape($d.head)+'[^\r\n]*\r?\n(?<body>.*?)(?=^## |\z)').Groups['body'].Value
 $first=[regex]::Match($section,'(?ms)^First encounter:\s*(?<lines>.*?)(?=^Later visit:)').Groups['lines'].Value
 $later=[regex]::Match($section,'(?ms)^Later visit:\s*(?<lines>.*)\z').Groups['lines'].Value
 $beats=@();for($i=0;$i -lt 2;$i++){
  $body=@($first,$later)[$i];$lines=@();$j=0
  foreach($m in [regex]::Matches($body,'(?m)^- ([A-Z]+): ([^\r\n]+)')){$j++;$speaker=if($m.Groups[1].Value -eq 'ROBIN'){'Robin'}else{$d.name};$lines+=@{id=('{0:D2}' -f $j);speaker=$speaker;text=$m.Groups[2].Value}}
  if($lines.Count -lt 3){throw "Missing dialogue for $($d.name)"};$beats+=@{id=$d.beats[$i];allowSameVisit=$false;lines=$lines}
 }
 $tracks+=@{id=$d.id;displayName=$d.name;beats=$beats}
}
$index=$raw.LastIndexOf(']');if($index -lt 0){throw 'Bad catalog terminator.'}
$append=($tracks | ForEach-Object {ConvertTo-Json $_ -Depth 12}) -join ",`n";$new=$raw.Insert($index,",`n$append`n  ");$parsed=ConvertFrom-Json $new
if($parsed.tracks.Count -ne $existing.tracks.Count+8){throw 'Expected eight new resident tracks.'}
for($i=0;$i -lt $existing.tracks.Count;$i++){if((ConvertTo-Json $existing.tracks[$i] -Depth 30 -Compress) -cne (ConvertTo-Json $parsed.tracks[$i] -Depth 30 -Compress)){throw "Existing dialogue changed at $i"}}
$backup=Join-Path $root ('Backups/HubResidentsRemaining-'+(Get-Date -Format 'yyyyMMdd-HHmmss'));New-Item -ItemType Directory -Path $backup|Out-Null;Copy-Item -LiteralPath $catalog -Destination (Join-Path $backup 'ConversationCatalog.json');[IO.File]::WriteAllText((Join-Path $root $catalog),$new,[Text.UTF8Encoding]::new($false));Copy-Item -LiteralPath $source2 -Destination $batch2;Copy-Item -LiteralPath $source3 -Destination $batch3
Write-Output "Staged eight original resident tracks and both sheets; original $($existing.tracks.Count) tracks preserved. Backup $backup. Actual Unity sprite slicing and room authoring still required."
