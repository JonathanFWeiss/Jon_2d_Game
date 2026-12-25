# Cosmetic adjustment to the arrival sign after observing HUD overlap in Play Mode.
# Run only when Unity is back in Edit Mode, before the next campaign build.
$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$scene='Assets/Scenes/GarrisonQuietAcre.unity'
$author='Assets/Scripts/QuietAcreAuthoring.cs'
$oldScene='m_AnchoredPosition: {x: -79, y: 8.4}'
$newScene='m_AnchoredPosition: {x: -79, y: 7.2}'
$oldAuthor='NewObject("Quiet Acre arrival"'
$utf=[Text.UTF8Encoding]::new($false)
$s=[IO.File]::ReadAllText((Resolve-Path $scene))
$a=[IO.File]::ReadAllText((Resolve-Path $author))
if(([regex]::Matches($s,[regex]::Escape($oldScene))).Count-ne 1 -or !$s.Contains('m_Name: Quiet Acre arrival')){throw 'Unexpected scene sign'}
if(!$a.Contains('"Quiet Acre arrival",new Vector3(-79,8.4f,0)')){throw 'Unexpected authoring sign'}
$backup='Backups/QuietAcreLabel-'+(Get-Date -Format 'yyyyMMdd-HHmmss')
New-Item -ItemType Directory $backup|Out-Null
Copy-Item $scene,$author -Destination $backup
[IO.File]::WriteAllText((Resolve-Path $scene),$s.Replace($oldScene,$newScene),$utf)
[IO.File]::WriteAllText((Resolve-Path $author),$a.Replace('"Quiet Acre arrival",new Vector3(-79,8.4f,0)','"Quiet Acre arrival",new Vector3(-79,7.2f,0)'),$utf)
Write-Output "Moved arrival sign down 1.2 units only; backup $backup"
