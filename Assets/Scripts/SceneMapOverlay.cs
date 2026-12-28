using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public static class SceneMapOverlay
{
    private const string OverlayRootName = "SceneMapOverlay";
    private const string TitleText = "Castle Map";
    private const string CurrentPrefix = "Current: ";

    public static bool Show(UIDocument uiDocument, SceneMapGraph mapGraph, string currentSceneName, string selectedRegion = null, bool roomDetail = false, Vector2? heroPosition = null)
    {
        if (uiDocument == null || uiDocument.rootVisualElement == null)
            return false;

        Hide(uiDocument);

        VisualElement overlay = new VisualElement
        {
            name = OverlayRootName,
            pickingMode = PickingMode.Ignore
        };

        overlay.style.position = Position.Absolute;
        overlay.style.top = 0f;
        overlay.style.left = 0f;
        overlay.style.right = 0f;
        overlay.style.bottom = 0f;
        overlay.style.paddingLeft = 28f;
        overlay.style.paddingRight = 28f;
        overlay.style.paddingTop = 28f;
        overlay.style.paddingBottom = 28f;
        overlay.style.alignItems = Align.Center;
        overlay.style.justifyContent = Justify.Center;
        overlay.style.backgroundColor = new Color(0f, 0f, 0f, 0.76f);

        VisualElement panel = CreatePanel();
        List<string> regions = WorldRegionCatalog.AvailableRegions(mapGraph);
        bool multiRegion = regions.Count > 1;
        if (!regions.Contains(selectedRegion)) selectedRegion = WorldRegionCatalog.RegionFor(currentSceneName);
        if (!regions.Contains(selectedRegion) && regions.Count > 0) selectedRegion=regions[0];
        panel.Add(CreateHeader(currentSceneName, roomDetail ? GetDisplaySceneName(currentSceneName)+" | Room chart" : multiRegion ? selectedRegion+" Map" : TitleText));
        if (multiRegion&&!roomDetail)
        {
            Label info = new Label(string.Join("  •  ", regions.ConvertAll(r => r==selectedRegion ? "["+r+"]" : r)) +
                "\n" + WorldRegionCatalog.DescribeRegionExits(mapGraph, selectedRegion))
            {name="MapRegionInfo",pickingMode=PickingMode.Ignore};
            info.style.color=new Color(.74f,.88f,.84f);
            info.style.fontSize=15f;
            info.style.unityTextAlign=TextAnchor.MiddleCenter;
            info.style.whiteSpace=WhiteSpace.Normal;
            panel.Add(info);
        }

        if(roomDetail)
        {
            var shape=RoomMapAtlas.Get(currentSceneName);
            if(shape==null)return false;
            var info=StoryJournalOverlay.Text("Explored screen areas: "+RoomMapProgress.CountRoom(shape)+" / "+shape.cells.Count+"   |   Chart based on actual terrain",16,new Color(.74f,.88f,.84f),true);
            info.name="MapDetailInfo";info.style.unityTextAlign=TextAnchor.MiddleCenter;panel.Add(info);
            if(TravelEquipment.Owned(TravelEquipment.Ledger))
            {
                var supply=StoryJournalOverlay.Text("SURVEY LEDGER  •  "+shape.VisibleUnclaimedCaches+" unclaimed cache(s) in explored cells only",15,new Color(1,.80f,.40f),true);supply.name="SurveyCacheCount";supply.style.unityTextAlign=TextAnchor.MiddleCenter;panel.Add(supply);
            }
            var view=new RoomFootprintView(shape,true,true,heroPosition);
            view.style.flexGrow=1;view.style.minHeight=0;view.style.width=Length.Percent(100);panel.Add(view);
            string currentLegend=shape.landmarks!=null&&shape.landmarks.Exists(l=>l.kind=="current")?"    VIOLET: current":"";
            if(shape.landmarks!=null&&shape.landmarks.Exists(l=>l.kind=="air"))currentLegend+="    GOLD/AMBER: warm-air shaft";
            if(shape.landmarks!=null&&shape.landmarks.Exists(l=>l.kind=="spring"))currentLegend+="    LILAC/GREEN: pressure bud";
            string transitLegend=shape.landmarks!=null&&shape.landmarks.Exists(l=>l.kind=="transit")?"    GREEN/AMBER bar: freight post":"";
            string tetherLegend=shape.landmarks!=null&&shape.landmarks.Exists(l=>l.kind=="wheel")?"    GOLD: wheel    GREEN/AMBER diamond: burst receiver":"";
            string equipmentLegend=shape.landmarks!=null&&shape.landmarks.Exists(l=>l.kind=="equipment")?"    LILAC/GREEN square: outfitter":"";
            string dispatchLegend=shape.landmarks!=null&&shape.landmarks.Exists(l=>l.kind=="dispatch")?"    BRONZE/GREEN: dispatch":"";
            var footer=StoryJournalOverlay.Text("WHITE: you    GOLD: rest    CYAN: recovery    AMBER: gated door    PALE: open door"+currentLegend+transitLegend+tetherLegend+equipmentLegend+dispatchLegend+(TravelEquipment.Owned(TravelEquipment.Ledger)?"    GOLD square: cache":"")+"    I / R3: regional map    M / Select: close",14,new Color(.83f,.86f,.80f));
            footer.style.unityTextAlign=TextAnchor.MiddleCenter;panel.Add(footer);
        }
        else
        {
            var graphView=new SceneMapGraphView();
            graphView.Populate(multiRegion ? WorldRegionCatalog.GetRegionGraph(mapGraph, selectedRegion) : mapGraph,currentSceneName,heroPosition);
            panel.Add(graphView);panel.Add(CreateLegend(multiRegion));
        }

        overlay.Add(panel);
        overlay.RegisterCallback<GeometryChangedEvent>(evt =>
        {
            float scale = Mathf.Clamp(Mathf.Min((evt.newRect.width - 28f) / 1100f, (evt.newRect.height - 28f) / 540f), 0.15f, 1f);
            panel.style.scale = new Scale(new Vector3(scale, scale, 1f));
        });
        uiDocument.rootVisualElement.Add(overlay);
        return true;
    }

    public static void Hide(UIDocument uiDocument)
    {
        if (uiDocument == null || uiDocument.rootVisualElement == null)
            return;

        VisualElement existingOverlay = uiDocument.rootVisualElement.Q<VisualElement>(OverlayRootName);
        if (existingOverlay != null)
        {
            existingOverlay.RemoveFromHierarchy();
        }
    }

    public static string GetDisplaySceneName(string sceneName)
    {
        switch (sceneName)
        {
            case "CastleStart": return "Outer Approach";
            case "Castle2": return "Castle Crossroads";
            case "Castle3": return "First Stack Keep";
            case "Castle4": return "Signal Tower";
            case "Castle5": return "Jellyworks";
            case "Castle6": return "Donut Garrison";
            case "Castle7": return "Syrupworks Intake";
            case "Castle8": return "Sky Archive";
            case "CastleBrokenAqueduct": return "Broken Aqueduct";
            case "CastleAshenParapets": return "Ashen Parapets";
            case "Castle9": return "Freight Depot";
            case "Castle10": return "Cargo Lift";
            case "Castle11": return "Transit Customs";
            case "Castle12": return "Neutral Station";
            case "CastleMillAnnex": return "Mill Annex";
            case "CastleGarrisonBattlements": return "Ruined Battlements";
            case "GarrisonFloodedBarracks": return "Flooded Barracks";
            case "GarrisonRoofworks": return "Roofworks";
            case "GarrisonBellFoundry": return "Bell Foundry";
            case "GarrisonQuietAcre": return "Quiet Acre";
            case "GarrisonWhiteCartRoad": return "White Cart Road";
            case "GarrisonEastMillRoof": return "East Mill Roof";
            case "YeastProofingGalleries": return "Proofing Galleries";
            case "YeastRestOven": return "Rest Oven";
            case "DropfieldCrosswind": return "Crosswind Trenches";
            case "DropfieldTetherSpire": return "Tether Spire";
              case "DropfieldAirmailYards": return "Windward Airmail Yards";
            case "DropfieldWatchPost": return "Watch Post";
            case "DropfieldLiftWorks": return "Lift Works";
            case "DropfieldDispatchLanding": return "Dispatch Landing";
            case "DropfieldRoyalDispatch": return "Royal Dispatch";
            case "DropfieldWindspan": return "Windspan";
            case "HarvestReceivingHall": return "Receiving Hall";
            case "HarvestInspectionOffice": return "Inspection Office";
            case "HarvestStampingGallery": return "Stamping Gallery";
            case "HarvestServiceOutlet": return "Service Outlet";
            case "HarvestFreightJunction": return "Freight Junction";
            case "HarvestSortingGallery": return "Sorting Gallery";
            case "HarvestKitchenVestibule": return "Kitchen Vestibule";
            case "HarvestPersonnelOffice": return "Personnel Office";
            case "HarvestRejectFoundry": return "Reject Foundry";
            case "HarvestRailSwitchyard": return "Rail Switchyard";
             case "HarvestMotherKitchen": return "Mother's Kitchen";
             case "ExportCatchWorks": return "Catch Works";
             case "ExportReflectionGallery": return "Reflection Gallery";
             case "ExportHighChain": return "High Chain";
             case "ExportLastDispatchViaduct": return "Last Dispatch Viaduct";
             case "ExportYard": return "The Yard";
             case "ExportEndingSchool": return "School and Gate";
             case "ExportEndingWatch": return "Next Watch";
             case "ExportEndingGranaries": return "River Pumps";
             case "YeastSporeHollows": return "Spore Hollows";
             case "YeastStarterVault": return "Starter Vault";
             case "YeastFermentationChimneys": return "Fermentation Chimneys";
             case "YeastCultureNursery": return "Culture Nursery";
             case "YeastProofingCarousel": return "Proofing Carousel";
            case "ArchiveFootnotes": return "City of Footnotes";
            case "ArchiveIndexVault": return "Index Vault";
            case "ArchiveQuillCourt": return "Quill's Reading Court";
            case "ArchiveSpecialCollections": return "Special Collections";
            case "ArchiveErasedAnnex": return "Erased Annex";
            case "ArchiveSealedBindery": return "Sealed Bindery";
            case "ArchivePalimpsestStacks": return "Palimpsest Stacks";
            case "SyrupworksRailhead": return "North Railhead";
            case "SyrupworksPressureLock": return "Pressure Lock";
            case "SyrupworksCounterflowReservoir": return "Counterflow Reservoir";
              case "SyrupworksDecantingGallery": return "Decanting Gallery";
            case "SyrupworksEqualizationHall": return "Equalization Hall";
            case "SyrupworksPumpHall": return "Pump Hall";
            case "SyrupworksServiceTunnel": return "Service Tunnel";
            default: return string.IsNullOrWhiteSpace(sceneName) ? "Unknown" : sceneName.Trim();
        }
    }

    private static VisualElement CreateLegend(bool multiRegion)
    {
        VisualElement row = new VisualElement { pickingMode = PickingMode.Ignore };
        row.style.flexDirection = FlexDirection.Row;
        row.style.justifyContent = Justify.Center;
        row.style.flexWrap = Wrap.Wrap;
        row.style.marginTop = 9f;
        foreach (var entry in new[]
        {
            (text: "Current room", color: new Color(0.27f, 0.94f, 0.75f)),
            (text: "Explored", color: new Color(0.63f, 0.79f, 0.66f)),
            (text: "Unexplored", color: new Color(0.56f, 0.60f, 0.56f)),
            (text: "— Open route", color: new Color(0.58f, 0.72f, 0.68f)),
            (text: "– – Unlock required", color: new Color(0.98f, 0.69f, 0.26f)),
            (text: "M / Select to close", color: new Color(0.78f, 0.78f, 0.74f)),
            (text: multiRegion ? "Tab / LB: region" : "J / RB: journal", color: new Color(0.78f, 0.78f, 0.74f)),
            (text: "I / R3: room chart",color: new Color(.78f,.78f,.74f))
        })
        {
            Label label = new Label(entry.text) { pickingMode = PickingMode.Ignore };
            label.style.fontSize = 13f;
            label.style.color = entry.color;
            label.style.marginLeft = 12f;
            label.style.marginRight = 12f;
            row.Add(label);
        }
        return row;
    }

    private static VisualElement CreatePanel()
    {
        VisualElement panel = new VisualElement
        {
            pickingMode = PickingMode.Ignore
        };

        // Keep a readable map topology at small editor and large player resolutions.
        // Scale the whole panel, rather than allowing node contents to overlap.
        panel.style.width = 1100f;
        panel.style.height = 540f;
        panel.style.flexShrink = 0f;
        panel.style.paddingLeft = 26f;
        panel.style.paddingRight = 26f;
        panel.style.paddingTop = 22f;
        panel.style.paddingBottom = 26f;
        panel.style.backgroundColor = new Color(0.045f, 0.048f, 0.046f, 0.96f);
        panel.style.borderTopWidth = 1f;
        panel.style.borderRightWidth = 1f;
        panel.style.borderBottomWidth = 1f;
        panel.style.borderLeftWidth = 1f;
        panel.style.borderTopColor = new Color(0.65f, 0.62f, 0.52f, 0.92f);
        panel.style.borderRightColor = new Color(0.65f, 0.62f, 0.52f, 0.92f);
        panel.style.borderBottomColor = new Color(0.65f, 0.62f, 0.52f, 0.92f);
        panel.style.borderLeftColor = new Color(0.65f, 0.62f, 0.52f, 0.92f);
        panel.style.borderTopLeftRadius = 8f;
        panel.style.borderTopRightRadius = 8f;
        panel.style.borderBottomLeftRadius = 8f;
        panel.style.borderBottomRightRadius = 8f;

        return panel;
    }

    private static VisualElement CreateHeader(string currentSceneName, string titleText)
    {
        VisualElement header = new VisualElement
        {
            pickingMode = PickingMode.Ignore
        };

        header.style.flexDirection = FlexDirection.Row;
        header.style.justifyContent = Justify.SpaceBetween;
        header.style.alignItems = Align.Center;
        header.style.marginBottom = 18f;

        Label title = new Label(titleText)
        {
            pickingMode = PickingMode.Ignore
        };

        title.style.color = new Color(0.96f, 0.91f, 0.78f, 1f);
        title.style.fontSize = 26f;
        title.style.unityFontStyleAndWeight = FontStyle.Bold;

        Label currentScene = new Label(CurrentPrefix + GetDisplaySceneName(currentSceneName))
        {
            pickingMode = PickingMode.Ignore
        };

        currentScene.style.color = new Color(0.74f, 0.88f, 0.84f, 1f);
        currentScene.style.fontSize = 16f;
        currentScene.style.unityTextAlign = TextAnchor.MiddleRight;

        header.Add(title);
        header.Add(currentScene);
        return header;
    }

    private sealed class SceneMapGraphView : VisualElement
    {
        private static readonly Color EdgeColor = new Color(0.58f, 0.72f, 0.68f, 0.82f);
        private static readonly Color LockedEdgeColor = new Color(0.98f, 0.69f, 0.26f, 1f);
        private static readonly Color NormalFillColor = new Color(0.075f, 0.08f, 0.075f, 1f);
        private static readonly Color VisitedFillColor = new Color(0.14f, 0.24f, 0.20f, 1f);
        private static readonly Color NormalBorderColor = new Color(0.38f, 0.42f, 0.38f, 0.92f);
        private static readonly Color VisitedBorderColor = new Color(0.63f, 0.79f, 0.66f, 1f);
        private static readonly Color StartFillColor = new Color(0.30f, 0.22f, 0.08f, 0.96f);
        private static readonly Color StartBorderColor = new Color(0.96f, 0.78f, 0.34f, 1f);
        private static readonly Color CurrentFillColor = new Color(0.07f, 0.30f, 0.27f, 0.96f);
        private static readonly Color CurrentBorderColor = new Color(0.27f, 0.94f, 0.75f, 1f);

        private readonly Dictionary<string, VisualElement> nodeViews = new Dictionary<string, VisualElement>(StringComparer.Ordinal);
        private readonly List<SceneMapConnection> visibleConnections = new List<SceneMapConnection>();
        private string startSceneName;
        private string currentSceneName;
        private Vector2? heroPosition;

        public SceneMapGraphView()
        {
            pickingMode = PickingMode.Ignore;
            style.flexGrow = 1f;
            style.flexDirection = FlexDirection.Row;
            style.justifyContent = Justify.SpaceEvenly;
            style.alignItems = Align.Stretch;
            style.paddingLeft = 20f;
            style.paddingRight = 20f;
            style.paddingTop = 18f;
            style.paddingBottom = 12f;

            generateVisualContent += DrawConnections;
            RegisterCallback<GeometryChangedEvent>(_ => MarkDirtyRepaint());
        }

        public void Populate(SceneMapGraph graph, string activeSceneName,Vector2? activePosition)
        {
            Clear();
            nodeViews.Clear();
            visibleConnections.Clear();

            currentSceneName = activeSceneName;
            heroPosition=activePosition;
            startSceneName = graph != null ? graph.StartSceneName : SceneMapDataLoader.DefaultStartSceneName;

            List<string> sceneNames = graph != null
                ? graph.GetReachableSceneNames()
                : new List<string>();

            Dictionary<string, int> depths = graph != null
                ? graph.GetReachableDepths()
                : new Dictionary<string, int>(StringComparer.Ordinal);

            if (sceneNames.Count == 0 && !string.IsNullOrWhiteSpace(startSceneName))
            {
                sceneNames.Add(startSceneName);
                depths[startSceneName] = 0;
            }

            AddConnections(graph);
            AddColumns(sceneNames, depths);
            MarkDirtyRepaint();
        }

        private void AddConnections(SceneMapGraph graph)
        {
            if (graph == null)
                return;

            Dictionary<string, int> seenConnections = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (SceneMapConnection connection in graph.GetReachableConnections())
            {
                string key = GetUndirectedConnectionKey(connection.fromScene, connection.toScene);
                if (seenConnections.TryGetValue(key, out int existingIndex))
                {
                    // A locked forward route can have an unrestricted return. Keep its gate
                    // metadata when drawing the single undirected map connection.
                    if (Draft3StoryRoute.HasStoryGate(connection.fromScene,connection.toScene)||(!Draft3StoryRoute.HasStoryGate(visibleConnections[existingIndex].fromScene,visibleConnections[existingIndex].toScene)&&string.IsNullOrEmpty(visibleConnections[existingIndex].requiredInventoryItem) &&
                        !string.IsNullOrEmpty(connection.requiredInventoryItem)))
                        visibleConnections[existingIndex] = connection;
                    continue;
                }
                seenConnections.Add(key, visibleConnections.Count);
                visibleConnections.Add(connection);
            }
        }

        private void AddColumns(List<string> sceneNames, Dictionary<string, int> depths)
        {
            int columnCount = GetColumnCount(depths);
            List<List<string>> columns = new List<List<string>>();

            for (int i = 0; i < columnCount; i++)
            {
                columns.Add(new List<string>());
            }

            foreach (string sceneName in sceneNames)
            {
                int columnIndex = depths.TryGetValue(sceneName, out int depth)
                    ? Mathf.Clamp(depth, 0, columnCount - 1)
                    : columnCount - 1;

                columns[columnIndex].Add(sceneName);
            }

            for (int columnIndex = 0; columnIndex < columns.Count; columnIndex++)
            {
                VisualElement column = CreateColumn();
                columns[columnIndex].Sort((left, right) =>
                {
                    int rowOrder = GetPreferredRow(left).CompareTo(GetPreferredRow(right));
                    return rowOrder != 0 ? rowOrder :
                        string.Compare(GetDisplaySceneName(left), GetDisplaySceneName(right), StringComparison.Ordinal);
                });

                foreach (string sceneName in columns[columnIndex])
                {
                    VisualElement node = CreateNode(sceneName,columns[columnIndex].Count,columns.Count);
                    column.Add(node);
                }

                Add(column);
            }
        }

        // The opening chapter's three branches run top-to-bottom in matching
        // order. New/unmapped regions still get a deterministic alphabetical order.
        private static int GetPreferredRow(string sceneName)
        {
            switch (sceneName)
            {
                case "Castle2": case "Castle3": case "Castle4": return 0;
                case "Castle6": case "Castle5": case "Castle8": return 1;
                case "Castle7": case "Castle9": return 2;
                case "CastleMillAnnex": return 3;
                case "CastleGarrisonBattlements": return 4;
                case "GarrisonQuietAcre": return 5;
                case "GarrisonWhiteCartRoad": return 6;
                case "GarrisonEastMillRoof": return 7;
                default: return 10;
            }
        }

        private static VisualElement CreateColumn()
        {
            VisualElement column = new VisualElement
            {
                pickingMode = PickingMode.Ignore
            };

            column.style.flexGrow = 1f;
            column.style.flexBasis = 0f;
            column.style.alignItems = Align.Center;
            column.style.justifyContent = Justify.Center;

            return column;
        }

        private VisualElement CreateNode(string sceneName,int roomsInColumn,int totalColumns)
        {
            bool isCurrent=string.Equals(sceneName,currentSceneName,StringComparison.Ordinal);
            bool visited=isCurrent||PlayerData.HasVisitedScene(sceneName);
            var room=RoomMapAtlas.Get(sceneName);
            var container=new VisualElement{pickingMode=PickingMode.Ignore,name="room-map-container-"+sceneName};
            container.style.width=Length.Percent(96);container.style.maxWidth=155;
            container.style.alignItems=Align.Center;container.style.justifyContent=Justify.Center;
            container.style.marginTop=roomsInColumn>3?3:8;container.style.marginBottom=roomsInColumn>3?3:8;
            var footprint=new RoomFootprintView(room,false,isCurrent,isCurrent?heroPosition:null);
            float maxWidth=Mathf.Min(147f,1020f/Mathf.Max(1,totalColumns)-12f);
            float w=room!=null?Mathf.Clamp(room.Width*1.04f+14f,49,maxWidth):Mathf.Min(maxWidth,110);
            float maxHeight=Mathf.Clamp(315f/Mathf.Max(1,roomsInColumn)-30,24,100);
            float h=room!=null?Mathf.Clamp(room.Height*1.08f+10,28,maxHeight):38;
            footprint.style.width=w;footprint.style.height=h;footprint.style.flexShrink=0;
            nodeViews[sceneName]=footprint;container.Add(footprint);
            var label=new Label(GetDisplaySceneName(sceneName)){name="map-room-"+sceneName,pickingMode=PickingMode.Ignore,tooltip=sceneName};
            label.AddToClassList(visited?"visited-room":"unvisited-room");
            label.style.color=isCurrent?HeroEdgeLabel():visited?new Color(.84f,.94f,.86f):new Color(.63f,.70f,.66f);
            label.style.fontSize=roomsInColumn>3?12:14;label.style.whiteSpace=WhiteSpace.Normal;label.style.unityTextAlign=TextAnchor.MiddleCenter;
            label.style.unityFontStyleAndWeight=isCurrent?FontStyle.Bold:FontStyle.Normal;
            label.style.marginTop=1;label.style.marginBottom=0;label.style.maxWidth=Length.Percent(100);
            container.Add(label);
            return container;
        }
        private static Color HeroEdgeLabel()=>new Color(.30f,.96f,.77f);
        private static int GetColumnCount(Dictionary<string, int> depths)
        {
            int maxDepth = 0;
            foreach (int depth in depths.Values)
            {
                maxDepth = Mathf.Max(maxDepth, depth);
            }

            return Mathf.Max(1, maxDepth + 1);
        }

        private static string GetUndirectedConnectionKey(string fromScene, string toScene)
        {
            return string.Compare(fromScene, toScene, StringComparison.Ordinal) <= 0
                ? $"{fromScene}\u001f{toScene}"
                : $"{toScene}\u001f{fromScene}";
        }

        private void DrawConnections(MeshGenerationContext context)
        {
            if (visibleConnections.Count == 0)
                return;

            Painter2D painter = context.painter2D;
            painter.lineWidth = 3f;
            painter.strokeColor = EdgeColor;

            foreach (SceneMapConnection connection in visibleConnections)
            {
                if (!TryGetNodeCenter(connection.fromScene, out Vector2 fromCenter) ||
                    !TryGetNodeCenter(connection.toScene, out Vector2 toCenter))
                {
                    continue;
                }

                bool locked = Draft3StoryRoute.IsLocked(connection.fromScene,connection.toScene,connection.requiredInventoryItem);
                painter.strokeColor = locked ? LockedEdgeColor : EdgeColor;
                if (Mathf.Abs(fromCenter.x - toCenter.x) < 1f)
                {
                    // Same-column connections use an outside gutter, so a shortcut
                    // never looks like it passes through an unrelated middle room.
                    float fromRight = this.WorldToLocal(nodeViews[connection.fromScene].worldBound.max).x;
                    float toRight = this.WorldToLocal(nodeViews[connection.toScene].worldBound.max).x;
                    float gutter = Mathf.Max(fromRight, toRight) + 12f;
                    Vector2 start = new Vector2(fromRight, fromCenter.y);
                    Vector2 end = new Vector2(toRight, toCenter.y);
                    Vector2 turn1 = new Vector2(gutter, fromCenter.y);
                    Vector2 turn2 = new Vector2(gutter, toCenter.y);
                    DrawSegment(painter, start, turn1, locked);
                    DrawSegment(painter, turn1, turn2, locked);
                    DrawSegment(painter, turn2, end, locked);
                }
                else
                    DrawSegment(painter, fromCenter, toCenter, locked);
            }
        }

        private static void DrawSegment(Painter2D painter, Vector2 from, Vector2 to, bool locked)
        {
            if (!locked)
            {
                painter.BeginPath();
                painter.MoveTo(from);
                painter.LineTo(to);
                painter.Stroke();
                return;
            }
            Vector2 delta = to - from;
            float length = delta.magnitude;
            if (length < 0.01f) return;
            Vector2 direction = delta / length;
            for (float offset = 0; offset < length; offset += 14f)
            {
                painter.BeginPath();
                painter.MoveTo(from + direction * offset);
                painter.LineTo(from + direction * Mathf.Min(offset + 8f, length));
                painter.Stroke();
            }
        }

        private bool TryGetNodeCenter(string sceneName, out Vector2 center)
        {
            center = Vector2.zero;

            if (!nodeViews.TryGetValue(sceneName, out VisualElement node) || node.panel == null)
                return false;

            center = this.WorldToLocal(node.worldBound.center);
            return true;
        }
    }
}
