$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$p='Assets/Scripts/AdventureRegressionSuite.cs';$code=[IO.File]::ReadAllText((Resolve-Path $p))
if($code.Contains('live-arrival-candidates') -or (Test-Path 'Assets/Scripts/LiveArrivalCandidateAudit.cs')){throw 'Live arrival candidate audit already installed.'}
$rows=Get-Content 'Docs/QA-EncounterArrivalClearance-20261225-190848.md' | % { if($_ -match '^- SAME DECK: (?<room>[^ ]+) / (?<kind>rest|entry) (?<marker>.*?) at \('){[PSCustomObject]@{Room=$Matches.room;Kind=$Matches.kind;Marker=$Matches.marker}}}
$groups=$rows|Sort Room,Kind,Marker -Unique|Group Room|Sort Name
if($groups.Count -ne 25 -or ($groups|Measure-Object -Property Count -Sum).Sum -ne 66){throw 'Original clearance candidate list changed; inspect before installation.'}
$cases=($groups|%{'new Test("'+$_.Name+'","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",'+($_.Count*18+30)+')'}) -join ','
$code=$code.Replace('static Test[] Tests=>','static Test[] Tests=>Get("Mode")=="live-arrival-candidates"?new[]{'+$cases+'}:')
$menu='    [MenuItem("Tools/Opening Chapter/Run Isolated Four Peaceful Hubs")]'
if(!$code.Contains($menu)){throw 'Suite menu anchor missing.'}
$code=$code.Replace($menu,'    [MenuItem("Tools/Opening Chapter/Run Isolated Live Arrival Candidate Audit")]'+"`n"+'    static void StartLiveArrivalCandidateAudit()=>Start("live-arrival-candidates");'+"`n"+$menu)
$backup='Backups/LiveArrivalCandidateAudit-'+(Get-Date -Format 'yyyyMMdd-HHmmss');New-Item -ItemType Directory $backup|Out-Null;Copy-Item -LiteralPath $p -Destination $backup
Copy-Item -LiteralPath 'Docs/LiveArrivalCandidateAudit.cs.stage' -Destination 'Assets/Scripts/LiveArrivalCandidateAudit.cs'
[IO.File]::WriteAllText((Resolve-Path $p),$code,[Text.UTF8Encoding]::new($false))
Write-Output 'Staged 25-room, 66-marker enemy-on arrival/respawn evidence harness installed. Report execution success is not a safe-marker certification.'
