$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$root=(Get-Location).Path
$art='Assets/Art/TessStationClerk.png'
$author='Assets/Scripts/NeutralStationHubAuthoring.cs'
$dialogue='Assets/Resources/ConversationCatalog.json'
$baker='Assets/Scripts/RoomMapAtlasBaker.cs'
$audit='Assets/Scripts/RoomGameplayAudit.cs'
if((Test-Path $author) -or (Test-Path $art)){throw 'Hub pilot already installed: inspect before proceeding.'}
$backup=Join-Path $root ('Backups/NeutralStationHubIntegration-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $backup|Out-Null
foreach($p in @($dialogue,$baker,$audit)){Copy-Item -LiteralPath $p -Destination (Join-Path $backup ([IO.Path]::GetFileName($p)))}
$utf8=[Text.UTF8Encoding]::new($false)
$raw=[IO.File]::ReadAllText((Join-Path $root $dialogue));$old=ConvertFrom-Json -InputObject $raw
if($old.tracks.id -contains 'tess-station-clerk'){throw 'Duplicate resident conversation.'}
$track=@{
 id='tess-station-clerk';displayName='Tess';beats=@(
  @{id='waiting-room';lines=@(
   @{id='01';speaker='Tess';text='You can sit up here. Downstairs is for people who are in a hurry to wait.'},
   @{id='02';speaker='Robin';text='Does that happen often?'},
   @{id='03';speaker='Tess';text='Constantly. I have two timetables, a broken clock and a perfectly reliable queue.'},
   @{id='04';speaker='Robin';text='What are they waiting for?'},
   @{id='05';speaker='Tess';text='A train, officially. Some of them would settle for a letter.'},
   @{id='06';speaker='Tess';text="Stay as long as you like. I don't stamp tickets for the waiting room."}
  )},
  @{id='clock-requisition';allowSameVisit=$false;lines=@(
   @{id='01';speaker='Tess';text="I've fixed the clock. It now tells me the wrong time with much greater confidence."},
   @{id='02';speaker='Robin';text='Progress, then.'},
   @{id='03';speaker='Tess';text='Precisely. I have put in a requisition for the correct time.'}
  )}
 )
}
$trackJson=ConvertTo-Json $track -Depth 12
$index=$raw.LastIndexOf(']');if($index -lt 0){throw 'Catalog terminator missing.'}
$new=$raw.Insert($index,",`n    $trackJson`n  ");$parsed=ConvertFrom-Json -InputObject $new
if($parsed.tracks.Count -ne $old.tracks.Count+1){throw 'Catalogue append failed.'}
for($i=0;$i -lt $old.tracks.Count;$i++){if((ConvertTo-Json $old.tracks[$i] -Depth 30 -Compress) -cne (ConvertTo-Json $parsed.tracks[$i] -Depth 30 -Compress)){throw "Existing dialogue changed: $i"}}
$b=[IO.File]::ReadAllText((Join-Path $root $baker));$needle='        foreach(var p in All<RoomEntryPoint>().Where(x=>x.gameObject.activeInHierarchy))Mark(p.transform.position);'
if(!$b.Contains($needle)){throw 'Baker insert location absent.'}
$b=$b.Replace($needle,@'
        foreach(var deck in All<BoxCollider2D>().Where(x=>x.gameObject.activeInHierarchy&&!x.isTrigger&&x.name.StartsWith("Hub deck | ",StringComparison.Ordinal)))
        {
            Vector2 a=deck.transform.TransformPoint(deck.offset+new Vector2(-deck.size.x*.5f,deck.size.y*.5f));
            Vector2 c=deck.transform.TransformPoint(deck.offset+new Vector2(deck.size.x*.5f,deck.size.y*.5f));
            float start=Mathf.Max(min.x+.05f,Mathf.Min(a.x,c.x)),end=Mathf.Min(max.x-.05f,Mathf.Max(a.x,c.x));
            if(end<=start||a.y<min.y||a.y>max.y-1.1f)continue;
            result.ledges.Add(new RoomMapLedge{x1=start,x2=end,y=a.y});
            for(float x=start+.05f;x<=end;x+=2)Mark(new Vector2(x,a.y+1.6f));
            Mark(new Vector2(end-.05f,a.y+1.6f));
        }
        foreach(var p in All<RoomEntryPoint>().Where(x=>x.gameObject.activeInHierarchy))Mark(p.transform.position);
'@)
$a=[IO.File]::ReadAllText((Join-Path $root $audit));$needle2='        float height=camera!=null?camera.orthographicSize*2:11; // 16:9 target viewport'
if(!$a.Contains($needle2)){throw 'Audit insert location absent.'}
$a=$a.Replace($needle2,'        m.runs+=All<BoxCollider2D>().Count(c=>c.gameObject.activeInHierarchy&&!c.isTrigger&&c.name.StartsWith("Hub deck | ",StringComparison.Ordinal));'+"`n"+$needle2)
$chunks=Get-ChildItem Docs -Filter 'TessClerkArt-*.b64'|Sort-Object Name
if($chunks.Count -ne 6){throw 'Incomplete ticket clerk art chunks.'}
$base64=($chunks|ForEach-Object{[IO.File]::ReadAllText($_.FullName).Trim()}) -join ''
if($base64.Length -ne 1517356){throw 'Unexpected image transfer length.'}
$bytes=[Convert]::FromBase64String($base64);if($bytes[0] -ne 137 -or $bytes[1] -ne 80 -or $bytes[2] -ne 78 -or $bytes[3] -ne 71){throw 'Invalid PNG.'}
[IO.File]::WriteAllBytes((Join-Path $root $art),$bytes)
[IO.File]::WriteAllText((Join-Path $root $dialogue),$new,$utf8)
[IO.File]::WriteAllText((Join-Path $root $baker),$b,$utf8)
[IO.File]::WriteAllText((Join-Path $root $audit),$a,$utf8)
Copy-Item -LiteralPath Docs/NeutralStationHubAuthoring.cs.stage -Destination $author
Get-FileHash -LiteralPath $art -Algorithm SHA256
Write-Output "Installed optional Tess dialogue and hub pilot author (not yet applied). Preserved $($old.tracks.Count) prior tracks. Backup $backup."
