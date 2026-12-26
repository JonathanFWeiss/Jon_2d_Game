using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class BestiarySaveEntry
{
    public string speciesId;
    public int defeated;
}

public sealed class BestiarySpecies
{
    public readonly string Id, Name, Kind, Lore;
    public readonly bool UniqueEncounter;
    public BestiarySpecies(string id,string name,string kind,string lore,bool uniqueEncounter=false)
    { Id=id;Name=name;Kind=kind;Lore=lore;UniqueEncounter=uniqueEncounter; }
}

/// <summary>Stable authored species identifiers. Concrete-type matching is deliberate:
/// generic projectile, hazard, destructible-wall and pogo EnemyBase subclasses are not enemies.</summary>
public static class BestiaryCatalog
{
    public const string BeetleId="beetle";
    public const string BellowsMiteId="yeast-bellows-mite";
    public const string SourdoughKeeperId="yeast-sourdough-keeper";
    public const string CisternSkaterId="garrison-cistern-skater";
    public const string BlotMothId="archive-blot-moth";
    public const string SiltLanternId="syrupworks-silt-lantern";
    public const string RibbonWardenId="dropfields-ribbon-warden";
    public const string ReclaimerId="harvest-reclaimer";
    public const string SluiceShellId="castle-sluice-shell";
    public const string RedactorId="archive-redactor";
    public const string BelfryTickerId="garrison-belfry-ticker";
    public const string BellwrightId="garrison-bellwright";
    public const string SailbackId="yeast-sailback";
    public const string DecanterId="syrupworks-decanter";
    public const string BrindleRoofId="brindle-drop-captain";
    public const string CrowId="ground-crow";
    public const string WarriorId="pancake-warrior";
    public const string ThrowerId="pancake-thrower";
    public const string ShouterId="pancake-shouter";
    public const string JetpackId="pancake-jetpack";
    public const string SlimeId="syrup-slime";
    public const string StackId="stack-warrior";
    public const string RegulatorId="pressure-regulator";
    public const string KingId="pancake-king";
    public const string InspectorId="inspection-automaton";
    public const string ArchiveStackerId="archive-stacker";
    public static readonly IReadOnlyList<BestiarySpecies> Species=new[]
    {
        new BestiarySpecies(BeetleId,"Crustback","Battlefield wildlife","Old bread crusts sometimes acquire a life of their own beneath the abandoned mess halls. A crustback trundles between ledges, wearing its baked shell like armor. Both armies mistake its stubbornness for loyalty."),
        new BestiarySpecies(CrowId,"Crumb Hound","Battlefield wildlife","These feral scraps of toasted dough follow the abandoned ration carts. They stuff their cracked mane with crumbs, crouch before bounding over rubble, and chase anyone who disturbs their next meal."),
        new BestiarySpecies(WarriorId,"Pancake Warrior","Pancake infantry","A rank-and-file soldier with the standard iron skillet shield and a determination to hold the next ledge. Their marching orders are never quite clear about why the last one was lost."),
        new BestiarySpecies(ThrowerId,"Pancake Thrower","Pancake artillery","The throwers do not advance with the infantry. They find a dry shelf, stack their ammunition neatly and pelt anyone who crosses the line marked on their dispatch sheet."),
        new BestiarySpecies(ShouterId,"Pancake Shouter","Pancake signals","A voice trained to carry across the noisiest freight yard. The signal corps once used its calls to guide workers; the war has taught it a rather less helpful vocabulary."),
        new BestiarySpecies(JetpackId,"Jetpack Pancake","Pancake aerial corps","The aerial corps trades solid footing for a noisy, temperamental harness. Its pilots insist that the danger is worth it, and the ground crew insists that the fuel fittings be checked twice."),
        new BestiarySpecies(SlimeId,"Syrup Slime","Syrupworks wildlife","Sticky runoff collects in the darkest pipework. Given time, the spill learns to crawl along the walls and ceilings in search of warmer currents. Keep one eye on the roof."),
        new BestiarySpecies(StackId,"Stack Warrior","Heavy infantry | major encounter","A stack of seasoned front-line fighters trained to move as one. The weight makes a full charge frightening, but turning that much momentum is another matter entirely.",true),
        new BestiarySpecies(RegulatorId,"Pressure Regulator","Syrupworks | major encounter","A pressure-control machine that was meant to make the works safer. Its warning lamps still announce every release, even after its new orders turned the service floor into an arena.",true),
        new BestiarySpecies(KingId,"Pancake King","Royal aerial corps | major encounter","The King's enormous flight harness is a display of power and a considerable maintenance problem. His court sees the royal lamps as ceremony; the flight engineers know exactly what they do.",true),
        new BestiarySpecies(InspectorId,"Inspection Automaton","Harvestworks machinery","The inspector was built to reject damaged cargo, but someone made its specifications terribly broad. After each sweep its hatch opens to cool the overheated lenses."),
        new BestiarySpecies(ArchiveStackerId,"The Stacker","Waffle Archive | major encounter","The archive originally used this bread engine to stack reference volumes above its reading terraces. Its fork now protects the census cage. The toast racks are only loosely latched while it reloads.",true),
        new BestiarySpecies(BellowsMiteId,"Bellows Mite","Yeast Warrens wildlife","These little scavengers have learned to puff their dough folds full of air. A startled mite inhales before committing to a straight rush; it needs a surprisingly long rest afterward. Bakers say their presence means the galleries are warmer than the temperature chart admits."),
        new BestiarySpecies(SourdoughKeeperId,"Sourdough Keeper","Yeast Warrens | major encounter","Older than the first garrison oven, this living culture took root in a discarded clay crock. It remembers the smell of each baker. When its shell contracts, the floor itself rolls outward in a warm wave; only after the pressure drains does its soft core lie exposed.",true),
        new BestiarySpecies(CisternSkaterId,"Cistern Skater","Donut Garrison wildlife","The cistern skaters thrived on the crumbs of the flooded mess hall after its evacuation. Their thin legs sit on the surface like folded springs. A skater crouches before leaping to a fixed spot, leaving deep water as an escape route."),
        new BestiarySpecies(BlotMothId,"Blot Moth","Waffle Archive wildlife","These parchment-winged pests feed on abandoned ink. Their droplet descends along a marked, fixed line and can be blocked by solid shelving. Quill suspects the moths have consumed several particularly inconvenient tax records."),
        new BestiarySpecies(SiltLanternId,"Silt Lantern","Syrupworks wildlife","The old settling tanks were never quite clean after a lantern colony moved in. Their amber sacs swell before sending a visible pressure ripple through the syrup. Stone partitions shelter a swimmer, and a spent lantern must rest before pulsing again."),
        new BestiarySpecies(RibbonWardenId,"Ribbon Warden","Dropfields aerial signals","These patched canvas flyers once measured the gusts that carried the freight baskets. They still mark each flight path before committing to a single swoop. Watch the amber line, move aside, and strike while the warden struggles back to its tether."),
        new BestiarySpecies(ReclaimerId,"The Reclaimer","Harvestworks | major encounter","An old weighing engine was entrusted with everything the export line rejected. Its records eventually classified the attendants as cargo. Avoid each locked counterweight, then pull the green calibration brake with Millhand; its cracked balance core is vulnerable only while the scales are released.",true),
        new BestiarySpecies(SluiceShellId,"Sluice Shell","Siege Castle wildlife","When the royal waterworks were abandoned, these squat scavengers moved into the valve housings. The heavy bronze lid guards their front; their soft rear remains exposed. Jump their committed shove and strike during the slow return, or approach from behind."),
        new BestiarySpecies(RedactorId,"The Redactor","Waffle Archive | major encounter","The press was built to produce faithful copies. Later its orders required correcting anything that disagreed with the official accounts. Jump the low ribbon of ink, stay below the high one, and use the Margin Lens at the teal original binding; the other impressions are only paper.",true),
        new BestiarySpecies(BelfryTickerId,"Belfry Ticker","Donut Garrison wildlife","These little alarm bells wandered away from the ruined signal towers when there were no longer enough keepers. A ticker winds its clapper through a fixed arc before releasing it. Wait out the swing; there is a wonderfully peaceful moment before it winds up again."),
        new BestiarySpecies(BellwrightId,"The Bellwright","Donut Garrison | major encounter","The Bellwright once tuned the bells announcing the start and end of a shift. A military requisition reassigned it to permanent alarm duty. Escape the marked pendulum, then strike the upper tuning peg with an upward slash; in its final phase the lower peg must be struck as well.",true),
        new BestiarySpecies(SailbackId,"Yeast Sailback","Yeast Warrens wildlife","Sailbacks drift between warm fermentation chimneys without ever touching the ovens. Before diving they fold the soft sail and fix their eyes on one landing spot. Step aside when the line appears, then strike while the creature is gathering its sail."),
        new BestiarySpecies(BrindleRoofId,"Captain Brindle","Donut Garrison | major duel","The captain has reserved precisely one patch of the East Mill roof. A chalk cross and its shadow announce where he will fall. Move the loose chalk before the mark locks, clear the landing, then strike his exposed guard. He keeps count of his men and yields rather than die here.",true),
        new BestiarySpecies(DecanterId,"The Decanter","Syrupworks | major encounter","The decanter once separated syrup from solids for the civil kitchens. Now its paperwork calls every solid an acceptable loss. Its tide gauge rises and falls before each committed pressure front; leave the marked lane, then strike the mint core only when its collar has drained. At half health it makes two transfers.",true)
    };
    private static readonly Dictionary<string,BestiarySpecies> byId=Build();
    private static Dictionary<string,BestiarySpecies> Build(){var r=new Dictionary<string,BestiarySpecies>(StringComparer.Ordinal);foreach(var e in Species)r.Add(e.Id,e);return r;}
    public static BestiarySpecies Get(string id)=>id!=null&&byId.TryGetValue(id,out var entry)?entry:null;
    private static readonly Dictionary<Type,string> classes=new Dictionary<Type,string>
    {
        {typeof(Beetle),BeetleId},{typeof(GroundCrow),CrowId},{typeof(GroundPersuerEnemy),WarriorId},
        {typeof(Thrower),ThrowerId},{typeof(Shouter),ShouterId},{typeof(RocketPack),JetpackId},
        {typeof(StickyCrawlerEnemy),SlimeId},{typeof(BossBase),StackId},{typeof(StackWarrior),StackId},
        {typeof(PressureRegulator),RegulatorId},{typeof(PancakeKingFlight),KingId},{typeof(InspectionAutomaton),InspectorId},{typeof(ArchiveStackerBoss),ArchiveStackerId},{typeof(YeastBellowsMite),BellowsMiteId},{typeof(SourdoughKeeper),SourdoughKeeperId},{typeof(GarrisonCisternSkater),CisternSkaterId},{typeof(ArchiveBlotMoth),BlotMothId},{typeof(SyrupworksSiltLantern),SiltLanternId},{typeof(DropfieldsRibbonWarden),RibbonWardenId},{typeof(HarvestReclaimer),ReclaimerId},{typeof(CastleSluiceShell),SluiceShellId},{typeof(ArchiveRedactor),RedactorId},{typeof(GarrisonBelfryTicker),BelfryTickerId},{typeof(GarrisonBellwright),BellwrightId},{typeof(YeastSailback),SailbackId},{typeof(SyrupworksDecanter),DecanterId},{typeof(BrindleDropCaptain),BrindleRoofId}
    };
    public static BestiarySpecies Resolve(EnemyBase enemy)=>enemy!=null&&classes.TryGetValue(enemy.GetType(),out var id)?Get(id):null;
    public static string EncounterKey(BestiarySpecies species,string scene)
    {
        if(species==null||!species.UniqueEncounter)return null;
        if(species.Id==KingId)return PancakeKingFlight.CompletionKey;
        if(species.Id==RegulatorId)return PressureRegulator.CompletionKey;
        if(species.Id==ArchiveStackerId)return ArchiveStackerBoss.CompletionKey;
        if(species.Id==SourdoughKeeperId)return SourdoughKeeper.CompletionKey;
        if(species.Id==ReclaimerId)return HarvestReclaimer.CompletionKey;
        if(species.Id==RedactorId)return ArchiveRedactor.CompletionKey;
        if(species.Id==BellwrightId)return GarrisonBellwright.CompletionKey;
        if(species.Id==DecanterId)return SyrupworksDecanter.CompletionKey;
        if(species.Id==BrindleRoofId)return BrindleDropCaptain.CompletionKey;
        // Stack encounters are separately authored in their own rooms.
        return species.Id+":"+scene;
    }
}

/// <summary>Only actual accepted player damage crossing positive HP to zero can increase a
/// count; no OnDestroy, unload, scene reset, fixture TakeDamage or projectile callbacks.</summary>
public static class BestiaryProgress
{
    private static readonly Dictionary<string,int> entries=new Dictionary<string,int>(StringComparer.Ordinal);
    private static readonly HashSet<string> completedBossEncounters=new HashSet<string>(StringComparer.Ordinal);
    public static int DiscoveredCount=>entries.Count;
    public static bool IsDiscovered(string id)=>id!=null&&entries.ContainsKey(id);
    public static int Defeated(string id)=>id!=null&&entries.TryGetValue(id,out int n)?n:0;
    public static bool Discover(string id)
    {
        if(BestiaryCatalog.Get(id)==null||entries.ContainsKey(id))return false;
        entries.Add(id,0);return true;
    }
    internal static bool RecordLethalHit(BestiarySpecies species,string scene)
    {
        if(species==null)return false;
        Discover(species.Id);
        string encounter=BestiaryCatalog.EncounterKey(species,scene);
        if(encounter!=null&&!completedBossEncounters.Add(encounter))return false;
        if(entries[species.Id]>=int.MaxValue)return false;
        entries[species.Id]++;return true;
    }
    public static void ObservePlayerHit(EnemyBase enemy,int before,int after)
    {
        var species=BestiaryCatalog.Resolve(enemy);
        if(species==null||before<=0||after>=before||!CampaignScene(enemy.gameObject.scene.name))return;
        Discover(species.Id);
        if(after<=0)RecordLethalHit(species,enemy.gameObject.scene.name);
    }
    // Discover only active living combatants in the player's vicinity and on the camera.
    public static void ObserveNearby(Transform hero)
    {
        if(hero==null||PlayerData.HP<=0||!CampaignScene(hero.gameObject.scene.name))return;
        var camera=Camera.main;if(camera==null)return;
        foreach(var enemy in UnityEngine.Object.FindObjectsByType<EnemyBase>(FindObjectsInactive.Exclude))
        {
            if(enemy==null||!enemy.isActiveAndEnabled||enemy.hp<=0||enemy.gameObject.scene!=hero.gameObject.scene)continue;
            if((enemy.transform.position-hero.position).sqrMagnitude>14f*14f)continue;
            var p=camera.WorldToViewportPoint(enemy.transform.position);
            if(p.z<=0||p.x<.015f||p.x>.985f||p.y<.015f||p.y>.985f)continue;
            var species=BestiaryCatalog.Resolve(enemy);
            if(species!=null)Discover(species.Id);
        }
    }
    private static bool CampaignScene(string scene)=>!string.IsNullOrEmpty(scene)&&scene!="AllTheMechanics"&&scene!="Mario1-1"&&scene!="MainMenu";
    public static void Reset(){entries.Clear();completedBossEncounters.Clear();}
    public static void Write(PlayerSaveData save)
    {
        save.bestiaryEntries.Clear();save.bestiaryBossEncounters.Clear();
        foreach(var species in BestiaryCatalog.Species)
            if(entries.TryGetValue(species.Id,out var n))save.bestiaryEntries.Add(new BestiarySaveEntry{speciesId=species.Id,defeated=n});
        save.bestiaryBossEncounters.AddRange(completedBossEncounters);save.bestiaryBossEncounters.Sort(StringComparer.Ordinal);
    }
    public static void Read(PlayerSaveData save)
    {
        Reset();
        if(save==null||save.version<6)return; // older saves never tracked kills; do not invent them
        if(save.bestiaryEntries!=null)foreach(var e in save.bestiaryEntries)
        {
            if(e==null||BestiaryCatalog.Get(e.speciesId)==null)continue;
            int count=Mathf.Max(0,e.defeated);
            entries[e.speciesId]=Mathf.Max(Defeated(e.speciesId),count);
        }
        if(save.bestiaryBossEncounters!=null)foreach(var key in save.bestiaryBossEncounters)
            if(!string.IsNullOrWhiteSpace(key))completedBossEncounters.Add(key);
    }
}
