using System;
using System.Collections.Generic;
using UnityEngine;

public static class PlayerData
{
    public const int DefaultHP = 3;
    public const string DashPickupItemName = "DashPickup";
    public const string SecondWindItemName = "SecondWind";
    public const string DoubleJumpPickupItemName = "DoubleJumpPickup";
    public const string WallJumpPickupItemName = "WallJumpPickup";
    public const string MaxHealthPickupItemName = "MaxHealthPickup";
    public const int MaxEnergy = 20;
    private const float RemoveHpCooldownSeconds = 1f;
    private const SimulationMode2D DefaultPhysics2DMode = SimulationMode2D.FixedUpdate;
    private const SimulationMode DefaultPhysicsMode = SimulationMode.FixedUpdate;

    public static int Coins { get; private set; }
    public static int Energy { get; private set; }
    public static int HP { get; private set; } = DefaultHP;
    public static int MaxHP => DefaultHP + GetInventoryItemCount(MaxHealthPickupItemName);
    public static IReadOnlyDictionary<string, int> InventoryItems => inventoryItems;
    public static IReadOnlyCollection<string> CompletedGauntletKeys => completedGauntletKeys;
    public static IReadOnlyCollection<string> TriggeredDiscoverableVisibilityKeys => triggeredDiscoverableVisibilityKeys;
    public static IReadOnlyCollection<string> VisitedScenes => visitedScenes;
    public static event Action PlayerDied;
    public static bool LastCombatHitShielded { get; private set; }

    private static readonly Dictionary<string, int> inventoryItems = new Dictionary<string, int>();
    private static readonly HashSet<string> completedGauntletKeys = new HashSet<string>();
    private static readonly HashSet<string> triggeredDiscoverableVisibilityKeys = new HashSet<string>();
    private static readonly HashSet<string> collectedHealthPickupIds = new HashSet<string>(StringComparer.Ordinal);
    private static readonly HashSet<string> collectedCoinPickupIds = new HashSet<string>(StringComparer.Ordinal);
    private static readonly HashSet<string> visitedScenes = new HashSet<string>(StringComparer.Ordinal);
    // Pre-v3 saves recorded total health but not which of these four chests were collected.
    private static readonly HashSet<string> legacyHealthPickupIds = new HashSet<string>(StringComparer.Ordinal)
    {
        "castle-start-health-01",
        "castle-2-health-01",
        "castle-3-health-01",
        "castle-5-health-01"
    };
    private static int legacyUnassignedHealthCredits;
    private static float nextAllowedHpRemovalTime = 0f;

    public static bool HasVisitedScene(string sceneName)
    {
        return !string.IsNullOrWhiteSpace(sceneName) && visitedScenes.Contains(sceneName.Trim());
    }

    public static bool MarkSceneVisited(string sceneName)
    {
        return !string.IsNullOrWhiteSpace(sceneName) && visitedScenes.Add(sceneName.Trim());
    }

    public static void AddCoins(int amount = 1)
    {
        if (amount <= 0)
            return;

        Coins += amount;
    }

    // Hand-placed one-time currency pickups are distinct from repeatable enemy drops.
    public static bool HasCollectedCoinPickup(string pickupId)
    {
        return !string.IsNullOrWhiteSpace(pickupId) && collectedCoinPickupIds.Contains(pickupId.Trim());
    }

    public static bool TryCollectCoinPickup(string pickupId, int amount)
    {
        if (string.IsNullOrWhiteSpace(pickupId) || amount <= 0 || !collectedCoinPickupIds.Add(pickupId.Trim()))
            return false;
        AddCoins(amount);
        return true;
    }

    public static void AddEnergy(int amount = 1)
    {
        if (amount <= 0)
            return;

        Energy = Mathf.Min(Energy + amount, MaxEnergy);
    }

    public static void RemoveEnergy(int amount = 1)
    {
        if (amount <= 0)
            return;

        Energy = Mathf.Max(Energy - amount, 0);
    }

    public static void AddInventoryItem(string itemName, int amount = 1)
    {
        if (string.IsNullOrWhiteSpace(itemName) || amount <= 0)
            return;

        if (!inventoryItems.ContainsKey(itemName))
        {
            inventoryItems[itemName] = 0;
        }

        inventoryItems[itemName] += amount;
    }

    public static bool HasInventoryItem(string itemName)
    {
        return GetInventoryItemCount(itemName) > 0;
    }

    public static int GetInventoryItemCount(string itemName)
    {
        if (string.IsNullOrWhiteSpace(itemName))
            return 0;

        return inventoryItems.TryGetValue(itemName, out int count) ? count : 0;
    }

    // Ability unlocks are global, even when several scene chests grant the same ability.
    public static bool TryGrantUniqueInventoryItem(string itemName)
    {
        if (string.IsNullOrWhiteSpace(itemName) || HasInventoryItem(itemName))
            return false;

        AddInventoryItem(itemName);
        return true;
    }

    public static bool HasCollectedHealthPickup(string pickupId)
    {
        return !string.IsNullOrWhiteSpace(pickupId) &&
            collectedHealthPickupIds.Contains(pickupId.Trim());
    }

    public static bool TryCollectHealthPickup(string pickupId, int amount, out int newlyGrantedHealth)
    {
        newlyGrantedHealth = 0;
        if (string.IsNullOrWhiteSpace(pickupId) || amount <= 0)
            return false;

        string id = pickupId.Trim();
        if (!collectedHealthPickupIds.Add(id))
            return false;

        // Credit old saves against the original four pickups, without reducing existing HP
        // or crediting the same historical heart a second time. Future IDs are unaffected.
        int credited = legacyHealthPickupIds.Contains(id)
            ? Mathf.Min(legacyUnassignedHealthCredits, amount)
            : 0;
        legacyUnassignedHealthCredits -= credited;
        newlyGrantedHealth = amount - credited;
        if (newlyGrantedHealth > 0)
            AddMaxHealthPickup(newlyGrantedHealth);

        return true;
    }

    // A purchase uses the same durable ID as a collected heart. Validate all
    // requirements before mutating currency or permanent reward state.
    public static bool TryPurchaseHealthReward(string rewardId, int cost)
    {
        if (string.IsNullOrWhiteSpace(rewardId) || cost <= 0 || Coins < cost)
            return false;
        string id = rewardId.Trim();
        if (legacyHealthPickupIds.Contains(id) || HasCollectedHealthPickup(id))
            return false;
        if (!TryCollectHealthPickup(id, 1, out int granted) || granted != 1)
            return false;
        Coins -= cost;
        return true;
    }
    // Only catalogued optional equipment can be purchased; no arbitrary story IDs.
    public static bool TryPurchaseTravelEquipment(string itemId)
    {
        var offer=TravelEquipment.Get(itemId);
        if(offer==null||Coins<offer.Cost||HasInventoryItem(itemId))return false;
        if(!TryGrantUniqueInventoryItem(itemId))return false;
        Coins-=offer.Cost;
        return true;
    }
    public static void AddMaxHealthPickup(int amount = 1)
    {
        if (amount <= 0)
            return;

        AddInventoryItem(MaxHealthPickupItemName, amount);
        HP = Mathf.Min(HP + amount, MaxHP);
    }

    public static bool HasCompletedGauntlet(IEnumerable<string> gauntletKeys)
    {
        if (gauntletKeys == null)
            return false;

        foreach (string gauntletKey in gauntletKeys)
        {
            string normalizedGauntletKey = NormalizeGauntletKey(gauntletKey);
            if (normalizedGauntletKey != null &&
                completedGauntletKeys.Contains(normalizedGauntletKey))
            {
                return true;
            }
        }

        return false;
    }

    public static int MarkGauntletCompleted(IEnumerable<string> gauntletKeys)
    {
        if (gauntletKeys == null)
            return 0;

        int addedCount = 0;
        foreach (string gauntletKey in gauntletKeys)
        {
            string normalizedGauntletKey = NormalizeGauntletKey(gauntletKey);
            if (normalizedGauntletKey != null &&
                completedGauntletKeys.Add(normalizedGauntletKey))
            {
                addedCount++;
            }
        }

        return addedCount;
    }

    public static void SetCompletedGauntlets(IEnumerable<string> gauntletKeys)
    {
        completedGauntletKeys.Clear();
        MarkGauntletCompleted(gauntletKeys);
    }

    public static PlayerSaveData CreateSaveData()
    {
        PlayerSaveData saveData = new PlayerSaveData
        {
            coins = Coins,
            energy = Energy,
            hp = HP,
            legacyUnassignedHealthCredits = PlayerData.legacyUnassignedHealthCredits
        };

        List<string> inventoryItemNames = new List<string>(inventoryItems.Keys);
        inventoryItemNames.Sort(StringComparer.Ordinal);
        foreach (string itemName in inventoryItemNames)
        {
            saveData.inventoryItems.Add(new PlayerInventorySaveItem
            {
                itemName = itemName,
                count = inventoryItems[itemName]
            });
        }

        List<string> gauntletKeys = new List<string>(completedGauntletKeys);
        gauntletKeys.Sort(StringComparer.Ordinal);
        saveData.completedGauntletKeys.AddRange(gauntletKeys);

        List<string> triggerKeys = new List<string>(triggeredDiscoverableVisibilityKeys);
        triggerKeys.Sort(StringComparer.Ordinal);
        saveData.triggeredDiscoverableVisibilityKeys.AddRange(triggerKeys);

        List<string> healthPickupIds = new List<string>(collectedHealthPickupIds);
        healthPickupIds.Sort(StringComparer.Ordinal);
        saveData.collectedHealthPickupIds.AddRange(healthPickupIds);

        List<string> coinPickupIds = new List<string>(collectedCoinPickupIds);
        coinPickupIds.Sort(StringComparer.Ordinal);
        saveData.collectedCoinPickupIds.AddRange(coinPickupIds);
        List<string> visitedSceneNames = new List<string>(visitedScenes);
        visitedSceneNames.Sort(StringComparer.Ordinal);
        saveData.visitedSceneNames.AddRange(visitedSceneNames);
        BestiaryProgress.Write(saveData);
        RoomMapProgress.Write(saveData);

        return saveData;
    }

    public static void ApplySaveData(PlayerSaveData saveData)
    {
        if (saveData == null)
        {
            Debug.LogWarning("PlayerData could not apply a null save data payload.");
            return;
        }

        BossRewardUpgrades.ResetTransient();LastCombatHitShielded=false;
        BestiaryProgress.Read(saveData);
        RoomMapProgress.Read(saveData);
        Coins = Mathf.Max(0, saveData.coins);
        Energy = Mathf.Clamp(saveData.energy, 0, MaxEnergy);

        inventoryItems.Clear();
        if (saveData.inventoryItems != null)
        {
            foreach (PlayerInventorySaveItem inventoryItem in saveData.inventoryItems)
            {
                if (inventoryItem == null)
                    continue;

                AddInventoryItem(inventoryItem.itemName, inventoryItem.count);
            }
        }

        completedGauntletKeys.Clear();
        MarkGauntletCompleted(saveData.completedGauntletKeys);

        triggeredDiscoverableVisibilityKeys.Clear();
        SetTriggeredDiscoverableVisibility(saveData.triggeredDiscoverableVisibilityKeys);

        collectedHealthPickupIds.Clear();
        if (saveData.collectedHealthPickupIds != null)
        {
            foreach (string pickupId in saveData.collectedHealthPickupIds)
            {
                if (!string.IsNullOrWhiteSpace(pickupId))
                    collectedHealthPickupIds.Add(pickupId.Trim());
            }
        }

        collectedCoinPickupIds.Clear();
        if (saveData.collectedCoinPickupIds != null)
        {
            foreach (string pickupId in saveData.collectedCoinPickupIds)
                if (!string.IsNullOrWhiteSpace(pickupId))
                    collectedCoinPickupIds.Add(pickupId.Trim());
        }

        visitedScenes.Clear();
        if (saveData.visitedSceneNames != null)
            foreach (string sceneName in saveData.visitedSceneNames)
                MarkSceneVisited(sceneName);

        // Older save formats did not track visits. Mark only known locations.
        if (saveData.version < 5)
        {
            MarkSceneVisited(SceneMapDataLoader.DefaultStartSceneName);
            if (saveData.hasCheckpointRespawnPosition)
                MarkSceneVisited(saveData.checkpointRespawnSceneName);
        }

        int maxLegacyCredit = Mathf.Min(legacyHealthPickupIds.Count, GetInventoryItemCount(MaxHealthPickupItemName));
        legacyUnassignedHealthCredits = saveData.version < 3
            ? maxLegacyCredit
            : Mathf.Clamp(saveData.legacyUnassignedHealthCredits, 0, maxLegacyCredit);

        HP = Mathf.Clamp(saveData.hp, 0, MaxHP);
        nextAllowedHpRemovalTime = Time.time + RemoveHpCooldownSeconds;
    }

    public static bool HasTriggeredDiscoverableVisibility(string triggerKey)
    {
        string normalizedTriggerKey = NormalizeTriggerKey(triggerKey);
        return normalizedTriggerKey != null &&
            triggeredDiscoverableVisibilityKeys.Contains(normalizedTriggerKey);
    }

    public static bool MarkDiscoverableVisibilityTriggered(string triggerKey)
    {
        string normalizedTriggerKey = NormalizeTriggerKey(triggerKey);
        return normalizedTriggerKey != null &&
            triggeredDiscoverableVisibilityKeys.Add(normalizedTriggerKey);
    }

    public static bool ClearDiscoverableVisibilityTriggered(string triggerKey)
    {
        string normalizedTriggerKey = NormalizeTriggerKey(triggerKey);
        return normalizedTriggerKey != null &&
            triggeredDiscoverableVisibilityKeys.Remove(normalizedTriggerKey);
    }

    public static void SetTriggeredDiscoverableVisibility(IEnumerable<string> triggerKeys)
    {
        triggeredDiscoverableVisibilityKeys.Clear();

        if (triggerKeys == null)
            return;

        foreach (string triggerKey in triggerKeys)
        {
            MarkDiscoverableVisibilityTriggered(triggerKey);
        }
    }

    private static string NormalizeGauntletKey(string gauntletKey)
    {
        return string.IsNullOrWhiteSpace(gauntletKey)
            ? null
            : gauntletKey.Trim();
    }

    private static string NormalizeTriggerKey(string triggerKey)
    {
        return string.IsNullOrWhiteSpace(triggerKey)
            ? null
            : triggerKey.Trim();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void InitializeOnPlayModeStart()
    {
        RestoreDefaultPauseState();

        BestiaryProgress.Reset();
        RoomMapProgress.Reset();
        Coins = 0;
        Energy = 0;
        HP = DefaultHP;
        inventoryItems.Clear();
        completedGauntletKeys.Clear();
        triggeredDiscoverableVisibilityKeys.Clear();
        collectedHealthPickupIds.Clear();
        collectedCoinPickupIds.Clear();
        visitedScenes.Clear();
        legacyUnassignedHealthCredits = 0;
        nextAllowedHpRemovalTime = 0f;
        PlayerDied = null;
        LastCombatHitShielded=false;BossRewardUpgrades.ResetTransient();
    }

    public static void RestoreDefaultPauseState()
    {
        Time.timeScale = 1f;
        Physics2D.simulationMode = DefaultPhysics2DMode;
        Physics.simulationMode = DefaultPhysicsMode;
    }

    public static void RemoveHP(int amount = 1)
    {// Prevent HP removal if the amount is not positive or if we're still in the cooldown period

//        Debug.Log("Current time: " + Time.time + ", Next allowed HP removal time: " + nextAllowedHpRemovalTime);
        LastCombatHitShielded=false;
        if (RoomTransition.IsRoomTransitionInProgress || amount <= 0 || HP <= 0)
            return;
        // A shield consumes precisely one accepted combat contact, independently
        // of the ordinary health cooldown, which could otherwise still knock back.
        if(BossRewardUpgrades.TryAbsorbCombatHit()){LastCombatHitShielded=true;return;}
        if(Time.time < nextAllowedHpRemovalTime)return;
        ApplyHPDamage(amount);
    }

    // Environmental recovery has its own per-player contact latch. A recent
    // enemy hit must not silently cancel the damage for a genuine new fall.
    internal static void RemoveEnvironmentalHP(int amount)
    {
        LastCombatHitShielded=false;
        if (RoomTransition.IsRoomTransitionInProgress || amount <= 0 || HP <= 0) return;
        ApplyHPDamage(amount);
    }

    private static void ApplyHPDamage(int amount)
    {

        nextAllowedHpRemovalTime = Time.time + RemoveHpCooldownSeconds;
        int previousHp = HP;
        HP -= amount;
        HP = Mathf.Max(HP, 0);
        if(HP<previousHp)BossRewardUpgrades.OnActualDamage();
        if (previousHp > 0 && HP <= 0)
        {
            PlayerDied?.Invoke();
        }
//        Debug.Log("Player HP: " + HP);

    }

    internal static void RestoreOnePassiveHeart()
    {
        if(HP>0&&HP<MaxHP)HP++;
    }

    public static void RestoreFullHP()
    {
        HP = MaxHP;
        Debug.Log("Player HP restored to: " + HP);
        nextAllowedHpRemovalTime = Time.time + RemoveHpCooldownSeconds;
    }

    public static void Reset()
    {
        BossRewardUpgrades.ResetTransient();LastCombatHitShielded=false;
        BestiaryProgress.Reset();
        RoomMapProgress.Reset();
        Coins = 0;
        Energy = 0;
        HP = DefaultHP;
        inventoryItems.Clear();
        completedGauntletKeys.Clear();
        triggeredDiscoverableVisibilityKeys.Clear();
        collectedHealthPickupIds.Clear();
        collectedCoinPickupIds.Clear();
        visitedScenes.Clear();
        legacyUnassignedHealthCredits = 0;
        nextAllowedHpRemovalTime = Time.time + RemoveHpCooldownSeconds;
    }

    public static void ResetEnergy()
    {
        Energy = 0;
    }
}
