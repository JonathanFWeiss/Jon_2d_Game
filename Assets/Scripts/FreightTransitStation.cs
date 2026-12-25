using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>The neutral freight network is deliberately separate from room doors.
/// A post must be physically registered in a visited refuge, and the ordinary
/// room graph must still be reachable with the player's earned inventory.</summary>
public sealed class FreightTransitStation : MonoBehaviour
{
    public sealed class Stop
    {
        public readonly string Scene,Name;
        public readonly float X;
        public Stop(string scene,string name,float x){Scene=scene;Name=name;X=x;}
        public string Registration=>RegistrationItem(Scene);
        public string Entry=>EntryId(Scene);
    }
    public static readonly IReadOnlyList<Stop> Stops=Array.AsReadOnly(new[]{
        new Stop("Castle6","Donut Garrison",-77.2f),
        new Stop("Castle12","Neutral Station",-77.4f),
        new Stop("SyrupworksServiceTunnel","Service Tunnel",-78.8f),
        new Stop("YeastRestOven","Rest Oven",-74.6f),
        new Stop("ArchiveQuillCourt","Reading Court",-79.3f),
        new Stop("DropfieldDispatchLanding","Dispatch Landing",-74.6f),
        new Stop("HarvestInspectionOffice","Inspection Office",-74.8f),
        new Stop("HarvestFreightJunction","Freight Junction",-80.2f)
    });
    public string sceneId;
    public float interactionRadius=2.5f;
    static string pendingArrival;
    public Stop Definition=>Get(sceneId);
    public bool Registered=>IsRegistered(sceneId);
    public static bool NetworkReady=>PlayerData.HasInventoryItem(TransitSealPickup.ItemName);
    public static Stop Get(string scene)=>Stops.FirstOrDefault(s=>s.Scene==scene);
    public static string RegistrationItem(string scene)=>"FreightRegistration:"+scene;
    public static string EntryId(string scene)=>"FreightArrival:"+scene;
    public static bool IsRegistered(string scene)=>Get(scene)!=null&&PlayerData.HasVisitedScene(scene)&&PlayerData.HasInventoryItem(RegistrationItem(scene));
    public bool IsNear(Vector3 p)=>isActiveAndEnabled&&Definition!=null&&gameObject.scene.name==sceneId&&Vector2.Distance(p,transform.position)<=interactionRadius;

    public static HashSet<string> ReachableWithInventory(SceneMapGraph graph,Func<string,bool> hasItem)
    {
        var seen=new HashSet<string>(StringComparer.Ordinal);
        if(graph==null||string.IsNullOrWhiteSpace(graph.StartSceneName)||hasItem==null)return seen;
        var pending=new Queue<string>();seen.Add(graph.StartSceneName);pending.Enqueue(graph.StartSceneName);
        while(pending.Count>0)
        {
            string current=pending.Dequeue();
            foreach(var c in graph.Connections)
                if(c.fromScene==current&&(string.IsNullOrWhiteSpace(c.requiredInventoryItem)||hasItem(c.requiredInventoryItem))&&seen.Add(c.toScene))pending.Enqueue(c.toScene);
        }
        return seen;
    }
    static HashSet<string> CurrentReachable()=>ReachableWithInventory(SceneMapDataLoader.Load(),PlayerData.HasInventoryItem);
    public bool Register(Vector3 playerPosition)
    {
        if(PlayerData.HP<=0||!IsNear(playerPosition)||!PlayerData.HasVisitedScene(sceneId)||!CurrentReachable().Contains(sceneId))return false;
        bool newlyRegistered=PlayerData.TryGrantUniqueInventoryItem(RegistrationItem(sceneId));
        if(newlyRegistered&&PlayerSaveSystem.HasActiveSlot)PlayerSaveSystem.TrySaveActiveSlot();
        return IsRegistered(sceneId);
    }
    public IReadOnlyList<Stop> Destinations()
    {
        if(!NetworkReady||!Registered)return Array.Empty<Stop>();
        var reachable=CurrentReachable();if(!reachable.Contains(sceneId))return Array.Empty<Stop>();
        return Stops.Where(s=>s.Scene!=sceneId&&reachable.Contains(s.Scene)&&IsRegistered(s.Scene)&&Application.CanStreamedLevelBeLoaded(s.Scene)).ToArray();
    }
    public bool CanDepart(Vector3 p,string destination)=>PlayerData.HP>0&&IsNear(p)&&Destinations().Any(s=>s.Scene==destination)&&!FindObjectsByType<RoomTransition>().Any(d=>d.IsTransitioning);
    public bool Depart(Vector3 p,string destination)
    {
        if(!CanDepart(p,destination))return false;
        var stop=Get(destination);pendingArrival=destination;
        RoomTransitionData.SetTarget(destination,stop.Entry);
        try{SceneManager.LoadScene(destination);return true;}
        catch(Exception ex){pendingArrival=null;RoomTransitionData.ClearTargetEntryId();Debug.LogError("Freight transit failed: "+ex.Message);return false;}
    }
    private void Start()
    {
        if(pendingArrival!=sceneId)return;
        pendingArrival=null;
        var hero=FindAnyObjectByType<JonCharacterController>();var gm=FindAnyObjectByType<GameMaster>();
        if(hero==null||gm==null||Vector2.Distance(hero.transform.position,transform.position)>1.5f||!Registered)
        {Debug.LogWarning("Freight arrival did not resolve to its registered post.");return;}
        // Safe-hub arrivals establish a real recovery anchor. Travel never resets
        // rewards or invents an otherwise unavailable route.
        gm.TrySetCheckpointRespawnPosition(transform.position,0);
        PlayerData.RestoreFullHP();RoomMapProgress.Observe(sceneId,hero.transform.position);
        if(PlayerSaveSystem.HasActiveSlot)PlayerSaveSystem.TrySaveActiveSlot();
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetPending()=>pendingArrival=null;
}
