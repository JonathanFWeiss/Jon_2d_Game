using UnityEngine;

/// <summary>Only a return after the reunion enables the doorjamb exchange, not completing the reunion itself.</summary>
public sealed class KitchenVisitState : MonoBehaviour
{
    public const string PassageItem="KitchenPassage";
    public const string ReunionFlag="kitchen-reunion-complete";
    public const string ReturnFlag="kitchen-returned";
    private void Start()
    {
        if(PlayerData.HasTriggeredDiscoverableVisibility(ReunionFlag))
            PlayerData.MarkDiscoverableVisibilityTriggered(ReturnFlag);
    }
}
