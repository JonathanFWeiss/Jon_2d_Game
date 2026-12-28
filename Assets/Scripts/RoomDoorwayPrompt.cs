using UnityEngine;
using UnityEngine.UIElements;

/// <summary>Contextual navigation help for actual room transitions, not hard-coded signs.</summary>
public sealed class RoomDoorwayPrompt
{
    private const string RootName = "RoomDoorwayPrompt";
    private const float ApproachDistance = 3.5f;
    private RoomTransition[] routes;
    private VisualElement panel;
    private Label destinationLabel;
    private Label instructionLabel;

    public void Refresh(UIDocument document, Transform player, bool suppressed)
    {
        if (suppressed || document == null || document.rootVisualElement == null || player == null || PersistentConversation.HasVisibleFocus(player.position))
        {
            Hide();
            return;
        }

        if (routes == null)
            routes = Object.FindObjectsByType<RoomTransition>();
        RoomTransition nearest = null;
        float best = ApproachDistance * ApproachDistance;
        foreach (RoomTransition route in routes)
        {
            if (route == null || !route.isActiveAndEnabled || route.IsTransitioning || MarginLensReveal.IsHiddenRoute(route.RequiredInventoryItem) ||
                string.IsNullOrWhiteSpace(route.sceneToLoad) || !Application.CanStreamedLevelBeLoaded(route.sceneToLoad))
                continue;

            Collider2D area = route.GetComponent<Collider2D>();
            if (area == null || !area.enabled) continue;
            Vector2 delta = area.ClosestPoint(player.position) - (Vector2)player.position;
            float distance = delta.sqrMagnitude;
            if (distance >= best) continue;
            best = distance;
            nearest = route;
        }

        if (nearest == null)
        {
            Hide();
            return;
        }

        EnsurePanel(document);
        string required = nearest.EffectiveRequiredItem;
        bool locked = nearest.RouteLocked;
        string storyBlock=nearest.StoryBlockReason;
        destinationLabel.text = SceneMapOverlay.GetDisplaySceneName(nearest.sceneToLoad);
        instructionLabel.text = locked
            ? (!string.IsNullOrEmpty(storyBlock)?"Next: "+storyBlock:"Locked: " + GetRequirementName(required) + " required")
            : nearest.RequiresInteraction ? "E / Y (north): enter" : "Walk through to enter";
        instructionLabel.style.color = locked ? new Color(1f, 0.68f, 0.33f) : new Color(0.73f, 0.89f, 0.79f);
        panel.style.display = DisplayStyle.Flex;
    }

    public void Hide()
    {
        if (panel != null) panel.style.display = DisplayStyle.None;
    }

    private void EnsurePanel(UIDocument document)
    {
        if (panel != null && panel.parent == document.rootVisualElement) return;
        VisualElement existing = document.rootVisualElement.Q<VisualElement>(RootName);
        existing?.RemoveFromHierarchy();
        panel = new VisualElement { name = RootName, pickingMode = PickingMode.Ignore };
        panel.style.position = Position.Absolute;
        panel.style.left = Length.Percent(8);
        panel.style.right = Length.Percent(8);
        panel.style.bottom = 14f;
        panel.style.alignItems = Align.Center;
        panel.style.backgroundColor = Color.clear;
        VisualElement card = new VisualElement { pickingMode = PickingMode.Ignore };
        card.style.backgroundColor = new Color(0.025f, 0.035f, 0.036f, 0.91f);
        card.style.minWidth = 170f;
        card.style.maxWidth = Length.Percent(100);
        card.style.paddingLeft = 20f;
        card.style.paddingRight = 20f;
        card.style.paddingTop = 7f;
        card.style.paddingBottom = 9f;
        card.style.borderTopLeftRadius = 7f;
        card.style.borderTopRightRadius = 7f;
        card.style.borderBottomLeftRadius = 7f;
        card.style.borderBottomRightRadius = 7f;
        destinationLabel = new Label { name = "DoorDestination", pickingMode = PickingMode.Ignore };
        destinationLabel.style.color = new Color(0.99f, 0.88f, 0.63f);
        destinationLabel.style.fontSize = 17f;
        destinationLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
        destinationLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
        destinationLabel.style.whiteSpace = WhiteSpace.Normal;
        instructionLabel = new Label { name = "DoorInstruction", pickingMode = PickingMode.Ignore };
        instructionLabel.style.fontSize = 13f;
        instructionLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
        instructionLabel.style.whiteSpace = WhiteSpace.Normal;
        card.Add(destinationLabel);
        card.Add(instructionLabel);
        panel.Add(card);
        document.rootVisualElement.Add(panel);
    }

    private static string GetRequirementName(string item)
    {
        switch (item)
        {
            case PlayerData.DashPickupItemName: return "Dash";
            case PlayerData.SecondWindItemName: return "Second Wind";
            case WindspanReturnControl.PermitItemName: return "Windspan return lift";
            case HarvestMachineControl.CutoffItem: return "Master cutoff";
            case HarvestMachineControl.ShortcutItem: return "Service outlet permit";
            case HarvestMachineControl.FreightWatchKey: return "Freight watch key";
             case KitchenVisitState.PassageItem: return "Cart passage";
             case ExportRescueBank.DiversionItem: return "Yard diversion";
             case ExportRescueBank.BankOneItem: return "First rescue bank secured";
             case ExportRescueBank.BankTwoItem: return "Second rescue bank secured";
             case ExportRescueBank.BankThreeItem: return "All forty soldiers rescued";
             case ExportYardDecision.EndingA: return "Break the drive decision";
             case ExportYardDecision.EndingB: return "Take the watch decision";
             case ExportYardDecision.EndingC: return "Open the granaries decision";
             case YeastSporeHollowsProgress.VentPermit: return "Spore ventilation shortcut";
             case SourdoughKeeper.PassageItem: return "Sourdough Keeper victory";
             case YeastChimneyProgress.PassageItem: return "Fermentation summit latch release";
             case CultureNurseryProgress.PassageItem: return "Nursery root hatch release";
             case GarrisonCisternProgress.SluicePassage: return "Barracks cistern sluice release";
             case ArchiveIndexMarker.PassageItem: return "Archive index corridor release";
             case SwimmingFlowField.PassageItem: return "Reservoir return permit";
               case SyrupworksDecanter.PassageItem: return "Decanter victory";
               case DecantingRefillValve.FilledItem: return "Settling basin refill";
               case SyrupEqualizationChamber.PassageItem: return "Equalization summit latch";
               case "QuietAcreReturnPermit": return "Crossroads pedestrian gate";
               case "WhiteCartRoadOpen": return "Collector’s brass pull ring";
               case "WhiteCartRoadReturn": return "Freight Depot inspection hatch";
               case "BrindleRoofReturn": return "Brindle's watch and roof gate";
               case "AshParapetsReturnPermit": return "Ashen Parapets summit latch";
               case "HarvestSwitchyardReturn": return "Switchyard return latch";
               case "YeastCarouselReturn": return "Carousel summit latch";
               case "LastDispatchReturnPermit": return "Last Dispatch return";
               case WindGustField.PassageItem: return "Airmail ridge release";
             case TetherSpireProgress.PassageItem: return "Observatory cable release";
              case HarvestReclaimer.PassageItem: return "Reclaimer victory";
              case CastleAqueductDrain.PassageItem: return "Aqueduct outlet release";
              case ArchiveRedactor.PassageItem: return "Redactor victory";
                case PalimpsestShutter.PassageItem: return "Both witness registers";
              case RoofworksDrawbridge.PassageItem: return "Roofworks summit latch release";
              case GarrisonBellwright.PassageItem: return "Bellwright victory";
            case MillhandPullSwitch.AbilityItemName: return "Millhand";
            case MarginLensPickup.ItemName: return "Margin Lens";
            case MarginLensReveal.SeamItem: return "Margin Lens seam";
            case PlayerData.DoubleJumpPickupItemName: return "Double jump";
            case PlayerData.WallJumpPickupItemName: return "Wall jump";
            case FreightPermitTerminal.PermitItemName: return "Freight permit";
            case TransitSealPickup.ItemName: return "Transit seal";
            case SyrupworksSluiceControl.SluiceItemName: return "Pressure bypass";
            case PressureRegulator.OverrideItemName: return "Pump override";
            case MillhandPullSwitch.AnnexLatchItemName: return "Millhand latch";
            default: return item;
        }
    }
}
