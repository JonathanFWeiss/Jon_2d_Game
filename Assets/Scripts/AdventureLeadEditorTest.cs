#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class AdventureLeadEditorTest
{
    [MenuItem("Tools/Player Data/Test Journal Progress Leads (Read Only)")]
    private static void Run()
    {
        var items=new HashSet<string>(StringComparer.Ordinal);
        var flags=new HashSet<string>(StringComparer.Ordinal);
        var bosses=new HashSet<string>(StringComparer.Ordinal);
        int checks=0;
        string Lead()=>AdventureLead.Resolve(items.Contains,flags.Contains,bosses.Contains);
        void Check(string fragment)
        {
            string actual=Lead();
            if(!actual.Contains(fragment,StringComparison.Ordinal))
                throw new InvalidOperationException("Expected lead containing '"+fragment+"', got '"+actual+"'");
            checks++;
        }
        try
        {
            Check("First Stack Keep");
            if(Lead().Contains("Yard")||Lead().Contains("Margin Lens"))throw new InvalidOperationException("Fresh lead spoils late game.");
            bosses.Add("castle3-first-stack");Check("Collect the Dash reward");
            items.Add(PlayerData.DashPickupItemName);Check("miller in First Stack Keep");
            items.Add(MillhandPullSwitch.AbilityItemName);Check("freight control");
            items.Add(FreightPermitTerminal.PermitItemName);Check("Transit Customs");
            items.Add(TransitSealPickup.ItemName);Check("Pressure Lock");
            items.Add(SyrupworksSluiceControl.SluiceItemName);Check("Pump Hall");
            items.Add(PressureRegulator.OverrideItemName);Check("Starter Vault");items.Add(SourdoughKeeper.PassageItem);Check("Recover Double Jump");items.Add(PlayerData.DoubleJumpPickupItemName);Check("Royal Dispatch");
            items.Add(MarginLensPickup.ItemName);Check("Royal Dispatch"); // Archive-first route remains valid.
            items.Remove(MarginLensPickup.ItemName);
            items.Add(PlayerData.SecondWindItemName);Check("Windspan's receiver");
            items.Add(WindspanReturnControl.PermitItemName);Check("Waffle Archive");
            items.Add(MarginLensPickup.ItemName);Check("erased census");
            flags.Add("story-journal:"+MarginLensReveal.CensusClue);Check("master cutoff");
            items.Add(HarvestMachineControl.CutoffItem);Check("Lot 811");
            items.Add(HarvestMachineControl.FreightWatchKey);Check("Kitchen Vestibule");
            items.Add(KitchenVisitState.PassageItem);Check("conversation with Mother");
            flags.Add(KitchenVisitState.ReunionFlag);Check("red handle");
            items.Add(ExportRescueBank.DiversionItem);Check("fourteen");
            items.Add(ExportRescueBank.BankOneItem);Check("Bank II");
            items.Add(ExportRescueBank.BankTwoItem);Check("strike the brake");
            items.Add(ExportRescueBank.BankThreeItem);Check("All forty are safe");
            flags.Add(ExportYardDecision.ReadyFlag);Check("Mill Annex seed ledger");
            flags.Add(ExportYardDecision.QuillPlanFlag);Check("King of Donuts");
            items.Add(ExportYardDecision.JointWatchItem);Check("second interaction commits");
            items.Add(ExportYardDecision.EndingA);Check("family count");items.Remove(ExportYardDecision.EndingA);
            items.Add(ExportYardDecision.EndingB);Check("sign the order");items.Remove(ExportYardDecision.EndingB);
            items.Add(ExportYardDecision.EndingC);Check("pump shifts");
            items.Add(ExportEndingAction.MainStoryComplete);Check("Explore unfinished paths");
            Debug.Log("JOURNAL PROGRESS LEADS PASSED: "+checks+" read-only fixture states, both branch orders and all endings; no save touched.");
        }
        catch(Exception ex){Debug.LogError("JOURNAL PROGRESS LEADS FAILED: "+ex);}
    }
}
#endif
