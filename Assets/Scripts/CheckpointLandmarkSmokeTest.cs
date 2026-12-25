#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class CheckpointLandmarkSmokeTest
{
    static bool running,rest;
    static int step;
    static double next,deadline;
    static Keyboard kb;
    static Vector3 saved;
    static string scene;
    static Checkpoint target;
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static Checkpoint FindTarget()=>SceneManager.GetActiveScene().GetRootGameObjects()
        .SelectMany(g=>g.GetComponentsInChildren<Checkpoint>(true))
        .Where(c=>c.RestoresHealth==rest && c.GetComponent<CheckpointBeaconVisual>()!=null&&(scene!="HarvestStampingGallery"||c.name=="Cutoff landing rest"))
        .OrderBy(c=>c.transform.position.x).First();
    [MenuItem("Tools/Room Design/Smoke Test Checkpoint Landmarks")]
    static void Begin()
    {
        scene=SceneManager.GetActiveScene().name;
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||running||(scene!="Castle2"&&scene!="DropfieldRoyalDispatch"&&scene!="HarvestStampingGallery"))
        {Debug.LogWarning("Start Castle2, Royal Dispatch or Stamping Gallery directly in Play Mode without a save slot.");return;}
        rest=scene=="DropfieldRoyalDispatch"||scene=="HarvestStampingGallery";running=true;step=0;next=EditorApplication.timeSinceStartup+1.0;deadline=next+35;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        var now=EditorApplication.timeSinceStartup;if(now<next)return;
        try
        {
            Check(!PlayerSaveSystem.HasActiveSlot&&now<deadline&&SceneManager.GetActiveScene().name==scene,"isolated scene retained");
            switch(step)
            {
                case 0:
                    kb=InputSystem.AddDevice<Keyboard>("CheckpointLandmarkKeyboard");
                    target=FindTarget();var visual=target.GetComponent<CheckpointBeaconVisual>();
                    Check(visual.Ready&&visual.IsRest==rest&&visual.VisibleRole.StartsWith(rest?"REST":"RECOVERY"),"correct visible role");
                    Check(target.GetComponent<SpriteRenderer>().sprite==null&&!target.GetComponent<SpriteRenderer>().enabled,"root has no star");
                    Place(target.transform.position.x+(scene=="HarvestStampingGallery"?5.5f:-5.5f),scene=="HarvestStampingGallery"?40.74f:rest?2.74f:2.25f);
                    PlayerData.RemoveHP(1);Advance(1.15);break;
                case 1:
                    Check(Hero().isGrounded&&PlayerData.HP==PlayerData.MaxHP-1,"injured hero safely grounded");
                    Keys(scene=="HarvestStampingGallery"?Key.A:Key.D);Advance(.05);break;
                case 2:
                    if(!target.GetComponent<CheckpointBeaconVisual>().IsCurrentCheckpoint&&(scene=="HarvestStampingGallery"?Hero().transform.position.x>target.transform.position.x-1.4f:Hero().transform.position.x<target.transform.position.x+1.4f)){next=now+.04;break;}
                    Keys();Advance(.5);break;
                case 3:
                    var marker=target.GetComponent<CheckpointBeaconVisual>();
                    Check(marker.IsCurrentCheckpoint&&marker.VisibleRole.Contains("ACTIVE"),"actual approach shows activated role");
                    Check(PlayerData.HP==PlayerData.MaxHP-(rest?0:1),"correct healing behavior");
                    var d=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(d);saved=d.checkpointRespawnPosition;
                    Check(d.hasCheckpointRespawnPosition&&d.checkpointRespawnSceneName==scene&&Vector2.Distance(saved,target.transform.position)<4f,"saved local checkpoint anchor");
                    Advance(1.1);break;
                case 4:
                    PlayerData.RemoveHP(PlayerData.MaxHP+1);Check(PlayerData.HP==0,"real death triggered");Advance(5.5);break;
                case 5:
                    target=FindTarget();marker=target.GetComponent<CheckpointBeaconVisual>();
                    Check(PlayerData.HP==PlayerData.MaxHP&&Hero().isGrounded&&Vector2.Distance(Hero().transform.position,saved)<1.2f,"restored at same anchor, full health");
                    Check(marker.IsCurrentCheckpoint&&marker.VisibleRole.Contains("ACTIVE"),"active role survives actual retry");
                    Debug.Log("CHECKPOINT LANDMARK SMOKE TEST PASSED: "+(rest?"REST":"RECOVERY")+" role, actual walking activation, healing behavior, saved position, death and active-state restoration.");
                    Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch(Exception e){Debug.LogError("CHECKPOINT LANDMARK SMOKE TEST FAILED phase "+step+": "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    static void Place(float x,float y){var h=Hero();h.transform.position=new Vector3(x,y,0);var rb=h.GetComponent<Rigidbody2D>();rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Advance(double delay){step++;next=EditorApplication.timeSinceStartup+delay;}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);Debug.Log("Checkpoint landmark test: "+message);}
    static void OnPlay(PlayModeStateChange state){if(state==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;running=false;}
}
#endif
