using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Optional requests from existing characters. Objective completion is
/// derived from the actual persisted exploration and mechanic rewards, never
/// from a parallel progress counter. Acceptance and payout are separate.</summary>
public static class FieldDispatches
{
    public enum Status{Unaccepted,InProgress,Ready,Delivered}
    public sealed class Objective
    {
        public readonly string Label;public readonly Func<bool> Completed;
        public Objective(string label,Func<bool> completed){Label=label;Completed=completed;}
        public bool Done=>Completed();
    }
    public sealed class Dispatch
    {
        public readonly string Id,Title,Poster,Scene,Location,Request,Thanks;public readonly int Reward;public readonly float BoardX;public readonly IReadOnlyList<Objective> Objectives;
        public Dispatch(string id,string title,string poster,string scene,string location,float x,int reward,string request,string thanks,params Objective[] objectives){Id=id;Title=title;Poster=poster;Scene=scene;Location=location;BoardX=x;Reward=reward;Request=request;Thanks=thanks;Objectives=Array.AsReadOnly(objectives);}
        public int Done=>Objectives.Count(o=>o.Done);
        public bool Completed=>Done==Objectives.Count;
        public string Progress=>$"{Done} / {Objectives.Count}";
        public string StateText=>State(Id)==Status.Delivered?"Delivered":State(Id)==Status.Ready?"Return to "+Location:"In progress";
    }
    static Objective Item(string label,string id)=>new Objective(label,()=>PlayerData.HasInventoryItem(id));
    static Objective Cache(string label,string id)=>new Objective(label,()=>PlayerData.HasCollectedCoinPickup(id));
    static Objective Register(string label,string scene)=>new Objective(label,()=>FreightTransitStation.IsRegistered(scene));
    public static readonly IReadOnlyList<Dispatch> All=Array.AsReadOnly(new[]{
        new Dispatch("glaze-payroll","The missing paybox","Quartermaster Glaze","Castle6","Donut Garrison",-33.2f,30,
            "The aqueduct watch left its pay in the water. The Sky Archive has a way in. Bring the old box home; their names are still on my books.",
            "Good. I'll keep the names on the ledger, even if nobody comes to collect.",
            Cache("Recover the Broken Aqueduct watchman's reserve","castle-aqueduct-basin"),Item("Release the aqueduct's Garrison outlet",CastleAqueductDrain.PassageItem)),
        new Dispatch("marn-registers","Proof of passage","Courier Marn","Castle12","Neutral Station",-35.8f,40,
            "Three stops, three live registers. No stamped papers handed to me at a desk. Show me the line really runs.",
            "Three marks, all from living hands. That's a route I can trust.",
            Register("Register Donut Garrison (T / R3)","Castle6"),Register("Register Neutral Station","Castle12"),Register("Register Syrupworks Service Tunnel","SyrupworksServiceTunnel"),Item("Restore the pump district",PressureRegulator.OverrideItemName)),
        new Dispatch("quill-index","The misfiled index","Professor Quill","ArchiveQuillCourt","Reading Court",-42.8f,45,
            "The index was folded out of sight. With a proper lens, read its three corrections. Please do not alphabetize the missing people.",
            "Splendid. A correction in the margin is nothing short of a door left ajar.",
            Item("Read the west Index Vault marker",ArchiveIndexMarker.FirstItem),Item("Read the middle marker",ArchiveIndexMarker.SecondItem),Item("Read the east marker",ArchiveIndexMarker.ThirdItem)),
        new Dispatch("len-rejects","Names in the rejects","Len","HarvestPersonnelOffice","Personnel Office",-47.0f,55,
            "If you go to the weighhouse, don't just bring the rejected pay. Make the scale stop calling its attendants cargo.",
            "Thank you. I'll put the names back where they belong. Nobody belongs in a weight column.",
            Item("Release the Reclaimer's passage",HarvestReclaimer.PassageItem),Cache("Recover the foundry west payroll","foundry-west-payroll"),Cache("Recover the reject-floor reserve","foundry-floor-reserve"))
    });
    public static Dispatch Get(string id)=>All.FirstOrDefault(d=>d.Id==id);
    public static string AcceptedKey(string id)=>"dispatch-accepted:"+id;
    public static string RewardKey(string id)=>"dispatch-reward:"+id;
    public static bool Accepted(string id)=>Get(id)!=null&&(PlayerData.HasTriggeredDiscoverableVisibility(AcceptedKey(id))||Claimed(id));
    public static bool Claimed(string id)=>Get(id)!=null&&PlayerData.HasCollectedCoinPickup(RewardKey(id));
    public static int VisibleCount=>All.Count(d=>Accepted(d.Id));
    public static int DeliveredCount=>All.Count(d=>Claimed(d.Id));
    public static IEnumerable<Dispatch> Visible=>All.Where(d=>Accepted(d.Id));
    public static Status State(string id){var d=Get(id);if(d==null||!Accepted(id))return Status.Unaccepted;if(Claimed(id))return Status.Delivered;return d.Completed?Status.Ready:Status.InProgress;}
    public static bool TryAccept(string id)=>Get(id)!=null&&!Accepted(id)&&PlayerData.MarkDiscoverableVisibilityTriggered(AcceptedKey(id));
    public static bool TryClaim(string id){var d=Get(id);return d!=null&&State(id)==Status.Ready&&PlayerData.TryCollectCoinPickup(RewardKey(id),d.Reward);}
}
