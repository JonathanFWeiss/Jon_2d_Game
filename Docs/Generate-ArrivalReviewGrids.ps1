param([Parameter(Mandatory=$true)][string]$ArrivalFolder,[switch]$FlaggedOnly)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$docs=(Resolve-Path -LiteralPath $PSScriptRoot).Path
$folder=(Resolve-Path -LiteralPath $ArrivalFolder).Path
if(!$folder.StartsWith($docs+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or (Split-Path -Leaf $folder) -notmatch '^ArrivalQA-[A-Za-z0-9-]+$'){throw 'Choose an existing ArrivalQA folder under Docs.'}
$entries=@(
    foreach($img in (Get-ChildItem -LiteralPath $folder -File -Filter '*.png' | Sort-Object Name)){
        $name=$img.BaseName
        if($name -cnotmatch '^[A-Za-z0-9_-]+$'){throw "Unexpected image $name"}
        $meta=Join-Path $folder ($name+'.txt')
        if(!(Test-Path -LiteralPath $meta)){throw "Missing capture record for $name"}
        $text=[IO.File]::ReadAllText($meta)
        if($text -notmatch ("(?m)^Room: "+[regex]::Escape($name)+"\s*$")){throw "Capture room identity mismatch for $name"}
        $flags=[Collections.Generic.List[string]]::new()
        $health=[regex]::Match($text,'HP:\s*(\d+)/(\d+)')
        if(!$health.Success){$flags.Add('missing HP')}elseif([int]$health.Groups[1].Value-lt [int]$health.Groups[2].Value){$flags.Add('damage')}
        if($text -match 'Grounded: False Swimming: False'){$flags.Add('airborne')}
        $viewport=[regex]::Match($text,'Camera viewport:\s*\((-?\d+(?:\.\d+)?),\s*(-?\d+(?:\.\d+)?),\s*(-?\d+(?:\.\d+)?)\)')
        if(!$viewport.Success){$flags.Add('missing viewport')}else{
            $cx=[double]::Parse($viewport.Groups[1].Value,[Globalization.CultureInfo]::InvariantCulture)
            $cy=[double]::Parse($viewport.Groups[2].Value,[Globalization.CultureInfo]::InvariantCulture)
            if($cx-lt .08-or $cx-gt .92-or $cy-lt .1-or $cy-gt .9){$flags.Add('camera edge')}
        }
        if(!$FlaggedOnly-or $flags.Count-gt 0){[pscustomobject]@{Name=$name;Path=$img.FullName;Flags=($flags-join ', ');HP=$health.Value}}
    }
)
if(!$entries.Count){Write-Host 'No matching arrival images';return}
$output=Join-Path $folder ("ReviewGrids-"+(Get-Date -Format yyyyMMdd-HHmmss)+$(if($FlaggedOnly){'-flagged'}else{'-all'}))
New-Item -ItemType Directory -Path $output|Out-Null
$cols=3;$rows=3;$w=480;$h=270;$labelH=48;$tileH=$h+$labelH+12;$gap=12
$font=[Drawing.Font]::new('Arial',13,[Drawing.FontStyle]::Bold)
$small=[Drawing.Font]::new('Arial',11)
$bg=[Drawing.Brushes]::Black;$white=[Drawing.Brushes]::White;$muted=[Drawing.Brushes]::LightGray;$warn=[Drawing.Brushes]::Orange
try{
    for($page=0;$page-lt [Math]::Ceiling($entries.Count/($cols*$rows));$page++){
        $canvas=[Drawing.Bitmap]::new(($cols*($w+$gap)+$gap),($rows*$tileH+$gap))
        $g=[Drawing.Graphics]::FromImage($canvas)
        try{
            $g.Clear([Drawing.Color]::FromArgb(24,26,31))
            $g.InterpolationMode=[Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
            $g.TextRenderingHint=[Drawing.Text.TextRenderingHint]::ClearTypeGridFit
            for($n=0;$n-lt $cols*$rows;$n++){
                $i=$page*($cols*$rows)+$n;if($i-ge $entries.Count){break}
                $item=$entries[$i];$x=$gap+($n%$cols)*($w+$gap);$y=$gap+[Math]::Floor($n/$cols)*$tileH
                $g.FillRectangle($bg,$x,$y,$w,$h)
                $img=[Drawing.Image]::FromFile($item.Path)
                try{$scale=[Math]::Min($w/$img.Width,$h/$img.Height);$iw=[int]($img.Width*$scale);$ih=[int]($img.Height*$scale);$g.DrawImage($img,[int]($x+($w-$iw)/2),[int]($y+($h-$ih)/2),$iw,$ih)}finally{$img.Dispose()}
                $g.DrawString($item.Name,$font,$white,[float]$x,[float]($y+$h+4))
                $status=if($item.Flags){$item.HP+' | '+$item.Flags}else{$item.HP+' | no automatic flag'}
                $brush=if($item.Flags){$warn}else{$muted}
                $g.DrawString($status,$small,$brush,[float]$x,[float]($y+$h+24))
            }
            $canvas.Save((Join-Path $output ('ArrivalGrid-{0:D2}.png' -f ($page+1))),[Drawing.Imaging.ImageFormat]::Png)
        }finally{$g.Dispose();$canvas.Dispose()}
    }
}finally{$font.Dispose();$small.Dispose()}
Write-Output "Generated $([Math]::Ceiling($entries.Count/($cols*$rows))) QA contact sheets for $($entries.Count) actual captures in $output"