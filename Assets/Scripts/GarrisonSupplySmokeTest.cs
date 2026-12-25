#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class GarrisonSupplySmokeTest
{
    private static Keyboard keyboard;
    private static int step;
    private static double next;
    private static bool running;

    [MenuItem("Tools/Opening Chapter/Smoke Test Garrison Supply")]
    private static void Begin()
    {
        if (!EditorApplication.isPlaying || PlayerSaveSystem.HasActiveSlot || running ||
            SceneManager.GetActiveScene().name != "Castle6")
        {
            Debug.LogWarning("Open Castle6 directly in Play Mode, without an active save slot.");
            return;
        }
        running=true; step=0; next=EditorApplication.timeSinceStartup+1.2;
        EditorApplication.update+=Tick;
        EditorApplication.playModeStateChanged+=OnPlayMode;
    }

    private static void Tick()
    {
        if (EditorApplication.timeSinceStartup<next) return;
        try
        {
            if (PlayerSaveSystem.HasActiveSlot) throw new InvalidOperationException("Test must remain isolated");
            switch(step++)
            {
                case 0:
                    Check(PlayerData.Coins==0 && PlayerData.MaxHP==3,"Fresh traveler has no currency or upgrades");
                    keyboard=InputSystem.AddDevice<Keyboard>("StickmanSupplyTestKeyboard");
                    Place(-25,2.75f);
                    Wait(.6);
                    break;
                case 1: KeyE(true); Wait(.35); break;
                case 2:
                    KeyE(false);
                    Check(!Shop().Purchased && PlayerData.Coins==0 && PlayerData.MaxHP==3,"Unaffordable interaction gives no reward");
                    Check(GameObject.Find("Garrison end").GetComponent<TMPro.TextMeshPro>().text.Contains("Need 25 more"),"Sign shows missing coins");
                    PlayerData.AddCoins(30);
                    Wait(.55);
                    break;
                case 3:
                    Check(GameObject.Find("Garrison end").GetComponent<TMPro.TextMeshPro>().text.Contains("purchase"),"Affordable sign shows purchase command");
                    Debug.Log("Supply post preview ready.");
                    Wait(12);
                    break;
                case 4: KeyE(true); Wait(.35); break;
                case 5:
                    KeyE(false);
                    Check(Shop().Purchased && PlayerData.Coins==5 && PlayerData.MaxHP==4,"Real E press buys exactly one heart for 25 coins");
                    Check(!GameObject.Find("Permanent heart stock indicator").GetComponent<SpriteRenderer>().enabled,"Sold stock disappears");
                    Check(GameObject.Find("Garrison end").GetComponent<TMPro.TextMeshPro>().text.Contains("Harness issued"),"Sold-out sign shows purchase result");
                    PlayerData.AddCoins(30);
                    Wait(.35);
                    break;
                case 6: KeyE(true); Wait(.35); break;
                case 7:
                    KeyE(false);
                    Check(PlayerData.Coins==35 && PlayerData.MaxHP==4,"Repeated interaction cannot charge or regrant");
                    Place(-83.8f,2.75f); Wait(2.5); break;
                case 8:
                    Check(SceneManager.GetActiveScene().name=="CastleStart","Return route still works");
                    Place(-76.3f,2.75f); Wait(.5); break;
                case 9: KeyE(true); Wait(.35); break;
                case 10: KeyE(false); Wait(2.4); break;
                case 11:
                    Check(SceneManager.GetActiveScene().name=="Castle6","Player revisits Garrison");
                    Check(Shop().Purchased && PlayerData.MaxHP==4,"Merchant stock and awarded heart persist on revisit");
                    Debug.Log("GARRISON SUPPLY SMOKE TEST PASSED.");
                    Stop(); EditorApplication.ExitPlaymode();
                    break;
            }
        }
        catch(Exception error)
        {
            Debug.LogError("GARRISON SUPPLY SMOKE TEST FAILED: "+error);
            Stop(); EditorApplication.ExitPlaymode();
        }
    }
    private static GarrisonSupplyPost Shop()=>UnityEngine.Object.FindAnyObjectByType<GarrisonSupplyPost>();
    private static void Place(float x,float y)
    {
        JonCharacterController player=UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
        player.transform.position=new Vector3(x,y,0);
        Rigidbody2D body=player.GetComponent<Rigidbody2D>();
        body.position=player.transform.position;body.linearVelocity=Vector2.zero;
        Physics2D.SyncTransforms();
    }
    private static void KeyE(bool down)=>InputSystem.QueueStateEvent(keyboard,down?new KeyboardState(Key.E):new KeyboardState());
    private static void Wait(double seconds)=>next=EditorApplication.timeSinceStartup+seconds;
    private static void Check(bool valid,string desc)
    {
        if(!valid)throw new InvalidOperationException(desc);
        Debug.Log("Supply test: "+desc);
    }
    private static void OnPlayMode(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop()
    {
        EditorApplication.update-=Tick; EditorApplication.playModeStateChanged-=OnPlayMode;
        if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);
        keyboard=null; running=false;
    }
}
#endif
