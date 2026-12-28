using UnityEngine;

/// <summary>Factory press: predictable quiet, warning, downstroke and recovery.
/// The head is visual; the authored lane damages once only when fully down.</summary>
public sealed class TimedStampPress : MonoBehaviour
{
    public enum PressStage { Quiet, Warning, Down, Retracting }
    [Min(.3f)]public float quietSeconds=2.3f, warningSeconds=1.0f, downSeconds=.65f, retractSeconds=.5f;
    [Min(0)]public float initialDelay=.6f;
    [Min(1)]public float width=2.8f, travel=4.4f;
    public Transform head;
    public SpriteRenderer laneMarker;
    public PressStage Stage{get;private set;}
    public float StageRemaining{get;private set;}
    private Vector3 headOrigin;
    private float startTime;
    private bool hit,parked;
    public bool IsParked=>parked;
    public void SetParked(bool value)
    {
        if(parked==value)return;parked=value;hit=false;Stage=PressStage.Quiet;
        if(head!=null)head.localPosition=headOrigin;if(laneMarker!=null)laneMarker.color=new Color(.40f,.75f,.66f,.65f);
        if(!parked)startTime=Time.time+initialDelay;
    }
    private JonCharacterController player;
    private void Awake(){if(head!=null)headOrigin=head.localPosition;}
    private void OnEnable(){startTime=Time.time+initialDelay;Stage=PressStage.Quiet;hit=false;}
    private void Update()
    {
        if(parked||Time.timeScale<=0)return;
        float q=Mathf.Max(.3f,quietSeconds),w=Mathf.Max(.3f,warningSeconds),d=Mathf.Max(.3f,downSeconds),r=Mathf.Max(.3f,retractSeconds);
        float elapsed=Time.time-startTime;float c=elapsed<0?elapsed:Mathf.Repeat(elapsed,q+w+d+r);
        var newStage=c<q?PressStage.Quiet:c<q+w?PressStage.Warning:c<q+w+d?PressStage.Down:PressStage.Retracting;
        if(newStage!=Stage){Stage=newStage;if(Stage==PressStage.Down)hit=false;}
        float depth=0;
        if(Stage==PressStage.Quiet){StageRemaining=q-c;}
        else if(Stage==PressStage.Warning){StageRemaining=q+w-c;depth=.18f*Mathf.Clamp01((c-q)/w);}
        else if(Stage==PressStage.Down){StageRemaining=q+w+d-c;depth=1;}
        else{StageRemaining=q+w+d+r-c;depth=1-Mathf.Clamp01((c-q-w-d)/r);}
        if(head!=null)head.localPosition=headOrigin+Vector3.down*(travel*depth);
        if(laneMarker!=null)laneMarker.color=Stage==PressStage.Quiet?new Color(.40f,.75f,.66f,.65f):Stage==PressStage.Warning?new Color(1f,.67f,.18f,.82f+.17f*Mathf.Sin(Time.time*15)):Stage==PressStage.Down?new Color(1f,.22f,.12f):new Color(.62f,.72f,.60f);
        if(Stage!=PressStage.Down||hit||PlayerData.HP<=0)return;
        if(player==null)player=FindAnyObjectByType<JonCharacterController>();if(player==null)return;
        Vector2 p=player.transform.position,basePos=transform.position;
        if(Mathf.Abs(p.x-basePos.x)>width*.5f+.18f||p.y<basePos.y-.1f||p.y>basePos.y+3.1f)return;
        int before=PlayerData.HP;PlayerData.RemoveHP(1);
        if(PlayerData.LastCombatHitShielded)hit=true;else if(PlayerData.HP<before){hit=true;var rb=player.GetComponent<Rigidbody2D>();if(rb!=null)rb.AddForce(new Vector2(p.x>=basePos.x?2.5f:-2.5f,1.5f),ForceMode2D.Impulse);}
    }
}
