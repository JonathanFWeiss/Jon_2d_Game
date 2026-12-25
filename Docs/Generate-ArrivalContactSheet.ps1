param([Parameter(Mandatory=$true)][string]$ArrivalFolder)
$ErrorActionPreference='Stop'
$root=(Resolve-Path -LiteralPath $PSScriptRoot).Path
$folder=(Resolve-Path -LiteralPath $ArrivalFolder).Path
if(!$folder.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or (Split-Path -Leaf $folder) -notmatch '^ArrivalQA-[A-Za-z0-9-]+$'){throw 'Choose an existing ArrivalQA folder under Docs.'}
$pngs=@(Get-ChildItem -LiteralPath $folder -File -Filter '*.png'|Sort-Object Name)
if($pngs.Count -eq 0){throw 'No arrival screenshots found.'}
$metadata=@(Get-ChildItem -LiteralPath $folder -File -Filter '*.txt');$missing=@($metadata|Where-Object{! (Test-Path -LiteralPath (Join-Path $folder ($_.BaseName+'.png')))})
function HtmlEscape([string]$s){[Net.WebUtility]::HtmlEncode($s)}
$cards=[Text.StringBuilder]::new();$flaggedCount=0;$missingMetadata=0
foreach($png in $pngs){
    $name=$png.BaseName;if($name -cnotmatch '^[A-Za-z0-9_-]+$'){throw "Unexpected screenshot name: $name"}
    $m=Join-Path $folder ($name+'.txt');$lines=if(Test-Path -LiteralPath $m){[IO.File]::ReadAllText($m)}else{$missingMetadata++;'Metadata missing; inspect capture separately.'}
    $flags=[Collections.Generic.List[string]]::new()
    if($lines -match 'Metadata missing'){$flags.Add('Missing metadata')}
    else{
        if($lines -match 'Grounded: False Swimming: False'){$flags.Add('Airborne arrival')}
        $hp=[regex]::Match($lines,'HP:\s*(\d+)/(\d+)');if(!$hp.Success){$flags.Add('Missing HP')}elseif([int]$hp.Groups[1].Value -lt [int]$hp.Groups[2].Value){$flags.Add('Damage on arrival')}
        $vp=[regex]::Match($lines,'Camera viewport:\s*\((-?\d+(?:\.\d+)?),\s*(-?\d+(?:\.\d+)?),\s*(-?\d+(?:\.\d+)?)\)')
        if(!$vp.Success){$flags.Add('Missing viewport')}else{
            $x=[double]::Parse($vp.Groups[1].Value,[Globalization.CultureInfo]::InvariantCulture);$y=[double]::Parse($vp.Groups[2].Value,[Globalization.CultureInfo]::InvariantCulture);$z=[double]::Parse($vp.Groups[3].Value,[Globalization.CultureInfo]::InvariantCulture)
            if($x -lt 0 -or $x -gt 1 -or $y -lt 0 -or $y -gt 1 -or $z -le 0){$flags.Add('Hero outside camera')}elseif($x -lt .08 -or $x -gt .92 -or $y -lt .08 -or $y -gt .92){$flags.Add('Hero near viewport edge')}
        }
    }
    $isFlagged=if($flags.Count){$flaggedCount++;'true'}else{'false'}
    $warning=if($flags.Count){'<span class="warning">'+(HtmlEscape ($flags -join '; '))+'</span>'}else{''}
    $safeName=HtmlEscape $name;$safeLines=HtmlEscape $lines;$safePng=HtmlEscape $png.Name
    [void]$cards.Append("<article data-flagged=`"$isFlagged`" data-search=`"$safeName $safeLines`"><header><strong>$safeName</strong> $warning</header><a href=`"$safePng`" target=`"_blank`"><img loading=`"lazy`" src=`"$safePng`" alt=`"Actual Game View of $safeName`"></a><details><summary>Capture metadata</summary><pre>$safeLines</pre></details></article>`n")
}
$title=HtmlEscape (Split-Path -Leaf $folder);$cardText=$cards.ToString();$count=$pngs.Count;$missingCount=$missing.Count
$html=@"
<!doctype html><html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>$title</title>
<style>body{background:#15181c;color:#e9e3d9;font:15px/1.45 system-ui,sans-serif;margin:0;padding:24px}h1{margin:0 0 5px}p{max-width:850px;color:#c2c7cb}input{font:inherit;padding:10px 12px;background:#222831;color:#fff;border:1px solid #525c6a;border-radius:6px;min-width:260px}main{display:grid;grid-template-columns:repeat(auto-fit,minmax(min(100%,360px),1fr));gap:16px;margin-top:22px}article{border:1px solid #3f454e;background:#22272c;border-radius:9px;overflow:hidden}article[hidden]{display:none}header{padding:9px 12px;display:flex;justify-content:space-between;align-items:center}img{display:block;width:100%;height:auto;background:#0d0f11}details{padding:10px 12px}pre{margin-bottom:0;font-size:12px;white-space:pre-wrap;overflow-wrap:anywhere}summary{color:#c8d4e0;cursor:pointer}.warning{font-size:12px;background:#64441d;color:#ffdda0;padding:3px 7px;border-radius:5px}#count{color:#aebfcc;margin-left:12px}</style>
<h1>Campaign arrival visual QA</h1><p>$title • $count actual Game View captures • $missingCount metadata records missing their matching PNG. Direct-scene isolated fixtures; no claim of continuous traversal, balance, or visual quality. Click each image for its original resolution. Flag blocked or unclear entrances, camera/HUD overlap, unreadable ledges, unsafe arrival, seams and premature spoilers.</p>
<p>$flaggedCount automatically flagged arrivals; $missingMetadata screenshots without metadata. These flags supplement manual screenshot review, not certify unflagged rooms.</p>
<input id="search" placeholder="Search room or metadata"><label style="margin-left:12px"><input style="min-width:0" id="flagged" type="checkbox"> Flagged only</label><span id="count">$count visible</span><main>$cardText</main>
<script>const box=document.getElementById('search'),flagged=document.getElementById('flagged'),cards=[...document.querySelectorAll('article')],count=document.getElementById('count');function filter(){const q=box.value.toLowerCase();let n=0;for(const c of cards){c.hidden=!c.dataset.search.toLowerCase().includes(q)||(flagged.checked&&c.dataset.flagged!=='true');if(!c.hidden)n++;}count.textContent=n+' visible';}box.addEventListener('input',filter);flagged.addEventListener('change',filter);</script></html>
"@
$out=Join-Path $folder 'ArrivalContactSheet.html';[IO.File]::WriteAllText($out,$html,[Text.UTF8Encoding]::new($false));"Arrival contact sheet: $count actual PNGs, $flaggedCount automatically flagged, $missingCount metadata records without screenshot, $missingMetadata screenshots without metadata; $out"
