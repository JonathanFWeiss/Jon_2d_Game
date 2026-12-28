using System;
using TMPro;
using UnityEngine;

/// <summary>Strict Draft 3 source 11/12/G4 visit controller.
/// Scene authoring supplies the actual existing Agnes body, safe service-span
/// collider and Millhand switch; this does not create or move unrelated terrain.</summary>
public sealed class Draft3AgnesLaterVisit : MonoBehaviour
{
    public const string EveningTrack="agnes-evening-out",HobTrack="agnes-thursday-hob",
        ReturnTrack="agnes-thursday-return",FrontTrack="agnes-front-of-house",CriticTrack="agnes-critic";
    public const string Discussed="agnes-evening-plans-heard",SpanDown="agnes-service-span-down",
        Hired="agnes-hob-relief-hired",Returned="agnes-returned-from-pictures",FrontDone="agnes-front-of-house-complete";
    public const string ShortcutPermit="AgnesServiceSpanPass";
    const string SourceTen="conversation:agnes-far-bank:agnes-first-crossing:complete";
    [Header("Authored strict optional story actors")]
    [SerializeField] GameObject originalBridgeBody,originalBridgeLabel,originalNearTalk,originalFarTalk,eveningActor,hobActor,returnedActor,frontActor,criticActor,criticPip,paperHat;
    [SerializeField] MillhandPullSwitch serviceCounterweight;
    [SerializeField] Transform serviceSpan;
    [SerializeField] BoxCollider2D spanCollider;
    [SerializeField] TextMeshPro shortcutStatus,counterweightPrompt;
    [SerializeField] GameObject shortcutEntrance;
    [SerializeField] Transform bridgeDepartureTarget;
    private bool strict,eligibleAtArrival,hadHobAtArrival,hadReturnAtArrival,hadFrontAtArrival,hadCriticAtArrival;
    private bool departurePlaying;
    private Vector3 originalBodyPosition;
    private float departureT;
    public bool PhysicalSpanDown=>serviceCounterweight!=null&&serviceCounterweight.MotionComplete&&spanCollider!=null&&spanCollider.enabled&&spanCollider.gameObject.activeInHierarchy;
    public static bool BothBossesEarned=>PlayerData.HasCompletedGauntlet(new[]{ArchiveStackerBoss.CompletionKey})&&
        PlayerData.HasCompletedGauntlet(new[]{PancakeKingFlight.CompletionKey})&&
        PlayerData.HasInventoryItem(MarginLensPickup.ItemName)&&PlayerData.HasInventoryItem(PlayerData.SecondWindItemName);
    public static bool EveningEligible=>Draft3StoryRoute.Enabled&&PlayerData.HasTriggeredDiscoverableVisibility(SourceTen)&&
        BothBossesEarned&&PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName);
    static bool Flag(string f)=>PlayerData.HasTriggeredDiscoverableVisibility(f);
    static void Show(GameObject g,bool on){if(g!=null&&g.activeSelf!=on)g.SetActive(on);}
    void Start()
    {
        strict=Draft3StoryRoute.Enabled;
        if(originalBridgeBody!=null)originalBodyPosition=originalBridgeBody.transform.position;
        eligibleAtArrival=EveningEligible;
        hadHobAtArrival=Flag(Hired);hadReturnAtArrival=Flag(Returned);hadFrontAtArrival=Flag(FrontDone);hadCriticAtArrival=Flag("conversation:agnes-critic:gazette-letter:complete")&&Flag("conversation:agnes-critic:gazette-column:complete");
        if(serviceSpan==null||spanCollider==null||serviceCounterweight==null||originalBridgeBody==null||bridgeDepartureTarget==null)
        {
            Debug.LogError("Draft3 Agnes late visit requires authored physical service span, counterweight and departure styling.",this);enabled=false;return;
        }
        if(!strict){HideLate();return;}
        if(eligibleAtArrival||Flag(SpanDown))HideObsoleteStarterHints();
        Refresh();
    }
    void HideObsoleteStarterHints()
    {
        // Four exact authored noninteractive starter labels only.
        // Real E/Y doorway prompt, map, terrain, collision and early tutorial unchanged.
        foreach(string name in new[]{"Arrival sign","Garrison doorway sign","Jump sign","Combat sign"})
        {
            var go=GameObject.Find(name);
            if(go!=null&&go.scene==gameObject.scene&&go.GetComponent<TextMeshPro>() is TextMeshPro hint)hint.enabled=false;
        }
    }
    void HideLate()
    {
        Show(eveningActor,false);Show(hobActor,false);Show(returnedActor,false);Show(frontActor,false);Show(criticActor,false);Show(criticPip,false);
        Show(serviceCounterweight!=null?serviceCounterweight.gameObject:null,false);Show(shortcutStatus!=null?shortcutStatus.gameObject:null,false);Show(counterweightPrompt!=null?counterweightPrompt.gameObject:null,false);Show(shortcutEntrance,false);Show(paperHat,false);Show(serviceSpan!=null?serviceSpan.gameObject:null,false);
    }
    void Refresh()
    {
        bool down=Flag(SpanDown);
        // Snapshot at scene entry ensures Hob and Agnes's return never collapse into one visit.
        bool onLeave=down&&!hadHobAtArrival;
        bool returning=down&&hadHobAtArrival&&!hadReturnAtArrival;
        bool front=down&&hadReturnAtArrival&&!hadFrontAtArrival;
        bool critic=down&&hadFrontAtArrival;
        Show(originalBridgeBody,!onLeave||departurePlaying);
        Show(originalBridgeLabel,!onLeave);
        Show(originalNearTalk,!eligibleAtArrival&&!down);Show(originalFarTalk,!eligibleAtArrival&&!down);
        Show(paperHat,down&&hadHobAtArrival);Show(serviceSpan.gameObject,eligibleAtArrival||down);
        Show(eveningActor,eligibleAtArrival&&!down&&!Flag(Discussed));
        Show(serviceCounterweight.gameObject,eligibleAtArrival&&(Flag(Discussed)||down));
        Show(counterweightPrompt!=null?counterweightPrompt.gameObject:null,eligibleAtArrival&&Flag(Discussed)&&!down);
        Show(shortcutStatus!=null?shortcutStatus.gameObject:null,eligibleAtArrival||down);
        Show(hobActor,onLeave&&!departurePlaying);
        Show(returnedActor,returning);
        Show(frontActor,front);Show(criticActor,critic);Show(criticPip,critic&&hadCriticAtArrival);
        // Door itself must also use normal ExportDiversion inventory gate and route policy.
        Show(shortcutEntrance,down&&!departurePlaying);
        if(shortcutStatus!=null)shortcutStatus.text=down?
            (PlayerData.HasInventoryItem(ExportRescueBank.DiversionItem)?"<color=#A0E2BA>OLD SERVICE SPAN</color>\nE / north: Final district":"<color=#F3C77A>OLD SERVICE SPAN</color>\nFinal district diversion required"):
            "<color=#F3C77A>OLD SERVICE SPAN</color>\nAgnes still on duty";
    }
    void Update()
    {
        if(!strict||Time.timeScale<=0||PlayerData.HP<=0)return;
        // The actual Millhand switch drives the physical authored bridge.
        // Never mark departure solely from the dialogue or the initial button press.
        if(!Flag(SpanDown)&&eligibleAtArrival&&Flag(Discussed)&&PhysicalSpanDown)
        {
            if(PlayerData.MarkDiscoverableVisibilityTriggered(SpanDown))
            {
                PlayerData.TryGrantUniqueInventoryItem(ShortcutPermit);
                departurePlaying=true;departureT=0;Debug.Log("Agnes: actual Millhand-lowered service span complete.");
            }
        }
        if(departurePlaying&&originalBridgeBody!=null)
        {
            departureT+=Time.deltaTime;
            originalBridgeBody.transform.position=Vector3.Lerp(originalBodyPosition,bridgeDepartureTarget.position,Mathf.SmoothStep(0,1,Mathf.Clamp01(departureT/1.65f)));
            if(departureT>=1.65f){departurePlaying=false;originalBridgeBody.transform.position=originalBodyPosition;Debug.Log("Agnes visibly leaves for Thursday; Hob takes duty.");}
        }
        Refresh();
    }
}
