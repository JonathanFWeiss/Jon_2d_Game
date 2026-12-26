$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$root=(Get-Location).Path;$catalog='Assets/Resources/ConversationCatalog.json';$art='Assets/Art/HubResidentsBatch1.png'
if(Test-Path $art){throw 'Four-resident sheet already present; inspect current import.'}
$source='Docs/HubResidentsBatch1.png.stage';$hash=(Get-FileHash -LiteralPath $source -Algorithm SHA256).Hash
if($hash -ne '58598AEA6134F92A3C8212F8AA381FFF98AE18674DCA16DF987506D47FA87A56'){throw 'Unexpected original sheet pixels.'}
$raw=[IO.File]::ReadAllText((Join-Path $root $catalog));$existing=ConvertFrom-Json $raw
$draft=Get-Content -LiteralPath Docs/HUB_RESIDENTS_BATCH_1.md -Raw
$defs=@(@{name='Darna';id='darna-uniform-mender';head='Donut Garrison';beats=@('the-blue-tin','wrong-sized-sole')},@{name='Fenn';id='fenn-millwright';head='Mill Annex';beats=@('the-bearing','straightedge')},@{name='Rill';id='rill-valve-attendant';head='Syrupworks Service Tunnel';beats=@('valve-fifteen','tuesday-diagram')},@{name='Oma';id='oma-oven-keeper';head='Yeast Rest Oven';beats=@('sit-briefly','lost-scarf')})
$tracks=@();foreach($d in $defs){
 if($existing.tracks.id -contains $d.id){throw "Duplicate hub track $($d.id)"}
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
$index=$raw.LastIndexOf(']');if($index -lt 0){throw 'Bad existing catalog.'}
$append=($tracks | ForEach-Object {ConvertTo-Json $_ -Depth 12}) -join ",`n";$new=$raw.Insert($index,",`n$append`n  ");$parsed=ConvertFrom-Json $new
if($parsed.tracks.Count -ne $existing.tracks.Count+4){throw 'Track append count mismatch.'}
for($i=0;$i -lt $existing.tracks.Count;$i++){if((ConvertTo-Json $existing.tracks[$i] -Depth 30 -Compress) -cne (ConvertTo-Json $parsed.tracks[$i] -Depth 30 -Compress)){throw "Original script track changed: $i"}}
$backup=Join-Path $root ('Backups/HubResidentsBatch1-'+(Get-Date -Format 'yyyyMMdd-HHmmss'));New-Item -ItemType Directory -Path $backup|Out-Null;Copy-Item -LiteralPath $catalog -Destination (Join-Path $backup 'ConversationCatalog.json')
[IO.File]::WriteAllText((Join-Path $root $catalog),$new,[Text.UTF8Encoding]::new($false))
Copy-Item -LiteralPath $source -Destination $art
Copy-Item -LiteralPath Docs/HubResidentSpriteAuthoring.cs.stage -Destination Assets/Scripts/HubResidentSpriteAuthoring.cs
Copy-Item -LiteralPath Docs/PeacefulHubSurvey.cs.stage -Destination Assets/Scripts/PeacefulHubSurvey.cs
Write-Output "Installed exactly four original dialogue tracks and sprite sheet; previous $($existing.tracks.Count) tracks unchanged; survey and slice commands pending. Backup: $backup"
