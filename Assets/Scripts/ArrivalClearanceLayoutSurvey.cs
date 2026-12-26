#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Read-only local design survey. Report actual grounded candidate
/// pockets; never move markers or enemies automatically.</summary>
public static class ArrivalClearanceLayoutSurvey
{
    static T[] All<T>(Scene scene)where T:Component=>scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    [MenuItem("Tools/Opening Chapter/Survey Arrival Repair Pockets")]
    static void Run()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty)return;
        const string source="Docs/QA-EncounterArrivalClearance-20261225-190848.md";
        var entries=File.ReadLines(source).Where(l=>(l.StartsWith("- SAME DECK:",StringComparison.Ordinal)||l.StartsWith("- CHECK COVER:",StringComparison.Ordinal))).Select(x=>Regex.Match(x,@"^- (?:SAME DECK|CHECK COVER): (?<scene>[^ ]+) / (?<kind>rest|entry) (?<name>.*?) at \(")).Where(m=>m.Success).GroupBy(m=>m.Groups["scene"].Value).ToArray();
        var prior=SceneManager.GetActiveScene().path;var lines=new List<string>{"# Arrival repair pocket survey","","Read-only: actual saved markers, foes and real exposed terrain; candidate pockets are not live-certified. Choose individual placements and verify actual enemy-on recovery. No room changes."};int total=0;
        try{
            foreach(var group in entries){var scene=EditorSceneManager.OpenScene("Assets/Scenes/"+group.Key+".unity",OpenSceneMode.Single);Physics2D.SyncTransforms();var footprint=RoomMapAtlas.Get(group.Key);if(footprint==null)throw new InvalidOperationException("Missing actual footprint "+group.Key);
                var foes=All<EnemyBase>(scene).Where(e=>e.hp>0&&BestiaryCatalog.Resolve(e)!=null&&!BestiaryCatalog.Resolve(e).UniqueEncounter).ToArray();var hero=All<JonCharacterController>(scene).FirstOrDefault();var body=hero?.GetComponentsInChildren<Collider2D>(true).Where(x=>x.enabled&&!x.isTrigger&&x.bounds.size.y>.5f).OrderByDescending(x=>x.bounds.size.y).FirstOrDefault();
                Vector2 bodySize=body==null?new Vector2(.9f,2.3f):(Vector2)body.bounds.size,offset=body==null?new Vector2(0,-.25f):(Vector2)(body.bounds.center-hero.transform.position);float groundOffset=1.74f;
                var hazard=All<WaterHazard>(scene).Cast<Component>().Concat(All<SpikeHazard>(scene)).Concat(All<MovingSawBlade>(scene)).Concat(All<Spikes>(scene)).Concat(All<TimedStampPress>(scene)).SelectMany(x=>x.GetComponentsInChildren<Collider2D>(true)).Where(x=>x.enabled&&x.gameObject.activeInHierarchy).Distinct().ToArray();
                var physicalMarkers=All<Checkpoint>(scene).Where(c=>c.FixedRespawnAnchor!=null).Select(c=>(c.name,(Vector2)c.FixedRespawnAnchor.position)).Concat(All<RoomEntryPoint>(scene).Select(e=>(e.entryId,(Vector2)e.transform.position))).Concat(All<RoomTransition>(scene).Select(d=>(d.name,(Vector2)d.transform.position))).ToArray();
                var enclosure=All<RoomBoundaryEnclosure>(scene).Single();int mask=LayerMask.GetMask("Ground");lines.Add("\n## "+group.Key+"; standing body size "+bodySize+", offset "+offset);foreach(var foe in foes)lines.Add($"- FOE {foe.name} | {BestiaryCatalog.Resolve(foe).Name} | {foe.transform.position} | speed {foe.moveSpeed:F2} | leash {(foe is GroundPersuerEnemy p?p.pursuitLeash:foe is RocketPack r?r.patrolRadius:0):F2} | {foe.GetType().Name}");
                foreach(var marker in group.GroupBy(m=>m.Groups["kind"].Value+"|"+m.Groups["name"].Value).Select(g=>g.First())){
                    string name=marker.Groups["name"].Value;bool rest=marker.Groups["kind"].Value=="rest";Vector2 old;
                    if(rest){var cp=All<Checkpoint>(scene).SingleOrDefault(c=>c.name==name&&c.FixedRespawnAnchor!=null);if(cp==null)continue;old=cp.FixedRespawnAnchor.position;}
                    else{var e=All<RoomEntryPoint>(scene).SingleOrDefault(x=>x.entryId==name);if(e==null)continue;old=e.transform.position;}
                    var pockets=new List<(Vector2 p,float score,float foe,float other,string closest)>();
                    foreach(var l in footprint.ledges.Where(l=>string.IsNullOrEmpty(l.requiredItem)&&l.x2-l.x1>2.1f&&Mathf.Abs(l.y+groundOffset-old.y)<=4.3f&&l.x2>old.x-14&&l.x1<old.x+14)){
                        float margin=Mathf.Max(.85f,bodySize.x*.5f+.30f),min=Mathf.Max(l.x1+margin,old.x-14),max=Mathf.Min(l.x2-margin,old.x+14);if(max<min)continue;
                        for(float x=min;x<=max+.001f;x+=.55f){var p=new Vector2(x,l.y+groundOffset);if(Vector2.Distance(old,p)<.7f||!enclosure.ContainsPlayablePosition(p,1f))continue;
                            bool supported=true;foreach(float dx in new[]{-.42f,0f,.42f}){var hits=Physics2D.RaycastAll(new Vector2(x+dx,l.y+.12f),Vector2.down,.4f,mask);if(!hits.Any(h=>h.collider&&!h.collider.isTrigger&&h.normal.y>.6f&&h.collider.GetComponentInParent<MovingPlatform2D>()==null)){supported=false;break;}}if(!supported)continue;
                            var center=p+offset;var overlaps=Physics2D.OverlapBoxAll(center,bodySize-new Vector2(.10f,.14f),0,mask);if(overlaps.Any(h=>h!=null&&!h.isTrigger))continue;
                            if(hazard.Any(h=>Vector2.Distance(h.bounds.ClosestPoint(p),p)<2.3f))continue;
                            float other=physicalMarkers.Where(m=>m.Item1!=name).Select(m=>Vector2.Distance(m.Item2,p)).DefaultIfEmpty(99).Min();if(other<1.6f)continue;
                            var nearest=foes.OrderBy(e=>Mathf.Sqrt(Mathf.Pow(e.transform.position.x-p.x,2)+Mathf.Pow((e.transform.position.y-p.y)*1.45f,2))).FirstOrDefault();float distance=nearest==null?99:Mathf.Sqrt(Mathf.Pow(nearest.transform.position.x-p.x,2)+Mathf.Pow((nearest.transform.position.y-p.y)*1.45f,2));
                            if(distance<3.4f)continue;
                            float score=Mathf.Min(12,distance)*2f-Vector2.Distance(p,old)*.55f-Mathf.Abs(p.y-old.y)*.65f;
                            pockets.Add((p,score,distance,other,nearest?.name??"none"));
                        }
                    }
                    lines.Add($"\n### {(rest?"rest":"entry")} {name} current {old}");var chosen=new List<Vector2>();foreach(var p in pockets.OrderByDescending(x=>x.score)){if(chosen.Any(x=>Vector2.Distance(x,p.p)<1.7f))continue;chosen.Add(p.p);lines.Add($"- pocket {p.p} | nearest foe {p.closest} weighted distance {p.foe:F2} | other marker {p.other:F2} | score {p.score:F2}");if(chosen.Count==5)break;}
                    if(chosen.Count==0)lines.Add("- No automatically suggested nearby pocket: inspect actual terrain and authored encounter space.");total++;
                }
            }
            string file=Path.Combine("Docs","QA-ArrivalRepairPockets-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".md");File.WriteAllLines(file,lines);Debug.Log($"ARRIVAL REPAIR POCKET SURVEY COMPLETE: {entries.Length} rooms, {total} markers. {file}. No authored changes.");
        }catch(Exception ex){Debug.LogError("ARRIVAL REPAIR POCKET SURVEY FAILED: "+ex);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
}
#endif
