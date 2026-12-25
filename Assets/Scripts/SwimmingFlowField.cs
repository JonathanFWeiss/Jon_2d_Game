using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>Localized authored flow in actual deep water. It adds a bounded velocity to
/// swimming input, never to walking or airborne motion. A persistent valve can reverse it.</summary>
[RequireComponent(typeof(BoxCollider2D))]
public sealed class SwimmingFlowField:MonoBehaviour
{
    public const string ReversalItem="SyrupReservoirReversed",PassageItem="SyrupReservoirPassage";
    public Vector2 initialFlow=Vector2.left*3, reversedFlow=Vector2.right*3;
    public string reversalItem=ReversalItem;
    public TextMeshPro directionLabel;
    private BoxCollider2D area;
    private bool lastReversed,initialized;
    private static readonly HashSet<SwimmingFlowField> active=new HashSet<SwimmingFlowField>();
    public bool IsReversed=>!string.IsNullOrWhiteSpace(reversalItem)&&PlayerData.HasInventoryItem(reversalItem);
    public Vector2 Velocity=>IsReversed?reversedFlow:initialFlow;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRegistry()=>active.Clear();
    private void Awake(){area=GetComponent<BoxCollider2D>();area.isTrigger=true;}
    private void OnEnable(){active.Add(this);}
    private void OnDisable(){active.Remove(this);}
    private void Update()
    {
        if(initialized&&lastReversed==IsReversed)return;initialized=true;lastReversed=IsReversed;
        if(directionLabel!=null){string arrow=Velocity.x<0?"FLOW WEST":Velocity.x>0?"FLOW EAST":"VERTICAL FLOW";directionLabel.fontSize=3.4f;directionLabel.text="<color=#F6CA79><b>"+arrow+"</b></color>\n<size=72%>"+(Velocity.magnitude>5?"STRONG CURRENT - HOLD DASH":"CURRENT")+"</size>";}
    }
    public static Vector2 At(Vector2 position)
    {
        Vector2 result=Vector2.zero;
        foreach(var field in active)if(field!=null&&field.isActiveAndEnabled&&field.area!=null&&field.area.OverlapPoint(position))result+=field.Velocity;
        return Vector2.ClampMagnitude(result,6.25f);
    }
}
