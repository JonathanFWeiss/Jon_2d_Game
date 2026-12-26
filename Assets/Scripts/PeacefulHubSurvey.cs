#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public static class PeacefulHubSurvey
{
    [MenuItem("Tools/Opening Chapter/Audit Peaceful Hub Layouts")]
    static void Survey()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty)return;
        var paths=new[]{"Castle6","CastleMillAnnex","Castle12","SyrupworksServiceTunnel","YeastRestOven","DropfieldDispatchLanding","DropfieldWatchPost","HarvestInspectionOffice","HarvestServiceOutlet","HarvestFreightJunction","ArchiveErasedAnnex","ArchiveQuillCourt","ExportYard"};
        string previous=SceneManager.GetActiveScene().path;var report=new StringBuilder("# Peaceful hub real layout survey\n\nNo scenes modified. Positions and visible labels from the actual saved scenes.\n");int checkedRooms=0;
        try
        {
            foreach(string name in paths)
            {
                var s=EditorSceneManager.OpenScene("Assets/Scenes/"+name+".unity",OpenSceneMode.Single);Physics2D.SyncTransforms();
                T[] All<T>()where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
                var doors=All<RoomTransition>().Where(x=>x.gameObject.activeInHierarchy).ToArray();var foes=All<EnemyBase>().Where(x=>x.gameObject.activeInHierarchy).ToArray();var waves=All<EnemyGauntletRoom>().Where(x=>x.gameObject.activeInHierarchy).ToArray();
                var e=All<RoomBoundaryEnclosure>().Single();report.AppendLine($"\n## {name}: {doors.Length} doors, {foes.Length} active foes, {waves.Length} active gauntlets. Bounds [{e.left:F2},{e.right:F2}] × [{e.bottom:F2},{e.top:F2}].");
                if(doors.Length<3||foes.Length>0||waves.Length>0)throw new InvalidOperationException(name+" is no longer a peaceful multi-link hub.");
                foreach(var c in doors.Cast<Component>().Concat(All<RoomEntryPoint>()).Concat(All<Checkpoint>()).Concat(All<PersistentConversation>()).Concat(All<NearbyDialogue>()).Concat(All<FieldDispatchBoard>()).Where(x=>x.gameObject.activeInHierarchy))report.AppendLine($"- {c.GetType().Name}: {c.name}, {c.transform.position}");
                foreach(var l in All<TextMeshPro>().Where(x=>x.gameObject.activeInHierarchy&&x.enabled)){var p=l.transform.position;report.AppendLine($"- Label {l.name}: {p} size {l.rectTransform.rect.size}, font {l.fontSize:F1}");}
                // Record actual solid obstacles above the main approach and all ground-level protected marker x ranges.
                foreach(var c in All<BoxCollider2D>().Where(c=>c.gameObject.activeInHierarchy&&c.enabled&&!c.isTrigger&&c.gameObject.layer==LayerMask.NameToLayer("Ground")&&c.GetComponentInParent<RoomBoundaryEnclosure>()==null))report.AppendLine($"- Solid box {c.name}: {c.bounds.min} .. {c.bounds.max}");
                checkedRooms++;
            }
            string path=Path.Combine("Docs","QA-PeacefulHubLayout-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".md");File.WriteAllText(path,report.ToString());Debug.Log($"PEACEFUL HUB SURVEY PASSED: {checkedRooms}/13 rooms, actual marked objects and solid obstacles. {path}");
        }
        catch(Exception ex){Debug.LogError("PEACEFUL HUB SURVEY FAILED: "+ex);}
        finally{if(!string.IsNullOrEmpty(previous))EditorSceneManager.OpenScene(previous,OpenSceneMode.Single);}
    }
}
#endif
