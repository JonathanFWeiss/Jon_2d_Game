# Additional read-only audit; preserve existing geometry report and atlas parser.
$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$path=(Resolve-Path 'Assets/Scripts/RoomGameplayAudit.cs').Path
$s=[IO.File]::ReadAllText($path)
function Repl([string]$old,[string]$new){if(([regex]::Matches($script:s,[regex]::Escape($old))).Count-ne 1){throw "Missing/duplicate audit anchor: $old"};$script:s=$script:s.Replace($old,$new)}
Repl 'public float width,height,area,screens;public int runs,enemy,activeEnemy,waveSpawns,beacon,moving,doors,coins;' @'
public float width,height,area,screens;public int runs,enemy,activeEnemy,waveSpawns,beacon,moving,doors,coins;
        public int ordinaryRoster,majorRoster,unmatched,unmatchedContact,plannedRoster,plannedMajor,plannedUnmatched,heal,nonHeal;
        public string rosterTypes,unmatchedTypes;
'@
Repl '        int rooms=0,review=0,substantial=0;' @'
        var combat=new StringBuilder("# Room combat and recovery pacing audit\n\n");
        combat.Append("Generated alongside the geometry audit from the actual reachable Unity scene actors. Ordinary roster and majors use exact BestiaryCatalog.Resolve concrete classes; unmatched EnemyBase subclasses may be hazards, helpers or genuinely undocumented enemies. Contact-damage settings identify review candidates, not proof of a hostile encounter. Gauntlets count the planned prefab roster separately. Full-healing REST anchors and non-healing RECOVERY anchors are distinguished by actual Checkpoint.RestoresHealth. No changes to scenes, save data or the existing geometry report.\n\n");
        combat.Append("| Region | Room | Kind | Screens | Ordinary | Major | Unmatched (contact) | Planned ordinary/major/unmatched | REST | RECOVERY | Ordinary / REST | Roster | Unmatched types |\n| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | --- | --- |\n");
        int rooms=0,review=0,substantial=0;
'@
Repl 'flag);rooms++;' @'
flag);rooms++;
                    string ratio=m.heal>0?((float)m.ordinaryRoster/m.heal).ToString("F1",CultureInfo.InvariantCulture):"-";
                    combat.AppendFormat(CultureInfo.InvariantCulture,"| {0} | {1} | {2} | {3:F1} | {4} | {5} | {6} ({7}) | {8}/{9}/{10} | {11} | {12} | {13} | {14} | {15} |\n",region,SceneMapOverlay.GetDisplaySceneName(name),kind,m.screens,m.ordinaryRoster,m.majorRoster,m.unmatched,m.unmatchedContact,m.plannedRoster,m.plannedMajor,m.plannedUnmatched,m.heal,m.nonHeal,ratio,m.rosterTypes,m.unmatchedTypes);
'@
Repl 'Directory.CreateDirectory(Path.GetDirectoryName(ReportPath));File.WriteAllText(ReportPath,report.ToString(),new UTF8Encoding(false));' @'
Directory.CreateDirectory(Path.GetDirectoryName(ReportPath));File.WriteAllText(ReportPath,report.ToString(),new UTF8Encoding(false));
        combat.Append("\nCompare representative rooms using actual uninterrupted enemy-on runs and human feedback before changing REST anchors or encounter density. Keep all respawn anchors; a recovery-only change is a separate balance decision.\n");
        File.WriteAllText("Docs/ROOM_COMBAT_PACING_AUDIT.md",combat.ToString(),new UTF8Encoding(false));
'@
Repl '        m.enemy=placed.Count;m.activeEnemy=activeEnemies.Length;' @'
        m.enemy=placed.Count;m.activeEnemy=activeEnemies.Length;
        var typed=placed.Where(e=>e!=null).Select(e=>new{enemy=e,species=BestiaryCatalog.Resolve(e)}).ToArray();
        m.ordinaryRoster=typed.Count(t=>t.species!=null&&!t.species.UniqueEncounter);m.majorRoster=typed.Count(t=>t.species!=null&&t.species.UniqueEncounter);
        m.unmatched=typed.Count(t=>t.species==null);m.unmatchedContact=typed.Count(t=>t.species==null&&t.enemy.contactDamage>0);
        m.rosterTypes=string.Join(", ",typed.Where(t=>t.species!=null).GroupBy(t=>t.species.Name).OrderBy(t=>t.Key).Select(t=>$"{t.Key}: {t.Count()}"));
        m.unmatchedTypes=string.Join(", ",typed.Where(t=>t.species==null).GroupBy(t=>t.enemy.GetType().Name).OrderBy(t=>t.Key).Select(t=>$"{t.Key}: {t.Count()}"));
'@
Repl 'var count=spawn.FindPropertyRelative("count");if(prefab?.objectReferenceValue!=null&&count!=null)m.waveSpawns+=Mathf.Max(0,count.intValue);' @'
var count=spawn.FindPropertyRelative("count");if(prefab?.objectReferenceValue!=null&&count!=null)
                    {
                        int n=Mathf.Max(0,count.intValue);m.waveSpawns+=n;var go=prefab.objectReferenceValue as GameObject;var enemy=go!=null?go.GetComponentInChildren<EnemyBase>(true):null;var species=BestiaryCatalog.Resolve(enemy);
                        if(species==null)m.plannedUnmatched+=n;else if(species.UniqueEncounter)m.plannedMajor+=n;else m.plannedRoster+=n;
                    }
'@
Repl '        m.beacon=All<Checkpoint>().Count(x=>x.gameObject.activeInHierarchy);' @'
        var anchors=All<Checkpoint>().Where(x=>x.gameObject.activeInHierarchy).ToArray();m.beacon=anchors.Length;m.heal=anchors.Count(x=>x.RestoresHealth);m.nonHeal=m.beacon-m.heal;
'@
$backup=Join-Path 'Backups' ('RoomCombatAudit-'+(Get-Date -Format 'yyyyMMdd-HHmmss'));New-Item -ItemType Directory -Path $backup|Out-Null;Copy-Item -LiteralPath $path -Destination $backup
[IO.File]::WriteAllText($path,$s,[Text.UTF8Encoding]::new($false));Write-Output "Additional read-only combat audit integrated; backup: $backup"
