#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class PersonnelPassageSmokeTest
{
    const string Gallery="HarvestSortingGallery",Office="HarvestPersonnelOffice";static Keyboard kb;static bool running;static int step;static double next,deadline;
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    [MenuItem("Tools/Archive/Smoke Test Personnel Passage")]
    static void Begin(){if(running||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=Gallery){Debug.LogWarning("Start HarvestSortingGallery directly without an active save slot.");return;}running=true;step=0;next=EditorApplication.timeSinceStartup+1.3;deadline=next+35;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    static void Tick(){double now=EditorApplication.timeSinceStartup;if(now<next)return;try{
        if(now>deadline||PlayerSaveSystem.HasActiveSlot)throw new InvalidOperationException("Lost isolation or timeout.");
        switch(step){
            case 0:kb=InputSystem.AddDevice<Keyboard>("PersonnelPassage");foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);Place(19.4f,20.74f);Advance(.4);break;
            case 1:Keys(Key.E);Advance(.3);break;
            case 2:Keys();Advance(2.5);break;
            case 3:
                Check(SceneManager.GetActiveScene().name==Office&&Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x+79.2f)<2,"Actual upper door enters safe Personnel Office");Check(All<PersistentConversation>().Length==1&&!All<InventoryConditionalObject>().Single().target.activeSelf,"Len present but rescued worker absent before bell");Place(-83.84f,2.74f);Advance(.4);break;
            case 4:Keys(Key.E);Advance(.3);break;
            case 5:Keys();Advance(2.5);break;
            case 6:
                Check(SceneManager.GetActiveScene().name==Gallery&&Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x-17.8f)<2&&Mathf.Abs(Hero().transform.position.y-20.74f)<.9f,"Reciprocal door returns to real upper platform safely");
                Debug.Log("PERSONNEL PASSAGE SMOKE TEST PASSED: reciprocal actual input, safe refuge, conditional worker state.");Stop();EditorApplication.ExitPlaymode();break;
        }
    }catch(Exception e){Debug.LogError("PERSONNEL PASSAGE SMOKE TEST FAILED step "+step+": "+e+" hero="+Hero()?.transform.position);Stop();EditorApplication.ExitPlaymode();}}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Place(float x,float y){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Advance(double seconds){step++;next=EditorApplication.timeSinceStartup+seconds;}
    static void Check(bool valid,string message){if(!valid)throw new InvalidOperationException(message);Debug.Log("Personnel passage: "+message);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;running=false;}
}
#endif
