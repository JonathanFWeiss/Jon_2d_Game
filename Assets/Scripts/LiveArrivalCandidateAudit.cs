#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Evidence-only fixture for the saved same-deck candidate report. Never
/// changes authored content or grants invulnerability. Each entry uses the real
/// spawn resolver; each recovery anchor uses the actual death/reload system.</summary>
public static class LiveArrivalCandidateAudit
{
    const string Source="Docs/QA-EncounterArrivalClearance-20261225-190848.md";
    const string Result="LIVE ARRIVAL CANDIDATE AUDIT EXECUTION";
    sealed class Candidate{public bool rest;public string marker;public string scene;}
    static IEnumerator<double> sequence;static double next,deadline;static string scene;static List<string> results;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static bool Isolated()=>!PlayerSaveSystem.HasActiveSlot&&!string.IsNullOrWhiteSpace(SessionState.GetString("BreakfastWar.QA.SaveRoot",""))&&PlayerSaveSystem.SaveDirectoryPath==SessionState.GetString("BreakfastWar.QA.SaveRoot","");
    static bool Retest=>SessionState.GetString("BreakfastWar.QA.Mode","")=="live-arrival-retest";
    static IEnumerable<Candidate> Cases()
    {
        var source=File.ReadLines(Source).Where(s=>(s.StartsWith("- SAME DECK:",StringComparison.Ordinal)||(Retest&&s.StartsWith("- CHECK COVER:",StringComparison.Ordinal)))).Select(s=>Regex.Match(s,@"^- (?:SAME DECK|CHECK COVER): (?<room>[^ ]+) / (?<kind>rest|entry) (?<marker>.*?) at \(")).Where(m=>m.Success).Select(m=>new Candidate{scene=m.Groups["room"].Value,marker=m.Groups["marker"].Value,rest=m.Groups["kind"].Value=="rest"}).GroupBy(c=>c.scene+"|"+c.rest+"|"+c.marker).Select(g=>g.First());
        if(!Retest)return source;
        var chosen=new HashSet<string>(File.ReadLines("Docs/ArrivalWrongStartRetest.txt"),StringComparer.Ordinal);return source.Where(c=>chosen.Contains(c.scene+"|"+(c.rest?"rest":"entry")+"|"+c.marker));
    }
    [MenuItem("Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit")]
    static void Begin(){if(sequence!=null||!EditorApplication.isPlaying||!Isolated())return;scene=SceneManager.GetActiveScene().name;var cases=Cases().Where(c=>c.scene==scene).ToArray();if(cases.Length==0){Debug.LogError(Result+" FAILED: no saved candidates in "+scene);EditorApplication.ExitPlaymode();return;}results=new List<string>{"# Live enemy-on arrival candidate audit: "+scene,"","This is a direct fixture, not a human progression run. Unsafe observations are findings, not a failed test harness. No foes were disabled; all markers were resolved from the current live scene."};sequence=Run(cases).GetEnumerator();next=EditorApplication.timeSinceStartup+.4;deadline=next+cases.Length*18+15;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    static void Tick(){if(EditorApplication.timeSinceStartup<next)return;try{if(!Isolated()||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Audit isolation or time budget failed");if(sequence.MoveNext()){next=EditorApplication.timeSinceStartup+sequence.Current;return;}Write();Debug.Log(Result+" PASSED: evidence captured for "+scene+"; see report for unsafe markers (not safety certification)");Stop();EditorApplication.ExitPlaymode();}catch(Exception ex){results?.Add("\nAUDIT INTERRUPTED: "+ex);Write();Debug.LogError(Result+" FAILED: "+scene+" "+ex);Stop();EditorApplication.ExitPlaymode();}}
    static void Write(){if(results==null)return;var run=SessionState.GetString("BreakfastWar.QA.RunId","unknown");File.WriteAllLines(Path.Combine("Docs","QA-LiveArrivalCandidates-"+run+"-"+scene+".md"),results);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;sequence?.Dispose();sequence=null;results=null;}
    static IEnumerable<double> Run(Candidate[] cases)
    {
        foreach(var c in cases)
        {
            // Fresh scene and base player state, with no actual save slot. No inventory,
            // checkpoint or conversation from a previous case should leak into this one.
            PlayerData.Reset();GameMaster.ApplyCheckpointSaveData(null);RoomTransitionData.ClearTargetEntryId();
            if(!c.rest)RoomTransitionData.SetTarget(scene,c.marker);
            SceneManager.LoadScene(scene);yield return c.rest ? .6 : .12;
            var hero=Hero();if(hero==null||SceneManager.GetActiveScene().name!=scene)throw new InvalidOperationException("Missing real scene hero "+scene);
            Vector3 target;
            if(c.rest)
            {
                var checkpoint=All<Checkpoint>().SingleOrDefault(x=>x.name==c.marker&&x.FixedRespawnAnchor!=null);
                if(checkpoint==null){results.Add("- UNRESOLVED rest "+c.marker+" (anchor changed; rerun candidate survey)");continue;}
                if(!checkpoint.gameObject.activeInHierarchy||checkpoint.GetComponent<Collider2D>()?.enabled!=true||!checkpoint.FixedRespawnAnchor.gameObject.activeInHierarchy){results.Add("- UNRESOLVED rest "+c.marker+" (not available in the base direct fixture; use legitimately earned gate state)");continue;}
                target=checkpoint.FixedRespawnAnchor.position;
                var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();if(gm==null)throw new InvalidOperationException("Missing GameMaster");
                // Establish the controlled death fixture at the intended physical
                // checkpoint, after the original arrival checkpoint has settled.
                // This avoids an unrelated default spawn trigger overwriting the
                // selected anchor during the death animation. No post-death placement.
                hero.transform.position=target;var rb=hero.GetComponent<Rigidbody2D>();rb.position=target;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();yield return .2;
                gm.TrySetCheckpointRespawnPosition(target);if(!gm.TryGetCurrentRespawnPosition(out var beforeDeath)||Vector2.Distance(beforeDeath,target)>.05f){results.Add("- UNRESOLVED rest "+c.marker+" (actual pre-death anchor did not match)");continue;}
                PlayerData.RemoveEnvironmentalHP(PlayerData.MaxHP);
                // Controlled lethal damage deliberately exercises the actual normal
                // death coroutine; it is not a claim about natural player combat.
                var oldHero=hero;double end=EditorApplication.timeSinceStartup+12;
                while(EditorApplication.timeSinceStartup<end){hero=Hero();if(oldHero==null&&hero!=null&&PlayerData.HP>0)break;yield return .035;}
                if(hero==null||oldHero!=null||PlayerData.HP<=0){results.Add("- UNRESOLVED rest "+c.marker+": normal respawn not observed");continue;}
            }
            else
            {
                var entry=All<RoomEntryPoint>().SingleOrDefault(x=>x.entryId==c.marker);
                if(entry==null){results.Add("- UNRESOLVED entry "+c.marker+" (entry changed; rerun candidate survey)");continue;}
                if(!entry.gameObject.activeInHierarchy){results.Add("- UNRESOLVED entry "+c.marker+" (not available in the base direct fixture; use legitimately earned gate state)");continue;}
                target=entry.transform.position;
                RoomSpawnResolver.ResolveLoadedScene(SceneManager.GetActiveScene());Physics2D.SyncTransforms();
            }
            var start=Hero().transform.position;int minHp=PlayerData.HP;bool dead=Hero().isDead;float maxDelta=Vector2.Distance(start,target);double sampleEnd=EditorApplication.timeSinceStartup+3.5;string firstHit="none observed";
            while(EditorApplication.timeSinceStartup<sampleEnd){hero=Hero();if(hero==null){dead=true;break;}if(PlayerData.HP<minHp&&firstHit=="none observed"){var closest=All<EnemyBase>().Where(e=>e.gameObject.activeInHierarchy&&BestiaryCatalog.Resolve(e)!=null).OrderBy(e=>Vector2.Distance(e.transform.position,hero.transform.position)).FirstOrDefault();firstHit=$"hero {hero.transform.position}; closest active cataloged foe {(closest==null?"none":closest.name+" at "+closest.transform.position)}";}minHp=Math.Min(minHp,PlayerData.HP);dead|=hero.isDead;maxDelta=Math.Max(maxDelta,Vector2.Distance(hero.transform.position,target));if(dead||minHp<=0)break;yield return .05;}
            bool clean=!dead&&minHp==PlayerData.MaxHP&&Mathf.Abs(start.x-target.x)<1.1f&&Mathf.Abs(start.y-target.y)<1.5f&&maxDelta<2.5f;
            string row=$"- {(clean?"CLEAR":"REVIEW")} {(c.rest?"rest":"entry")} {c.marker}: authored {target}; actual start {start}; HP low {minHp}/{PlayerData.MaxHP}; death {dead}; max displacement {maxDelta:F2}; actual wait up to 3.5s; first-hit location {firstHit} (closest foe is evidence, not an attribution).";
            results.Add(row);Debug.Log("ARRIVAL CANDIDATE: "+scene+" "+row);Write();if(!clean){var folder=Path.Combine("Docs","ArrivalCandidateCaptures");Directory.CreateDirectory(folder);ScreenCapture.CaptureScreenshot(Path.Combine(folder,scene+"-"+Regex.Replace(c.marker,"[^a-zA-Z0-9]+","-")+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png"));yield return .25;}yield return .15;
        }
        results.Add("\nA REVIEW finding needs actual contact/cover diagnosis with the legitimate regional gate state before changing checkpoint or enemy positions. Base-kit direct fixtures can lack conditional platforms or unlocked doors; these are not certified late-campaign states. A CLEAR fixture means no harm during this observation interval, not immunity forever.");
    }
}
#endif
