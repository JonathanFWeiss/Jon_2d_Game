using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

/// <summary>Draft 3's civil interval: the actual grate is a temporary solid
/// behind Robin, then a permanently lowered ramp. Prior saves never enable
/// this new staging. Conversation progress and the physical hinge survive
/// death, travel and save/reload.</summary>
public sealed class Draft3CivilInterval : MonoBehaviour
{
    public const string Track="draft3-civil-interval";
    public const string Trapped="draft3-civil-trapped",Receipt="draft3-civil-receipt",GuardGone="draft3-civil-guard-gone",HingeReady="draft3-civil-hinge-ready", HingePulled="draft3-civil-hinge-pulled",HingeItem="Draft3CivilHinge",Finished="draft3-civil-finished",CartPassed="draft3-civil-cart-passed",Returned="draft3-civil-warrant-returned";
    public GameObject cast,guard,cart,warrant,receipt,portal;
    public Transform grate,hinge;
    public BoxCollider2D grateCollider;
    public TextMeshPro status;
    JonCharacterController hero;
    PlatformEffector2D rampEffector;
    Vector3 grateOrigin;
    float angle,portalTime,cartX;
    bool started,guardWasGone;
    bool Flag(string key)=>PlayerData.HasTriggeredDiscoverableVisibility(key);
    public bool Lowered=>PlayerData.HasInventoryItem(HingeItem);
    public bool FinishedBeat=>Flag(Finished);
    void Start()
    {
        if(!Draft3StoryRoute.Enabled){gameObject.SetActive(false);return;}
        if(cast==null||grate==null||hinge==null||grateCollider==null||status==null){Debug.LogError("Civil interval lacks authored stage props.");enabled=false;return;}
        grateOrigin=grate.position;rampEffector=grate.GetComponent<PlatformEffector2D>();if(rampEffector==null)rampEffector=grate.gameObject.AddComponent<PlatformEffector2D>();rampEffector.useOneWay=true;rampEffector.useOneWayGrouping=true;rampEffector.surfaceArc=100f;rampEffector.rotationalOffset=90f;rampEffector.enabled=false;angle=Flag(HingePulled)?-90f:Flag(Trapped)?0f:90f;cartX=-78.2f;guardWasGone=Flag(GuardGone);started=true;Present();if(!FinishedBeat){var scenic=cast.GetComponent<Draft3CivilScenicActions>();if(scenic==null)scenic=cast.AddComponent<Draft3CivilScenicActions>();scenic.Stage=this;}
    }
    void Update()
    {
        if(!started||Time.timeScale<=0)return;
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();
        if(Flag(GuardGone)&&!guardWasGone)portalTime=.75f;
        guardWasGone=Flag(GuardGone);portalTime=Mathf.Max(0,portalTime-Time.deltaTime);
        float target=Flag(HingePulled)?-90f:Flag(Trapped)?0f:90f;
        angle=Mathf.MoveTowardsAngle(angle,target,125f*Time.deltaTime);
        if(Flag(HingePulled)&&Mathf.Abs(Mathf.DeltaAngle(angle,-90f))<.1f&&!Lowered)
            PlayerData.TryGrantUniqueInventoryItem(HingeItem); // only after actual hinge action and completed motion
        if(cart!=null&&Flag(CartPassed))cartX=Mathf.MoveTowards(cartX,-69.3f,7f*Time.deltaTime);
        Present();
        if(hero==null||!Flag(HingeReady)||Flag(HingePulled)||!PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName)||PlayerData.HP<=0)return;
        if(Vector2.Distance(hero.transform.position,hinge.position)>2.4f||PersistentConversation.ClaimsInteract(hero.transform.position))return;
        var interact=InputSystem.actions?.FindAction("Interact",false);
        if(interact!=null&&interact.enabled&&interact.WasPressedThisFrame()&&PlayerData.MarkDiscoverableVisibilityTriggered(HingePulled))
            Debug.Log("DRAFT 3 CIVIL INTERVAL: actual Millhand hinge pulled.");
    }
    void Present()
    {
        bool done=FinishedBeat,trapped=Flag(Trapped),pulled=Flag(HingePulled);
        Set(cast,!done);Set(guard,!done&&!Flag(GuardGone));
        bool showCart=!done&&!trapped&&cartX<-69.31f;Set(cart,showCart);
        if(cart!=null)cart.transform.position=new Vector3(cartX,1.9f,cart.transform.position.z);
        Set(warrant,!done&&trapped&&!Flag(Returned));Set(receipt,!done&&Flag(Receipt)&&!Flag(GuardGone));
        Set(portal,portalTime>0);
        grate.localRotation=Quaternion.Euler(0,0,angle);
        // A retry starts at the original rest west of the grate. The player
        // can reenter before it becomes solid behind them; no story softlock.
        bool inside=hero!=null&&hero.transform.position.x>grate.position.x+.65f;
        // The closed bar is thick and solid. The fully lowered ramp is a thin, one-way walkable surface, laid level with the existing narrow pipe floor. This prevents pushing Robin sideways when it deploys.
        bool ramp=Lowered;grate.position=grateOrigin+Vector3.down*(ramp ? .115f : 0);
        grateCollider.size=new Vector2(ramp ? .14f : .55f,4.3f);rampEffector.enabled=ramp;grateCollider.usedByEffector=ramp;
        grateCollider.enabled=ramp||(trapped&&!pulled&&inside);
        status.text=done?"<color=#A7FAE3>GRATE RAMP OPEN</color>":Flag(HingeReady)&&!pulled?"<color=#F3C77A>HINGE PIN</color>\n<size=75%>E / north: pull with Millhand.</size>":pulled?"<color=#A7FAE3>HINGE RELEASED</color>":"<color=#F3C77A>THE PIPE BELOW THE ROAD</color>";
    }
    static void Set(GameObject o,bool state){if(o!=null&&o.activeSelf!=state)o.SetActive(state);}
}
