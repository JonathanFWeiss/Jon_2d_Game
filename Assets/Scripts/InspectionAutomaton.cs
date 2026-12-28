using UnityEngine;

/// <summary>Small armored factory inspector. Its scanner winds up and flashes,
/// then the inspection hatch opens for a short real sword-damage window.</summary>
public sealed class InspectionAutomaton : EnemyBase
{
    public enum InspectionStage { Waiting, Warning, Pulse, Exposed }
    public InspectionStage Stage{get;private set;}
    private float deadline;
    private bool hit;
    private JonCharacterController player;
    private SpriteRenderer armor;private RegionalAttackArt pulseArt;
    private Color normal=new Color(.62f,.82f,.86f);
    protected override void Awake()
    {
        base.Awake();RegionalAttackArt.Warm(RegionalAttackArt.Kind.Scanner);rb2d.bodyType=RigidbodyType2D.Kinematic;contactDamage=0;
        armor=GetComponentInChildren<SpriteRenderer>();if(armor!=null)normal=armor.color;Stage=InspectionStage.Waiting;WarriorInspectorMotion.Install(this,armor);CacheHitFlashRenderers();
    }
    protected override void FixedUpdate(){}
    protected override void Update()
    {
        base.Update();if(isDead||Time.timeScale<=0||PlayerData.HP<=0)return;
        if(player==null)player=FindAnyObjectByType<JonCharacterController>();if(player==null)return;
        Vector2 d=player.transform.position-transform.position;
        if(Stage==InspectionStage.Waiting)
        {
            if(Mathf.Abs(d.x)<5.2f&&Mathf.Abs(d.y)<3.2f){Stage=InspectionStage.Warning;deadline=Time.time+1.0f;}
            SetColor(normal);return;
        }
        if(Stage==InspectionStage.Warning){SetColor(Color.Lerp(new Color(.9f,.45f,.17f),Color.white,.3f+.3f*Mathf.Sin(Time.time*16f)));if(Time.time>=deadline){Stage=InspectionStage.Pulse;hit=false;deadline=Time.time+.48f;var scale=transform.lossyScale; pulseArt=RegionalAttackArt.Attach(transform,RegionalAttackArt.Kind.Scanner,new Vector3(4.4f/Mathf.Max(.01f,Mathf.Abs(scale.x)),4.4f/Mathf.Max(.01f,Mathf.Abs(scale.y)),1),Vector3.zero,6,18);}}
        else if(Stage==InspectionStage.Pulse)
        {
            SetColor(new Color(1f,.32f,.12f));
            if(!hit&&Mathf.Abs(d.x)<2.2f&&Mathf.Abs(d.y)<2.2f)
            {
                int before=PlayerData.HP;PlayerData.RemoveHP(1);if(PlayerData.HP<before||PlayerData.LastCombatHitShielded)hit=true;
            }
            if(Time.time>=deadline){Stage=InspectionStage.Exposed;deadline=Time.time+2.35f;ClearPulseArt();}
        }
        else{SetColor(new Color(.76f,1f,.86f));if(Time.time>=deadline){Stage=InspectionStage.Waiting;}}
    }
    private void ClearPulseArt(){if(pulseArt!=null){pulseArt.gameObject.SetActive(false);Destroy(pulseArt.gameObject);}pulseArt=null;}
    protected override void OnDisable(){ClearPulseArt();base.OnDisable();}
    private void SetColor(Color color){if(armor!=null)armor.color=color;}
    public override void TakeDamage(int amount)
    {
        if(Stage!=InspectionStage.Exposed||isDead)return;
        base.TakeDamage(amount);
    }
}
