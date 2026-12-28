using System;
using System.Linq;
using UnityEngine;

/// <summary>Only previously authored, now-retired save point locations migrate.
/// Fixed old anchors match exactly; the small saved-position bounds for legacy
/// variable triggers include the original player body overlap. Never route an
/// entire room or touch an unrelated location.</summary>
public static class CampaignCheckpointPruningMigration
{
    [Serializable] public sealed class Entry
    {
        public string scene,marker;public Vector3 from,to,center,size;public bool variable;
    }
    [Serializable] public sealed class Data { public int version=1;public Entry[] entries=Array.Empty<Entry>(); }
    const float Exact=.06f;
    static Data cached;
    public static Data Read()
    {
        if(cached!=null)return cached;
        var a=Resources.Load<TextAsset>("CampaignCheckpointPruningMigrations");
        return cached=a==null?new Data():JsonUtility.FromJson<Data>(a.text);
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset()=>cached=null;
    public static void Invalidate()=>cached=null;
    public static bool Matches(Entry e,string scene,Vector3 p)
    {
        if(e==null||e.scene!=scene)return false;
        if(!e.variable)return Vector3.Distance(e.from,p)<Exact;
        // Original hero collider offset ~(-.07,-.88), size (.52,1.69).
        // A saved player's transform can overlap the old trigger rather
        // than its center. Padding covers that exact physical overlap.
        return Mathf.Abs(p.z-e.center.z)<.3f&&Mathf.Abs(p.x-e.center.x)<=e.size.x*.5f+.45f&&p.y>=e.center.y-e.size.y*.5f-.18f&&p.y<=e.center.y+e.size.y*.5f+1.90f;
    }
    public static bool TryResolve(string scene,Vector3 previous,out Vector3 target)
    {
        target=previous;
        var hits=Read()?.entries?.Where(e=>Matches(e,scene,previous)).ToArray();
        if(hits==null||hits.Length==0)return false;
        if(hits.Any(e=>string.IsNullOrWhiteSpace(e.marker)||Vector3.Distance(e.to,hits[0].to)>.01f)){Debug.LogWarning("Ambiguous retired checkpoint; previous location retained in "+scene);return false;}
        target=hits[0].to;return true;
    }
    public static Vector3 Resolve(string scene,Vector3 previous)=>TryResolve(scene,previous,out var p)?p:previous;
}
