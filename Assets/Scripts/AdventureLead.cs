using System;

/// <summary>Read-only, save-aware navigation hints. Never grants items, reveals undiscovered
/// map cells, or requires a particular optional exploration order.</summary>
public static class AdventureLead
{
    public static string Current => Resolve(PlayerData.HasInventoryItem,
        PlayerData.HasTriggeredDiscoverableVisibility,
        key => PlayerData.HasCompletedGauntlet(new[] { key }));

    public static string Resolve(Func<string,bool> item, Func<string,bool> flag, Func<string,bool> gauntlet)
    {
        if(item(ExportEndingAction.MainStoryComplete))
            return "Your decision is recorded. Explore unfinished paths, or replay the ending from an earlier choice in an empty slot.";
        if(ExportYardDecision.Items != null)
        {
            if(item(ExportYardDecision.EndingA)) return "Follow the chosen passage from the Yard and finish the family count at the school.";
            if(item(ExportYardDecision.EndingB)) return "Follow the chosen passage from the Yard, sign the order and speak with the young soldier.";
            if(item(ExportYardDecision.EndingC)) return "Follow the chosen passage from the Yard, cover the pump shifts and speak with Quill.";
        }
        string draft3=Draft3StoryRoute.Lead(item,flag,gauntlet);if(!string.IsNullOrEmpty(draft3))return draft3;
        if(!item(PlayerData.DashPickupItemName))
            return gauntlet("castle3-first-stack") ? "Collect the Dash reward in First Stack Keep." : "Follow the supply trail from the Outer Approach and Castle Crossroads to First Stack Keep.";
        if(!item(MillhandPullSwitch.AbilityItemName))
            return "Speak to the miller in First Stack Keep after the duel to acquire Millhand. Return to marked chains later.";
        if(!item(FreightPermitTerminal.PermitItemName))
            return flag(Draft3StoryRoute.RouteFlag)?"Enter the Freight Depot from White Cart Road. Authorize the freight control.":"Cross Signal Tower with Dash. Authorize the freight control in the Freight Depot.";
        if(!item(TransitSealPickup.ItemName))
            return "Ride the depot hoist and Cargo Lift, then clear Transit Customs to reach Neutral Station.";
        if(!item(SyrupworksSluiceControl.SluiceItemName))
            return "Follow the rails from Neutral Station to Pressure Lock and raise the decks. The Archive is another route worth investigating.";
        if(!item(PressureRegulator.OverrideItemName))
            return "Ride the valve-powered platform in Pressure Lock to reach and clear Pump Hall.";
        if(!item(PlayerData.DoubleJumpPickupItemName)&&!item(PlayerData.SecondWindItemName))
            return item(SourdoughKeeper.PassageItem) ? "Recover Double Jump from the eastern exit of the Starter Vault." : "From Service Tunnel, explore Yeast Warrens and defeat the Keeper in the Starter Vault to earn Double Jump.";
        if(!item(PlayerData.SecondWindItemName))
            return "From Service Tunnel, cross Yeast Warrens and the Dropfields. Follow the freight lifts to Royal Dispatch.";
        if(!item(WindspanReturnControl.PermitItemName))
            return "Use a second airborne Dash at Windspan's receiver, then authorize the return lift on the far side.";
        if(!item(MarginLensPickup.ItemName))
            return "Return to Neutral Station and explore the Waffle Archive. Use Millhand to enter Special Collections.";
        if(!flag("story-journal:"+MarginLensReveal.CensusClue))
            return "Use the Margin Lens on the erased census in Special Collections; save the evidence for the freight registers.";
        if(!item(HarvestMachineControl.CutoffItem))
            return "Enter Harvestworks from Windspan. Reach the Stamping Gallery's master cutoff and switch off the line.";
        if(!item(HarvestMachineControl.FreightWatchKey))
            return "Read the scratched Lot 811 register in Freight Junction with your recovered evidence, then speak to Captain Brindle.";
        if(!item(KitchenVisitState.PassageItem))
            return "Explore the Sorting Gallery and follow the freight into the Kitchen Vestibule. Inspect the cart with the Lens.";
        if(!flag(KitchenVisitState.ReunionFlag))
            return "Enter the kitchen and finish the conversation with Mother. You can inspect the room afterward.";
        if(!item(ExportRescueBank.DiversionItem))
            return "When ready, speak to Mother at the red handle and decide whether to open the yard route.";
        if(!item(ExportRescueBank.BankOneItem))
            return "At Catch Works, use Millhand to position the sack under each warned lane. Rescue all fourteen.";
        if(!item(ExportRescueBank.BankTwoItem))
            return "In Reflection Gallery, inspect the reflections with the Margin Lens and rescue the thirteen in Bank II.";
        if(!item(ExportRescueBank.BankThreeItem))
            return "Reach the upper chain using Second Wind. Ask Len for help if available, or strike the brake; rescue the last thirteen.";
        if(!flag(ExportYardDecision.ReadyFlag))
            return "All forty are safe. Enter the Yard and speak to Mother before choosing what happens next.";
        if(!flag(ExportYardDecision.QuillPlanFlag))
            return "Inspect a decision in the Yard. For another possibility, find the Mill Annex seed ledger and take it to Quill via the service stair.";
        if(!item(ExportYardDecision.JointWatchItem))
            return "Bring Quill's plan to the King of Donuts in the Yard, or consider the other available decisions.";
        return "All three decisions are available. Inspect a choice to read its consequences; only a second interaction commits it.";
    }
}
