using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>A physical timed archive shutter. Read either Lens register to lift
/// it; the moving collision and art stay together. Closing is delayed while the
/// player occupies the threshold, never dealing damage or trapping the hero.</summary>
[RequireComponent(typeof(Rigidbody2D),typeof(BoxCollider2D))]
public sealed class PalimpsestShutter:MonoBehaviour
{
    public const string WestStamp="PalimpsestWestRegister",EastStamp="PalimpsestEastRegister",PassageItem="PalimpsestReturnPermit";
    public string stampItem=WestStamp,registerName="WEST REGISTER";
    public Transform westControl,eastControl;
    public TextMeshPro westStatus,eastStatus;
    public SpriteRenderer signal;
    public float travel=7.7f,speed=8f,openSeconds=5.5f,controlRadius=2.5f;
    Rigidbody2D body;BoxCollider2D box;JonCharacterController hero;Vector2 closed;
    float openUntil;bool opening;int crossingSide;bool initialized;
    public bool FullyOpen=>initialized&&body.position.y>=closed.y+travel-.04f;
    public bool FullyClosed=>initialized&&body.position.y<=closed.y+.04f;
    public bool SafetyHold{get;private set;}
    public bool Stamped=>PlayerData.HasInventoryItem(stampItem);
    public float Rise=>initialized?body.position.y-closed.y:0;
    public float Remaining=>Mathf.Max(0,openUntil-Time.time);
    void Awake(){body=GetComponent<Rigidbody2D>();box=GetComponent<BoxCollider2D>();closed=body.position;initialized=true;}
    bool Nearby(Transform t)=>hero!=null&&t!=null&&Vector2.Distance(hero.transform.position,t.position)<=controlRadius;
    bool ThresholdOccupied()
    {
        if(hero==null)return false;Vector2 p=hero.transform.position;
        return Mathf.Abs(p.x-closed.x)<box.size.x*.5f+1.2f&&p.y>closed.y-box.size.y*.5f-1.4f&&p.y<closed.y+travel+box.size.y*.5f+1.4f;
    }
    void Update()
    {
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();
        bool hasLens=PlayerData.HasInventoryItem(MarginLensPickup.ItemName);
        if(hero!=null&&PlayerData.HP>0&&Time.timeScale>0)
        {
            var a=InputSystem.actions?.FindAction("Interact",false);
            if(hasLens&&a!=null&&a.enabled&&a.WasPressedThisFrame()&&(Nearby(westControl)||Nearby(eastControl))&&!PersistentConversation.ClaimsInteract(hero.transform.position))
            {opening=true;openUntil=Time.time+openSeconds+travel/speed;crossingSide=0;Debug.Log("Palimpsest register opened physical "+registerName);}
            Vector2 p=hero.transform.position;float x=p.x-closed.x;
            bool low=p.y>closed.y-box.size.y*.5f&&p.y<closed.y+box.size.y*.5f;
            if(FullyOpen&&low&&Mathf.Abs(x)<3){int side=x< -1.35f?-1:x>1.35f?1:0;if(side!=0){if(crossingSide!=0&&side!=crossingSide&&PlayerData.TryGrantUniqueInventoryItem(stampItem))Debug.Log("Palimpsest genuine threshold crossed: "+stampItem);crossingSide=side;}}
            else if(!low||Mathf.Abs(x)>4)crossingSide=0;
        }
        string status=!hasLens?"Margin Lens required.":SafetyHold?"Clear threshold; safety hold.":FullyOpen?($"OPEN  {Mathf.CeilToInt(Remaining)}s"):opening?"Shutter rising...":FullyClosed?"E / north: read and lift.":"Shutter lowering...";
        string label=$"<color=#{(FullyOpen?"A7FAE3":SafetyHold?"F6D68E":"DCCEFF")}><b>{registerName}</b></color>\n<size=76%>{status}{(Stamped?" | stamped":"")}</size>";
        if(westStatus!=null&&westStatus.text!=label)westStatus.text=label;if(eastStatus!=null&&eastStatus.text!=label)eastStatus.text=label;
        if(signal!=null)signal.color=FullyOpen?new Color(.48f,1,.78f):SafetyHold?new Color(1,.73f,.32f):new Color(.77f,.58f,.83f);
    }
    void FixedUpdate()
    {
        if(!initialized)return;
        if(opening&&Time.time>=openUntil)opening=false;
        bool wantOpen=opening;SafetyHold=!wantOpen&&!FullyClosed&&ThresholdOccupied();
        if(SafetyHold)wantOpen=true;
        Vector2 target=closed+Vector2.up*(wantOpen?travel:0);
        // Do not raise into a hero standing above the current shutter either.
        if(wantOpen&&!FullyOpen&&hero!=null){Vector2 p=hero.transform.position;if(Mathf.Abs(p.x-closed.x)<box.size.x*.5f+1f&&p.y>body.position.y+box.size.y*.5f&&p.y<body.position.y+box.size.y*.5f+2.1f){SafetyHold=true;return;}}
        body.MovePosition(Vector2.MoveTowards(body.position,target,speed*Time.fixedDeltaTime));
    }
}
