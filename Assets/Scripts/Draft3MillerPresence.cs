using UnityEngine;

/// <summary>Preserve legacy Bess in First Stack. In Draft 3 saves, the same
/// authored Bess artwork appears on the cleared East Mill roof only after the
/// real duel and yield conversation. She stays after the handoff.</summary>
public sealed class Draft3MillerPresence : MonoBehaviour
{
    public GameObject actor;
    void Start(){Refresh();}
    void Update(){Refresh();}
    void Refresh()
    {
        if(actor==null)return;
        bool visible=Draft3StoryRoute.Enabled&&PlayerData.HasInventoryItem(BrindleDropCaptain.DuelItem)&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Yield);
        if(actor.activeSelf!=visible)actor.SetActive(visible);
        if(visible)
        {
            var talk=actor.GetComponent<PersistentConversation>();
            if(actor.GetComponent<Draft3MillerStaging>()==null)actor.AddComponent<Draft3MillerStaging>();
            bool needsTalk=!PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Wrapper);
            if(talk!=null&&talk.enabled!=needsTalk)talk.enabled=needsTalk;
        }
    }
}

