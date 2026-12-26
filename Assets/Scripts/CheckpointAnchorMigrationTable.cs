using System;
using System.Linq;
using UnityEngine;

/// <summary>Exact legacy-coordinate repairs for specific authored checkpoint
/// markers. Never relocates a player based on proximity to a generic checkpoint.</summary>
public static class CheckpointAnchorMigrationTable
{
    [Serializable] public sealed class Entry
    {
        public string scene,marker;
        public Vector3 from,to;
    }
    [Serializable] public sealed class Data{public int version=1;public Entry[] entries=Array.Empty<Entry>();}
    const float MatchTolerance=.06f;
    static Data Read(){var a=Resources.Load<TextAsset>("CheckpointAnchorMigrations");return a==null?null:JsonUtility.FromJson<Data>(a.text);}
    public static Vector3 Resolve(string scene,Vector3 previous)
    {
        var entries=Read()?.entries;if(entries==null||string.IsNullOrWhiteSpace(scene))return previous;
        var matches=entries.Where(e=>e!=null&&string.Equals(e.scene,scene,StringComparison.Ordinal)&&Vector3.Distance(e.from,previous)<MatchTolerance).ToArray();
        if(matches.Length==0)return previous;
        if(matches.Length!=1||string.IsNullOrWhiteSpace(matches[0].marker)||float.IsNaN(matches[0].to.x)||float.IsNaN(matches[0].to.y)||float.IsInfinity(matches[0].to.x)||float.IsInfinity(matches[0].to.y))
        {Debug.LogWarning("Ambiguous or invalid exact checkpoint relocation; previous position retained for "+scene);return previous;}
        return matches[0].to;
    }
#if UNITY_EDITOR
    [UnityEditor.MenuItem("Tools/Opening Chapter/Validate Exact Checkpoint Legacy Migrations")]
    static void Validate()
    {
        var data=Read();if(data==null||data.entries==null){Debug.LogError("No authored checkpoint migration table.");return;}
        int n=0;var atlas=Resources.Load<TextAsset>("RoomFootprints");var rooms=atlas==null?null:JsonUtility.FromJson<RoomMapAtlasData>(atlas.text);
        foreach(var row in data.entries){if(row==null||string.IsNullOrWhiteSpace(row.scene)||string.IsNullOrWhiteSpace(row.marker)||Vector3.Distance(row.from,row.to)<MatchTolerance||rooms?.rooms?.Exists(r=>r.scene==row.scene)!=true||data.entries.Count(e=>e!=null&&e.scene==row.scene&&Vector3.Distance(e.from,row.from)<MatchTolerance*2)!=1||data.entries.Any(e=>e!=null&&e.scene==row.scene&&Vector3.Distance(e.from,row.to)<MatchTolerance))throw new InvalidOperationException("Invalid, ambiguous, or chained checkpoint repair "+row?.scene+"/"+row?.marker);
            if(Resolve(row.scene,row.from)!=row.to||Resolve("UnrelatedRoom",row.from)!=row.from||Resolve(row.scene,row.to)!=row.to)throw new InvalidOperationException("Exact compatibility failed "+row.scene+"/"+row.marker);n++;}
        Debug.Log("EXACT CHECKPOINT MIGRATION TABLE PASSED: "+n+" unique authored anchor substitutions, unrelated room and current position untouched.");
    }
#endif
}
