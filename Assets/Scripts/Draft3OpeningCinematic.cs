using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// Source 01: one-time, played rather than merely marked complete. The pending
/// marker is set only by New Game; older Draft 3 slots remain unchanged.
public sealed class Draft3OpeningCinematic : MonoBehaviour
{
    public const string Pending="draft3-opening-cinematic-pending", Complete="draft3-opening-cinematic-complete";
    public Sprite bridge, pip, robin, robinLift, captain, thrower, ball, backdrop, gate, river;
    public static bool InputLocked {get;private set;}
    public static bool InProgress {get;private set;}
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetRuntime(){InputLocked=false;InProgress=false;}
    public int Stage {get;private set;}
    public int DropCount {get;private set;}
    public bool RealAirborneHandoff {get;private set;}
    public bool Deflected {get;private set;}
    public static readonly string[] Speakers={"BRIDGE","KNIGHT","BRIDGE","KNIGHT","BRIDGE","KNIGHT","BRIDGE","PIP","CAPTAIN","THROWER","CAPTAIN","","PIP","BRIDGE"};
    public static readonly string[] Lines={"Take it off.","Which bit?","The spur. Left heel. It’s in my eye.","Oh, Christ. I’m sorry.","Oh, listen to that. An apology. I shall tell the cavalry at once.","I was told there weren’t any horses here.","Exactly. Which is why I’d love to know what the cavalry do all day, apart from go up and down me in those boots.","Up! No, your head. Look UP!","Wind?","Butter’s going east, sir.","Two inches west. Stagger the drops. On my hand.","","Welcome to the capital!","Take your bloody spur with you!"};
    GameMaster master;
    JonCharacterController hero;
    Rigidbody2D body;
    Draft3OpeningBall finalBall;
    InputAction advance;
    float entered, oldTimeScale=1, impactAt=-1; public bool ImpactSeen {get;private set;}
    bool next, locked, begun, finished;
    GUIStyle nameStyle, lineStyle, hintStyle, titleStyle;
    static Color ink=new Color(.94f,.84f,.66f);
    static Color blue=new Color(.34f,.78f,1f);
    float Age=>Time.unscaledTime-entered;
    public static void Install(GameMaster master)
    {
        if(SceneManager.GetActiveScene().name!="CastleStart"||!Draft3StoryRoute.Enabled||
           !PlayerData.HasTriggeredDiscoverableVisibility(Pending)||PlayerData.HasTriggeredDiscoverableVisibility(Complete))return;
        if(FindAnyObjectByType<Draft3OpeningCinematic>()!=null)return;
        var prefab=Resources.Load<GameObject>("Draft3OpeningCinematic");
        if(prefab==null){Debug.LogError("Opening cinematic resource is missing; pending marker retained.");return;}
        Instantiate(prefab).GetComponent<Draft3OpeningCinematic>().master=master;
    }
    void Start()
    {
        hero=FindAnyObjectByType<JonCharacterController>();
        body=hero!=null?hero.GetComponent<Rigidbody2D>():null;
        if(master==null||body==null||bridge==null||robin==null||captain==null||pip==null||ball==null)
        {Debug.LogError("Opening cinematic: missing actual actor or authored art. No completion recorded.");Destroy(gameObject);return;}
        oldTimeScale=Time.timeScale;locked=true;InputLocked=true;master.SetOpeningCinematicInput(false);
        Time.timeScale=0f;advance=new InputAction("Opening dialogue",InputActionType.Button);
        advance.AddBinding("<Keyboard>/e");advance.AddBinding("<Gamepad>/buttonNorth");advance.performed+=Advance;advance.Enable();
        begun=true;InProgress=true;Enter(0);
    }
    void Advance(InputAction.CallbackContext _) {if(locked&&Stage<11&&Age>(Stage==3?1.45f:Stage==7?.55f:.22f))next=true;}
    void Enter(int stage)
    {
        Stage=stage;entered=Time.unscaledTime;next=false;
        if(stage!=11)Debug.Log("DRAFT3 OPENING LINE "+stage+" "+Speakers[stage]+": "+Lines[stage]);
    }
    void Update()
    {
        if(!begun||finished)return;
        if(locked&&Stage<11&&next){Enter(Stage+1);return;}
        if(Stage==11)
        {
            DropCount=Mathf.Clamp(Mathf.FloorToInt(Age*14f)+1,0,40);
            if(Age>3.35f)Handoff();
        }
        else if(Stage==12){if(impactAt<0&&Age>.12f&&hero!=null&&hero.isGrounded){impactAt=Time.unscaledTime;ImpactSeen=true;Debug.Log("DRAFT3 OPENING TITLE actual landing impact.");}if(impactAt<0&&Age>4.5f)impactAt=Time.unscaledTime;if(impactAt>=0&&Age>3f&&Time.unscaledTime-impactAt>2.25f)Enter(13);}
        else if(Stage==13&&Age>3.6f)Finish();
    }
    void ReleaseInput()
    {
        if(!locked)return;
        if(master!=null)master.SetOpeningCinematicInput(false);locked=false;InputLocked=false;Time.timeScale=oldTimeScale>0?oldTimeScale:1f;
        if(master!=null)master.SetOpeningCinematicInput(true);
    }
    void Handoff()
    {
        // Preserve the genuine spawn's x coordinate, checkpoint and inventory.
        // Only lift the real actor above the known initial safe approach.
        Vector2 start=body.position;
        Vector2 destination=start+Vector2.up*2.2f;
        var ground=LayerMask.GetMask("Ground");
        if(Physics2D.Linecast(start,destination,ground).collider==null)
        {hero.transform.position=destination;body.position=destination;body.linearVelocity=new Vector2(0,1.5f);Physics2D.SyncTransforms();}
        RealAirborneHandoff=body.position.y>start.y+1f;
        if(RealAirborneHandoff)
        {
            var g=new GameObject("Opening last spiked iron ball");
            g.layer=LayerMask.NameToLayer("NPCs");
            finalBall=g.AddComponent<Draft3OpeningBall>();
            float facing=hero.transform.localScale.x<0?-1f:1f;
            finalBall.Begin(this,hero,ball,body.position+new Vector2(1.9f*facing,-.35f),facing);
        }
        ReleaseInput();Enter(12);
        Debug.Log("DRAFT3 OPENING HANDOFF drops="+DropCount+" airborne="+RealAirborneHandoff+" start="+start+" body="+body.position);
    }
    public void RecordDeflection(){Deflected=true;Debug.Log("DRAFT3 OPENING actual last ball returned by sword.");}
    void Finish()
    {
        if(!RealAirborneHandoff){Debug.LogError("Opening airborne handoff failed; pending marker retained.");Destroy(gameObject);return;}
        PlayerData.MarkDiscoverableVisibilityTriggered(Complete);
        PlayerData.ClearDiscoverableVisibilityTriggered(Pending);
        // Source 01 has already enacted the original spur exchange; only the
        // later Agnes name introduction remains eligible on strict new saves.
        PlayerData.MarkDiscoverableVisibilityTriggered("conversation:agnes-near-bank:agnes-spur:complete");
        if(PlayerSaveSystem.HasActiveSlot&&!PlayerSaveSystem.TrySaveActiveSlot())
            Debug.LogWarning("Opening completed in memory; disk save will retry at the next normal save.");
        finished=true;InProgress=false;Debug.Log("DRAFT3 OPENING COMPLETE drops="+DropCount+" airborne="+RealAirborneHandoff+" deflected="+Deflected);
        Destroy(gameObject);
    }
    void OnDestroy()
    {
        InProgress=false;ReleaseInput();
        if(advance!=null){advance.performed-=Advance;advance.Dispose();}
        if(finalBall!=null)Destroy(finalBall.gameObject);
    }
    void Styles()
    {
        if(nameStyle!=null)return;
        nameStyle=new GUIStyle(GUI.skin.label){fontSize=20,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleLeft};nameStyle.normal.textColor=ink;
        lineStyle=new GUIStyle(GUI.skin.label){fontSize=29,wordWrap=true,alignment=TextAnchor.MiddleLeft};lineStyle.normal.textColor=Color.white;
        hintStyle=new GUIStyle(GUI.skin.label){fontSize=17,alignment=TextAnchor.MiddleRight};hintStyle.normal.textColor=ink;
        titleStyle=new GUIStyle(GUI.skin.label){fontSize=68,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};titleStyle.normal.textColor=ink;
    }
    static void RectFill(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
    static void Draw(Sprite s,Rect area,float rotation=0,Color? tint=null)
    {
        if(s==null)return;
        Rect sr=s.rect;float a=sr.width/sr.height, w=Mathf.Min(area.width,area.height*a),h=w/a;
        Rect dst=new Rect(area.center.x-w*.5f,area.center.y-h*.5f,w,h);
        Matrix4x4 old=GUI.matrix;Color col=GUI.color;
        if(rotation!=0)GUI.matrix=old*Matrix4x4.Translate(dst.center)*Matrix4x4.Rotate(Quaternion.Euler(0,0,rotation))*Matrix4x4.Translate(-dst.center);
        GUI.color=tint??Color.white;
        GUI.DrawTextureWithTexCoords(dst,s.texture,new Rect(sr.x/s.texture.width,sr.y/s.texture.height,sr.width/s.texture.width,sr.height/s.texture.height));
        GUI.color=col;GUI.matrix=old;
    }
    static void Portal(float x,float y,float width,float height)
    {
        for(int i=0;i<15;i++)
        {
            float t=(i+0.5f)/15f*2f-1f;
            float h=height*Mathf.Sqrt(1-t*t),strip=width/15f;
            float left=x-width*.5f+i*strip;
            RectFill(new Rect(left-1,y-h*.62f-2,strip+2,h*1.24f+4),new Color(.11f,.24f,.54f,.8f));
            RectFill(new Rect(left,y-h*.5f,strip+1,h),blue);
            RectFill(new Rect(left,y-h*.24f,strip+1,h*.48f),new Color(.035f,.11f,.29f));
        }
    }
    static void Arrow(float x,float y,float angle)
    {
        var old=GUI.matrix;var pivot=new Vector3(x,y,0);GUI.matrix=old*Matrix4x4.Translate(pivot)*Matrix4x4.Rotate(Quaternion.Euler(0,0,angle))*Matrix4x4.Translate(-pivot);
        RectFill(new Rect(x-33,y-2,60,4),new Color(.73f,.55f,.34f));
        RectFill(new Rect(x+25,y-5,11,10),new Color(.84f,.89f,.87f));
        RectFill(new Rect(x-37,y-7,13,14),new Color(.63f,.24f,.19f));
        GUI.matrix=old;
    }
    static void Spur(float x,float y)
    {
        RectFill(new Rect(x-11,y,22,6),new Color(.55f,.63f,.67f));
        RectFill(new Rect(x+7,y-8,4,19),new Color(.83f,.88f,.88f));
        RectFill(new Rect(x+1,y-3,16,4),new Color(.83f,.88f,.88f));
    }
    static void Paper(float x,float y)
    {
        RectFill(new Rect(x,y,44,31),new Color(.85f,.72f,.48f));
        RectFill(new Rect(x+5,y+4,34,2),new Color(.43f,.33f,.23f));
        RectFill(new Rect(x+5,y+9,26,2),new Color(.43f,.33f,.23f));
        RectFill(new Rect(x+5,y+14,30,2),new Color(.43f,.33f,.23f));
    }
    void OnGUI()
    {
        if(!begun||finished)return;
        Styles();var matrix=GUI.matrix;int depth=GUI.depth;GUI.depth=-200;
        // A fixed aspect stage, protecting text on ultrawide and small screens.
        float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
        float ox=(Screen.width-1280*scale)*.5f,oy=(Screen.height-720*scale)*.5f;
        if(locked)RectFill(new Rect(0,0,Screen.width,Screen.height),Color.black);
        GUI.matrix=Matrix4x4.TRS(new Vector3(ox,oy,0),Quaternion.identity,new Vector3(scale,scale,1));
        if(Stage>=2&&Stage<=11)
        {
            RectFill(new Rect(0,0,1280,720),new Color(.035f,.09f,.14f));
            Draw(backdrop,new Rect(0,-60,1280,720),0,new Color(.7f,.82f,.89f));
            if(river!=null)GUI.DrawTextureWithTexCoords(new Rect(0,315,1280,250),river.texture,new Rect(0,0,1,.14f));
            else
            {
                RectFill(new Rect(0,315,1280,250),new Color(.045f,.19f,.24f,.9f));
                for(int i=0;i<22;i++){float x=(i*67+Age*12)%1280;RectFill(new Rect(x,340+i%3*62,45,2),new Color(.21f,.51f,.55f,.55f));}
            }
            if(Stage<=7)
            {
                float zoom=Stage==2?1.64f:Stage==3?Mathf.Lerp(1.64f,1f,Mathf.SmoothStep(0,1,Mathf.Clamp01(Age/1.5f))):1;
                Draw(bridge,new Rect(640-510*zoom,455-440*zoom,1020*zoom,440*zoom));
                float shift=Stage==2?0:Mathf.Lerp(0,20,Mathf.Clamp01(Age*2));
                if(Stage==2){Draw(robin,new Rect(218,-165,250,250));Spur(305,82);}else Draw(Stage<=4?robinLift:robin,new Rect(372,216-shift,195,195));
                if(Stage>=3)Spur(330,358);
                if(Stage==3&&Age>.05f&&Age<.28f){float ex=640-206*zoom,ey=455-233*zoom;for(int i=0;i<9;i++){float t=(i+.5f)/9f*2-1;float h=28*zoom*Mathf.Sqrt(1-t*t);RectFill(new Rect(ex-24*zoom+i*48*zoom/9,ey-h*.5f,48*zoom/9+1,h),new Color(.70f,.37f,.12f));}RectFill(new Rect(ex-20*zoom,ey,40*zoom,2*zoom),new Color(.25f,.11f,.045f));}
                if(Stage>=7){Draw(pip,new Rect(980,40,155,190));float flight=Mathf.Clamp01(Age/.46f);Arrow(Mathf.Lerp(1020,475,flight),Mathf.Lerp(182,367,flight),135);}
            }
            else
            {
                Draw(bridge,new Rect(130,80,1010,380),0,new Color(.55f,.70f,.76f));
                if(Stage<11)Draw(robin,new Rect(355,229,178,178));Draw(pip,new Rect(1000,52,130,160));
                if(Stage<11)
                {
                    Portal(710,98,440,28);Draw(captain,new Rect(477,95,218,270),180);
                    Draw(thrower,new Rect(725,90,210,250),180);
                }
                else
                {
                    for(int i=0;i<DropCount;i++)
                    {
                        int row=i/8,col=i%8;float x=55+col*164+(row%2)*9,y=18+row*31;
                        float age=Age-i/14f;
                        Portal(x,y,67,10);
                        if(age>=0&&age<1.4f)Draw(ball,new Rect(x-24,y+12+age*255,48,48),age*90);
                    }
                    Draw(gate,new Rect(1050,235,160,225));float launch=Mathf.Clamp01((Age-2.7f)/.65f);
                    Draw(robin,new Rect(370+launch*680,215-launch*40,180*(1-launch*.65f),180*(1-launch*.65f)),launch*-25);
                }
            }
        }
        if(Stage>=12)
        {
            if(Stage==12&&impactAt>=0&&Time.unscaledTime-impactAt<2.2f){RectFill(new Rect(0,100,1280,120),new Color(0,0,0,.60f));GUI.Label(new Rect(20,110,1240,100),"BREAKFAST WAR",titleStyle);}
            if(Stage==12&&finalBall!=null&&!Deflected)GUI.Label(new Rect(870,235,350,40),"Attack: left click / west button",hintStyle);
            // The folded paper visual closes the source action alongside Pip's arrow.
            if(Stage==13){RectFill(new Rect(925,330,306,222),new Color(.035f,.07f,.1f,.94f));Draw(gate,new Rect(987,342,164,198));float slide=Mathf.Clamp01(Age/.8f);Paper(Mathf.Lerp(965,1090,slide),Mathf.Lerp(385,425,slide));if(Age>.5f)Arrow(Mathf.Lerp(960,1069,Mathf.Clamp01((Age-.5f)/.34f)),439,0);Spur(965,530);}
        }
        if(Stage!=11)
        {
            RectFill(new Rect(0,565,1280,155),new Color(.015f,.02f,.035f,.94f));
            RectFill(new Rect(60,565,1160,2),new Color(.62f,.46f,.25f));
            GUI.Label(new Rect(78,577,1120,33),Speakers[Stage],nameStyle);
            GUI.Label(new Rect(78,610,1120,75),Lines[Stage],lineStyle);
            if(locked)GUI.Label(new Rect(750,683,450,27),"E / Y  Continue",hintStyle);
        }
        GUI.matrix=matrix;GUI.depth=depth;
    }
}

