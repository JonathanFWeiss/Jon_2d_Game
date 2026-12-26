$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$utf=[Text.UTF8Encoding]::new($false)
$specs=@(
 @{file='Assets/Scripts/LiftWorksSmokeTest.cs';old='Check(All<EncounterActivationZone>().Length==9&&!All<EnemyBase>().Any(x=>x.gameObject.activeInHierarchy),"Nine local encounters are dormant at arrival");';new='Check(All<EncounterActivationZone>().Length==9,"Nine original local encounters remain");Check(All<EnemyBase>().Where(e=>BestiaryCatalog.Resolve(e)!=null&&EncounterActivationZone.IsWithinCameraLead(Camera.main,e.transform.position)).All(e=>e.gameObject.activeInHierarchy)&&!Find("High lift patrol").activeInHierarchy&&PlayerData.HP==3&&!Player().isDead,"All camera-lead opponents prewarmed, distant patrol dormant and arrival healthy");'},
 @{file='Assets/Scripts/StampingGallerySmokeTest.cs';old='Check(All<EncounterActivationZone>().Length==11&&!All<EnemyBase>().Any(e=>e.gameObject.activeInHierarchy),"Eleven local enemies dormant at arrival");';new='Check(All<EncounterActivationZone>().Length==11,"Eleven original local encounters remain");Check(All<EnemyBase>().Where(e=>BestiaryCatalog.Resolve(e)!=null&&EncounterActivationZone.IsWithinCameraLead(Camera.main,e.transform.position)).All(e=>e.gameObject.activeInHierarchy)&&!All<EnemyBase>().Single(e=>e.name=="Return line inspector").gameObject.activeInHierarchy&&PlayerData.HP==3&&!Hero().isDead,"Camera-lead opponents prewarmed, distant inspector dormant and actual arrival healthy");'}
)
foreach($s in $specs){$raw=[IO.File]::ReadAllText((Resolve-Path $s.file));if(!$raw.Contains($s.old)){throw "Prior assertion changed $($s.file)"}}
$backup='Backups/RemainingHubPrewarmTestAlignment-'+(Get-Date -Format 'yyyyMMdd-HHmmss');New-Item -ItemType Directory $backup|Out-Null
foreach($s in $specs){Copy-Item -LiteralPath $s.file -Destination $backup;$raw=[IO.File]::ReadAllText((Resolve-Path $s.file));[IO.File]::WriteAllText((Resolve-Path $s.file),$raw.Replace($s.old,$s.new),$utf)}
Write-Output "Aligned two old all-dormant assertions with the verified camera-prewarm rule, exact original encounter counts, distant dormant foe and real healthy arrival. Gameplay unchanged. $backup"
