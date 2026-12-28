using UnityEngine;

/// <summary>The original duel and watch exchange are separate interactions.
/// The actual yielded captain remains where the last landing occurred. His
/// original watch appears nearby only after the source yield conversation;
/// the two actual choice flags and final completion control later visibility.
/// No damage, player motion, rewards or automatic conversation advancement.</summary>
public sealed class BrindleRoofWatchState:MonoBehaviour
{
    public const string YieldHeard="brindle-roof-yield-heard",Returned="brindle-watch-returned",Courtesy="brindle-watch-courtesy",Copy="brindle-watch-copy";
    public BrindleDropCaptain captain;
    public GameObject watchProp,watchConversation;
    float departure;
    bool initialized;
    public bool ReturnedWatch=>PlayerData.HasTriggeredDiscoverableVisibility(Returned);
    public bool WatchAvailable=>captain!=null&&captain.Completed&&PlayerData.HasTriggeredDiscoverableVisibility(YieldHeard)&&(!Draft3StoryRoute.Enabled||PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Wrapper))&&!ReturnedWatch;
    void Start(){if(captain==null||watchProp==null||watchConversation==null){Debug.LogError("Brindle watch requires yielded actor and separate prop/interact root.");enabled=false;return;}departure=ReturnedWatch?1:0;initialized=true;Refresh();}
    void Update(){if(!initialized||Time.timeScale<=0)return;if(ReturnedWatch)departure=Mathf.MoveTowards(departure,1,Time.deltaTime/.6f);Refresh();}
    void Refresh()
    {
        bool available=WatchAvailable,done=ReturnedWatch;
        if(watchProp.activeSelf!=available)watchProp.SetActive(available);if(watchConversation.activeSelf!=available)watchConversation.SetActive(available);
        if(available)
        {
            float x=Draft3StoryRoute.Enabled?-20.7f:Mathf.Clamp(captain.transform.position.x+2f,captain.left+1.5f,captain.right-1.5f);
            if(Draft3StoryRoute.Enabled&&watchConversation.GetComponent<Draft3WatchStaging>()==null)watchConversation.AddComponent<Draft3WatchStaging>().state=this;
            watchProp.transform.position=new Vector3(x,captain.floorTop+.55f,watchProp.transform.position.z);
            watchConversation.transform.position=new Vector3(x,captain.floorTop+1.74f,watchConversation.transform.position.z);
        }
        if(captain.Completed&&PlayerData.HasTriggeredDiscoverableVisibility(YieldHeard)&&captain.conversationRoot!=null&&captain.conversationRoot.activeSelf)captain.conversationRoot.SetActive(false);
        if(captain.Completed&&captain.fightLabel!=null&&(available||done||(Draft3StoryRoute.Enabled&&PlayerData.HasTriggeredDiscoverableVisibility(YieldHeard)))&&captain.fightLabel.gameObject.activeSelf)captain.fightLabel.gameObject.SetActive(false);
        if(Draft3StoryRoute.Enabled&&captain.Completed&&!done&&captain.art!=null&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Glove))
        {var c=captain.art.color;c.a=0;captain.art.color=c;}
        if(done&&captain.art!=null){var color=captain.art.color;color.a=Draft3StoryRoute.Enabled?0:1-departure;captain.art.color=color;if(departure>=1f)captain.art.enabled=false;}
    }
}


