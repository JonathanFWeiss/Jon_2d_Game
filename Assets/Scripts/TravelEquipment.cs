using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Optional equipment only: no item is a story or ability gate.</summary>
public static class TravelEquipment
{
    public const string Ledger="Equipment:SurveyLedger",Coil="Equipment:ReserveCoil",Wrap="Equipment:FocusWrap";
    public sealed class Offer
    {
        public readonly string Id,Name,Effect,Scene,Sprite;
        public readonly int Cost;
        public readonly float X;
        public Offer(string id,string name,string effect,int cost,string scene,float x,string sprite)
        {Id=id;Name=name;Effect=effect;Cost=cost;Scene=scene;X=x;Sprite=sprite;}
    }
    public static readonly IReadOnlyList<Offer> Offers=Array.AsReadOnly(new[]{
        new Offer(Ledger,"Survey Ledger","Mark unclaimed caches in explored map cells",45,"Castle12",-48.2f,"SurveyLedger"),
        new Offer(Coil,"Reserve Coil","Rest beacons restore at least 5 energy",65,"SyrupworksServiceTunnel",-37.2f,"ReserveCoil"),
        new Offer(Wrap,"Focus Wrap","Healing spell costs 1 less energy",90,"YeastRestOven",-49.2f,"FocusWrap")});
    public static Offer Get(string item)=>Offers.FirstOrDefault(o=>o.Id==item);
    public static bool Owned(string item)=>Get(item)!=null&&PlayerData.HasInventoryItem(item);
    public static int SpellCost(int normal)=>Owned(Wrap)?Mathf.Max(1,normal-1):normal;
    public static void OnRest(){if(Owned(Coil)&&PlayerData.Energy<5)PlayerData.AddEnergy(5-PlayerData.Energy);}
    public static string Manifest()
    {
        var goods=Offers.Where(o=>Owned(o.Id)).Select(o=>o.Name+"  •  "+o.Effect).ToList();
        if(PlayerData.HasCollectedHealthPickup(GarrisonSupplyPost.HarnessRewardId))goods.Insert(0,"Reinforced Harness  •  +1 max heart");
        goods.AddRange(BossRewardUpgrades.Manifest());
        return goods.Count==0?"No optional equipment purchased yet.":string.Join("\n",goods);
    }
}

