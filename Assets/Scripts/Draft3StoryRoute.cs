using System;

/// <summary>Source-aligned early story gates. Only genuine new games created
/// with the Draft 3 marker adopt the new route; old saves keep their exact
/// previous gates and dialogue eligibility. No acquisition or migration grants.</summary>
public static class Draft3StoryRoute
{
    public const string RouteFlag="draft3-main-route-v1";
    public const string Contract="king-contract-signed";
    public const string Acre="conversation:pip-quiet-acre:the-quiet-acre:complete";
    public const string Yield="brindle-roof-yield-heard";
    public const string MillerTrack="draft3-miller";
    public const string Glove="conversation:draft3-miller:millhand:complete";
    public const string Wrapper="conversation:draft3-miller:wrapper:complete";
    public const string Watch="brindle-watch-returned";
    public const string Collector="clean-plate-road-seen";
    public const string Wage="king-second-wage";
    public const string RoofMillerRoot="Bess at the East Mill";
    public static bool Enabled=>PlayerData.HasTriggeredDiscoverableVisibility(RouteFlag);
    public static string EffectiveInventoryItem(string from,string to,string original)
        => EffectiveInventoryItem(from,to,original,Enabled);
    public static string EffectiveInventoryItem(string from,string to,string original,bool enabled)
    {
        if(enabled&&((from=="Castle6"&&to=="CastleMillAnnex")||(from=="CastleMillAnnex"&&to=="GarrisonEastMillRoof")))
            return PlayerData.DashPickupItemName;
        return original;
    }
    public static bool IsAgnesShortcut(string from,string to)=>
        (from=="CastleStart"&&to=="ExportCatchWorks")||(from=="ExportCatchWorks"&&to=="CastleStart");
    public static bool HasStoryGate(string from,string to)=>IsAgnesShortcut(from,to)||Enabled&&IsStoryGate(from,to);
    public static bool IsStoryGate(string from,string to)
        => IsAgnesShortcut(from,to)||(from=="CastleStart"&&to=="Castle2")||(from=="Castle6"&&(to=="CastleGarrisonBattlements"||to=="CastleMillAnnex"))
        ||(from=="CastleGarrisonBattlements"&&to=="GarrisonQuietAcre")
        ||(from=="GarrisonQuietAcre"&&(to=="Castle2"||to=="GarrisonWhiteCartRoad"))
        ||(from=="Castle2"&&(to=="Castle3"||to=="Castle7"||to=="Castle5"))
        ||(from=="CastleMillAnnex"&&to=="GarrisonEastMillRoof")
        ||(from=="Castle3"&&to=="Castle4")||(from=="GarrisonWhiteCartRoad"&&to=="Castle9");
    public static string StoryBlock(string from,string to)=>StoryBlock(from,to,PlayerData.HasInventoryItem,PlayerData.HasTriggeredDiscoverableVisibility);
    public static string StoryBlock(string from,string to,Func<string,bool> item,Func<string,bool> flag)
    {
        if(IsAgnesShortcut(from,to))
        {
            if(!flag(RouteFlag)||!flag(Draft3AgnesLaterVisit.SpanDown)||!item(Draft3AgnesLaterVisit.ShortcutPermit))
                return "Free Agnes and lower the old service span";
            if(!item(ExportRescueBank.DiversionItem))return "Complete the final district diversion first";
            return "";
        }
        if(!flag(RouteFlag)||!IsStoryGate(from,to)) return "";
        if(!flag(Contract)) return "Sign the King's contract in Donut Garrison";
        if(from=="CastleStart"||to=="CastleGarrisonBattlements"||to=="GarrisonQuietAcre") return "";
        if(!flag(Acre)) return "Speak to Pip at Quiet Acre";
        if(to=="Castle2") return "";
        if(to=="Castle3")
            return item(PlayerData.WallJumpPickupItemName)?"":"Recover Wall Jump in the Outer Approach";
        if(to=="CastleMillAnnex"||to=="GarrisonEastMillRoof")
            return item(PlayerData.DashPickupItemName)?"":"Defeat the First Stack Captain and collect Dash";
        if(!item(BrindleDropCaptain.DuelItem)||!flag(Yield))return "Meet and defeat Brindle at the East Mill Roof";
        if(!flag(Glove)||!item(MillhandPullSwitch.AbilityItemName))return "Speak to Bess at the East Mill";
        if(!flag(Wrapper))return "Show Bess the wrapper";
        if(!flag(Watch))return "Return Brindle's watch";
        if(!flag(Collector))return "Return to Quiet Acre and meet the Collector";
        if(!flag(Wage)||!item("JulianGraveWarrant"))return "Return to the King for the second wage";
        if(to=="GarrisonWhiteCartRoad")return "";
        if(!flag(Draft3CivilInterval.Finished))return "Follow the white carts and finish the encounter with Brindle below the road";
        if(to=="Castle9")return "";
        if(!item("WhiteCartRoadReturn"))return "Cross White Cart Road and release the Depot hatch";
        return "";
    }
    public static bool IsLocked(string from,string to,string original)
    {
        string item=EffectiveInventoryItem(from,to,original);
        return !string.IsNullOrEmpty(StoryBlock(from,to))||(!string.IsNullOrWhiteSpace(item)&&!PlayerData.HasInventoryItem(item));
    }
    public static bool IsLocalDoorLocked(string from,string label,string original)
    {
        // Room chart labels are the canonical display names from the same graph.
        foreach(var to in new[]{"CastleStart","ExportCatchWorks"})
            if(SceneMapOverlay.GetDisplaySceneName(to)==label&&IsAgnesShortcut(from,to))
                return IsLocked(from,to,original);
        if(Enabled)
            foreach(var to in new[]{"Castle2","Castle3","Castle4","Castle5","Castle6","Castle7","CastleGarrisonBattlements","GarrisonQuietAcre","CastleMillAnnex","GarrisonEastMillRoof","GarrisonWhiteCartRoad","Castle9"})
                if(SceneMapOverlay.GetDisplaySceneName(to)==label&&IsStoryGate(from,to))
                    return IsLocked(from,to,original);
        return !string.IsNullOrWhiteSpace(original)&&!PlayerData.HasInventoryItem(original);
    }
    public static bool BeatAllowed(string track,string beat)
        => BeatAllowed(track,beat,PlayerData.HasInventoryItem,PlayerData.HasTriggeredDiscoverableVisibility);
    public static bool BeatAllowed(string track,string beat,Func<string,bool> item,Func<string,bool> flag)
    {
        bool lateAgnes=track==Draft3AgnesLaterVisit.EveningTrack||track==Draft3AgnesLaterVisit.HobTrack||
            track==Draft3AgnesLaterVisit.ReturnTrack||track==Draft3AgnesLaterVisit.FrontTrack||track==Draft3AgnesLaterVisit.CriticTrack;
        if(!flag(RouteFlag))return !lateAgnes&&track!=MillerTrack&&track!=Draft3CivilInterval.Track;
        switch(track)
        {
            case Draft3CivilInterval.Track: return flag(Wage)&&item("JulianGraveWarrant")&&item("WhiteCartRoadOpen")&&flag(Watch);
            case "miller-equipment": return false; // old Castle3 NPC cannot grant the glove early
            case Draft3AgnesLaterVisit.EveningTrack:return flag("conversation:agnes-far-bank:agnes-first-crossing:complete")&&
                item(MillhandPullSwitch.AbilityItemName)&&item(MarginLensPickup.ItemName)&&item(PlayerData.SecondWindItemName);
            case Draft3AgnesLaterVisit.HobTrack:return flag(Draft3AgnesLaterVisit.SpanDown)&&item(Draft3AgnesLaterVisit.ShortcutPermit)&&flag(Draft3AgnesMoatArrival.Arrived);
            case Draft3AgnesLaterVisit.ReturnTrack:return flag(Draft3AgnesLaterVisit.Hired);
            case Draft3AgnesLaterVisit.FrontTrack:return flag(Draft3AgnesLaterVisit.Returned);
            case Draft3AgnesLaterVisit.CriticTrack:return flag(Draft3AgnesLaterVisit.FrontDone)&&
                (beat=="five-stars"||!flag("agnes-final-crossing-complete"));
            case "agnes-near-bank": return beat!="agnes-name"||!flag(Draft3OpeningCinematic.Complete)||flag(Contract); // Draft 3 source 09 follows the signed contract; legacy slots retain prior eligibility.
            case "pip-correspondence": return Draft3PipLocations.Eligible(beat,flag); // Strict source 13/14 require actual separate rests; legacy is unchanged.
            case "pip-quiet-acre": return flag(Contract);
            case "brindle-roof-duel": return flag(Acre)&&item(PlayerData.DashPickupItemName);
            case MillerTrack: return item(BrindleDropCaptain.DuelItem)&&flag(Yield);
            case "brindle-roof-watch": return flag(Wrapper)&&item(MillhandPullSwitch.AbilityItemName);
            case "quiet-acre-collector": return flag(Wrapper)&&flag(Watch);
            case "king-contract": return beat!="the-second-wage"||(flag(Watch)&&flag(Wrapper)&&flag(Collector));
            default: return true;
        }
    }
    public static string Lead(Func<string,bool> item,Func<string,bool> flag,Func<string,bool> gauntlet)
    {
        if(!flag(RouteFlag))return "";
        if(!flag(Contract))return "Find Pip and the King in Donut Garrison. Sign the contract to rescue Bess.";
        if(!flag(Acre))return "Cross the Ruined Battlements to Quiet Acre. Ask Pip what happened to the fallen.";
        if(!item(PlayerData.WallJumpPickupItemName))return "Recover Wall Jump in the Outer Approach before continuing to First Stack Keep.";
        if(!item(PlayerData.DashPickupItemName))return gauntlet("castle3-first-stack")?"Collect Dash in First Stack Keep.":"Reach First Stack Keep through Castle Crossroads and defeat its Captain.";
        if(!item(BrindleDropCaptain.DuelItem))return "Return to Donut Garrison. Enter the Mill Annex and reach Brindle on the East Mill Roof.";
        if(!flag(Yield))return "Speak with Brindle after he yields.";
        if(!flag(Glove)||!item(MillhandPullSwitch.AbilityItemName))return "Find Bess by the cleared landing square on the East Mill Roof and receive Millhand.";
        if(!flag(Wrapper))return "Show Bess the parcel wrapping.";
        if(!flag(Watch))return "Inspect Brindle's watch and choose how to return it.";
        if(!flag(Collector))return "Return to Quiet Acre and speak to the Collector by the cart.";
        if(!flag(Wage)||!item("JulianGraveWarrant"))return "Return to the King of Donuts for the second commission and Julian's warrant.";
        if(!item("WhiteCartRoadOpen"))return "Return to Quiet Acre. Pull the exposed brass ring using Millhand and enter the White Cart Road.";
        if(!flag(Draft3CivilInterval.Finished))return "Follow the white carts below the road. Speak with Brindle and use Millhand on the grate hinge.";
        if(!item("WhiteCartRoadReturn"))return "Cross White Cart Road and release the eastern Freight Depot inspection hatch.";
        return "";
    }
}
