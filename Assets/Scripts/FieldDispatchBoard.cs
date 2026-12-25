using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>A physical request and return point in a quiet refuge. One input
/// accepts; a later, distinct input at this board claims exactly one payout.</summary>
public sealed class FieldDispatchBoard:MonoBehaviour
{
    public string dispatchId; public TextMeshPro statusLabel;public SpriteRenderer boardArt;public float radius=2f;
    public FieldDispatches.Dispatch Definition=>FieldDispatches.Get(dispatchId);
    public FieldDispatches.Status State=>FieldDispatches.State(dispatchId);
    JonCharacterController hero;string lastText;float messageUntil;FieldDispatches.Status lastState;
    void Start()=>Refresh();
    void Update()
    {
        if(Definition==null)return;if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();
        bool near=hero!=null&&Vector2.Distance(hero.transform.position,transform.position)<=radius;
        if(near&&Time.timeScale>0&&PlayerData.HP>0&&!PersistentConversation.ClaimsInteract(hero.transform.position))
        {
            var interact=InputSystem.actions?.FindAction("Interact",false);
            if(interact!=null&&interact.enabled&&interact.WasPressedThisFrame())
            {
                bool changed=State==FieldDispatches.Status.Unaccepted?FieldDispatches.TryAccept(dispatchId):State==FieldDispatches.Status.Ready&&FieldDispatches.TryClaim(dispatchId);
                if(changed){messageUntil=Time.unscaledTime+5.5f;if(PlayerSaveSystem.HasActiveSlot)PlayerSaveSystem.TrySaveActiveSlot();Debug.Log("Field dispatch "+dispatchId+": "+State);}
            }
        }
        if(!near)messageUntil=0;Refresh();
    }
    void Refresh()
    {
        var d=Definition;if(d==null||statusLabel==null)return;var state=State;
        string step=state==FieldDispatches.Status.Unaccepted?"<color=#F3C77A>E / north: accept optional dispatch</color>":state==FieldDispatches.Status.Ready?"<color=#B9F4D9>READY: E / north to deliver | +"+d.Reward+" coins</color>":state==FieldDispatches.Status.Delivered?"<color=#A8E5BA>DELIVERED | reward received</color>":"<color=#D1E9E0>Accepted | "+d.Progress+" objectives | J / RB: journal</color>";
        bool detail=hero!=null&&Vector2.Distance(hero.transform.position,transform.position)<4.6f;
        string note=!detail?(state==FieldDispatches.Status.Unaccepted?"Optional request":state==FieldDispatches.Status.Delivered?"Report filed":state==FieldDispatches.Status.Ready?"Ready to report":"See Field Journal"):state==FieldDispatches.Status.Delivered?d.Thanks:state==FieldDispatches.Status.Unaccepted?d.Request:state==FieldDispatches.Status.Ready?"All objectives complete. Report to "+d.Poster+".":"The details are in your Field Journal.";
        if(state==FieldDispatches.Status.Ready&&messageUntil>Time.unscaledTime)note="Dispatch accepted. Report on a separate input.";
        if(state==FieldDispatches.Status.Delivered&&messageUntil>Time.unscaledTime)note=d.Thanks+" (+"+d.Reward+" coins)";
        string text="<color=#F3D7A1><b>"+d.Title.ToUpperInvariant()+"</b></color>\n<size=76%>"+d.Poster+" | "+note+"</size>\n<size=73%>"+step+"</size>";
        if(lastText==text)return;lastText=text;statusLabel.text=text;if(boardArt!=null&&lastState!=state)boardArt.color=state==FieldDispatches.Status.Delivered?new Color(.69f,.94f,.75f):Color.white;lastState=state;
    }
}
