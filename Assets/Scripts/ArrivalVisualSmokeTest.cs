#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Actual Game View captures for original project visual QA. This is
/// a local direct-scene fixture, not a claim of a continuous campaign run.</summary>
public static class ArrivalVisualSmokeTest
{
    static double at,deadline;
    static string sceneName,entryId,image,report,selectionReason;
    static bool capturing,requested;
    [MenuItem("Tools/Adventure QA/Capture Current Room Arrival")]
    static void Capture()
    {
        try{CaptureChecked();}catch(Exception ex){Debug.LogError("ARRIVAL VISUAL "+SceneManager.GetActiveScene().name+" SMOKE TEST FAILED: "+ex);Stop();if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();}
    }
    static void CaptureChecked()
    {
        if(capturing||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot){Debug.LogWarning("Use fresh isolated Play Mode with no active slot.");return;}
        string saveRoot=SessionState.GetString("BreakfastWar.QA.SaveRoot","");
        if(string.IsNullOrWhiteSpace(saveRoot)||!string.Equals(PlayerSaveSystem.SaveDirectoryPath,saveRoot,StringComparison.Ordinal)){Debug.LogWarning("Run from the isolated visual QA suite.");return;}
        var scene=SceneManager.GetActiveScene();sceneName=scene.name;entryId="";
        var graph=SceneMapDataLoader.Load();var depths=graph.GetReachableDepths();
        var entries=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<RoomEntryPoint>(true)).Where(e=>e.gameObject.activeInHierarchy&&!string.IsNullOrWhiteSpace(e.entryId)).ToArray();
        var incoming=graph.Connections.Where(c=>c.toScene==sceneName).OrderBy(c=>depths.TryGetValue(c.fromScene,out int d)?d:int.MaxValue).ToArray();
        // The unweighted graph can prefer a later return or secret shortcut
        // over the genuine rescue sequence. Pin the documented primary Export
        // arrivals and verify the actual graph edge and serialized entry.
        string preferred=sceneName switch
        {
            "ArchiveErasedAnnex"=>"ArchiveSpecialCollections",
            "ArchiveFootnotes"=>"Castle12",
            "ArchiveIndexVault"=>"ArchiveFootnotes",
            "ArchivePalimpsestStacks"=>"ArchiveSealedBindery",
            "ArchiveQuillCourt"=>"ArchiveFootnotes",
            "ArchiveSealedBindery"=>"ArchiveErasedAnnex",
            "ArchiveSpecialCollections"=>"ArchiveQuillCourt",
            "Castle10"=>"Castle9",
            "Castle11"=>"Castle10",
            "Castle12"=>"Castle11",
            "Castle2"=>"CastleStart",
            "Castle3"=>"Castle2",
            "Castle4"=>"Castle3",
            "Castle5"=>"Castle2",
            "Castle6"=>"CastleStart",
            "Castle7"=>"Castle2",
            "Castle8"=>"Castle5",
            "Castle9"=>"Castle4",
            "CastleAshenParapets"=>"Castle4",
            "CastleBrokenAqueduct"=>"Castle8",
            "CastleGarrisonBattlements"=>"Castle6",
            "CastleMillAnnex"=>"Castle6",
            "DropfieldAirmailYards"=>"DropfieldTetherSpire",
            "DropfieldCrosswind"=>"YeastRestOven",
            "DropfieldDispatchLanding"=>"DropfieldLiftWorks",
            "DropfieldLiftWorks"=>"DropfieldWatchPost",
            "DropfieldRoyalDispatch"=>"DropfieldDispatchLanding",
            "DropfieldTetherSpire"=>"DropfieldWatchPost",
            "DropfieldWatchPost"=>"DropfieldCrosswind",
            "DropfieldWindspan"=>"DropfieldRoyalDispatch",
            "ExportCatchWorks"=>"HarvestMotherKitchen",
            "ExportEndingGranaries"=>"ExportYard",
            "ExportEndingSchool"=>"ExportYard",
            "ExportEndingWatch"=>"ExportYard",
            "ExportHighChain"=>"ExportReflectionGallery",
            "ExportLastDispatchViaduct"=>"ExportHighChain",
            "ExportReflectionGallery"=>"ExportCatchWorks",
            "ExportYard"=>"ExportHighChain",
            "GarrisonBellFoundry"=>"Castle6",
            "GarrisonEastMillRoof"=>"CastleMillAnnex",
            "GarrisonFloodedBarracks"=>"CastleMillAnnex",
            "GarrisonQuietAcre"=>"CastleGarrisonBattlements",
            "GarrisonRoofworks"=>"GarrisonFloodedBarracks",
            "GarrisonWhiteCartRoad"=>"GarrisonQuietAcre",
            "HarvestFreightJunction"=>"HarvestServiceOutlet",
            "HarvestInspectionOffice"=>"HarvestReceivingHall",
            "HarvestKitchenVestibule"=>"HarvestSortingGallery",
            "HarvestMotherKitchen"=>"HarvestKitchenVestibule",
            "HarvestPersonnelOffice"=>"HarvestSortingGallery",
            "HarvestRailSwitchyard"=>"HarvestServiceOutlet",
            "HarvestReceivingHall"=>"DropfieldWindspan",
            "HarvestRejectFoundry"=>"HarvestPersonnelOffice",
            "HarvestServiceOutlet"=>"HarvestStampingGallery",
            "HarvestSortingGallery"=>"HarvestFreightJunction",
            "HarvestStampingGallery"=>"HarvestInspectionOffice",
            "SyrupworksCounterflowReservoir"=>"SyrupworksPressureLock",
            "SyrupworksDecantingGallery"=>"SyrupworksCounterflowReservoir",
            "SyrupworksEqualizationHall"=>"SyrupworksDecantingGallery",
            "SyrupworksPressureLock"=>"SyrupworksRailhead",
            "SyrupworksPumpHall"=>"SyrupworksPressureLock",
            "SyrupworksRailhead"=>"Castle12",
            "SyrupworksServiceTunnel"=>"SyrupworksPumpHall",
            "YeastCultureNursery"=>"YeastProofingGalleries",
            "YeastFermentationChimneys"=>"YeastRestOven",
            "YeastProofingCarousel"=>"YeastCultureNursery",
            "YeastProofingGalleries"=>"SyrupworksServiceTunnel",
            "YeastRestOven"=>"YeastProofingGalleries",
            "YeastSporeHollows"=>"YeastProofingGalleries",
            "YeastStarterVault"=>"YeastSporeHollows",
            _=>null
        };
        selectionReason="Graph-derived direct fixture (may choose a return route)";
        if(preferred!=null)
        {
            string expected=(sceneName=="Castle2"||sceneName=="Castle6")?preferred+"To"+sceneName:preferred+"to"+sceneName;
            if(!incoming.Any(c=>c.fromScene==preferred)||!entries.Any(e=>e.entryId==expected))throw new InvalidOperationException("Missing documented primary entry: "+expected);
            entryId=expected;selectionReason="Documented primary route from "+preferred;
        }
        else if(sceneName!="CastleStart")foreach(var c in incoming){var found=entries.FirstOrDefault(e=>e.entryId==c.fromScene+"to"+sceneName);if(found!=null){entryId=found.entryId;break;}}
        if(sceneName!="CastleStart"&&string.IsNullOrEmpty(entryId)&&incoming.Length>0&&entries.Length>0){entryId=entries.OrderBy(e=>e.entryId,StringComparer.Ordinal).First().entryId;selectionReason="Existing authored entry fallback";}
        if(string.IsNullOrEmpty(entryId))selectionReason=sceneName=="CastleStart"?"Actual authored new-game start":"Authored default scene start";
        if(!string.IsNullOrEmpty(entryId)){RoomTransitionData.SetTarget(sceneName,entryId);RoomSpawnResolver.ResolveLoadedScene(scene);Physics2D.SyncTransforms();}
        string run=SessionState.GetString("BreakfastWar.QA.RunId",DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        if(run.IndexOfAny(Path.GetInvalidFileNameChars())>=0||run.Contains(".."))throw new InvalidOperationException("Invalid visual run ID");
        string folder=Path.GetFullPath(Path.Combine("Docs","ArrivalQA-"+run));Directory.CreateDirectory(folder);
        image=Path.Combine(folder,sceneName+".png");report=Path.Combine(folder,sceneName+".txt");
        if(File.Exists(image)||File.Exists(report)){Debug.LogError("ARRIVAL VISUAL "+sceneName+" SMOKE TEST FAILED: refusing to overwrite an existing screenshot.");EditorApplication.ExitPlaymode();return;}
        capturing=true;requested=false;at=EditorApplication.timeSinceStartup+1.1;deadline=at+10;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<at)return;
        try
        {
            if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=sceneName||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolated scene or capture timeout.");
            var hero=UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();var camera=Camera.main;
            if(hero==null||camera==null)throw new InvalidOperationException("Missing real hero or game camera.");
            if(!requested)
            {
                var pos=hero.transform.position;var viewport=camera.WorldToViewportPoint(pos);
                File.WriteAllText(report,"Room: "+sceneName+"\nFixture entry: "+(string.IsNullOrEmpty(entryId)?"authored scene default":entryId)+"\nEntry selection: "+selectionReason+"\nHero: "+pos+"\nCamera viewport: "+viewport+"\nGrounded: "+hero.isGrounded+" Swimming: "+hero.isSwimming+"\nHP: "+PlayerData.HP+"/"+PlayerData.MaxHP+"\nNo active slot. No enemies disabled or rewards granted.\n");
                ScreenCapture.CaptureScreenshot(image,1);requested=true;at=EditorApplication.timeSinceStartup+.3;return;
            }
            if(!File.Exists(image)||new FileInfo(image).Length<1000){at=EditorApplication.timeSinceStartup+.15;return;}
            var bytes=File.ReadAllBytes(image);if(bytes.Length<24||bytes[0]!=137||bytes[1]!=80||bytes[2]!=78||bytes[3]!=71)throw new InvalidOperationException("No valid game screenshot.");
            Debug.Log("ARRIVAL VISUAL "+sceneName+" SMOKE TEST PASSED: "+Path.GetFileName(image)+" captured for review. This does not certify visual quality.");
        }
        catch(Exception e){Debug.LogError("ARRIVAL VISUAL "+sceneName+" SMOKE TEST FAILED: "+e);}
        Stop();EditorApplication.ExitPlaymode();
    }
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){capturing=false;requested=false;EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;}
}
#endif
