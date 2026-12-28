using UnityEngine;

/// <summary>A later optional Quiet Acre story encounter. All props are
/// visual only: an actual completed conversation rights and lowers the cart,
/// and the stable story state restores the exposed ring on reload.</summary>
public sealed class CleanPlateScene : MonoBehaviour
{
    public const string PipComplete="conversation:pip-quiet-acre:the-quiet-acre:complete",CompleteFlag="clean-plate-road-seen";
    public GameObject collectorActor,cart,ring;
    public PersistentConversation conversation;
    public float rightingSeconds=.7f,loweringSeconds=1.8f,lowerDistance=4.2f;
    Vector3 cartPosition;
    Quaternion tippedRotation,uprightRotation;
    float righting,lowering;
    bool initialized,seen;
    public bool Eligible=>PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName)&&PlayerData.HasTriggeredDiscoverableVisibility(PipComplete)&&(!Draft3StoryRoute.Enabled||PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Watch));
    public bool Completed=>PlayerData.HasTriggeredDiscoverableVisibility(CompleteFlag);
    public bool RingExposed=>ring!=null&&ring.activeSelf;
    public float LoweringProgress=>lowering;
    void Start()
    {
        if(collectorActor==null||cart==null||ring==null||conversation==null||rightingSeconds<=0||loweringSeconds<=0){Debug.LogError("Clean Plate requires distinct story props.");enabled=false;return;}
        cartPosition=cart.transform.localPosition;tippedRotation=cart.transform.localRotation;uprightRotation=Quaternion.identity;
        seen=Completed;righting=lowering=seen?1:0;initialized=true;Present();
    }
    void Update()
    {
        if(!initialized||Time.timeScale<=0)return;
        if(!Completed){seen=false;lowering=0;righting=Mathf.MoveTowards(righting,conversation.ActiveLineId=="09"||conversation.ActiveLineId=="10"?1:0,Time.deltaTime/rightingSeconds);}
        else
        {
            if(!seen){seen=true;righting=Mathf.Max(righting,.1f);}
            righting=Mathf.MoveTowards(righting,1,Time.deltaTime/rightingSeconds);
            if(righting>=.9999f)lowering=Mathf.MoveTowards(lowering,1,Time.deltaTime/loweringSeconds);
        }
        Present();
    }
    void Present()
    {
        bool complete=Completed,available=Eligible;
        // On repeat visits before prerequisites, the safe lower field remains unchanged.
        Set(collectorActor,available&&!complete);
        if(Draft3StoryRoute.Enabled&&available&&!complete&&collectorActor.GetComponent<Draft3CollectorStaging>()==null)collectorActor.AddComponent<Draft3CollectorStaging>().scene=this;
        Set(cart,(available||complete)&&lowering<.9999f);
        cart.transform.localRotation=Quaternion.Slerp(tippedRotation,uprightRotation,righting);
        cart.transform.localPosition=cartPosition+Vector3.down*(lowerDistance*Mathf.SmoothStep(0,1,lowering));
        Set(ring,complete&&lowering>=.9999f);
    }
    static void Set(GameObject o,bool state){if(o.activeSelf!=state)o.SetActive(state);}
}


