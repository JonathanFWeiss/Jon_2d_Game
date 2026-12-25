using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class PlayerSaveSystem
{
    public const int SaveSlotCount = 4;
    public const int FirstSlotNumber = 1;
    public const int LastSlotNumber = FirstSlotNumber + SaveSlotCount - 1;
    public const int CurrentSaveVersion = 7;
    public static int ActiveSlotNumber { get; private set; }
    public static bool HasActiveSlot => IsValidSlotNumber(ActiveSlotNumber);

    private const string SaveDirectoryName = "PlayerSaveSlots";
    private const string SaveFileNameFormat = "player-slot-{0}.json";

    public static string SaveDirectoryPath
    {
        get
        {
#if UNITY_EDITOR
            if (!string.IsNullOrEmpty(isolatedTestSaveDirectory))
                return isolatedTestSaveDirectory;
#endif
            return Path.Combine(Application.persistentDataPath, SaveDirectoryName);
        }
    }

    public static bool TrySaveToSlot(int slotNumber)
    {
        if (!IsValidSlotNumber(slotNumber))
        {
            LogInvalidSlot(slotNumber);
            return false;
        }

        try
        {
            Directory.CreateDirectory(SaveDirectoryPath);

            PlayerSaveData saveData = PlayerData.CreateSaveData();
            saveData.version = CurrentSaveVersion;
            saveData.slotNumber = slotNumber;
            saveData.savedAtUtc = DateTime.UtcNow.ToString("O");
            GameMaster.WriteCheckpointSaveData(saveData);

            string json = JsonUtility.ToJson(saveData, true);
            string savePath = GetSlotPath(slotNumber);
            string temporaryPath = savePath + ".tmp";

            File.WriteAllText(temporaryPath, json);
            File.Copy(temporaryPath, savePath, true);
            File.Delete(temporaryPath);
            ActiveSlotNumber = slotNumber;
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"Failed to save PlayerData to slot {slotNumber}: {exception}");
            return false;
        }
    }

    public static bool TryLoadFromSlot(int slotNumber)
    {
        if (!IsValidSlotNumber(slotNumber))
        {
            LogInvalidSlot(slotNumber);
            return false;
        }

        string savePath = GetSlotPath(slotNumber);
        if (!File.Exists(savePath))
        {
            Debug.LogWarning($"No PlayerData save exists in slot {slotNumber}.");
            return false;
        }

        try
        {
            return TryLoadSaveData(slotNumber, null, out _);
        }
        catch (Exception exception)
        {
            Debug.LogError($"Failed to load PlayerData from slot {slotNumber}: {exception}");
            return false;
        }
    }

    public static bool TryLoadFromSlot(int slotNumber, string fallbackSceneName, out string sceneNameToLoad)
    {
        sceneNameToLoad = null;

        if (!IsValidSlotNumber(slotNumber))
        {
            LogInvalidSlot(slotNumber);
            return false;
        }

        string savePath = GetSlotPath(slotNumber);
        if (!File.Exists(savePath))
        {
            Debug.LogWarning($"No PlayerData save exists in slot {slotNumber}.");
            return false;
        }

        try
        {
            return TryLoadSaveData(slotNumber, fallbackSceneName, out sceneNameToLoad);
        }
        catch (Exception exception)
        {
            Debug.LogError($"Failed to load PlayerData from slot {slotNumber}: {exception}");
            return false;
        }
    }

    public static bool SlotExists(int slotNumber)
    {
        return IsValidSlotNumber(slotNumber) && File.Exists(GetSlotPath(slotNumber));
    }

    public static bool TryDeleteSlot(int slotNumber)
    {
        if (!IsValidSlotNumber(slotNumber))
        {
            LogInvalidSlot(slotNumber);
            return false;
        }

        string savePath = GetSlotPath(slotNumber);
        if (!File.Exists(savePath))
            return true;

        try
        {
            File.Delete(savePath);
            if (ActiveSlotNumber == slotNumber)
            {
                ClearActiveSlot();
            }

            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"Failed to delete PlayerData save slot {slotNumber}: {exception}");
            return false;
        }
    }

    public static bool TryGetSlotInfo(int slotNumber, out PlayerSaveSlotInfo slotInfo)
    {
        slotInfo = null;

        if (!IsValidSlotNumber(slotNumber))
        {
            LogInvalidSlot(slotNumber);
            return false;
        }

        string savePath = GetSlotPath(slotNumber);
        if (!File.Exists(savePath))
            return false;

        try
        {
            PlayerSaveData saveData = ReadSaveData(savePath);
            if (!IsSupportedSaveData(saveData, slotNumber))
                return false;

            slotInfo = PlayerSaveSlotInfo.FromSaveData(saveData);
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"Failed to read PlayerData save slot {slotNumber}: {exception}");
            return false;
        }
    }

    public static string GetSlotPath(int slotNumber)
    {
        if (!IsValidSlotNumber(slotNumber))
        {
            throw new ArgumentOutOfRangeException(
                nameof(slotNumber),
                slotNumber,
                $"Save slot must be between {FirstSlotNumber} and {LastSlotNumber}."
            );
        }

        return Path.Combine(SaveDirectoryPath, string.Format(SaveFileNameFormat, slotNumber));
    }

    public static bool TrySaveActiveSlot()
    {
        if (!HasActiveSlot)
        {
            Debug.LogWarning("Cannot save PlayerData because no save slot is active.");
            return false;
        }

        return TrySaveToSlot(ActiveSlotNumber);
    }

    public static void ClearActiveSlot()
    {
        ActiveSlotNumber = 0;
    }

    public static bool IsValidSlotNumber(int slotNumber)
    {
        return slotNumber >= FirstSlotNumber && slotNumber <= LastSlotNumber;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetActiveSlotOnPlayModeStart()
    {
        ClearActiveSlot();
    }

    private static PlayerSaveData ReadSaveData(string savePath)
    {
        string json = File.ReadAllText(savePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new InvalidDataException("Save file is empty.");
        }

        PlayerSaveData saveData = JsonUtility.FromJson<PlayerSaveData>(json);
        if (saveData == null)
        {
            throw new InvalidDataException("Save file did not contain PlayerData.");
        }

        return saveData;
    }

    private static bool TryLoadSaveData(int slotNumber, string fallbackSceneName, out string sceneNameToLoad)
    {
        sceneNameToLoad = null;

        PlayerSaveData saveData = ReadSaveData(GetSlotPath(slotNumber));
        if (!IsSupportedSaveData(saveData, slotNumber))
            return false;

        PlayerData.ApplySaveData(saveData);
        PlayerData.RestoreFullHP();
        GameMaster.ApplyCheckpointSaveData(saveData);
        ActiveSlotNumber = slotNumber;
        sceneNameToLoad = GetSceneNameToLoad(saveData, fallbackSceneName);
        return true;
    }

    private static string GetSceneNameToLoad(PlayerSaveData saveData, string fallbackSceneName)
    {
        if (saveData != null &&
            saveData.hasCheckpointRespawnPosition &&
            !string.IsNullOrWhiteSpace(saveData.checkpointRespawnSceneName))
        {
            return saveData.checkpointRespawnSceneName.Trim();
        }

        return string.IsNullOrWhiteSpace(fallbackSceneName)
            ? null
            : fallbackSceneName.Trim();
    }

    private static bool IsSupportedSaveData(PlayerSaveData saveData, int requestedSlotNumber)
    {
        if (saveData.version <= 0 || saveData.version > CurrentSaveVersion)
        {
            Debug.LogWarning(
                $"PlayerData save slot {requestedSlotNumber} uses unsupported version {saveData.version}."
            );
            return false;
        }

        if (saveData.slotNumber != 0 && saveData.slotNumber != requestedSlotNumber)
        {
            Debug.LogWarning(
                $"PlayerData save slot {requestedSlotNumber} contains data for slot {saveData.slotNumber}."
            );
            return false;
        }

        return true;
    }

#if UNITY_EDITOR
    // Editor-only scope. No player build can redirect the production save directory.
    private static string isolatedTestSaveDirectory;

    [UnityEditor.MenuItem("Tools/Player Data/Test Save Slots (Isolated Disk)")]
    public static void TestSaveSlotsOnDisk()
    {
        if (UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode || isolatedTestSaveDirectory != null)
        {
            Debug.LogWarning("Run the isolated save-slot test in Edit Mode only.");
            return;
        }

        string productionDirectory = Path.GetFullPath(SaveDirectoryPath);
        string testDirectory = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "BreakfastWar-SaveQA-" + Guid.NewGuid().ToString("N")));
        if (Directory.Exists(testDirectory) || string.Equals(productionDirectory, testDirectory, StringComparison.OrdinalIgnoreCase))
        {
            Debug.LogError("Could not allocate a distinct temporary save test directory.");
            return;
        }

        PlayerSaveData original = PlayerData.CreateSaveData();
        GameMaster.WriteCheckpointSaveData(original);
        int originalSlot = ActiveSlotNumber;
        // Only these known fixture files can be cleaned up; never recursively delete a directory.
        string[] fixturePaths = new string[]
        {
            Path.Combine(testDirectory, string.Format(SaveFileNameFormat, 1)),
            Path.Combine(testDirectory, string.Format(SaveFileNameFormat, 2)),
            Path.Combine(testDirectory, string.Format(SaveFileNameFormat, 1) + ".tmp"),
            Path.Combine(testDirectory, string.Format(SaveFileNameFormat, 2) + ".tmp")
        };

        try
        {
            isolatedTestSaveDirectory = testDirectory;
            ExpectSaveTest(string.Equals(Path.GetFullPath(SaveDirectoryPath), testDirectory, StringComparison.OrdinalIgnoreCase), "Save root is isolated.");
            ClearActiveSlot();
            PlayerData.Reset();
            GameMaster.ApplyCheckpointSaveData(null);
            ExpectSaveTest(!SlotExists(1) && !SlotExists(2), "Fixture directory starts empty.");
            ExpectSaveTest(TrySaveToSlot(1) && SlotExists(1) && ActiveSlotNumber == 1, "Fresh save file is created and active.");
            ExpectSaveTest(TryGetSlotInfo(1, out PlayerSaveSlotInfo fresh) && fresh.version == CurrentSaveVersion && fresh.hp == 3, "Fresh slot metadata and initial health are correct.");

            ExpectSaveTest(PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName), "Fresh ability pickup succeeds.");
            ExpectSaveTest(PlayerData.TryGrantUniqueInventoryItem(FreightPermitTerminal.PermitItemName), "Fresh freight permit succeeds.");
            ExpectSaveTest(PlayerData.TryCollectHealthPickup("castle-start-health-01", 1, out int newHeart) && newHeart == 1, "Fresh health reward succeeds.");
            PlayerData.AddCoins(16);
            ExpectSaveTest(PlayerData.TryCollectCoinPickup("fixture-arrival-coin", 1), "One-time world coin collected.");
            ExpectSaveTest(!PlayerData.TryCollectCoinPickup("fixture-arrival-coin", 1), "Duplicate world coin rejected.");
            PlayerData.AddEnergy(5);
            PlayerData.MarkGauntletCompleted(new[] { "fixture-gauntlet" });
            PlayerData.MarkDiscoverableVisibilityTriggered("fixture-secret");
            ExpectSaveTest(StoryJournal.Record("tower-dispatch") && !StoryJournal.Record("tower-dispatch"), "Journal clue records once.");
            ExpectSaveTest(PlayerData.MarkSceneVisited("CastleStart") && PlayerData.MarkSceneVisited("Castle3") && !PlayerData.MarkSceneVisited("Castle3"), "Room visits are unique.");
            var checkpoint = new PlayerSaveData { hasCheckpointRespawnPosition = true, checkpointRespawnSceneName = "Castle3", checkpointRespawnPosition = new Vector3(-80f, 6f, 0f) };
            GameMaster.ApplyCheckpointSaveData(checkpoint);
            ExpectSaveTest(BestiaryProgress.Discover(BestiaryCatalog.ThrowerId), "Bestiary zero-count discovery recorded.");
            var warrior=BestiaryCatalog.Get(BestiaryCatalog.WarriorId);
            var king=BestiaryCatalog.Get(BestiaryCatalog.KingId);
            ExpectSaveTest(BestiaryProgress.RecordLethalHit(warrior,"Castle2")&&BestiaryProgress.RecordLethalHit(warrior,"Castle2"),"Repeat ordinary species count increments.");
            ExpectSaveTest(BestiaryProgress.RecordLethalHit(king,"DropfieldRoyalDispatch")&&!BestiaryProgress.RecordLethalHit(king,"DropfieldRoyalDispatch"),"Unique boss never counts twice.");
            ExpectSaveTest(RoomMapProgress.Observe("HarvestReceivingHall",new Vector2(-81.2f,2.74f))&&RoomMapProgress.Observe("HarvestReceivingHall",new Vector2(-58.5f,8.74f)),"Two actual baked cells recorded in isolated slot.");
            ExpectSaveTest(PlayerData.TryGrantUniqueInventoryItem(HarvestMachineControl.CutoffItem)&&PlayerData.TryGrantUniqueInventoryItem(HarvestMachineControl.ShortcutItem),"Harvestworks cutoff and shortcut are independent one-time progression flags.");
            ExpectSaveTest(TrySaveActiveSlot(), "Updated fresh slot saves.");
            ExpectSaveTest(!File.Exists(GetSlotPath(1) + ".tmp"), "No temporary write file remains.");

            // A locked temp path simulates a failed write without touching production files.
            // The previous successfully saved slot must remain readable and unchanged.
            string failureFixture = GetSlotPath(1) + ".tmp";
            PlayerData.AddCoins(2);
            using (FileStream hold = File.Open(failureFixture, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
            {
                ExpectSaveTest(!TrySaveActiveSlot(), "Failed write returns failure rather than reporting success.");
                ExpectSaveTest(TryGetSlotInfo(1, out PlayerSaveSlotInfo oldSave) && oldSave.coins == 17,
                    "Failed write leaves previous saved progress intact.");
            }
            File.Delete(failureFixture);

            PlayerData.Reset();
            GameMaster.ApplyCheckpointSaveData(null);
            ClearActiveSlot();
            ExpectSaveTest(TryLoadFromSlot(1, "CastleStart", out string checkpointScene) && checkpointScene == "Castle3", "Actual load selects the saved checkpoint scene.");
            ExpectSaveTest(PlayerData.MaxHP == 4 && PlayerData.HP == 4 && PlayerData.Coins == 17 && PlayerData.Energy == 5, "Health, coins, energy and full-health checkpoint restore are correct.");
            ExpectSaveTest(PlayerData.HasInventoryItem(PlayerData.DashPickupItemName) && !PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName), "Saved dash doesn't grant twice.");
            ExpectSaveTest(PlayerData.HasInventoryItem(FreightPermitTerminal.PermitItemName) && !PlayerData.TryGrantUniqueInventoryItem(FreightPermitTerminal.PermitItemName), "Saved freight permit cannot grant twice.");
            ExpectSaveTest(PlayerData.HasCollectedHealthPickup("castle-start-health-01") && !PlayerData.TryCollectHealthPickup("castle-start-health-01", 1, out _), "Saved heart doesn't grant twice.");
            ExpectSaveTest(PlayerData.HasCompletedGauntlet(new[] { "fixture-gauntlet" }) && PlayerData.HasTriggeredDiscoverableVisibility("fixture-secret"), "Gauntlet and secret state survive on disk.");
            ExpectSaveTest(StoryJournal.IsRecorded("tower-dispatch") && !StoryJournal.IsRecorded("archive-docket"), "Journal evidence persists without revealing unrecorded clues.");
            ExpectSaveTest(PlayerData.HasVisitedScene("CastleStart") && PlayerData.HasVisitedScene("Castle3") && !PlayerData.HasVisitedScene("Castle8"), "Visited-room history persists without inventing visits.");
            ExpectSaveTest(BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==2&&BestiaryProgress.IsDiscovered(BestiaryCatalog.ThrowerId)&&BestiaryProgress.Defeated(BestiaryCatalog.ThrowerId)==0&&BestiaryProgress.Defeated(BestiaryCatalog.KingId)==1&&!BestiaryProgress.RecordLethalHit(king,"DropfieldRoyalDispatch"),"Bestiary counts, zero discoveries and unique-boss keys persist on disk.");
            ExpectSaveTest(RoomMapProgress.Count==2&&RoomMapProgress.IsExplored("HarvestReceivingHall",-5,0)&&RoomMapProgress.IsExplored("HarvestReceivingHall",-3,0)&&!RoomMapProgress.IsExplored("HarvestReceivingHall",1,1),"Disk round-trip preserves exact explored map cells.");
            ExpectSaveTest(PlayerData.HasInventoryItem(HarvestMachineControl.CutoffItem)&&PlayerData.HasInventoryItem(HarvestMachineControl.ShortcutItem),"Factory machinery and shortcut state round trip through disk.");
            var restoredCheckpoint = new PlayerSaveData();
            GameMaster.WriteCheckpointSaveData(restoredCheckpoint);
            ExpectSaveTest(restoredCheckpoint.hasCheckpointRespawnPosition && restoredCheckpoint.checkpointRespawnPosition == checkpoint.checkpointRespawnPosition, "Checkpoint world position round trips.");

            // This fixture deliberately omits all fields introduced in version 3.
            File.WriteAllText(GetSlotPath(2), "{\"version\":2,\"slotNumber\":2,\"hp\":5,\"coins\":9,\"energy\":0,\"inventoryItems\":[{\"itemName\":\"MaxHealthPickup\",\"count\":2},{\"itemName\":\"DashPickup\",\"count\":1}]}");
            ExpectSaveTest(TryLoadFromSlot(2, "CastleStart", out string fallbackScene) && fallbackScene == "CastleStart", "Legacy slot loads with the fallback scene.");
            ExpectSaveTest(PlayerData.MaxHP == 5 && PlayerData.HP == 5 && PlayerData.Coins == 9, "Legacy awarded health and currency are preserved.");
            ExpectSaveTest(BestiaryProgress.DiscoveredCount==0,"Legacy file migrates with no invented kills or discoveries.");
            ExpectSaveTest(RoomMapProgress.Count==0,"Legacy save invents no explored map cells.");
            ExpectSaveTest(!PlayerData.HasInventoryItem(HarvestMachineControl.CutoffItem)&&!PlayerData.HasInventoryItem(HarvestMachineControl.ShortcutItem),"Another slot does not inherit factory progression.");
            ExpectSaveTest(PlayerData.TryCollectHealthPickup("castle-start-health-01", 1, out int credited) && credited == 0, "First legacy heart is credited rather than awarded again.");
            ExpectSaveTest(TrySaveActiveSlot() && TryGetSlotInfo(2, out PlayerSaveSlotInfo upgraded) && upgraded.version == CurrentSaveVersion, "Legacy slot upgrades on normal save.");

            PlayerData.Reset();
            ClearActiveSlot();
            ExpectSaveTest(TryLoadFromSlot(2), "Upgraded legacy slot reloads.");
            ExpectSaveTest(!PlayerData.TryCollectHealthPickup("castle-start-health-01", 1, out _), "Upgraded save remembers which legacy pickup was claimed.");
            ExpectSaveTest(PlayerData.TryCollectHealthPickup("castle-2-health-01", 1, out int creditedAgain) && creditedAgain == 0, "Remaining legacy credit persists.");
            ExpectSaveTest(PlayerData.TryCollectHealthPickup("fixture-new-world-heart", 1, out int earned) && earned == 1 && PlayerData.MaxHP == 6, "Future rewards still grant genuinely new hearts.");
            ExpectSaveTest(TrySaveActiveSlot() && TryLoadFromSlot(2) && PlayerData.MaxHP == 6, "Second migration round-trip remains stable.");
            ExpectSaveTest(!PlayerData.HasCollectedCoinPickup("fixture-arrival-coin"), "Legacy fixture has no world coin claim.");
            ExpectSaveTest(!PlayerData.HasInventoryItem(FreightPermitTerminal.PermitItemName), "Other save has no freight permit.");
            ExpectSaveTest(!StoryJournal.IsRecorded("tower-dispatch"), "Journal history is isolated per save slot.");
            ExpectSaveTest(PlayerData.HasVisitedScene("CastleStart") && !PlayerData.HasVisitedScene("Castle8"), "Legacy saves have a conservative exploration history.");
            int prePurchaseCoins = PlayerData.Coins, prePurchaseHP = PlayerData.MaxHP;
            ExpectSaveTest(!PlayerData.TryPurchaseHealthReward(GarrisonSupplyPost.HarnessRewardId, GarrisonSupplyPost.HarnessCost)
                && PlayerData.Coins == prePurchaseCoins && PlayerData.MaxHP == prePurchaseHP, "Unaffordable supplies do not cost coins or grant health.");
            PlayerData.AddCoins(30);
            ExpectSaveTest(PlayerData.TryPurchaseHealthReward(GarrisonSupplyPost.HarnessRewardId, GarrisonSupplyPost.HarnessCost)
                && PlayerData.Coins == prePurchaseCoins + 5 && PlayerData.MaxHP == prePurchaseHP + 1, "Supply purchase deducts exactly the cost and grants one heart.");
            ExpectSaveTest(TrySaveActiveSlot() && TryLoadFromSlot(2) && PlayerData.HasCollectedHealthPickup(GarrisonSupplyPost.HarnessRewardId)
                && PlayerData.Coins == prePurchaseCoins + 5 && PlayerData.MaxHP == prePurchaseHP + 1, "Purchased harness and currency survive disk round-trip.");
            PlayerData.AddCoins(30);
            ExpectSaveTest(!PlayerData.TryPurchaseHealthReward(GarrisonSupplyPost.HarnessRewardId, GarrisonSupplyPost.HarnessCost)
                && PlayerData.Coins == prePurchaseCoins + 35 && PlayerData.MaxHP == prePurchaseHP + 1, "Sold-out stock cannot charge or grant again.");
            ExpectSaveTest(PlayerData.TryGrantUniqueInventoryItem(TransitSealPickup.ItemName) && TrySaveActiveSlot() && TryLoadFromSlot(2)
                && PlayerData.HasInventoryItem(TransitSealPickup.ItemName) && !PlayerData.TryGrantUniqueInventoryItem(TransitSealPickup.ItemName), "Transit seal survives disk round-trip and is unique.");
            ExpectSaveTest(PlayerData.TryGrantUniqueInventoryItem(SyrupworksSluiceControl.SluiceItemName) && TrySaveActiveSlot() && TryLoadFromSlot(2) && PlayerData.HasInventoryItem(SyrupworksSluiceControl.SluiceItemName) && !PlayerData.TryGrantUniqueInventoryItem(SyrupworksSluiceControl.SluiceItemName), "Pressure bypass state survives disk and is unique.");
            ExpectSaveTest(PlayerData.TryGrantUniqueInventoryItem(PressureRegulator.OverrideItemName) && PlayerData.MarkGauntletCompleted(new[]{PressureRegulator.CompletionKey})==1 && TrySaveActiveSlot() && TryLoadFromSlot(2) && PlayerData.HasInventoryItem(PressureRegulator.OverrideItemName) && PlayerData.HasCompletedGauntlet(new[]{PressureRegulator.CompletionKey}), "Regulator completion and permanent override survive disk.");
            ExpectSaveTest(TryLoadFromSlot(1) && PlayerData.MaxHP == 4 && PlayerData.Coins == 17, "Slots remain independent.");
            ExpectSaveTest(BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==2&&BestiaryProgress.Defeated(BestiaryCatalog.KingId)==1,"Other slot's migration leaves original Bestiary intact.");
            ExpectSaveTest(RoomMapProgress.Count==2,"Map cell exploration remains isolated per save slot.");
            ExpectSaveTest(PlayerData.HasCollectedCoinPickup("fixture-arrival-coin") &&
                !PlayerData.TryCollectCoinPickup("fixture-arrival-coin", 1) && PlayerData.Coins == 17,
                "Disk round-trip preserves world coin identity and value.");

            var pipTrack=ConversationCatalog.Get("pip-correspondence");
            ExpectSaveTest(pipTrack!=null&&pipTrack.beats.Length==3,"Pip script catalog is valid.");
            var firstBeat=ConversationProgress.NextAvailable(pipTrack);
            ExpectSaveTest(firstBeat!=null&&ConversationProgress.Advance(pipTrack,firstBeat,0)&&TrySaveActiveSlot()&&TryLoadFromSlot(1)
                &&ConversationProgress.FirstUnread(pipTrack,firstBeat)==1,"Partly read conversation resumes from exact line after disk reload.");
            for(int line=1;line<firstBeat.lines.Length;line++)
                ExpectSaveTest(ConversationProgress.Advance(pipTrack,firstBeat,line),"Dialogue advances in order.");
            ExpectSaveTest(TrySaveActiveSlot()&&TryLoadFromSlot(1)&&ConversationProgress.IsComplete(pipTrack,firstBeat)
                &&ConversationProgress.NextAvailable(pipTrack)==pipTrack.beats[1],"Completed conversation persists and unlocks next eligible exchange.");
            ExpectSaveTest(TryLoadFromSlot(2)&&ConversationProgress.FirstUnread(pipTrack,firstBeat)==0&&!ConversationProgress.IsComplete(pipTrack,firstBeat),"Dialogue history remains isolated between slots.");
            ExpectSaveTest(TryLoadFromSlot(1)&&ConversationProgress.IsComplete(pipTrack,firstBeat),"Original test slot still retains dialogue progress.");
            var millerTrack=ConversationCatalog.Get("miller-equipment");
            ExpectSaveTest(millerTrack!=null&&ConversationProgress.NextAvailable(millerTrack)==null&&!PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName),"Miller is gated by First Stack victory.");
            PlayerData.MarkGauntletCompleted(new[]{"castle3-first-stack"});
            var millerBeat=ConversationProgress.NextAvailable(millerTrack);
            ExpectSaveTest(millerBeat!=null,"Victory makes miller equipment dialogue available.");
            for(int line=0;line<millerBeat.lines.Length;line++)ExpectSaveTest(ConversationProgress.Advance(millerTrack,millerBeat,line),"Miller dialogue progresses.");
            ExpectSaveTest(PlayerData.GetInventoryItemCount(MillhandPullSwitch.AbilityItemName)==1,"Completing miller dialogue grants one glove.");
            PlayerData.MarkDiscoverableVisibilityTriggered("millhand-chain:garrison-mill-annex-latch");
            PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AnnexLatchItemName);
            PlayerData.MarkDiscoverableVisibilityTriggered("millhand-chain:mill-annex-platform");
            ExpectSaveTest(TrySaveActiveSlot()&&TryLoadFromSlot(1)&&ConversationProgress.IsComplete(millerTrack,millerBeat)
                &&PlayerData.GetInventoryItemCount(MillhandPullSwitch.AbilityItemName)==1&&PlayerData.HasInventoryItem(MillhandPullSwitch.AnnexLatchItemName)
                &&PlayerData.HasTriggeredDiscoverableVisibility("millhand-chain:mill-annex-platform"),"Glove, latch and platform state survive disk reload.");
            var agnesNear=ConversationCatalog.Get("agnes-near-bank");
            var agnesFar=ConversationCatalog.Get("agnes-far-bank");
            ExpectSaveTest(agnesNear!=null&&agnesFar!=null&&ConversationProgress.NextAvailable(agnesFar)==null,"Agnes far bank requires the name conversation.");
            foreach(var beat in agnesNear.beats)
                for(int line=0;line<beat.lines.Length;line++)ExpectSaveTest(ConversationProgress.Advance(agnesNear,beat,line),"Agnes near-bank dialogue progresses.");
            ExpectSaveTest(PlayerData.HasTriggeredDiscoverableVisibility("agnes-name-known"),"Agnes name becomes known.");
            var hello=ConversationProgress.NextAvailable(agnesFar);
            ExpectSaveTest(hello!=null&&hello.id=="agnes-far-hello","Far-bank greeting unlocked.");
            for(int line=0;line<hello.lines.Length;line++)ExpectSaveTest(ConversationProgress.Advance(agnesFar,hello,line),"Agnes greeting progresses.");
            var scratch=ConversationProgress.NextAvailable(agnesFar);
            ExpectSaveTest(scratch!=null&&scratch.id=="agnes-first-crossing"&&ConversationProgress.Advance(agnesFar,scratch,0)
                &&PlayerData.HasTriggeredDiscoverableVisibility("agnes-chain-scratched"),"Line action records one-time Millhand scratch.");
            ExpectSaveTest(TrySaveActiveSlot()&&TryLoadFromSlot(1)&&PlayerData.HasTriggeredDiscoverableVisibility("agnes-name-known")
                &&PlayerData.HasTriggeredDiscoverableVisibility("agnes-greeted-far-bank")&&PlayerData.HasTriggeredDiscoverableVisibility("agnes-chain-scratched")
                &&ConversationProgress.FirstUnread(agnesFar,scratch)==1&&!ConversationProgress.Advance(agnesFar,scratch,0),
                "Agnes's scratch and exact unread reaction persist across actual disk reload without duplication.");

            ExpectSaveTest(PlayerData.HasVisitedScene("Castle3") && !PlayerData.HasVisitedScene("Castle8"), "Room visits are isolated per slot.");
            Debug.Log("Isolated Save Slots self-test PASSED: actual disk saves and loads, fresh and v2 fixtures, checkpoints, rewards, secrets, gauntlets, migration, and slot independence. Production slots were never used.");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Isolated Save Slots self-test FAILED: {ex}");
        }
        finally
        {
            // Restore real routing *before* returning control to the editor.
            isolatedTestSaveDirectory = null;
            ActiveSlotNumber = originalSlot;
            PlayerData.ApplySaveData(original);
            GameMaster.ApplyCheckpointSaveData(original);
            try
            {
                foreach (string fixturePath in fixturePaths)
                {
                    if (File.Exists(fixturePath))
                        File.Delete(fixturePath);
                }
                if (Directory.Exists(testDirectory))
                    Directory.Delete(testDirectory, false);
            }
            catch (Exception cleanupError)
            {
                Debug.LogWarning($"Could not clean up the disposable save fixture: {cleanupError.Message}");
            }
        }
    }

    private static void ExpectSaveTest(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
#endif

    private static void LogInvalidSlot(int slotNumber)
    {
        Debug.LogWarning(
            $"Invalid PlayerData save slot {slotNumber}. Use slots {FirstSlotNumber} through {LastSlotNumber}."
        );
    }
}

[Serializable]
public sealed class PlayerSaveData
{
    public int version = PlayerSaveSystem.CurrentSaveVersion;
    public int slotNumber;
    public string savedAtUtc;
    public int coins;
    public int energy;
    public int hp;
    public bool hasCheckpointRespawnPosition;
    public string checkpointRespawnSceneName;
    public Vector3 checkpointRespawnPosition;
    public List<PlayerInventorySaveItem> inventoryItems = new List<PlayerInventorySaveItem>();
    public List<string> completedGauntletKeys = new List<string>();
    public List<string> triggeredDiscoverableVisibilityKeys = new List<string>();
    public List<string> collectedHealthPickupIds = new List<string>();
    public List<string> collectedCoinPickupIds = new List<string>();
    public List<string> visitedSceneNames = new List<string>();
    public int legacyUnassignedHealthCredits;
    public List<BestiarySaveEntry> bestiaryEntries = new List<BestiarySaveEntry>();
    public List<string> bestiaryBossEncounters = new List<string>();
    public List<string> exploredMapCellIds = new List<string>();
}

[Serializable]
public sealed class PlayerInventorySaveItem
{
    public string itemName;
    public int count;
}

public sealed class PlayerSaveSlotInfo
{
    public int slotNumber;
    public int version;
    public string savedAtUtc;
    public int coins;
    public int energy;
    public int hp;
    public bool hasCheckpointRespawnPosition;
    public string checkpointRespawnSceneName;
    public int inventoryItemCount;
    public int completedGauntletCount;
    public int triggeredDiscoverableVisibilityCount;

    public static PlayerSaveSlotInfo FromSaveData(PlayerSaveData saveData)
    {
        return new PlayerSaveSlotInfo
        {
            slotNumber = saveData.slotNumber,
            version = saveData.version,
            savedAtUtc = saveData.savedAtUtc,
            coins = saveData.coins,
            energy = saveData.energy,
            hp = saveData.hp,
            hasCheckpointRespawnPosition = saveData.hasCheckpointRespawnPosition,
            checkpointRespawnSceneName = saveData.checkpointRespawnSceneName,
            inventoryItemCount = CountList(saveData.inventoryItems),
            completedGauntletCount = CountList(saveData.completedGauntletKeys),
            triggeredDiscoverableVisibilityCount = CountList(saveData.triggeredDiscoverableVisibilityKeys)
        };
    }

    private static int CountList<T>(List<T> list)
    {
        return list != null ? list.Count : 0;
    }
}
