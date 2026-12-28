using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>The ancient culture protects a disused passage. Its three distinct
/// phases are a held coil, moving ground pulses, and an exposed core. Pulses
/// propagate outward; they never track the player after leaving the keeper.</summary>
public sealed class SourdoughKeeper : EnemyBase
{
    public const string CompletionKey="yeast-sourdough-keeper";
    public const string PassageItem="YeastVaultPassage";
    public enum KeeperStage { Awaiting, Coil, Spread, Recover, Defeated }
    public GameObject[] arenaGates;
    public float leftLimit=-44f,rightLimit=-8f,floorY=1f;
    public float warningSeconds=1.35f,pulseSpeed=9.7f,recoverySeconds=4.5f;
    public KeeperStage Stage{get;private set;}
    public bool IsEnraged=>hp<=initialHealth*.5f;
    public int InitialHealth=>initialHealth;
    public int PulsesLaunched{get;private set;}
    public int ActiveWaveCount=>waves.Count;
    public float StageRemaining=>Mathf.Max(0,deadline-Time.time);
    private sealed class Wave
    {
        public GameObject obj;
        public float direction;
        public bool hit;
    }
    private readonly List<Wave> waves=new List<Wave>();
    private int initialHealth,pairsRemaining;
    private float deadline,nextPulse;
    private SpriteRenderer art;
    private Vector3 baseScale;
    private Color baseColor;
    private JonCharacterController hero;
    private static Sprite pixel;
    private VisualElement hud,fill;
    private Label stateLabel,healthLabel;

    protected override void Awake()
    {
        base.Awake();ThemedBossAttackArt.First(ThemedBossAttackArt.Kind.CultureWave);initialHealth=Mathf.Max(1,hp);rb2d.bodyType=RigidbodyType2D.Kinematic;rb2d.linearVelocity=Vector2.zero;
        contactDamage=0;art=GetComponentInChildren<SpriteRenderer>();if(art!=null){baseScale=art.transform.localScale;baseColor=art.color;}
        RegionalBossBodyMotion.Install(this,art,RegionalBossBodyMotion.Kind.Keeper);
        Stage=KeeperStage.Awaiting;SetGates(false);
        if(PlayerData.HasInventoryItem(PassageItem)||PlayerData.HasCompletedGauntlet(new[]{CompletionKey}))
        {
            PlayerData.TryGrantUniqueInventoryItem(PassageItem);Stage=KeeperStage.Defeated;gameObject.SetActive(false);
        }
    }
    private void OnEnable()=>PlayerData.PlayerDied+=ResetAfterDeath;
    protected override void OnDisable(){PlayerData.PlayerDied-=ResetAfterDeath;ClearWaves();HideHud();base.OnDisable();}
    protected override void FixedUpdate(){}
    protected override void TryDamagePlayer(GameObject hitObject){}
    public override void TakeDamage(int amount)
    {
        if(Stage!=KeeperStage.Recover||isDead||amount<=0)return;
        base.TakeDamage(amount);RefreshHud();
    }
    protected override void Update()
    {
        base.Update();if(isDead||Stage==KeeperStage.Defeated||PlayerData.HP<=0||Time.timeScale<=0)return;
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();if(hero==null)return;
        if(Stage==KeeperStage.Awaiting)
        {
            var p=hero.transform.position;
            if(p.x>leftLimit+2.0f&&p.x<rightLimit-2.0f&&p.y<floorY+4f)
            {SetGates(true);ShowHud();BeginCoil();}
            return;
        }
        if(Stage==KeeperStage.Coil)
        {
            float p=1-Mathf.Clamp01(StageRemaining/Mathf.Max(.1f,warningSeconds));
            Appearance(1+.06f*p,1-.07f*p,Color.Lerp(baseColor,new Color(1,.6f,.23f),p));
            if(Time.time>=deadline){Stage=KeeperStage.Spread;LaunchPair();nextPulse=Time.time+1.05f;}
        }
        else if(Stage==KeeperStage.Spread)
        {
            if(pairsRemaining>0&&Time.time>=nextPulse){LaunchPair();nextPulse=Time.time+1.05f;}
            MoveWaves();
            if(Stage!=KeeperStage.Spread)return; // an actual fatal pulse may have reset the arena
            if(pairsRemaining==0&&waves.Count==0){Stage=KeeperStage.Recover;deadline=Time.time+recoverySeconds;Appearance(.97f,.94f,new Color(.68f,1,.83f));}
        }
        else if(Stage==KeeperStage.Recover&&Time.time>=deadline)BeginCoil();
        RefreshHud();
    }
    private void BeginCoil()
    {
        ClearWaves();Stage=KeeperStage.Coil;pairsRemaining=IsEnraged?2:1;PulsesLaunched=0;
        deadline=Time.time+warningSeconds;Appearance(1,1,baseColor);
    }
    private void LaunchPair()
    {
        pairsRemaining--;PulsesLaunched++;Appearance(1.08f,.89f,new Color(1,.53f,.26f));
        foreach(float dir in new[]{-1f,1f})
        {
            var o=new GameObject("Moving culture pulse");o.transform.SetParent(transform,true);
            o.transform.position=new Vector3(transform.position.x+dir*3.5f,floorY,0);
            // Low, stepped crest reads as a moving ground hazard (not a static target zone).
            ThemedBossAttackArt.Attach(o,ThemedBossAttackArt.Kind.CultureWave,new Vector3(2.25f,1.55f,1),new Vector3(0,.70f,0),5,dir<0,14);
            // Active shape is the original hand-pixelated culture crest above.
            // Existing physical pulse envelope and movement are unchanged.
            
            waves.Add(new Wave{obj=o,direction=dir});
        }
    }
    private void MoveWaves()
    {
        for(int i=waves.Count-1;i>=0;i--)
        {
            var w=waves[i];var p=w.obj.transform.position;float oldX=p.x;
            p.x+=w.direction*pulseSpeed*Time.deltaTime;w.obj.transform.position=p;
            if(!w.hit&&hero!=null)
            {
                var h=hero.transform.position;
                float lo=Mathf.Min(oldX,p.x)-.95f,hi=Mathf.Max(oldX,p.x)+.95f;
                if(h.x>=lo&&h.x<=hi&&h.y>floorY-.2f&&h.y<floorY+2.35f)
                {
                    int before=PlayerData.HP;PlayerData.RemoveHP(1);
                    if(Stage!=KeeperStage.Spread)return;
                    if(PlayerData.LastCombatHitShielded)w.hit=true;else if(PlayerData.HP<before){w.hit=true;hero.GetComponent<Rigidbody2D>()?.AddForce(new Vector2(w.direction*2.9f,2.4f),ForceMode2D.Impulse);}
                }
            }
            if(p.x<leftLimit+.45f||p.x>rightLimit-.45f){w.obj.SetActive(false);Destroy(w.obj);waves.RemoveAt(i);}
        }
    }
    private static void Bar(GameObject parent,Vector3 pos,Vector2 size,Color c)
    {
        if(pixel==null)pixel=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f),Texture2D.whiteTexture.width);
        var o=new GameObject("Pulse crest");o.transform.SetParent(parent.transform,false);o.transform.localPosition=pos;o.transform.localScale=new Vector3(size.x/pixel.bounds.size.x,size.y/pixel.bounds.size.y,1);
        var sr=o.AddComponent<SpriteRenderer>();sr.sprite=pixel;sr.color=c;sr.sortingLayerName="Foreground";sr.sortingOrder=4;
    }
    private void ClearWaves(){foreach(var w in waves)if(w.obj!=null){w.obj.SetActive(false);Destroy(w.obj);}waves.Clear();}
    private void SetGates(bool closed){if(arenaGates!=null)foreach(var g in arenaGates)if(g!=null)g.SetActive(closed);}
    private void Appearance(float x,float y,Color c)
    {
        if(art==null)return;art.transform.localScale=new Vector3(baseScale.x*x,baseScale.y*y,baseScale.z);art.color=c;
    }
    private void ResetAfterDeath()
    {
        if(isDead||Stage==KeeperStage.Defeated)return;
        Stage=KeeperStage.Awaiting;hp=initialHealth;PulsesLaunched=0;ClearWaves();SetGates(false);HideHud();Appearance(1,1,baseColor);
    }
    protected override void Die()
    {
        if(isDead)return;
        Stage=KeeperStage.Defeated;ClearWaves();SetGates(false);HideHud();
        PlayerData.MarkGauntletCompleted(new[]{CompletionKey});PlayerData.TryGrantUniqueInventoryItem(PassageItem);
        Debug.Log("Sourdough Keeper defeated: ancient garrison passage opened.");base.Die();
    }
    private void ShowHud()
    {
        HideHud();var root=FindAnyObjectByType<UIDocument>()?.rootVisualElement;if(root==null)return;
        hud=new VisualElement{name="SourdoughKeeperHud",pickingMode=PickingMode.Ignore};hud.style.position=Position.Absolute;hud.style.top=22;hud.style.left=Length.Percent(29);hud.style.right=Length.Percent(29);hud.style.alignItems=Align.Center;hud.style.paddingTop=7;hud.style.paddingBottom=8;hud.style.backgroundColor=new Color(.04f,.045f,.045f,.88f);
        hud.Add(StoryJournalOverlay.Text("SOURDOUGH KEEPER",20,new Color(.94f,.78f,.48f),true));
        var rail=new VisualElement();rail.style.width=Length.Percent(83);rail.style.height=12;rail.style.backgroundColor=new Color(.17f,.14f,.09f);
        fill=new VisualElement();fill.style.height=Length.Percent(100);fill.style.backgroundColor=new Color(.75f,.52f,.28f);rail.Add(fill);hud.Add(rail);
        healthLabel=StoryJournalOverlay.Text("",14,new Color(.91f,.87f,.78f),true);stateLabel=StoryJournalOverlay.Text("",15,new Color(.91f,.84f,.68f),true);hud.Add(healthLabel);hud.Add(stateLabel);root.Add(hud);RefreshHud();
    }
    private void RefreshHud()
    {
        if(hud==null)return;fill.style.width=Length.Percent(100*Mathf.Clamp01(hp/(float)initialHealth));healthLabel.text=hp+" / "+initialHealth+(IsEnraged?"  |  DOUBLE PULSE":"");
        stateLabel.text=Stage==KeeperStage.Coil?(IsEnraged?"Coiling - two pulses incoming":"Coiling - jump over the outgoing pulse"):Stage==KeeperStage.Spread?"GROUND PULSE - jump over the moving crest":Stage==KeeperStage.Recover?"CORE EXPOSED - strike!":"";
    }
    private void HideHud(){hud?.RemoveFromHierarchy();hud=null;fill=null;healthLabel=null;stateLabel=null;}
}
