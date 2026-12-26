param([Parameter(Mandatory=$true)][string]$InitialRun)
$ErrorActionPreference='Stop'
if($InitialRun -notmatch '^\d{8}-\d{6}-live-arrival-candidates-[0-9a-f]+$'){throw 'Use the exact completed initial audit run ID.'}
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$reports=Get-ChildItem -LiteralPath 'Docs' -File -Filter "QA-LiveArrivalCandidates-$InitialRun-*.md"
if($reports.Count -ne 25){throw 'Initial 25-room audit incomplete; do not install while playing.'}
$p='Assets/Scripts/AdventureRegressionSuite.cs';$a='Assets/Scripts/LiveArrivalCandidateAudit.cs';$s=[IO.File]::ReadAllText((Resolve-Path $p))
if($s.Contains('live-arrival-retest') -or (Test-Path 'Assets/Scripts/ArrivalClearanceLayoutSurvey.cs')){throw 'Retest already installed; inspect project first.'}
$cases=foreach($f in $reports){$scene=$f.BaseName.Substring(('QA-LiveArrivalCandidates-'+$InitialRun+'-').Length);foreach($line in (Get-Content -LiteralPath $f.FullName)){
 if($line -match '^- (?:CLEAR|REVIEW) (?<kind>rest|entry) (?<marker>.*?): authored \((?<ax>-?\d+\.\d+), (?<ay>-?\d+\.\d+), .*?\); actual start \((?<sx>-?\d+\.\d+), (?<sy>-?\d+\.\d+), .*?\);'){
  $m=$Matches;if([Math]::Abs([double]$m.ax-[double]$m.sx) -gt 1.1 -or [Math]::Abs([double]$m.ay-[double]$m.sy) -gt 1.5){[pscustomobject]@{Scene=$scene;Kind=$m.kind;Marker=$m.marker}}
 }
}}
$cases=@($cases|Sort Scene,Kind,Marker -Unique);if($cases.Count -eq 0){throw 'No wrong-start cases found; run layout survey separately.'}
$utf=[Text.UTF8Encoding]::new($false);[IO.File]::WriteAllLines((Join-Path $PWD 'Docs/ArrivalWrongStartRetest.txt'),[string[]]($cases|%{$_.Scene+'|'+$_.Kind+'|'+$_.Marker}),$utf)
$group=$cases|Group Scene|Sort Name
$method=@'
    static Test[] SelectedLiveArrivalCases(){return File.ReadAllLines("Docs/ArrivalWrongStartRetest.txt").Where(l=>!string.IsNullOrWhiteSpace(l)&&l.Contains("|")).Distinct().GroupBy(l=>l.Split('|')[0]).OrderBy(g=>g.Key,StringComparer.Ordinal).Select(g=>new Test(g.Key,"Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",g.Count()*18+30)).ToArray();}
'@
$s=$s.Replace('static Test[] Tests=>','static Test[] Tests=>Get("Mode")=="live-arrival-retest"?SelectedLiveArrivalCases():')
$s=$s.Replace('    static bool Active=>', $method+"`n"+'    static bool Active=>')
$anchor='    [MenuItem("Tools/Opening Chapter/Run Isolated Live Arrival Candidate Audit")]';if(!$s.Contains($anchor)){throw 'Suite anchor missing.'}
$s=$s.Replace($anchor,'    [MenuItem("Tools/Opening Chapter/Run Isolated Live Arrival Wrong Start Retest")]'+"`n"+'    static void StartLiveArrivalWrongStartRetest()=>Start("live-arrival-retest");'+"`n"+$anchor)
$backup='Backups/ArrivalRetestAndSurvey-'+(Get-Date -Format 'yyyyMMdd-HHmmss');New-Item -ItemType Directory $backup|Out-Null;Copy-Item -LiteralPath $p -Destination $backup;Copy-Item -LiteralPath $a -Destination $backup
Copy-Item -LiteralPath 'Docs/LiveArrivalCandidateAudit.cs.stage' -Destination $a -Force
Copy-Item -LiteralPath 'Docs/ArrivalClearanceLayoutSurvey.cs.stage' -Destination 'Assets/Scripts/ArrivalClearanceLayoutSurvey.cs'
[IO.File]::WriteAllText((Resolve-Path $p),$s,$utf)
Write-Output "Installed corrected actual pre-death anchor retest for $($cases.Count) wrong-start markers across $($group.Count) rooms and read-only actual pocket survey. Backup $backup. No gameplay or scene authoring changes."
