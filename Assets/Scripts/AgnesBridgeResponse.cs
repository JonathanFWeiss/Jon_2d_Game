using TMPro;
using UnityEngine;

/// <summary>Physical response to the one-time Millhand scratch in Agnes's talk.
/// The bridge is scenery on the existing safe crossing; no collision geometry changes.</summary>
public sealed class AgnesBridgeResponse : MonoBehaviour
{
    [SerializeField] private Transform body;
    [SerializeField] private TextMeshPro nameLabel;
    private Vector3 restingPosition;
    private Quaternion restingRotation;
    private bool scratched, named;
    private float reactionRemaining;
    public bool HasReacted=>scratched;
    public bool IsReacting=>reactionRemaining>0;

    private void OnEnable()
    {
        if(body!=null){restingPosition=body.localPosition;restingRotation=body.localRotation;}
        scratched=PlayerData.HasTriggeredDiscoverableVisibility("agnes-chain-scratched");
        named=PlayerData.HasTriggeredDiscoverableVisibility("agnes-name-known");
        UpdateName();
    }
    private void Update()
    {
        bool nowNamed=PlayerData.HasTriggeredDiscoverableVisibility("agnes-name-known");
        if(nowNamed!=named){named=nowNamed;UpdateName();}
        if(!scratched&&PlayerData.HasTriggeredDiscoverableVisibility("agnes-chain-scratched"))
        {scratched=true;reactionRemaining=1.4f;Debug.Log("Agnes relaxes after the Millhand scratch.");}
        if(body==null||reactionRemaining<=0)return;
        reactionRemaining=Mathf.Max(0,reactionRemaining-Time.deltaTime);
        float elapsed=1.4f-reactionRemaining;
        float wave=Mathf.Sin(elapsed*14f)*(reactionRemaining/1.4f);
        body.localPosition=restingPosition+new Vector3(0,Mathf.Abs(wave)*.12f,0);
        body.localRotation=restingRotation*Quaternion.Euler(0,0,wave*1.3f);
        if(reactionRemaining<=0){body.localPosition=restingPosition;body.localRotation=restingRotation;}
    }
    private void UpdateName()
    {
        if(nameLabel!=null)nameLabel.text=named?"<color=#F3C77A>AGNES</color>":"<color=#F3C77A>THE DRAWBRIDGE</color>";
    }
}
