#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

/// <summary>Original regional art, explicitly separate from gameplay terrain.</summary>
public static class SyrupTerrainAuthoring
{
    sealed class Palette
    {
        public readonly string Key,Log,Atlas,Folder,OverlayName;
        public readonly string[] Rooms,Names;
        public Palette(string key,string log,string atlas,string folder,string overlay,string[] rooms,string[] names)
        {Key=key;Log=log;Atlas=atlas;Folder=folder;OverlayName=overlay;Rooms=rooms;Names=names;}
    }
    static readonly Palette Syrup=new Palette("Syrup","SYRUP","Assets/Art/SyrupworksTerrainAtlas.png","Assets/Art/SyrupworksTerrain","Original Syrupworks terrain visuals",
        new[]{"SyrupworksRailhead","SyrupworksPressureLock","SyrupworksPumpHall","SyrupworksServiceTunnel","SyrupworksCounterflowReservoir","SyrupworksDecantingGallery","SyrupworksEqualizationHall"},
        new[]{"CopperTop","SteelBody","CopperCeiling","CopperTopAlt"});
    static readonly Palette Harvest=new Palette("Harvest","HARVEST","Assets/Art/HarvestworksTerrainAtlas.png","Assets/Art/HarvestworksTerrain","Original Harvestworks terrain visuals",
        new[]{"HarvestRailSwitchyard","HarvestReceivingHall","HarvestStampingGallery","HarvestRejectFoundry","HarvestSortingGallery","HarvestInspectionOffice","HarvestServiceOutlet","HarvestFreightJunction","HarvestKitchenVestibule","HarvestPersonnelOffice","HarvestMotherKitchen"},
        new[]{"MintTop","IronBody","MintCeiling","MintTopAlt"});
    static readonly Palette Yeast=new Palette("Yeast","YEAST","Assets/Art/YeastWarrensTerrainAtlas.png","Assets/Art/YeastWarrensTerrain","Original Yeast Warrens terrain visuals",
        new[]{"YeastCultureNursery","YeastFermentationChimneys","YeastProofingGalleries","YeastRestOven","YeastSporeHollows","YeastStarterVault","YeastProofingCarousel"},
        new[]{"CrustTop","YeaststoneBody","CrustCeiling","CrustTopAlt"});
    static readonly Palette Archive=new Palette("Archive","ARCHIVE","Assets/Art/WaffleArchiveTerrainAtlas.png","Assets/Art/WaffleArchiveTerrain","Original Waffle Archive terrain visuals",
        new[]{"ArchiveErasedAnnex","ArchiveFootnotes","ArchiveIndexVault","ArchivePalimpsestStacks","ArchiveQuillCourt","ArchiveSealedBindery","ArchiveSpecialCollections"},
        new[]{"ParchmentTop","IndigoBinding","BronzeCeiling","ParchmentTopAlt"});
    static readonly Palette Garrison=new Palette("Garrison","GARRISON","Assets/Art/GarrisonTerrainAtlas.png","Assets/Art/GarrisonTerrain","Original Donut Garrison terrain visuals",
        new[]{"CastleMillAnnex","CastleGarrisonBattlements","GarrisonFloodedBarracks","GarrisonRoofworks","GarrisonBellFoundry","GarrisonQuietAcre","GarrisonWhiteCartRoad","GarrisonEastMillRoof"},
        new[]{"MossTop","EarthStone","OchreCeiling","MossTopAlt"});
    static readonly Palette Dropfields=new Palette("Dropfields","DROPFIELDS","Assets/Art/DropfieldsTerrainAtlas.png","Assets/Art/DropfieldsTerrain","Original Pancake Dropfields terrain visuals",
        new[]{"DropfieldAirmailYards","DropfieldCrosswind","DropfieldDispatchLanding","DropfieldLiftWorks","DropfieldRoyalDispatch","DropfieldTetherSpire","DropfieldWatchPost","DropfieldWindspan"},
        new[]{"FrostTop","StormPlate","RustCeiling","FrostTopAlt"});
    static readonly Palette Export=new Palette("Export","EXPORT","Assets/Art/ExportGateTerrainAtlas.png","Assets/Art/ExportGateTerrain","Original Export Gate terrain visuals",
        new[]{"ExportCatchWorks","ExportEndingGranaries","ExportEndingSchool","ExportEndingWatch","ExportHighChain","ExportLastDispatchViaduct","ExportReflectionGallery","ExportYard"},
        new[]{"GoldTop","PortalBasalt","CopperCeiling","GoldTopAlt"});
    static readonly Palette Siege=new Palette("Siege","SIEGE","Assets/Art/SiegeTerrainAtlas.png","Assets/Art/SiegeTerrain","Original Siege Castle terrain visuals",
        new[]{"Castle9","Castle10","Castle11","Castle12","CastleAshenParapets","CastleBrokenAqueduct"},
        new[]{"SilverTop","AshlarBody","BurgundyCeiling","SilverTopAlt"});
    static readonly string[] SourceTiles={"ea1abe9a3c442444b96e3dacd5c50a9a","7555a7be5100f934d9cbaefd95e73b8a"};

    [MenuItem("Tools/Adventure QA/Pilot Original Syrupworks Terrain")]
    public static void Apply()=>ApplyPalette(Syrup);
    [MenuItem("Tools/Adventure QA/Author Original Harvestworks Terrain")]
    public static void ApplyHarvest()=>ApplyPalette(Harvest);
    [MenuItem("Tools/Adventure QA/Author Original Yeast Warrens Terrain")]
    public static void ApplyYeast()=>ApplyPalette(Yeast);
    [MenuItem("Tools/Adventure QA/Author Original Waffle Archive Terrain")]
    public static void ApplyArchive()=>ApplyPalette(Archive);
    [MenuItem("Tools/Adventure QA/Author Original Donut Garrison Terrain")]
    public static void ApplyGarrison()=>ApplyPalette(Garrison);
    [MenuItem("Tools/Adventure QA/Author Original Pancake Dropfields Terrain")]
    public static void ApplyDropfields()=>ApplyPalette(Dropfields);
    [MenuItem("Tools/Adventure QA/Author Original Export Gate Terrain")]
    public static void ApplyExport()=>ApplyPalette(Export);
    [MenuItem("Tools/Adventure QA/Author Original Siege Castle Terrain")]
    public static void ApplySiege()=>ApplyPalette(Siege);
    static void ApplyPalette(Palette palette)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))
        {Debug.LogWarning("Save rooms and exit Play Mode first.");return;}
        var prior=SceneManager.GetActiveScene().path;
        try
        {
            // Validate every configured source scene before writing any room.
            foreach(string room in palette.Rooms)
            {
                var scene=EditorSceneManager.OpenScene(PathFor(room),OpenSceneMode.Single);
                var original=FindGround(scene);
                Validate(original,palette);
            }
            Import(palette);
            var backup=Path.Combine("Backups",palette.Key+"Terrain-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));
            Directory.CreateDirectory(backup);
            foreach(string room in palette.Rooms)File.Copy(PathFor(room),Path.Combine(backup,room+".unity"),false);
            foreach(string room in palette.Rooms)
            {
                var scene=EditorSceneManager.OpenScene(PathFor(room),OpenSceneMode.Single);
                // A Single-scene open unloads unused Unity objects. Reload the
                // persisted tile assets only AFTER the destination scene opens.
                Tile[] tiles=LoadTiles(palette);
                var original=FindGround(scene);
                var sourceRenderer=original.GetComponent<TilemapRenderer>();
                var collider=original.GetComponent<TilemapCollider2D>();
                string originalData=EditorJsonUtility.ToJson(original),collisionData=EditorJsonUtility.ToJson(collider);
                var existing=original.transform.parent.Find(palette.OverlayName);
                GameObject obj=existing==null?new GameObject(palette.OverlayName):existing.gameObject;
                if(existing==null)
                {
                    Undo.RegisterCreatedObjectUndo(obj,"Add original terrain overlay");
                    obj.transform.SetParent(original.transform.parent,false);
                    Undo.AddComponent<Tilemap>(obj);
                    Undo.AddComponent<TilemapRenderer>(obj);
                }
                Undo.RecordObject(obj.transform,"Align terrain overlay");
                obj.transform.localPosition=original.transform.localPosition;
                obj.transform.localRotation=original.transform.localRotation;
                obj.transform.localScale=original.transform.localScale;
                obj.transform.SetSiblingIndex(original.transform.GetSiblingIndex()+1);
                obj.layer=LayerMask.NameToLayer("Default");
                var overlay=obj.GetComponent<Tilemap>();
                var renderer=obj.GetComponent<TilemapRenderer>();
                Undo.RegisterCompleteObjectUndo(overlay,"Copy visual occupied cells");
                overlay.ClearAllTiles();
                overlay.tileAnchor=original.tileAnchor;
                overlay.orientation=original.orientation;
                overlay.orientationMatrix=original.orientationMatrix;
                overlay.color=original.color;
                var positions=new List<Vector3Int>();
                var replacements=new List<TileBase>();
                foreach(var cell in original.cellBounds.allPositionsWithin)
                {
                    if(!original.HasTile(cell))continue;
                    positions.Add(cell);
                    replacements.Add(tiles[Choice(original,cell)]);
                }
                int count=positions.Count;
                if(replacements.Any(t=>t==null))throw new InvalidOperationException("Null imported visual tile.");
                overlay.SetTiles(positions.ToArray(),replacements.ToArray());
                overlay.RefreshAllTiles();
                overlay.CompressBounds();
                Undo.RecordObject(renderer,"Match terrain visibility");
                renderer.sharedMaterial=sourceRenderer.sharedMaterial;
                renderer.sortingLayerID=sourceRenderer.sortingLayerID;
                renderer.sortingOrder=sourceRenderer.sortingOrder;
                renderer.mode=sourceRenderer.mode;
                renderer.enabled=true;
                if(EditorJsonUtility.ToJson(original)!=originalData||EditorJsonUtility.ToJson(collider)!=collisionData)
                    throw new InvalidOperationException("Original collision or tile data changed in "+room);
                int visualCount=0;
                foreach(var p in overlay.cellBounds.allPositionsWithin)if(overlay.HasTile(p))visualCount++;
                int directCount=positions.Count(p=>overlay.HasTile(p));
                if(obj.GetComponents<Collider2D>().Length!=0||visualCount!=count||directCount!=count)
                    throw new InvalidOperationException("Overlay has unexpected cells or collision in "+room+": source="+count+", overlay="+visualCount+", directly present="+directCount+", bounds="+overlay.cellBounds+", used assets="+overlay.GetUsedTilesCount()+", colliders="+obj.GetComponents<Collider2D>().Length);
                Undo.RecordObject(sourceRenderer,"Hide old terrain preview only");
                sourceRenderer.enabled=false;
                if(palette==Syrup)PolishNamedDecorations(scene,tiles);
                if(palette==Yeast&&room=="YeastProofingCarousel")DimCarouselBackground(scene);
                if(palette==Garrison&&room=="GarrisonQuietAcre")PolishQuietAcreEarthworks(scene,sourceRenderer,tiles[1].sprite);
                EditorSceneManager.MarkSceneDirty(scene);
                if(!EditorSceneManager.SaveScene(scene))throw new IOException("Could not save "+room);
                Debug.Log(palette.Log+" TERRAIN VISUAL PILOT: "+room+" "+count+" occupied cells; original tilemap and collider serialized data unchanged.");
            }
            AssetDatabase.SaveAssets();
            Debug.Log(palette.Log+" TERRAIN VISUAL PILOT PASSED: "+palette.Rooms.Length+" rooms; physics untouched; original source scenes backed up in "+backup+".");
        }
        catch(Exception e){Debug.LogError(palette.Log+" TERRAIN VISUAL PILOT FAILED: "+e);}
        finally{if(!string.IsNullOrEmpty(prior)&&SceneManager.GetActiveScene().path!=prior&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    // The battlefield ground is a cutaway. Fill only below its physical floor
    // so the old meadow image does not show through the earthworks; the atlas
    // and every collision cell remain the single source of actual walkability.
    static void PolishQuietAcreEarthworks(Scene scene,TilemapRenderer source,Sprite body)
    {
        var root=scene.GetRootGameObjects().Single(g=>g.name=="Garrison - Quiet Acre");
        var parent=root.transform.Find("Quiet Acre nonphysical earthwork foundations");
        if(parent==null){var holder=new GameObject("Quiet Acre nonphysical earthwork foundations");holder.transform.SetParent(root.transform,false);Undo.RegisterCreatedObjectUndo(holder,"Add decorative cutaway earthwork");parent=holder.transform;}
        var spans=new[]{(-87,-58,0),(-57,-48,-3),(-47,-15,0),(-14,-3,-3),(-2,18,0),(19,27,-3),(28,42,0)};
        for(int i=0;i<spans.Length;i++)
        {
            var span=spans[i];string name="Subsoil "+i;var t=parent.Find(name);
            if(t==null){var obj=new GameObject(name);obj.transform.SetParent(parent,false);Undo.RegisterCreatedObjectUndo(obj,"Create original nonphysical foundation");Undo.AddComponent<SpriteRenderer>(obj);t=obj.transform;}
            var renderer=t.GetComponent<SpriteRenderer>();
            if(renderer==null||t.GetComponent<Collider2D>()!=null||t.GetComponent<Rigidbody2D>()!=null)throw new InvalidOperationException("Earthwork foundation must be purely decorative.");
            Undo.RecordObjects(new UnityEngine.Object[]{t,renderer},"Fit subsoil below real ground");
            t.position=new Vector3((span.Item1+span.Item2+1)*.5f,(-6+span.Item3)*.5f,0);t.localScale=Vector3.one;
            renderer.sprite=body;renderer.drawMode=SpriteDrawMode.Tiled;renderer.size=new Vector2(span.Item2-span.Item1+1,span.Item3+6);
            renderer.sharedMaterial=source.sharedMaterial;renderer.sortingLayerID=source.sortingLayerID;renderer.sortingOrder=source.sortingOrder-1;
            renderer.color=new Color(.47f,.47f,.40f,1);
        }
        Debug.Log("QUIET ACRE SUBSOIL: seven visual-only foundations below true ground; no collider additions.");
    }
    static void DimCarouselBackground(Scene scene)
    {
        var root=scene.GetRootGameObjects().Single(g=>g.name=="Yeast - Proofing Carousel");
        var sr=root.transform.Find("Original proofing chamber vista")?.GetComponent<SpriteRenderer>();
        if(sr==null||sr.GetComponent<Collider2D>()!=null||sr.GetComponent<Rigidbody2D>()!=null)throw new InvalidOperationException("Expected decorative-only Carousel vista");
        Undo.RecordObject(sr,"Dim distant scenery below actual cream walking edges");
        sr.color=new Color(.46f,.43f,.49f);
    }
    static void PolishNamedDecorations(Scene scene,Tile[] tiles)
    {
        var roots=scene.GetRootGameObjects();
        int count=0;
        foreach(var sr in roots.SelectMany(r=>r.GetComponentsInChildren<SpriteRenderer>(true)))
        {
            if(sr.sprite==null)continue;
            if(sr.name=="Foundation shadow"||sr.name=="Decanter shutter section")
            {
                if(sr.GetComponent<Collider2D>()!=null||sr.drawMode!=SpriteDrawMode.Simple)
                    throw new InvalidOperationException("Unexpected physical decoration "+sr.name);
                var next=tiles[1].sprite;
                var oldSize=sr.sprite.bounds.size;
                Undo.RecordObject(sr,"Use dark steel on nonphysical trim");
                Undo.RecordObject(sr.transform,"Preserve decorative dimensions");
                sr.sprite=next;
                sr.transform.localScale=Vector3.Scale(sr.transform.localScale,new Vector3(oldSize.x/next.bounds.size.x,oldSize.y/next.bounds.size.y,1));
                if(sr.name=="Foundation shadow")sr.color=new Color(.56f,.59f,.62f);
                count++;
            }
            // Keep the tinted moving decks and their attached SpriteRenderers
            // untouched: Unity updates serialized BoxCollider2D tiling metadata
            // when a tiled sprite changes, even when Auto Tiling is disabled.
        }
        if(count>0)Debug.Log("SYRUP TERRAIN DECOR UPDATE: "+scene.name+"; "+count+" named sprites; visual bounds retained.");
    }
    static int Choice(Tilemap source,Vector3Int cell)
    {
        bool upper=source.HasTile(cell+Vector3Int.up),lower=source.HasTile(cell+Vector3Int.down);
        return !upper?((unchecked(cell.x*73856093 ^ cell.y*19349663)&3)==0?3:0):!lower?2:1;
    }
    [MenuItem("Tools/Adventure QA/Validate Original Syrupworks Terrain")]
    static void ValidateMenu()=>ValidateSavedVisuals();
    /// <summary>Reject stale or misaligned authored art after future geometry edits.</summary>
    public static bool ValidateSavedVisuals()=>ValidatePalette(Syrup);
    [MenuItem("Tools/Adventure QA/Validate Original Harvestworks Terrain")]
    static void ValidateHarvestMenu()=>ValidateHarvestSavedVisuals();
    public static bool ValidateHarvestSavedVisuals()=>ValidatePalette(Harvest);
    [MenuItem("Tools/Adventure QA/Validate Original Yeast Warrens Terrain")]
    static void ValidateYeastMenu()=>ValidateYeastSavedVisuals();
    public static bool ValidateYeastSavedVisuals()=>ValidatePalette(Yeast);
    [MenuItem("Tools/Adventure QA/Validate Original Waffle Archive Terrain")]
    static void ValidateArchiveMenu()=>ValidateArchiveSavedVisuals();
    public static bool ValidateArchiveSavedVisuals()=>ValidatePalette(Archive);
    [MenuItem("Tools/Adventure QA/Validate Original Donut Garrison Terrain")]
    static void ValidateGarrisonMenu()=>ValidateGarrisonSavedVisuals();
    public static bool ValidateGarrisonSavedVisuals()=>ValidatePalette(Garrison);
    [MenuItem("Tools/Adventure QA/Validate Original Pancake Dropfields Terrain")]
    static void ValidateDropfieldsMenu()=>ValidateDropfieldsSavedVisuals();
    public static bool ValidateDropfieldsSavedVisuals()=>ValidatePalette(Dropfields);
    [MenuItem("Tools/Adventure QA/Validate Original Export Gate Terrain")]
    static void ValidateExportMenu()=>ValidateExportSavedVisuals();
    public static bool ValidateExportSavedVisuals()=>ValidatePalette(Export);
    [MenuItem("Tools/Adventure QA/Validate Original Siege Castle Terrain")]
    static void ValidateSiegeMenu()=>ValidateSiegeSavedVisuals();
    public static bool ValidateSiegeSavedVisuals()=>ValidatePalette(Siege);
    static bool ValidatePalette(Palette palette)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))
        {Debug.LogError("Save open rooms and leave Play Mode before validating terrain visuals.");return false;}
        var prior=SceneManager.GetActiveScene();
        int total=0;
        try
        {
            foreach(string room in palette.Rooms)
            {
                var scene=SceneManager.GetSceneByPath(PathFor(room));bool added=!scene.IsValid()||!scene.isLoaded;
                if(added)scene=EditorSceneManager.OpenScene(PathFor(room),OpenSceneMode.Additive);
                try
                {
                    var source=FindGround(scene);Validate(source,palette);
                    var sourceRenderer=source.GetComponent<TilemapRenderer>();
                    var visual=source.transform.parent.Find(palette.OverlayName);
                    if(visual==null)throw new InvalidOperationException("Missing visual overlay in "+room);
                    var over=visual.GetComponent<Tilemap>();var renderer=visual.GetComponent<TilemapRenderer>();
                    if(over==null||renderer==null||sourceRenderer.enabled||!renderer.enabled||visual.GetComponents<Collider2D>().Length!=0||
                       source.transform.localPosition!=visual.localPosition||source.transform.localRotation!=visual.localRotation||source.transform.localScale!=visual.localScale||
                       source.tileAnchor!=over.tileAnchor||source.orientation!=over.orientation||source.orientationMatrix!=over.orientationMatrix||
                       sourceRenderer.sortingLayerID!=renderer.sortingLayerID||sourceRenderer.sortingOrder!=renderer.sortingOrder)
                        throw new InvalidOperationException("Visual overlay alignment, rendering or physics guard failed in "+room);
                    int count=0,visualCount=0;
                    foreach(var p in source.cellBounds.allPositionsWithin)
                    {
                        if(!source.HasTile(p))continue;
                        var tile=over.GetTile<Tile>(p);
                        if(tile==null||tile.name!=palette.Names[Choice(source,p)]||tile.colliderType!=Tile.ColliderType.None)
                            throw new InvalidOperationException("Stale terrain visual at "+p+" in "+room+"; rerun the appropriate regional authoring command before building.");
                        count++;
                    }
                    foreach(var p in over.cellBounds.allPositionsWithin)if(over.HasTile(p))visualCount++;
                    if(count!=visualCount)throw new InvalidOperationException("Overlay has cells without matching physical terrain in "+room);
                    total+=count;
                }
                finally{if(added&&scene.IsValid()&&scene.isLoaded)EditorSceneManager.CloseScene(scene,true);}
            }
        }
        catch(Exception e){Debug.LogError(palette.Log+" TERRAIN VISUAL VALIDATION FAILED: "+e.Message);return false;}
        finally{if(prior.IsValid()&&prior.isLoaded)SceneManager.SetActiveScene(prior);}
        Debug.Log(palette.Log+" TERRAIN VISUAL VALIDATION PASSED: "+palette.Rooms.Length+" rooms, "+total+" matching visible and physical cells, no decorative colliders.");
        return true;
    }
    static string PathFor(string n)=>"Assets/Scenes/"+n+".unity";
    static Tilemap FindGround(Scene scene)=>scene.GetRootGameObjects().Single(g=>g.name=="Ground").GetComponentsInChildren<Tilemap>(true).Single(t=>t.GetComponent<TilemapCollider2D>()!=null);
    static void Validate(Tilemap source,Palette palette)
    {
        if(source.layoutGrid==null||source.layoutGrid.cellLayout!=GridLayout.CellLayout.Rectangle||source.layoutGrid.cellSize!=new Vector3(1,1,0)||source.layoutGrid.cellGap!=Vector3.zero||source.tileAnchor!=new Vector3(.5f,.5f,0)||source.orientation!=Tilemap.Orientation.XY)
            throw new InvalidOperationException("Unexpected grid geometry in "+source.gameObject.scene.name);
        if(source.GetComponent<TilemapRenderer>()==null||source.GetComponent<TilemapCollider2D>()==null)
            throw new InvalidOperationException("Expected a separate source renderer and collider.");
        int count=0;
        foreach(var cell in source.cellBounds.allPositionsWithin)
        {
            var t=source.GetTile(cell);if(t==null)continue;
            string guid=AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(t));
            if(!SourceTiles.Contains(guid)||source.GetTransformMatrix(cell)!=Matrix4x4.identity)
                throw new InvalidOperationException("Unknown source tile/transform at "+cell+" in "+source.gameObject.scene.name);
            count++;
        }
        if(count<(palette==Harvest?80:100))throw new InvalidOperationException("Unexpectedly small ground area.");
    }
    static Tile[] Import(Palette palette)
    {
        var imp=AssetImporter.GetAtPath(palette.Atlas) as TextureImporter;
        if(imp==null)throw new FileNotFoundException(palette.Atlas);
        imp.GetSourceTextureWidthAndHeight(out int w,out int h);
        if(w!=h||w%2!=0)throw new InvalidOperationException("Expected square 2x2 terrain atlas.");
        int half=w/2;
        imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Multiple;
        imp.spritePixelsPerUnit=half;imp.mipmapEnabled=false;
        imp.maxTextureSize=2048;imp.filterMode=FilterMode.Point;imp.textureCompression=TextureImporterCompression.Uncompressed;
        imp.wrapMode=TextureWrapMode.Clamp;imp.npotScale=TextureImporterNPOTScale.None;
        var settings=new TextureImporterSettings();imp.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;imp.SetTextureSettings(settings);
        imp.SaveAndReimport();
        imp=AssetImporter.GetAtPath(palette.Atlas) as TextureImporter;
        var factory=new SpriteDataProviderFactories();factory.Init();
        var provider=factory.GetSpriteEditorDataProviderFromObject(imp);provider.InitSpriteEditorDataProvider();
        var old=provider.GetSpriteRects();
        var rects=new[]{new Rect(0,half,half,half),new Rect(half,half,half,half),new Rect(0,0,half,half),new Rect(half,0,half,half)};
        var slices=palette.Names.Select((n,i)=>new SpriteRect{name=n,rect=rects[i],alignment=SpriteAlignment.Center,pivot=new Vector2(.5f,.5f),spriteID=old.FirstOrDefault(s=>s.name==n)?.spriteID??GUID.Generate()}).ToArray();
        provider.SetSpriteRects(slices);provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(slices.Select(s=>new SpriteNameFileIdPair(s.name,s.spriteID)));provider.Apply();imp.SaveAndReimport();
        if(!AssetDatabase.IsValidFolder(palette.Folder))AssetDatabase.CreateFolder("Assets/Art",Path.GetFileName(palette.Folder));
        var sprites=AssetDatabase.LoadAllAssetsAtPath(palette.Atlas).OfType<Sprite>().ToDictionary(s=>s.name);
        foreach(string n in palette.Names)
        {
            string path=palette.Folder+"/"+n+".asset";
            var tile=AssetDatabase.LoadAssetAtPath<Tile>(path);
            bool fresh=tile==null;if(fresh)tile=ScriptableObject.CreateInstance<Tile>();
            tile.name=n;tile.sprite=sprites[n];tile.color=Color.white;tile.colliderType=Tile.ColliderType.None;
            if(fresh)AssetDatabase.CreateAsset(tile,path);else EditorUtility.SetDirty(tile);
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        return LoadTiles(palette);
    }
    static Tile[] LoadTiles(Palette palette)
    {
        var loaded=palette.Names.Select(n=>AssetDatabase.LoadAssetAtPath<Tile>(palette.Folder+"/"+n+".asset")).ToArray();
        if(loaded.Any(t=>t==null||t.sprite==null||Mathf.Abs(t.sprite.bounds.size.x-1)>.01f||Mathf.Abs(t.sprite.bounds.size.y-1)>.01f))
            throw new InvalidOperationException("Four persisted one-unit visual sprites required.");
        return loaded;
    }
}
#endif
