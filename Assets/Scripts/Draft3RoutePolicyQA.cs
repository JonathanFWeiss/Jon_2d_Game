#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Draft3RoutePolicyQA
{
    [MenuItem("Tools/Adventure QA/Validate Draft 3 Early Story Policy")]
    public static void Validate()
    {
        var results=new List<string>();
        var items=new HashSet<string>();
        var flags=new HashSet<string>();
        bool Item(string s)=>items.Contains(s);
        bool Flag(string s)=>flags.Contains(s);
        string Block(string from,string to)=>Draft3StoryRoute.StoryBlock(from,to,Item,Flag);
        bool Beat(string track,string beat)=>Draft3StoryRoute.BeatAllowed(track,beat,Item,Flag);
        void Check(bool success,string name){if(!success)throw new InvalidOperationException(name);results.Add("PASS "+name);}
        Check(Block("CastleStart","Castle2")==""&&Beat("miller-equipment","millhand")&&!Beat("draft3-miller","millhand"),"Legacy route, prior Miller and no duplicate dialogue preserved");
        Check(Draft3StoryRoute.EffectiveInventoryItem("Castle6","CastleMillAnnex","MillAnnexLatch",false)=="MillAnnexLatch","Legacy annex lock unchanged");
        flags.Add(Draft3StoryRoute.RouteFlag);
        Check(Block("CastleStart","Castle2")!=""&&Block("Castle6","CastleGarrisonBattlements")!=""&&!Beat("pip-quiet-acre","the-quiet-acre"),"Contract cannot be skipped");
        flags.Add(Draft3StoryRoute.Contract);
        Check(Block("Castle6","CastleGarrisonBattlements")==""&&Block("CastleGarrisonBattlements","GarrisonQuietAcre")==""&&Beat("pip-quiet-acre","the-quiet-acre"),"Signed contract opens Quiet Acre");
        Check(Block("Castle2","Castle3")!=""&&!Beat("brindle-roof-duel","first-chalk"),"Missing field dialogue blocks Captain and Brindle");
        flags.Add(Draft3StoryRoute.Acre);
        Check(Block("Castle2","Castle3")!="","Wall Jump remains required");
        items.Add(PlayerData.WallJumpPickupItemName);
        Check(Block("Castle2","Castle3")==""&&Block("Castle6","CastleMillAnnex")!="","Wall Jump opens First Stack, not Brindle");
        items.Add(PlayerData.DashPickupItemName);
        Check(Block("Castle6","CastleMillAnnex")==""&&Block("CastleMillAnnex","GarrisonEastMillRoof")==""&&Beat("brindle-roof-duel","first-chalk"),"Earned Dash allows Brindle");
        Check(Draft3StoryRoute.EffectiveInventoryItem("Castle6","CastleMillAnnex","MillAnnexLatch",true)==PlayerData.DashPickupItemName&&!Beat("miller-equipment","millhand")&&!Beat("draft3-miller","millhand"),"No circular glove grant or early legacy handoff");
        items.Add(BrindleDropCaptain.DuelItem);
        Check(!Beat("draft3-miller","millhand")&&!Beat("brindle-roof-watch","terms-of-surrender"),"Boss reward alone does not skip yield");
        flags.Add(Draft3StoryRoute.Yield);
        Check(Beat("draft3-miller","millhand")&&!Beat("brindle-roof-watch","terms-of-surrender"),"Bess unlocked after yield, not watch yet");
        flags.Add(Draft3StoryRoute.Glove);items.Add(MillhandPullSwitch.AbilityItemName);
        Check(!Beat("brindle-roof-watch","terms-of-surrender")&&!Beat("quiet-acre-collector","a-clean-plate"),"Glove alone cannot skip wrapper");
        flags.Add(Draft3StoryRoute.Wrapper);
        Check(Beat("brindle-roof-watch","terms-of-surrender")&&!Beat("quiet-acre-collector","a-clean-plate"),"Wrapper opens watch");
        flags.Add(Draft3StoryRoute.Watch);
        Check(Beat("quiet-acre-collector","a-clean-plate")&&!Beat("king-contract","the-second-wage"),"Watch opens Collector, not wage");
        flags.Add(Draft3StoryRoute.Collector);
        Check(Beat("king-contract","the-second-wage")&&Block("Castle3","Castle4")!=""&&Block("GarrisonQuietAcre","GarrisonWhiteCartRoad")!="","Collector opens wage; not later route");
        flags.Add(Draft3StoryRoute.Wage);items.Add("JulianGraveWarrant");
        Check(Block("Castle3","Castle4")!=""&&Block("GarrisonQuietAcre","GarrisonWhiteCartRoad")==""&&Block("Castle2","Castle7")!=""&&Block("Castle2","Castle5")!="","Warrant unlocks actual White Cart route only; later route must follow source fork.");
        items.Add("WhiteCartRoadOpen");Check(Beat(Draft3CivilInterval.Track,"the-replacement")&&Block("GarrisonWhiteCartRoad","Castle9")!="","Physical ring permits civil interval, not Depot exit.");
        flags.Add(Draft3CivilInterval.Finished);Check(Block("GarrisonWhiteCartRoad","Castle9")==""&&Block("Castle3","Castle4")!="","Civil interval completion unlocks hatch only, not bypass.");
        items.Add("WhiteCartRoadReturn");Check(Block("Castle3","Castle4")==""&&Block("Castle2","Castle7")==""&&Block("Castle2","Castle5")=="","Crossing and physically opening White Cart hatch allows later routes.");
        var track=ConversationCatalog.Get(Draft3StoryRoute.MillerTrack);
        Check(track!=null&&track.beats.Length==2&&track.beats[0].lines.Length==8&&track.beats[1].lines.Length==9&&track.beats[0].grantItem==MillhandPullSwitch.AbilityItemName&&string.IsNullOrEmpty(track.beats[1].grantItem),"Unity catalog recognizes both new original source beats and one glove reward");
        var scene=SceneManager.GetSceneByName("GarrisonEastMillRoof");
        bool opened=!scene.isLoaded;
        if(opened)scene=EditorSceneManager.OpenScene("Assets/Scenes/GarrisonEastMillRoof.unity",OpenSceneMode.Additive);
        try
        {
            var presence=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Draft3MillerPresence>(true)).Single();
            var talk=presence.actor.GetComponent<PersistentConversation>();
            Check(!presence.actor.activeSelf&&talk!=null&&new SerializedObject(talk).FindProperty("conversationId").stringValue==Draft3StoryRoute.MillerTrack,"Authored Bess actor is present and initially hidden");
        }
        finally{if(opened)EditorSceneManager.CloseScene(scene,true);}
        Directory.CreateDirectory("Docs");
        string report="Docs/QA-Draft3EarlyRoutePolicy-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".md";
        File.WriteAllLines(report,new[]{"# Draft 3 early route policy / Edit Mode","", "Synthetic prerequisite policy plus actual catalog and authored actor. Not an end-to-end playthrough.",""}.Concat(results));
        Debug.Log("DRAFT 3 ROUTE POLICY PASSED: "+results.Count+" checks. "+report);
    }
}
#endif
