using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable] public sealed class RoomMapCell
{
    public int x,y;
}
[Serializable] public sealed class RoomMapLedge
{
    public float x1,x2,y;
    public string requiredItem;
}
[Serializable] public sealed class RoomMapLandmark
{
    public string kind,label,requiredItem;
    public Vector2 position;
}
[Serializable] public sealed class RoomMapCache
{
    public string id;
    public int value;
    public Vector2 position;
}
[Serializable] public sealed class RoomMapFootprint
{
    public string scene;
    public float cameraMinX,cameraMaxX,cameraMinY,cameraMaxY;
    public List<RoomMapCell> cells=new List<RoomMapCell>();
    public List<RoomMapLedge> ledges=new List<RoomMapLedge>();
    public List<RoomMapLandmark> landmarks=new List<RoomMapLandmark>();
    public List<RoomMapCache> caches=new List<RoomMapCache>();
    public bool CacheVisible(RoomMapCache cache)=>cache!=null&&TravelEquipment.Owned(TravelEquipment.Ledger)&&!PlayerData.HasCollectedCoinPickup(cache.id)&&RoomMapProgress.IsExplored(scene,RoomMapAtlas.CellX(cache.position.x),RoomMapAtlas.CellY(cache.position.y));
    public int VisibleUnclaimedCaches=>caches==null?0:caches.FindAll(CacheVisible).Count;
    public int minCellX,maxCellX,minCellY,maxCellY;
    public float MinX=>Mathf.Max(cameraMinX,minCellX*RoomMapAtlas.CellWidth);
    public float MaxX=>Mathf.Min(cameraMaxX,(maxCellX+1)*RoomMapAtlas.CellWidth);
    public float MinY=>Mathf.Max(cameraMinY,minCellY*RoomMapAtlas.CellHeight);
    public float MaxY=>Mathf.Min(cameraMaxY,(maxCellY+1)*RoomMapAtlas.CellHeight);
    public float Width=>Mathf.Max(1,MaxX-MinX);
    public float Height=>Mathf.Max(1,MaxY-MinY);
    public bool HasCell(int x,int y)
    {
        if(cells==null)return false;
        foreach(var c in cells)if(c.x==x&&c.y==y)return true;return false;
    }
}
[Serializable] public sealed class RoomMapAtlasData
{
    public int version=1;
    public List<RoomMapFootprint> rooms=new List<RoomMapFootprint>();
}

/// <summary>Room geometry is baked from this project's actual exposed terrain,
/// camera boundaries, moving deck waypoints, entry points and landmarks.</summary>
public static class RoomMapAtlas
{
    public const float CellWidth=20;
    public const float CellHeight=12;
    private static Dictionary<string,RoomMapFootprint> index;
    public static int CellX(float world)=>Mathf.FloorToInt(world/CellWidth);
    public static int CellY(float world)=>Mathf.FloorToInt(world/CellHeight);
    public static string Key(string scene,int x,int y)=>scene+"|"+x+"|"+y;
    private static void Load()
    {
        index=new Dictionary<string,RoomMapFootprint>(StringComparer.Ordinal);
        var asset=Resources.Load<TextAsset>("RoomFootprints");
        if(asset==null)return;
        var data=JsonUtility.FromJson<RoomMapAtlasData>(asset.text);
        if(data?.rooms==null)return;
        foreach(var room in data.rooms)if(room!=null&&!string.IsNullOrWhiteSpace(room.scene)&&room.cells!=null&&room.cells.Count>0)index[room.scene]=room;
    }
    public static RoomMapFootprint Get(string scene)
    {
        if(index==null)Load();
        return scene!=null&&index.TryGetValue(scene,out var footprint)?footprint:null;
    }
    public static int Count {get{if(index==null)Load();return index.Count;}}
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetIndex(){Invalidate();}
    public static void Invalidate(){index=null;}
}

/// <summary>Exploration is based on actual player position, using absolute world grid
/// IDs so expanding the far side of a scene cannot shift existing discovery records.</summary>
public static class RoomMapProgress
{
    private static readonly HashSet<string> explored=new HashSet<string>(StringComparer.Ordinal);
    public static int Count=>explored.Count;
    public static bool IsExplored(string scene,int x,int y)=>explored.Contains(RoomMapAtlas.Key(scene,x,y));
    public static bool Observe(string scene,Vector2 playerPosition)
    {
        var room=RoomMapAtlas.Get(scene);
        int x=RoomMapAtlas.CellX(playerPosition.x),y=RoomMapAtlas.CellY(playerPosition.y);
        if(room==null||!room.HasCell(x,y))return false;
        return explored.Add(RoomMapAtlas.Key(scene,x,y));
    }
    public static int CountRoom(RoomMapFootprint room)
    {
        if(room?.cells==null)return 0;int count=0;foreach(var cell in room.cells)if(IsExplored(room.scene,cell.x,cell.y))count++;return count;
    }
    public static void Reset()=>explored.Clear();
    public static void Write(PlayerSaveData save)
    {
        save.exploredMapCellIds.Clear();save.exploredMapCellIds.AddRange(explored);save.exploredMapCellIds.Sort(StringComparer.Ordinal);
    }
    public static void Read(PlayerSaveData save)
    {
        Reset();if(save==null||save.version<7||save.exploredMapCellIds==null)return;
        foreach(var id in save.exploredMapCellIds)
        {
            if(string.IsNullOrWhiteSpace(id))continue;
            var split=id.Split('|');
            if(split.Length==3&&int.TryParse(split[1],out int x)&&int.TryParse(split[2],out int y)&&RoomMapAtlas.Get(split[0])?.HasCell(x,y)==true)explored.Add(id);
        }
    }
}
