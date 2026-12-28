using TMPro;
using UnityEngine;

/// <summary>Only the explicitly authored introductory First Stack variant has
/// clearly signalled safe approach / recovery periods. The generic BossBase
/// and its original demo prefab are untouched.</summary>
[DefaultExecutionOrder(100)]
[RequireComponent(typeof(BossBase))]
public sealed class FirstStackCaptainRules : MonoBehaviour
{
    [SerializeField] float swingWindup=.55f;
    BossBase boss;TextMeshPro cue;int activeDamage;BossBase.BossBehaviorState seen=(BossBase.BossBehaviorState)(-1);
    bool lastLive;
    public float VisualSwingWindup=>swingWindup;
    void Start(){if(boss!=null)FirstStackCaptainMotion.Install(boss,this);}
    public bool ContactWindowLive=>boss!=null&&IsLive(boss.CurrentState,boss.CurrentStateElapsed);
    void Awake()
    {
        boss=GetComponent<BossBase>();activeDamage=Mathf.Max(1,boss.contactDamage);boss.contactDamage=0;
        var obj=new GameObject("Captain readable attack cue");obj.transform.SetParent(transform,false);
        cue=obj.AddComponent<TextMeshPro>();
        var font=Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if(font!=null)cue.font=font;
        var outline=Resources.Load<Material>("Fonts & Materials/LiberationSans SDF - Outline");if(outline!=null)cue.fontSharedMaterial=outline;
        cue.fontSize=2.65f;cue.alignment=TextAlignmentOptions.Center;cue.rectTransform.sizeDelta=new Vector2(8,1.2f);
        var renderer=cue.GetComponent<MeshRenderer>();renderer.sortingLayerName="Foreground";renderer.sortingOrder=15;
    }
    bool IsLive(BossBase.BossBehaviorState s,float elapsed)=>s==BossBase.BossBehaviorState.GroundCharge||s==BossBase.BossBehaviorState.JumpAttack||
        (s==BossBase.BossBehaviorState.Attack&&elapsed>=swingWindup);
    void FixedUpdate()=>UpdateContact();
    void UpdateContact(){if(boss!=null)boss.contactDamage=ContactWindowLive?activeDamage:0;}
    void LateUpdate()
    {
        if(boss==null||cue==null)return;UpdateContact();
        var state=boss.CurrentState;bool live=ContactWindowLive;
        // EnemyBase mirrors its root transform; keep world text unmirrored.
        var scale=transform.lossyScale;cue.transform.localScale=new Vector3(Mathf.Abs(scale.x)>.01f?1f/scale.x:1,Mathf.Abs(scale.y)>.01f?1f/scale.y:1,1);
        cue.transform.position=transform.position+Vector3.up*3.1f;
        if(state==seen&&live==lastLive)return;seen=state;lastLive=live;
        cue.enabled=state!=BossBase.BossBehaviorState.Dead&&state!=BossBase.BossBehaviorState.Inactive;
        cue.text=state==BossBase.BossBehaviorState.Recovery?"OPEN / STRIKE":state==BossBase.BossBehaviorState.Attack?(live?"SWING!":"WIND-UP"):
                 state==BossBase.BossBehaviorState.JumpAttack?"LEAP!":state==BossBase.BossBehaviorState.GroundCharge?"CHARGE!":"WATCH";
        cue.color=state==BossBase.BossBehaviorState.Recovery?new Color(.47f,.93f,.82f):live?new Color(1f,.42f,.24f):new Color(1,.82f,.49f);
    }
}
