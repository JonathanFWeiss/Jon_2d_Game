using UnityEngine;

/// <summary>Reveals the second wage only after the signed optional commission.
/// A completed pickup is never resurrected by the visibility component.</summary>
public sealed class KingSecondWageReveal : MonoBehaviour
{
    public const string Flag="king-second-wage",PickupId="king-second-wage-coins";
    public GameObject coin;
    void Start()=>Refresh();
    void Update()=>Refresh();
    void Refresh(){if(coin==null)return;bool visible=PlayerData.HasTriggeredDiscoverableVisibility(Flag)&&!PlayerData.HasCollectedCoinPickup(PickupId);if(coin.activeSelf!=visible)coin.SetActive(visible);}
}
