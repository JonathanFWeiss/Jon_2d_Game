#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

/// <summary>Actual 3-HP breakable wall sword hits and separate damage-plane
/// contact in isolated local fixtures. No enemy or damage rule changes.</summary>
public static class LegacyHazardWallSmokeTest
{
    static Keyboard kb;static Gamepad pad;static bool running,wallCase;static int phase,strikes,coins,initialHp;static double next,deadline;
    static DestructibleWall wall;static Material original;static Vector3 initialPosition;
    static string Result=>wallCase?"LEGACY CRACKED WALL SMOKE TEST":"LEGACY LOWER HAZARD SMOKE TEST";
    [MenuItem("Tools/Adventure QA/Smoke Test Original Cracked Wall Sword Hits")]
    static void StartWall()=>Begin(true);
    [MenuItem("Tools/Adventure QA/Smoke Test Original Lower Damage Liquid")]
    static void StartHazard()=>Begin(false);
    static void Begin(bool isWall)
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||running||
            SceneManager.GetActiveScene().name!=(isWall?"CastleStart":"Castle2")||
            string.IsNullOrEmpty(SessionState.GetString("BreakfastWar.QA.SaveRoot",""))){Debug.LogWarning("Use the isolated original hazard/wall fixture.");return;}
        running=true;wallCase=isWall;phase=0;strikes=0;next=EditorApplication.timeSinceStartup+1.3;deadline=next+35;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);Debug.Log(Result+": "+message);}
    static void Place(Vector3 p){var hero=Hero();hero.transform.position=p;var rb=hero.GetComponent<Rigidbody2D>();rb.position=p;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys){InputSystem.QueueStateEvent(kb,new KeyboardState(keys));InputSystem.Update();}
    static void Pad(params GamepadButton[] keys)
    {GamepadState state=new GamepadState();foreach(var button in keys)state=state.WithButton(button);InputSystem.QueueStateEvent(pad,state);InputSystem.Update();}
    static void Tick()
    {
        double t=EditorApplication.timeSinceStartup;if(t<next)return;
        try
        {
            if(t>deadline||PlayerSaveSystem.HasActiveSlot)throw new InvalidOperationException("Lost isolated fixture or timeout.");
            var hero=Hero();
            if(wallCase)
            {
                switch(phase)
                {
                    case 0:
                        kb=InputSystem.AddDevice<Keyboard>("Original wall approach");pad=InputSystem.AddDevice<Gamepad>("Original wall sword");
                        wall=UnityEngine.Object.FindAnyObjectByType<DestructibleWall>();original=wall.GetComponent<SpriteRenderer>().sharedMaterial;
                        Check(wall.hp==3&&original.shader.name=="BreakfastWar/Legacy Surface Presentation"&&original.GetFloat("_Mode")>1.5f,
                            "Original 3-HP wall now has visibly cracked slate material.");
                        coins=PlayerData.Coins;initialHp=PlayerData.HP;
                        Place(new Vector3(-85.6f,2.74f,0));phase++;next=t+.7;break;
                    case 1:
                        Check(hero.isGrounded&&!hero.isDead&&wall.hp==3,"Local actual floor beside original wall and no synthetic damage.");
                        Keys(Key.A);phase++;next=t+.08;break;
                    case 2:
                        Keys();phase++;next=t+.15;break;
                    case 3:
                        var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();Pad(GamepadButton.West);phase++;next=t+.24;break;
                    case 4:
                        Pad();phase++;next=t+.85;break;
                    case 5:
                        strikes++; Debug.Log(Result+": observed wall HP="+(wall==null?"destroyed":wall.hp.ToString())+", hero="+hero.transform.position+", wall="+(wall==null?"none":wall.transform.position.ToString())+", original material restored="+(wall!=null&&wall.GetComponent<SpriteRenderer>().sharedMaterial==original));
                        if(strikes<3)
                        {
                            Check(wall!=null&&wall.hp==3-strikes&&wall.GetComponent<SpriteRenderer>().sharedMaterial==original,
                                "Actual sword hit "+strikes+" removes one HP and original cracked material returns after hit flash.");
                            phase=3;next=t+.15;break;
                        }
                        Check(wall==null&&PlayerData.Coins==coins&&PlayerData.HP==initialHp,
                            "Third actual sword hit destroys original wall; no enemy coins or contact damage were added.");
                        Debug.Log(Result+" PASSED: three real accepted sword strikes, original hit flash, physical wall destroyed.");Stop();EditorApplication.ExitPlaymode();break;
                }
            }
            else
            {
                switch(phase)
                {
                    case 0:
                        var hazard=GameObject.Find("WaterHazard").GetComponent<WaterHazard>();
                        var area=hazard.GetComponent<Collider2D>();
                        var material=hazard.GetComponent<SpriteRenderer>().sharedMaterial;
                        Check(hero.isGrounded&&PlayerData.HP==PlayerData.MaxHP&&area.isTrigger&&
                              material.shader.name=="BreakfastWar/Legacy Surface Presentation"&&material.GetColor("_Rim").r>.8f,
                              "Actual healthy local start and separate lower danger trigger with original warm warning appearance.");
                        initialHp=PlayerData.HP;initialPosition=hero.transform.position;
                        Place(area.bounds.center);phase++;next=t+.8;break;
                    case 1:
                        Check(PlayerData.HP==initialHp-1&&hero.isGrounded&&Vector3.Distance(hero.transform.position,initialPosition)<2f,
                            "Actual lower damage-plane contact cost one heart and returned to the previous real grounded bank.");
                        Debug.Log(Result+" PASSED: actual trigger costs one heart and returns to previous safe ground.");Stop();EditorApplication.ExitPlaymode();break;
                }
            }
        }
        catch(Exception e){Debug.LogError(Result+" FAILED phase "+phase+": "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    static void OnPlay(PlayModeStateChange state){if(state==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;running=false;}
}
#endif
