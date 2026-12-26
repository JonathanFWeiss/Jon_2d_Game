#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

/// <summary>Read-only scene inspection. Writes a derived atlas JSON, never edits a room.</summary>
public static class RoomMapAtlasBaker
{
    const string AtlasPath="Assets/Resources/RoomFootprints.json";
    const string ReportPath="Docs/ROOM_MAP_FOOTPRINTS.md";
    [MenuItem("Tools/Scene Map/Bake Room Geometry Footprints")]
    public static void Bake()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))
        {Debug.LogWarning("Save any open scenes and exit Play Mode before baking map data.");return;}
        var graph=SceneMapDataLoader.Load();if(graph==null){Debug.LogError("Rebuild scene graph first.");return;}
        var names=graph.GetReachableSceneNames();
        var paths=EditorBuildSettings.scenes.Where(s=>s.enabled).ToDictionary(s=>Path.GetFileNameWithoutExtension(s.path),s=>s.path,StringComparer.Ordinal);
        var result=new RoomMapAtlasData();var problems=new List<string>();var prior=SceneManager.GetActiveScene();
        try
        {
            foreach(string name in names)
            {
                if(!paths.TryGetValue(name,out string path)){problems.Add(name+" missing enabled path");continue;}
                var s=SceneManager.GetSceneByPath(path);bool added=!s.IsValid()||!s.isLoaded;
                if(added)s=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
                try
                {
                    var data=Inspect(s);
                    if(data.cells.Count==0||data.Width<=0||data.Height<=0){problems.Add(name+" has no usable footprint");continue;}
                    result.rooms.Add(data);
                }
                finally{if(added&&s.IsValid()&&s.isLoaded)EditorSceneManager.CloseScene(s,true);}
            }
        }
        finally{if(prior.IsValid()&&prior.isLoaded)SceneManager.SetActiveScene(prior);}
        if(problems.Count>0||result.rooms.Count!=names.Count){Debug.LogError("ROOM FOOTPRINT BAKE FAILED: "+string.Join("; ",problems));return;}
        File.WriteAllText(AtlasPath,JsonUtility.ToJson(result,true),new UTF8Encoding(false));AssetDatabase.ImportAsset(AtlasPath,ImportAssetOptions.ForceUpdate);RoomMapAtlas.Invalidate();
        var report=new StringBuilder("# Baked room geometry footprints\n\nAll reachable rooms are inspected without modifying the underlying scenes. Exposed ground ledges, actual doors/entries, checkpoint positions, moving platforms and pogo targets identify playable screen-scale cells. The map is intentionally schematic, not a promise that every cell is reachable with current abilities. Only explored cells show inner ledges and landmarks.\n\n");
        report.Append("| Room | Camera W x H | Shape cells W x H | Footprint cells | Ledge runs | Landmarks |\n| --- | ---: | ---: | ---: | ---: | ---: |\n");
        foreach(var r in result.rooms)
            report.Append($"| {r.scene} | {r.cameraMaxX-r.cameraMinX:F0} x {r.cameraMaxY-r.cameraMinY:F0} | {r.maxCellX-r.minCellX+1} x {r.maxCellY-r.minCellY+1} | {r.cells.Count} | {r.ledges.Count} | {r.landmarks.Count} |\n");
        File.WriteAllText(ReportPath,report.ToString(),new UTF8Encoding(false));
        Debug.Log("ROOM FOOTPRINT BAKE PASSED: "+result.rooms.Count+" rooms, "+result.rooms.Sum(r=>r.cells.Count)+" genuine screen-scale footprint cells, "+result.rooms.Sum(r=>r.ledges.Count)+" terrain ledge runs, "+result.rooms.Sum(r=>r.landmarks.Count)+" landmarks.");
    }

    private static RoomMapFootprint Inspect(Scene scene)
    {
        var roots=scene.GetRootGameObjects();T[] All<T>()where T:Component=>roots.SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
        var confiner=roots.FirstOrDefault(g=>g.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
        var terrainLayers=roots.FirstOrDefault(g=>g.name=="Ground")?.GetComponentsInChildren<Tilemap>(true);
        var ground=terrainLayers?.FirstOrDefault(t=>t.GetComponent<TilemapCollider2D>()!=null)??terrainLayers?.FirstOrDefault();
        var result=new RoomMapFootprint{scene=scene.name};
        Vector2 min,max;
        if(confiner!=null&&confiner.pathCount>0)
        {
            var pts=confiner.GetPath(0).Select(p=>(Vector2)confiner.transform.TransformPoint(p)).ToArray();
            min=new Vector2(pts.Min(p=>p.x),pts.Min(p=>p.y));max=new Vector2(pts.Max(p=>p.x),pts.Max(p=>p.y));
        }
        else if(ground!=null)
        {
            min=ground.CellToWorld(ground.cellBounds.min);max=ground.CellToWorld(ground.cellBounds.max);
        }
        else
        {
            var entry=All<RoomEntryPoint>().FirstOrDefault();Vector2 p=entry!=null?entry.transform.position:Vector3.zero;
            min=p-new Vector2(10,6);max=p+new Vector2(10,6);
        }
        result.cameraMinX=min.x;result.cameraMaxX=max.x;result.cameraMinY=min.y;result.cameraMaxY=max.y;
        var cells=new HashSet<Vector2Int>();
        void Mark(Vector2 p)
        {
            if(p.x<min.x-.1f||p.x>max.x+.1f||p.y<min.y-.1f||p.y>max.y+.1f)return;
            cells.Add(new Vector2Int(RoomMapAtlas.CellX(Mathf.Clamp(p.x,min.x+.01f,max.x-.01f)),RoomMapAtlas.CellY(Mathf.Clamp(p.y,min.y+.01f,max.y-.01f))));
        }
        void AddLedge(int x0,int x1,int row)
        {
            if(x1-x0<1)return;
            var a=ground.CellToWorld(new Vector3Int(x0,row+1,0));var b=ground.CellToWorld(new Vector3Int(x1,row+1,0));
            if(a.y<min.y-.1f||a.y>max.y-1.1f||b.x<min.x||a.x>max.x)return;
            float start=Mathf.Max(min.x+.05f,Mathf.Min(a.x,b.x)),end=Mathf.Min(max.x-.05f,Mathf.Max(a.x,b.x));
            if(end<=start)return;
            result.ledges.Add(new RoomMapLedge{x1=start,x2=end,y=a.y});
            for(float x=start+.05f;x<=end;x+=2)Mark(new Vector2(x,a.y+1.6f));
            Mark(new Vector2(end-.05f,a.y+1.6f));
        }
        if(ground!=null)
        {
            var b=ground.cellBounds;
            for(int y=b.yMin;y<b.yMax;y++)
            {
                int runStart=int.MinValue;
                for(int x=b.xMin;x<=b.xMax;x++)
                {
                    var cell=new Vector3Int(x,y,0);
                    bool top=x<b.xMax&&ground.HasTile(cell)&&!ground.HasTile(cell+Vector3Int.up);
                    if(top&&runStart==int.MinValue)runStart=x;
                    else if(!top&&runStart!=int.MinValue){AddLedge(runStart,x,y);runStart=int.MinValue;}
                }
            }
        }
        // This separately authored solid rail landing is intentionally not
        // part of the old shape-rich Tilemap. Chart its real saved box.
        var standaloneLandings=roots.Where(g=>g.activeInHierarchy&&(g.name=="Central ferry transfer landing"||g.name=="Junction lava stepping stone"));
        foreach(var ferryLanding in standaloneLandings)
        {
            var box=ferryLanding.GetComponent<BoxCollider2D>();
            if(box!=null&&!box.isTrigger)
            {
                Vector2 a=box.transform.TransformPoint(box.offset+new Vector2(-box.size.x*.5f,box.size.y*.5f));
                Vector2 b=box.transform.TransformPoint(box.offset+new Vector2(box.size.x*.5f,box.size.y*.5f));
                float start=Mathf.Min(a.x,b.x),end=Mathf.Max(a.x,b.x);
                result.ledges.Add(new RoomMapLedge{x1=start,x2=end,y=a.y,requiredItem=""});
                for(float x=start+.05f;x<=end;x+=2)Mark(new Vector2(x,a.y+1.6f));Mark(new Vector2(end-.05f,a.y+1.6f));
                result.landmarks.Add(new RoomMapLandmark{kind="bridge",label=ferryLanding.name=="Junction lava stepping stone"?"Lava stepping stone":"Ferry transfer landing",position=new Vector2((start+end)*.5f,a.y),requiredItem=""});
            }
        }
        foreach(var deck in All<BoxCollider2D>().Where(x=>x.gameObject.activeInHierarchy&&!x.isTrigger&&x.name.StartsWith("Hub deck | ",StringComparison.Ordinal)))
        {
            Vector2 a=deck.transform.TransformPoint(deck.offset+new Vector2(-deck.size.x*.5f,deck.size.y*.5f));
            Vector2 c=deck.transform.TransformPoint(deck.offset+new Vector2(deck.size.x*.5f,deck.size.y*.5f));
            float start=Mathf.Max(min.x+.05f,Mathf.Min(a.x,c.x)),end=Mathf.Min(max.x-.05f,Mathf.Max(a.x,c.x));
            if(end<=start||a.y<min.y||a.y>max.y-1.1f)continue;
            result.ledges.Add(new RoomMapLedge{x1=start,x2=end,y=a.y});
            for(float x=start+.05f;x<=end;x+=2)Mark(new Vector2(x,a.y+1.6f));
            Mark(new Vector2(end-.05f,a.y+1.6f));
        }
        foreach(var p in All<RoomEntryPoint>().Where(x=>x.gameObject.activeInHierarchy))Mark(p.transform.position);
        foreach(var moving in All<MovingPlatform2D>().Where(x=>x.gameObject.activeInHierarchy))
        {
            Mark((Vector2)moving.transform.position+Vector2.up*1.3f);
            foreach(var t in new[]{moving.waypoint1,moving.waypoint2,moving.waypoint3,moving.waypoint4,moving.waypoint5})if(t!=null)Mark((Vector2)t.position+Vector2.up*1.3f);
            if(moving.gameObject.scene.name=="YeastProofingCarousel"&&moving.waypoint3!=null&&moving.waypoint4!=null&&!moving.HasForkRoute){result.landmarks.Add(new RoomMapLandmark{kind="wheel",label=moving.name,position=moving.waypoint1.position,requiredItem=""});result.landmarks.Add(new RoomMapLandmark{kind="wheel",label="Upper cradle receiver",position=moving.waypoint3.position,requiredItem=""});}
            if(moving.HasForkRoute)
            {
                result.landmarks.Add(new RoomMapLandmark{kind="wheel",label="Shared rail depot",position=moving.waypoint1.position,requiredItem=""});
                result.landmarks.Add(new RoomMapLandmark{kind="wheel",label="High rail receiver",position=moving.waypoint5.position,requiredItem=moving.forkRouteItem});
            }
        }
        foreach(var wheel in All<TetherOrbitVisual>().Where(x=>x.gameObject.activeInHierarchy))
        {
            var moving=wheel.GetComponent<CircularMovingPlatform2D>();Vector2 center=moving.centerPoint!=null?(Vector2)moving.centerPoint.position:moving.centerPosition;
            for(int i=0;i<24;i++){float angle=2*Mathf.PI*i/24;Mark(center+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*moving.radius+Vector2.up*1.3f);}
            result.landmarks.Add(new RoomMapLandmark{kind="wheel",label="Counterweight wheel",position=center,requiredItem=""});
        }
        foreach(var latch in All<TetherSpireProgress>().Where(x=>x.gameObject.activeInHierarchy))
        {
            Vector2 pos=latch.transform.position;Mark(pos);result.landmarks.Add(new RoomMapLandmark{kind="burst",label="Wind-vane receiver",position=pos,requiredItem=TetherSpireProgress.LatchItem});
        }
        foreach(var pogo in All<PogoableObject>().Where(x=>x.gameObject.activeInHierarchy))Mark((Vector2)pogo.transform.position+Vector2.up);
        // Conditional shelves have real authored collider dimensions even while
        // inactive in the saved scene. The local chart draws them only when
        // their actual unlock item is present.
        foreach(var marker in All<ArchiveIndexMarker>().Where(x=>x.gameObject.activeInHierarchy))
        {
            Vector2 mark=marker.transform.position;Mark(mark);
            result.landmarks.Add(new RoomMapLandmark{kind="index",label=marker.indexName,position=mark,requiredItem=marker.item});
            if(marker.revealedShelves==null)continue;
            foreach(var shelf in marker.revealedShelves)
            {
                var box=shelf!=null?shelf.GetComponent<BoxCollider2D>():null;if(box==null)continue;
                Vector2 a=box.transform.TransformPoint(box.offset+new Vector2(-box.size.x*.5f,box.size.y*.5f));
                Vector2 b=box.transform.TransformPoint(box.offset+new Vector2(box.size.x*.5f,box.size.y*.5f));
                float start=Mathf.Min(a.x,b.x),end=Mathf.Max(a.x,b.x);
                if(end<=start)continue;result.ledges.Add(new RoomMapLedge{x1=start,x2=end,y=a.y,requiredItem=marker.item});
                for(float x=start+.05f;x<=end;x+=2)Mark(new Vector2(x,a.y+1.6f));Mark(new Vector2(end-.05f,a.y+1.6f));
            }
        }
        foreach(var flow in All<SwimmingFlowField>().Where(x=>x.gameObject.activeInHierarchy))
        {
            Vector2 pos=flow.transform.position;Mark(pos);
            var box=flow.GetComponent<BoxCollider2D>();if(box!=null){var b=box.bounds;for(float x=b.min.x+.1f;x<b.max.x;x+=2)for(float y=b.min.y+.1f;y<b.max.y;y+=2)Mark(new Vector2(x,y));}
            result.landmarks.Add(new RoomMapLandmark{kind="current",label=flow.gameObject.name,position=pos,requiredItem=""});
        }
        foreach(var receiver in All<AirmailGantryLatch>().Where(x=>x.gameObject.activeInHierarchy))
        {
            Vector2 p=receiver.transform.position;Mark(p);result.landmarks.Add(new RoomMapLandmark{kind="burst",label="High mail receiver",position=p,requiredItem=AirmailGantryLatch.Item});
            if(receiver.lift!=null){var mover=receiver.lift.GetComponent<MovingPlatform2D>();if(mover!=null){if(mover.waypoint1!=null)Mark((Vector2)mover.waypoint1.position+Vector2.up*1.3f);if(mover.waypoint2!=null)Mark((Vector2)mover.waypoint2.position+Vector2.up*1.3f);}}
        }
        foreach(var shutter in All<PalimpsestShutter>().Where(x=>x.gameObject.activeInHierarchy))
        {
            foreach(var control in new[]{shutter.westControl,shutter.eastControl})if(control!=null){Vector2 pos=control.position;Mark(pos);result.landmarks.Add(new RoomMapLandmark{kind="index",label=shutter.registerName,position=pos,requiredItem=shutter.stampItem});}
            Mark(shutter.transform.position);
        }
        foreach(var wind in All<WindGustField>().Where(x=>x.gameObject.activeInHierarchy))
        {
            Vector2 p=new Vector2((wind.left+wind.right)*.5f,(wind.bottom+wind.top)*.5f);
            for(float x=wind.left+.1f;x<wind.right;x+=2)for(float y=wind.bottom+.1f;y<wind.top;y+=2)Mark(new Vector2(x,y));
            result.landmarks.Add(new RoomMapLandmark{kind="air",label=wind.gameObject.name,position=p,requiredItem=wind.reverseItem});
        }
        foreach(var tide in All<SyrupTideChamber>().Where(x=>x.gameObject.activeInHierarchy))
        {
            Vector2 p=new Vector2((tide.left+tide.right)*.5f,(tide.bottom+tide.high)*.5f);
            for(float x=tide.left+.1f;x<tide.right;x+=2)for(float y=tide.bottom+.1f;y<tide.high;y+=2)Mark(new Vector2(x,y));
            result.landmarks.Add(new RoomMapLandmark{kind="current",label=tide.gameObject.name,position=p,requiredItem=tide.persistentHighItem});
        }
        foreach(var balance in All<SyrupEqualizationChamber>().Where(x=>x.gameObject.activeInHierarchy))
        {
            foreach(var lowDeck in new[]{balance.westLowDeck,balance.eastLowDeck})
            {
                if(lowDeck==null)continue;bool west=lowDeck==balance.westLowDeck;
                foreach(var t in new[]{lowDeck.waypoint1,lowDeck.waypoint2})if(t!=null)Mark((Vector2)t.position+Vector2.up*1.3f);
                result.landmarks.Add(new RoomMapLandmark{kind="wheel",label=west?"West low deck (after transfer)":"East low deck (before transfer)",position=lowDeck.waypoint1!=null?lowDeck.waypoint1.position:lowDeck.transform.position,requiredItem=west?SyrupEqualizationChamber.TransferItem:""});
            }
            foreach(float cx in new[]{balance.westCenter,balance.eastCenter})
            {
                for(float x=cx-balance.width*.5f+.1f;x<cx+balance.width*.5f;x+=2)
                    for(float y=balance.bottom+.1f;y<balance.highTop;y+=2)Mark(new Vector2(x,y));
                result.landmarks.Add(new RoomMapLandmark{kind="current",label=cx==balance.westCenter?"West settling tank":"East receiving tank",position=new Vector2(cx,(balance.bottom+balance.highTop)*.5f),requiredItem=""});
            }
        }
        foreach(var air in All<FermentationUpdraft>().Where(x=>x.gameObject.activeInHierarchy))
        {
            Vector2 p=new Vector2(air.transform.position.x,(air.bottom+air.top)*.5f);for(float y=air.bottom+.1f;y<air.top;y+=2)Mark(new Vector2(p.x,y));
            result.landmarks.Add(new RoomMapLandmark{kind="air",label=air.gameObject.name,position=p,requiredItem=air.requiredItem});
        }
        foreach(var spring in All<CultureSpringBud>().Where(x=>x.gameObject.activeInHierarchy))
        {
            Vector2 p=spring.transform.position;Mark(p+Vector2.up*2.5f);Mark(p);result.landmarks.Add(new RoomMapLandmark{kind="spring",label=spring.marked?"Marked pressure bud":"Pressure bud",position=p,requiredItem=spring.marked?CultureNurseryProgress.Flag(spring.stableId):""});
        }
        foreach(var bridge in All<RoofworksDrawbridge>().Where(x=>x.gameObject.activeInHierarchy&&x.deckCollider!=null))
        {
            float start=bridge.FinalLeft,end=bridge.FinalRight,y=bridge.FinalTop;
            result.ledges.Add(new RoomMapLedge{x1=start,x2=end,y=y,requiredItem=RoofworksDrawbridge.BridgeItem});
            for(float x=start+.05f;x<=end;x+=2)Mark(new Vector2(x,y+1.6f));Mark(new Vector2(end-.05f,y+1.6f));
            Vector2 p=new Vector2(start,y);result.landmarks.Add(new RoomMapLandmark{kind="bridge",label="Hinged maintenance bridge",position=p,requiredItem=RoofworksDrawbridge.BridgeItem});
        }
        foreach(var deck in All<AshenScaffoldDeck>().Where(x=>x.gameObject.activeInHierarchy))
        {
            var box=deck.GetComponent<BoxCollider2D>();if(box==null)continue;float start=box.bounds.min.x,end=box.bounds.max.x,y=box.bounds.max.y;
            result.ledges.Add(new RoomMapLedge{x1=start,x2=end,y=y});
            for(float x=start+.05f;x<=end;x+=2)Mark(new Vector2(x,y+1.6f));Mark(new Vector2(end-.05f,y+1.6f));
            result.landmarks.Add(new RoomMapLandmark{kind="bridge",label="Worn scaffold (temporary support)",position=new Vector2((start+end)*.5f,y),requiredItem=""});
        }
        foreach(var c in All<Checkpoint>().Where(x=>x.gameObject.activeInHierarchy&&x.GetComponent<SpriteRenderer>()!=null&&x.GetComponent<SpriteRenderer>().enabled))
        {
            Vector2 pos=c.FixedRespawnAnchor!=null?c.FixedRespawnAnchor.position:c.transform.position;
            Mark(pos);result.landmarks.Add(new RoomMapLandmark{kind=c.RestoresHealth?"rest":"recovery",label=c.RestoresHealth?"Rest beacon":"Recovery beacon",position=pos});
        }
        foreach(var post in All<FreightTransitStation>().Where(x=>x.gameObject.activeInHierarchy&&x.Definition!=null))
        {
            Vector2 pos=post.transform.position;Mark(pos);result.landmarks.Add(new RoomMapLandmark{kind="transit",label="Freight register",position=pos,requiredItem=post.Definition.Registration});
        }
        foreach(var merchant in All<TravelEquipmentPost>().Where(x=>x.gameObject.activeInHierarchy&&x.Offer!=null))
        {
            Vector2 pos=merchant.transform.position;Mark(pos);result.landmarks.Add(new RoomMapLandmark{kind="equipment",label=merchant.Offer.Name,position=pos,requiredItem=merchant.itemId});
        }
        foreach(var board in All<FieldDispatchBoard>().Where(x=>x.gameObject.activeInHierarchy&&x.Definition!=null))
        {
            Vector2 pos=board.transform.position;Mark(pos);result.landmarks.Add(new RoomMapLandmark{kind="dispatch",label="Dispatch board",position=pos,requiredItem=board.dispatchId});
        }
        foreach(var door in All<RoomTransition>().Where(x=>x.gameObject.activeInHierarchy&&!string.IsNullOrWhiteSpace(x.sceneToLoad)))
        {
            Vector2 pos=door.transform.position;Mark(pos);
            result.landmarks.Add(new RoomMapLandmark{kind="door",label=SceneMapOverlay.GetDisplaySceneName(door.sceneToLoad),position=pos,requiredItem=door.RequiredInventoryItem});
        }
        // Survey Ledger indexes only visible, authored, fixed currency caches.
        // This list does not change the physical footprint or reveal any new cells.
        foreach(var coin in All<CoinPickup>().Where(x=>x.gameObject.activeInHierarchy&&x.coinValue>=5&&!string.IsNullOrWhiteSpace(x.PersistentPickupId)))
            result.caches.Add(new RoomMapCache{id=coin.PersistentPickupId,value=coin.coinValue,position=coin.transform.position});
        if(cells.Count==0)Mark((min+max)*.5f);
        // Include a single-cell gap between two known surfaces so a jump/shaft
        // can be explored without filling unused corners of the confiner.
        var seeds=cells.ToArray();
        foreach(var c in seeds){if(cells.Contains(c+Vector2Int.right*2))cells.Add(c+Vector2Int.right);if(cells.Contains(c+Vector2Int.up*2))cells.Add(c+Vector2Int.up);}
        result.cells=cells.OrderBy(c=>c.y).ThenBy(c=>c.x).Select(c=>new RoomMapCell{x=c.x,y=c.y}).ToList();
        if(cells.Count>0){result.minCellX=cells.Min(c=>c.x);result.maxCellX=cells.Max(c=>c.x);result.minCellY=cells.Min(c=>c.y);result.maxCellY=cells.Max(c=>c.y);}
        return result;
    }
}
#endif
