using TMPro;
using UnityEngine;

/// <summary>Draft 3 B3/B4: optional earned patience and an overheard correction.
/// Neither grants progression abilities nor changes the mandatory rescue count.</summary>
public sealed class KitCharacterArc:MonoBehaviour
{
    public const string RequestedFlag="brindle-kit-requested-wait",WaitedFlag="brindle-waited",NinthFlag="brindle-ninth";
    public const string WaitTrack="kit-in-his-own-time",CorrectionTrack="kit-correction";
    public bool correction;
    public GameObject actors,dialogue,mark;
    public TextMeshPro status;
    public SpriteRenderer progressBar;
    public Transform waitingSquare;
    public float waitSeconds=3.5f,squareRadius=1.15f;
    JonCharacterController hero;float waited;bool finishedHere;
    public bool Requested=>PlayerData.HasTriggeredDiscoverableVisibility(RequestedFlag);
    public bool Waited=>PlayerData.HasTriggeredDiscoverableVisibility(WaitedFlag);
    public bool Ninth=>PlayerData.HasTriggeredDiscoverableVisibility(NinthFlag);
    public float WaitProgress=>Mathf.Clamp01(waited/Mathf.Max(.1f,waitSeconds));
    public bool Expired=>PlayerData.HasInventoryItem(ExportRescueBank.DiversionItem)||PlayerData.HasTriggeredDiscoverableVisibility("kitchen-handle-pulled")||(!correction&&PlayerData.HasTriggeredDiscoverableVisibility("brindle-witness"));
    public bool Ready=>!Expired&&(correction?Waited&&PlayerData.HasInventoryItem("FreightWatchKey")&&!Ninth:PlayerData.HasInventoryItem(PlayerData.SecondWindItemName)&&(!Waited||finishedHere));
    public bool StandingOnMark{get;private set;}
    void OnEnable(){waited=0;finishedHere=false;Refresh();}
    void Update()
    {
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();
        StandingOnMark=false;
        if(!correction&&Ready&&Requested&&!Waited&&hero!=null&&waitingSquare!=null&&PlayerData.HP>0&&Time.timeScale>0)
        {
            Vector2 p=hero.transform.position;var rb=hero.GetComponent<Rigidbody2D>();
            StandingOnMark=hero.isGrounded&&Vector2.Distance(p,waitingSquare.position)<=squareRadius&&rb!=null&&Mathf.Abs(rb.linearVelocity.x)<.25f;
            if(StandingOnMark){waited=Mathf.Min(waitSeconds,waited+Time.deltaTime);if(waited>=waitSeconds&&PlayerData.MarkDiscoverableVisibilityTriggered(WaitedFlag)){finishedHere=true;Debug.Log("KIT: waited on the actual marked square; the other strap is finished.");}}
        }
        Refresh();
    }
    void Refresh()
    {
        bool visible=Ready;Set(actors,visible);Set(dialogue,visible&&(correction||!Requested));Set(mark,visible&&!correction);if(status!=null){status.gameObject.SetActive(visible);string s=correction?"<color=#E8D99E>VOICES BELOW</color>\n<size=76%>Pause here to listen.</size>":Waited?"<color=#A7FAE3>KIT</color>\n<size=76%>The other strap is on.</size>":Requested?"<color=#E8D99E>STAND WHERE KIT CAN SEE YOU</color>\n<size=76%>"+(StandingOnMark?"Give him time... "+Mathf.RoundToInt(100*WaitProgress)+"%":"Wait on the scuffed square; leaving pauses.")+"</size>":"<color=#E8D99E>KIT</color>\n<size=76%>E / north: speak quietly.</size>";if(status.text!=s)status.text=s;}
        if(progressBar!=null){progressBar.enabled=visible&&!correction&&Requested;progressBar.color=Color.Lerp(new Color(.74f,.58f,.27f),new Color(.45f,.98f,.72f),WaitProgress);}
    }
    static void Set(GameObject o,bool value){if(o!=null&&o.activeSelf!=value)o.SetActive(value);}
}
