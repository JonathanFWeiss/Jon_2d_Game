using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using TMPro;

/// <summary>The three explicitly approved boss trophies. Inventory persists
/// through existing saves; timers and the cast's one-hit ward are transient.
/// Pausing, dying, loading or leaving combat cannot bank passive regeneration.</summary>
public static class BossRewardUpgrades
{
    public const string GuardBell="BossUpgrade:GuardBell",DecanterCell="BossUpgrade:DecanterCell",ReclaimerHeart="BossUpgrade:ReclaimerHeart";
    public const float HeartInterval=30f,EnergyInterval=12f;
    public sealed class Reward
    {
        public readonly string Item,Name,Effect,Scene,Victory,Passage;
        public readonly Vector3 Position;public readonly int Art;
        public Reward(string item,string name,string effect,string scene,string victory,string passage,Vector3 position,int art)
        {Item=item;Name=name;Effect=effect;Scene=scene;Victory=victory;Passage=passage;Position=position;Art=art;}
        public bool EarnedBossVictory=>PlayerData.HasCompletedGauntlet(new[]{Victory})||PlayerData.HasInventoryItem(Passage);
        public bool Owned=>PlayerData.HasInventoryItem(Item);
    }
    public static readonly IReadOnlyList<Reward> Rewards=Array.AsReadOnly(new[]{
        new Reward(GuardBell,"Guard Bell","Blocks one combat hit during healing magic","GarrisonBellFoundry",GarrisonBellwright.CompletionKey,GarrisonBellwright.PassageItem,new Vector3(-25.5f,2.74f,0),0),
        new Reward(DecanterCell,"Decanter Cell","Slowly restores energy (+1 every 12s)","SyrupworksDecantingGallery",SyrupworksDecanter.CompletionKey,SyrupworksDecanter.PassageItem,new Vector3(-27.5f,2.74f,0),1),
        new Reward(ReclaimerHeart,"Reclaimer Heart","Restores one heart every 30s without a hit","HarvestRejectFoundry",HarvestReclaimer.CompletionKey,HarvestReclaimer.PassageItem,new Vector3(-25.5f,2.74f,0),2)
    });
    static float healElapsed,energyElapsed;
    static int lastFrame=-1;
    static JonCharacterController castingHero;
    static bool guardArmed;
    static GameObject ward;
    public static float HealingProgress=>healElapsed;
    public static float EnergyProgress=>energyElapsed;
    public static bool WardArmed=>guardArmed&&castingHero!=null&&castingHero.isActiveAndEnabled&&castingHero.IsHealingSpellCasting&&PlayerData.HP>0;
    public static void ResetTransient(){healElapsed=energyElapsed=0;lastFrame=-1;castingHero=null;guardArmed=false;if(ward!=null)UnityEngine.Object.Destroy(ward);ward=null;}
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetPlayMode()=>ResetTransient();
    public static void OnActualDamage(){healElapsed=0;if(PlayerData.HP<=0)ResetTransient();}
    public static void Tick(float dt)
    {
        if(dt<=0||Time.timeScale<=0||PlayerData.HP<=0||RoomTransition.IsRoomTransitionInProgress||lastFrame==Time.frameCount)return;
        lastFrame=Time.frameCount;
        if(!PlayerData.HasInventoryItem(ReclaimerHeart)||PlayerData.HP>=PlayerData.MaxHP)healElapsed=0;
        else
        {
            healElapsed+=dt;
            if(healElapsed>=HeartInterval){healElapsed-=HeartInterval;PlayerData.RestoreOnePassiveHeart();if(PlayerData.HP>=PlayerData.MaxHP)healElapsed=0;}
        }
        if(!PlayerData.HasInventoryItem(DecanterCell)||PlayerData.Energy>=PlayerData.MaxEnergy)energyElapsed=0;
        else
        {
            energyElapsed+=dt;
            if(energyElapsed>=EnergyInterval){energyElapsed-=EnergyInterval;PlayerData.AddEnergy(1);if(PlayerData.Energy>=PlayerData.MaxEnergy)energyElapsed=0;}
        }
    }
    public static void BeginHealing(JonCharacterController hero)
    {
        EndHealing(castingHero);
        castingHero=hero;guardArmed=hero!=null&&PlayerData.HasInventoryItem(GuardBell);
        if(!guardArmed)return;
        ward=new GameObject("Guard Bell protective cast shimmer");ward.transform.SetParent(hero.transform,false);ward.transform.localPosition=new Vector3(0,-.55f,0);ward.transform.localScale=Vector3.one*4.0f;
        var r=ward.AddComponent<SpriteRenderer>();r.sprite=BossRewardArt.Ward();r.sortingLayerName="Foreground";r.sortingOrder=11;r.color=new Color(1,.93f,.62f,.82f);
    }
    public static bool TryAbsorbCombatHit()
    {
        if(!WardArmed)return false;
        guardArmed=false;healElapsed=0;
        if(ward!=null){var r=ward.GetComponent<SpriteRenderer>();if(r!=null)r.color=new Color(1f,.94f,.65f,.25f);UnityEngine.Object.Destroy(ward,.12f);ward=null;}
        Debug.Log("Guard Bell absorbed first combat hit during actual healing cast.");return true;
    }
    public static void EndHealing(JonCharacterController hero)
    {
        if(castingHero!=hero)return;
        castingHero=null;guardArmed=false;if(ward!=null)UnityEngine.Object.Destroy(ward);ward=null;
    }
    public static IEnumerable<string> Manifest()=>Rewards.Where(r=>r.Owned).Select(r=>r.Name+"  •  "+r.Effect);
}

/// <summary>Persistent collectible physical drops. Nothing is awarded merely
/// by scene entry; the genuine boss victory flag spawns a recoverable trophy.</summary>
public sealed class BossRewardDrop : MonoBehaviour
{
    BossRewardUpgrades.Reward spec;GameObject token;
    public static void Install(GameMaster owner)
    {
        var spec=BossRewardUpgrades.Rewards.FirstOrDefault(x=>x.Scene==owner.gameObject.scene.name);
        if(spec==null)return;var w=owner.gameObject.AddComponent<BossRewardDrop>();w.spec=spec;
    }
    void Update()
    {
        if(spec==null)return;
        if(!spec.EarnedBossVictory||spec.Owned){if(token!=null)Destroy(token);token=null;return;}
        if(token!=null)return;
        token=new GameObject(spec.Name+" trophy drop");token.transform.position=spec.Position;
        var c=token.AddComponent<BoxCollider2D>();c.isTrigger=true;c.size=new Vector2(1.5f,1.6f);
        var pickup=token.AddComponent<BossRewardToken>();pickup.Initialize(spec);
        Debug.Log("Earned boss trophy physically available: "+spec.Name+" in "+spec.Scene);
    }
    void OnDestroy(){if(token!=null)Destroy(token);}
}
public sealed class BossRewardToken:MonoBehaviour
{
    BossRewardUpgrades.Reward reward;Transform art;float age;bool claimed;
    public string Item=>reward?.Item;
    public void Initialize(BossRewardUpgrades.Reward r)
    {
        reward=r;gameObject.layer=LayerMask.NameToLayer("Default");
        var o=new GameObject("Original trophy art");art=o.transform;art.SetParent(transform,false);art.localScale=Vector3.one*1.55f;
        var sr=o.AddComponent<SpriteRenderer>();sr.sprite=BossRewardArt.Icon(r.Art);sr.sortingLayerName="Foreground";sr.sortingOrder=7;
        var label=new GameObject("Earned trophy name");label.transform.SetParent(transform,false);label.transform.localPosition=Vector3.up*1.35f;
        var text=label.AddComponent<TextMeshPro>();text.text=r.Name.ToUpperInvariant();text.alignment=TextAlignmentOptions.Center;text.fontSize=2f;text.color=new Color(1f,.90f,.63f);text.rectTransform.sizeDelta=new Vector2(9,1.1f);
        var f=Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");if(f!=null)text.font=f;var renderer=label.GetComponent<MeshRenderer>();if(renderer!=null){renderer.sortingLayerName="Foreground";renderer.sortingOrder=12;}
    }
    void Update(){if(art!=null&&Time.timeScale>0){age+=Time.deltaTime;art.localPosition=Vector3.up*(.10f*Mathf.Sin(age*3.5f));}}
    void OnTriggerEnter2D(Collider2D c)=>Collect(c);
    void OnTriggerStay2D(Collider2D c)=>Collect(c);
    void Collect(Collider2D c)
    {
        if(claimed||reward==null||!reward.EarnedBossVictory||Time.timeScale<=0||PlayerData.HP<=0||RoomTransition.IsRoomTransitionInProgress||c==null||c.GetComponentInParent<JonCharacterController>()==null)return;
        if(!PlayerData.TryGrantUniqueInventoryItem(reward.Item))return;
        claimed=true;var root=FindAnyObjectByType<UIDocument>()?.rootVisualElement;
        if(root!=null)
        {
            var l=new Label(reward.Name+" acquired\n"+reward.Effect){name="BossUpgradeToast",pickingMode=PickingMode.Ignore};
            root.Q<Label>("BossUpgradeToast")?.RemoveFromHierarchy();l.style.position=Position.Absolute;l.style.top=75;l.style.left=Length.Percent(28);l.style.right=Length.Percent(28);l.style.paddingTop=8;l.style.paddingBottom=8;l.style.backgroundColor=new Color(.055f,.035f,.06f,.9f);l.style.color=new Color(1f,.91f,.69f);l.style.unityTextAlign=TextAnchor.MiddleCenter;l.style.fontSize=18;
            root.Add(l);root.schedule.Execute(()=>l.RemoveFromHierarchy()).StartingIn(2600);
        }
        Debug.Log("UNIQUE BOSS TROPHY COLLECTED: "+reward.Name);Destroy(gameObject);
    }
}
/// <summary>Original small, point-filtered copper/glass trophy renderers. No
/// gameplay collision, art from other games, or new audio.</summary>
public static class BossRewardArt
{
    static readonly Sprite[] sprites=new Sprite[3];static Sprite ward;
    public static Sprite Icon(int n)
    {
        if(sprites[n]!=null)return sprites[n];const int N=48;var a=new Color32[N*N];var dark=new Color32(43,28,35,255);var rim=new Color32(179,105,43,255);var gold=new Color32(244,186,88,255);var light=new Color32(255,232,166,255);
        for(int y=0;y<N;y++)for(int x=0;x<N;x++)
        {
            float u=x-23.5f,v=y-23.5f;float au=Mathf.Abs(u),av=Mathf.Abs(v);Color32 c=new(0,0,0,0);
            if(n==0)
            {
                bool handle=av<20&&v>11&&au<5;bool dome=v>-9&&v<14&&au<Mathf.Clamp(16f-(v+9f)*.52f,5,15);bool brim=v>=-13&&v<=-8&&au<18;bool clapper=(u*u+(v+15)*(v+15))<25;
                if(handle||dome||brim||clapper)
                {c=dark;if(handle&&au<3||dome&&au<Mathf.Clamp(14f-(v+9f)*.52f,3,13)&&v>-7&&v<12||brim&&au<16&&v>-12&&v<-9||clapper&&(u*u+(v+15)*(v+15))<13)c=u<-3?light:u>7?rim:gold;}
            }
            else if(n==1)
            {
                bool capsule=au<12&&av<17;bool cap=au<9&&av<20;
                if(capsule||cap){c=dark;if(au<10&&av<15){c=av>12||av< -12?gold:new Color32(33,86,96,255);if(v<-3+2*Mathf.Sin(u*.32f)&&av<12)c=u<-4?new Color32(141,245,228,255):new Color32(64,173,181,255);if(u<-6&&av<12)c=light;}else if(au<8&&av<19)c=rim;}
            }
            else
            {
                float hx=u/16f,hy=(v+1f)/15f;float f=Mathf.Pow(hx*hx+hy*hy-1,3)-hx*hx*hy*hy*hy;
                if(f<.05f&&av<20){c=f>-.13f?dark:f>-.3f?rim:gold;if(f<-.38f&&Mathf.Abs(u)<8)c=u<-2?new Color32(156,231,156,255):new Color32(68,142,106,255);}
            }
            a[y*N+x]=c;
        }
        var t=new Texture2D(N,N,TextureFormat.RGBA32,false){name="Original boss trophy "+n,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};t.SetPixels32(a);t.Apply(false,true);
        var s=Sprite.Create(t,new Rect(0,0,N,N),new Vector2(.5f,.5f),N);s.name=t.name;sprites[n]=s;return s;
    }
    public static Sprite Ward()
    {
        if(ward!=null)return ward;const int N=64;var a=new Color32[N*N];
        for(int y=0;y<N;y++)for(int x=0;x<N;x++)
        {
            float u=(x-31.5f)/28f,v=(y-31.5f)/29f,r=Mathf.Sqrt(u*u+v*v);
            if(r>.79f&&r<1.06f){float edge=Mathf.Clamp01(1-Mathf.Abs(r-.93f)*10);byte alpha=(byte)(edge*200);a[y*N+x]=new Color32(255,(byte)(205+(x%4)*9),93,alpha);}
            else if(r<.8f&&v>.3f&&Mathf.Abs(u)<.1f)a[y*N+x]=new Color32(255,235,160,24);
        }
        var t=new Texture2D(N,N,TextureFormat.RGBA32,false){name="Guard Bell ward shimmer",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};t.SetPixels32(a);t.Apply(false,true);ward=Sprite.Create(t,new Rect(0,0,N,N),new Vector2(.5f,.5f),N);return ward;
    }
}
