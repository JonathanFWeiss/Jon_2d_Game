using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>Original stationary factory guardian. Clearly telegraphed steam
/// lanes alternate with a generous vulnerable venting window.</summary>
public sealed class PressureRegulator : EnemyBase
{
    public const string OverrideItemName = "PumpOverride";
    public const string CompletionKey = "syrupworks-pressure-regulator";
    public enum EncounterStage { Awaiting, Warning, Steam, Venting, Defeated }

    [Header("Arena")]
    [SerializeField] private GameObject[] arenaGates;
    [SerializeField] private GameObject completionReward;
    [SerializeField] private float leftLimit = -66f;
    [SerializeField] private float rightLimit = -34f;
    [SerializeField] private float floorY = 1f;
    [SerializeField] private float ceilingY = 11.5f;
    [SerializeField] private float warningDuration = 1.15f;
    [SerializeField] private float steamDuration = .65f;
    [SerializeField] private float ventingDuration = 2.15f;

    private const float JetWidth = 3.1f;
    private readonly List<float> warningCenters = new List<float>();
    private readonly List<GameObject> jetVisuals = new List<GameObject>();
    private static Sprite solidSprite;
    private JonCharacterController player;
    private SpriteRenderer artRenderer;
    private Color originalColor;
    private Vector3 originalArtScale, originalArtPosition;
    private int initialHealth;
    private int attackIndex;
    private float stageEnds;
    private bool jetHit;
    private VisualElement bossHud, healthFill;
    private Label stateLabel, healthLabel;
    public EncounterStage Stage { get; private set; }
    public bool IsEnraged => hp <= initialHealth * .5f;
    public int InitialHealth => initialHealth;
    public float VisualStageRemaining => Mathf.Max(0f,stageEnds-Time.time);
    public IReadOnlyList<float> WarningCenters => warningCenters;

    protected override void Awake()
    {
        base.Awake();RegionalAttackArt.Warm(RegionalAttackArt.Kind.Steam);
        initialHealth=Mathf.Max(1,hp);
        artRenderer=GetComponentInChildren<SpriteRenderer>();
        originalColor=artRenderer!=null?artRenderer.color:Color.white;
        if(artRenderer!=null){originalArtScale=artRenderer.transform.localScale;originalArtPosition=artRenderer.transform.localPosition;}
        Stage=EncounterStage.Awaiting;
        RegulatorMachineMotion.Install(this,artRenderer);
        rb2d.bodyType=RigidbodyType2D.Kinematic;
        rb2d.linearVelocity=Vector2.zero;
        if(completionReward!=null)completionReward.SetActive(false);
        if(PlayerData.HasInventoryItem(OverrideItemName)||PlayerData.HasCompletedGauntlet(new[]{CompletionKey}))
        {
            Stage=EncounterStage.Defeated;
            SetGates(false);
            if(completionReward!=null)completionReward.SetActive(true);
            gameObject.SetActive(false);
        }
    }

    private void OnEnable() => PlayerData.PlayerDied += ResetAfterDeath;
    protected override void OnDisable()
    {
        PlayerData.PlayerDied-=ResetAfterDeath;
        ClearJets();
        HideHud();
        base.OnDisable();
    }

    protected override void FixedUpdate() { } // grounded stationary machine
    protected override void Update()
    {
        base.Update();
        if(isDead||Stage==EncounterStage.Defeated||Time.timeScale<=0||PlayerData.HP<=0)return;
        if(player==null)player=FindAnyObjectByType<JonCharacterController>();
        if(player==null)return;
        if(Stage==EncounterStage.Awaiting)
        {
            if(player.transform.position.x>leftLimit+2.5f&&player.transform.position.x<rightLimit-2.5f)
            {
                SetGates(true);ShowHud();BeginWarning();
            }
            return;
        }
        if(Stage==EncounterStage.Steam)TrySteamHit();
        if(Time.time>=stageEnds)
        {
            switch(Stage)
            {
                case EncounterStage.Warning: BeginSteam();break;
                case EncounterStage.Steam: BeginVenting();break;
                case EncounterStage.Venting: BeginWarning();break;
            }
        }
        RefreshHud();
        AnimatePressure();
    }

    private void AnimatePressure()
    {
        if(artRenderer==null)return;
        float amplitude=Stage==EncounterStage.Warning?.027f:Stage==EncounterStage.Steam?.012f:.008f;
        float pulse=Mathf.Sin(Time.time*(IsEnraged?10f:6f))*amplitude;
        Vector3 scale=originalArtScale;
        scale.x*=1f-pulse*.35f;scale.y*=1f+pulse;
        artRenderer.transform.localScale=scale;
        artRenderer.transform.localPosition=originalArtPosition+Vector3.up*(artRenderer.sprite.bounds.extents.y*(scale.y-originalArtScale.y));
    }
    public override void TakeDamage(int amount)
    {
        if(Stage!=EncounterStage.Venting||amount<=0||isDead)return;
        base.TakeDamage(amount);
        RefreshHud();
    }
    protected override void TryDamagePlayer(GameObject hitObject)
    {
        if(Stage==EncounterStage.Warning||Stage==EncounterStage.Steam)
            base.TryDamagePlayer(hitObject);
    }

    private void BeginWarning()
    {
        ClearJets();
        Stage=EncounterStage.Warning;
        attackIndex++;
        float target=Mathf.Clamp(player.transform.position.x,leftLimit+JetWidth,rightLimit-JetWidth);
        warningCenters.Add(target);
        if(IsEnraged)
        {
            // A second lane is separated by at least six units, always leaving escape space.
            float secondary=Mathf.Clamp(target+(target<transform.position.x?8f:-8f),leftLimit+JetWidth,rightLimit-JetWidth);
            if(Mathf.Abs(secondary-target)>6f)warningCenters.Add(secondary);
        }
        foreach(float x in warningCenters)CreateJet(x);
        SetJetColor(false);
        if(artRenderer!=null)artRenderer.color=originalColor*new Color(1f,.76f,.47f,1);
        stageEnds=Time.time+Mathf.Max(.75f,warningDuration-(IsEnraged?.22f:0));
    }

    private void BeginSteam()
    {
        Stage=EncounterStage.Steam;jetHit=false;SetJetColor(true);
        stageEnds=Time.time+steamDuration;
        TrySteamHit();
    }

    private void BeginVenting()
    {
        ClearJets();
        Stage=EncounterStage.Venting;
        if(artRenderer!=null)artRenderer.color=originalColor*new Color(.67f,1f,.85f,1);
        stageEnds=Time.time+Mathf.Max(1.55f,ventingDuration-(IsEnraged?.25f:0));
    }

    private void TrySteamHit()
    {
        if(jetHit||player==null||PlayerData.HP<=0)return;
        Vector3 p=player.transform.position;
        if(p.y<floorY-.5f||p.y>ceilingY+.5f)return;
        foreach(float center in warningCenters)
        {
            if(Mathf.Abs(p.x-center)>JetWidth*.5f+.28f)continue;
            int before=PlayerData.HP;
            PlayerData.RemoveHP(1);
            if(PlayerData.LastCombatHitShielded)jetHit=true;
            else if(PlayerData.HP<before)
            {
                jetHit=true;
                Rigidbody2D body=player.GetComponent<Rigidbody2D>();
                if(body!=null)body.AddForce(new Vector2(p.x>=center?4f:-4f,3f),ForceMode2D.Impulse);
                Debug.Log("Regulator steam hit traveler.");
            }
            break;
        }
    }

    private void CreateJet(float x)
    {
        if(solidSprite==null)
            solidSprite=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),
                new Vector2(.5f,.5f),Texture2D.whiteTexture.width);
        GameObject jet=new GameObject("Pressure warning lane");
        jet.transform.SetParent(transform,true);
        float height=ceilingY-floorY;
        jet.transform.position=new Vector3(x,floorY+height*.5f,0);
        var column=jet.AddComponent<SpriteRenderer>();
        column.sprite=solidSprite;column.sortingLayerName="Foreground";column.sortingOrder=3;
        jet.transform.localScale=new Vector3(JetWidth/solidSprite.bounds.size.x,height/solidSprite.bounds.size.y,1);
        GameObject mark=new GameObject("Steam floor warning");
        mark.transform.SetParent(jet.transform,false);
        mark.transform.localPosition=new Vector3(0,-.46f,0);
        mark.transform.localScale=new Vector3(1,.055f,1);
        var marker=mark.AddComponent<SpriteRenderer>();marker.sprite=solidSprite;marker.sortingLayerName="Foreground";marker.sortingOrder=4;
        for(int i=0;i<3;i++)
        {
            GameObject streak=new GameObject("Steam streak");streak.transform.SetParent(jet.transform,false);
            streak.transform.localPosition=new Vector3((i-1)*.26f,.02f,0);
            streak.transform.localScale=new Vector3(i==1?.17f:.10f,.92f,1);
            var streakRenderer=streak.AddComponent<SpriteRenderer>();streakRenderer.sprite=solidSprite;
            streakRenderer.sortingLayerName="Foreground";streakRenderer.sortingOrder=4;
        }
        jetVisuals.Add(jet);
    }

    private void SetJetColor(bool active)
    {
        foreach(GameObject jet in jetVisuals)
        {
            if(jet==null)continue;
            jet.GetComponent<SpriteRenderer>().color=active?new Color(1f,.83f,.45f,.16f):new Color(1f,.60f,.19f,.20f);
            jet.transform.GetChild(0).GetComponent<SpriteRenderer>().color=active?Color.white:new Color(1f,.63f,.19f,1);
            for(int i=1;i<jet.transform.childCount;i++)jet.transform.GetChild(i).GetComponent<SpriteRenderer>().color=active?new Color(1f,.93f,.68f,.12f):new Color(1f,.63f,.19f,.08f);
            if(active&&jet.GetComponentInChildren<RegionalAttackArt>()==null)RegionalAttackArt.Attach(jet.transform,RegionalAttackArt.Kind.Steam,Vector3.one,Vector3.zero,5,18);
        }
    }

    private void ClearJets()
    {
        foreach(GameObject visual in jetVisuals)if(visual!=null){visual.SetActive(false);Destroy(visual);}
        jetVisuals.Clear();warningCenters.Clear();
    }

    private void SetGates(bool closed)
    {
        if(arenaGates==null)return;
        foreach(GameObject gate in arenaGates)if(gate!=null)gate.SetActive(closed);
    }

    private void ResetAfterDeath()
    {
        if(Stage==EncounterStage.Defeated||isDead)return;
        Stage=EncounterStage.Awaiting;hp=initialHealth;attackIndex=0;jetHit=false;
        ClearJets();SetGates(false);HideHud();
        if(artRenderer!=null){artRenderer.color=originalColor;artRenderer.transform.localScale=originalArtScale;artRenderer.transform.localPosition=originalArtPosition;}
    }

    protected override void Die()
    {
        if(isDead)return;
        Stage=EncounterStage.Defeated;
        ClearJets();SetGates(false);HideHud();
        PlayerData.TryGrantUniqueInventoryItem(OverrideItemName);
        PlayerData.MarkGauntletCompleted(new[]{CompletionKey});
        if(completionReward!=null)completionReward.SetActive(true);
        Debug.Log("Pressure Regulator defeated: pump override recovered.");
        base.Die();
    }

    private void ShowHud()
    {
        HideHud();
        var doc=FindAnyObjectByType<UIDocument>();
        if(doc==null||doc.rootVisualElement==null)return;
        bossHud=new VisualElement{name="PressureRegulatorHud",pickingMode=PickingMode.Ignore};
        bossHud.style.position=Position.Absolute;bossHud.style.top=22;
        bossHud.style.left=Length.Percent(29);bossHud.style.right=Length.Percent(29);
        bossHud.style.alignItems=Align.Center;bossHud.style.paddingTop=7;bossHud.style.paddingBottom=9;
        bossHud.style.backgroundColor=new Color(.03f,.04f,.035f,.85f);
        var title=StoryJournalOverlay.Text("PRESSURE REGULATOR",20,new Color(.96f,.81f,.54f),true);
        bossHud.Add(title);
        var bar=new VisualElement{pickingMode=PickingMode.Ignore};
        bar.style.width=Length.Percent(90);bar.style.height=10;bar.style.backgroundColor=new Color(.20f,.18f,.15f);
        healthFill=new VisualElement{pickingMode=PickingMode.Ignore};healthFill.style.height=Length.Percent(100);
        healthFill.style.backgroundColor=new Color(.85f,.48f,.25f);bar.Add(healthFill);bossHud.Add(bar);
        healthLabel=StoryJournalOverlay.Text("",13,new Color(.77f,.83f,.79f));bossHud.Add(healthLabel);
        stateLabel=StoryJournalOverlay.Text("",15,new Color(.97f,.77f,.40f),true);bossHud.Add(stateLabel);
        doc.rootVisualElement.Add(bossHud);RefreshHud();
    }

    private void RefreshHud()
    {
        if(healthFill==null||healthLabel==null||stateLabel==null)return;
        healthFill.style.width=Length.Percent(100f*Mathf.Clamp01(hp/(float)initialHealth));
        healthLabel.text=$"{Mathf.Max(0,hp)} / {initialHealth}"+(IsEnraged?"  |  HIGH PRESSURE":"");
        stateLabel.text=Stage==EncounterStage.Venting?"VENTING — STRIKE":Stage==EncounterStage.Steam?"STEAM RELEASE":"ARMORED — MOVE OUT OF THE MARKED LANES";
        stateLabel.style.color=Stage==EncounterStage.Venting?new Color(.62f,1f,.79f):new Color(.98f,.72f,.38f);
    }

    private void HideHud()
    {
        bossHud?.RemoveFromHierarchy();bossHud=null;healthFill=null;healthLabel=null;stateLabel=null;
    }
}

