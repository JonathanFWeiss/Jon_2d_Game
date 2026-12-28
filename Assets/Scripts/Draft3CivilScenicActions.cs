using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Source 08a visual acting on the actual civil interval. Generated
/// original pixel props only: no new colliders, rewards, portals or movement
/// of the interaction root. The existing grate and route remain authoritative.</summary>
public sealed class Draft3CivilScenicActions : MonoBehaviour
{
    public Draft3CivilInterval Stage;
    PersistentConversation talk;
    JonCharacterController hero;
    SpriteRenderer hand,robinHand,arm,robinArm,blade,robinBlade,paper,ladder,bell,folded,remoteRipple,brindlePose,original,warrant,receipt;
    Sprite parchment,receiptArt;
    readonly List<UnityEngine.Object> generated=new();
    string beat,line;
    float age;
    bool ready;
    Vector3 castAt,guardAt;
    public bool ReachedWeapons {get;private set;}
    public bool OfferedHand {get;private set;}
    public bool WarrantTaken {get;private set;}
    public bool ReceiptSlid {get;private set;}
    public bool ReceiptFolded {get;private set;}
    public bool ReachedLadder {get;private set;}
    public bool FinalPalm {get;private set;}
    public bool WarrantReturned {get;private set;}
    static float Min(string b,string l)
    {
        if(b=="the-replacement")return l switch {"01"=>.7f,"02"=>1.25f,"05"=>.75f,"06"=>.9f,"09"=>.5f,"10"=>1f,"12"=>.75f,"13"=>.65f,_=>0};
        if(b=="the-hinge")return l switch {"01"=>.75f,"04"=>.85f,"07"=>.9f,_=>0};
        return 0;
    }
    public bool CanAdvance(string b,string l)=>Min(b,l)==0||(ready&&b==beat&&l==line&&age>=Min(b,l));
    void Start()
    {
        talk=GetComponent<PersistentConversation>();
        if(Stage==null||talk==null||Stage.cast==null||Stage.guard==null){enabled=false;return;}
        castAt=Stage.cast.transform.position;guardAt=Stage.guard.transform.position;
        original=Stage.cast.GetComponent<SpriteRenderer>();
        var palm=Make("civil open glove",23,18,(x,y)=>{
            bool skin=E(x,y,11,7,8,5)||E(x,y,3,8,3,3)||(x>=5&&x<=19&&y>=10&&y<=15&&(x-5)%4<3);
            if(!skin)return Color.clear;return y<=4?C("#704C38"):C("#D2A477");
        });
        var sword=Make("civil sheathed steel",12,46,(x,y)=>{
            if(y>42)return E(x,y,5,42,2,3)?C("#E6E6CE"):Color.clear;
            if(y>=12&&x>=4&&x<=7)return x==4?C("#8EA9AF"):C("#D9E2DA");
            if(y>=8&&y<=11&&x>=1&&x<=10)return C("#B48845");
            if(y<8&&x>=4&&x<=7)return C("#51382D");return Color.clear;
        });
        parchment=Make("Julian signed warrant paper",48,32,(x,y)=>{
            if(x<1||y<1||x>46||y>30)return Color.clear;
            if(x<3||y<3)return C("#947854");
            if(E(x,y,38,8,5,5))return C("#A14D41");
            if((y==23||y==18||y==13)&&x>5&&x<38)return C("#8F7552");return C("#EAD9AC");
        });
        receiptArt=Make("replacement receipt paper",37,26,(x,y)=>{
            if(x<1||y<1||x>35||y>24)return Color.clear;
            if(x<3||y<3)return C("#A29578");if(y>=5&&y<=6&&x>5&&x<30||y==15&&x>5&&x<27||y==19&&x>5&&x<32)return C("#796D56");return C("#EEE2C2");
        });
        var rung=Make("scenic iron ladder",20,68,(x,y)=>{
            if(x<2||x>17)return Color.clear;
            if(x<=4||x>=15||y%10<=2)return (x+y)%7==0?C("#BA9870"):C("#6B5948");
            return Color.clear;
        });
        var wave=Make("silent visual bell or water ring",48,22,(x,y)=>
            E(x,y,23,10,23,10)&&!E(x,y,23,10,20,7)?C("#A8DBD5"):Color.clear);
        var sleeve=Make("civil officer sleeve",28,10,(x,y)=>y<2||y>7?C("#443C36"):x>23?C("#A98050"):C("#625C55"));
        arm=Place("Brindle visible reaching sleeve",sleeve,.65f,.20f,10);robinArm=Place("Robin visible reaching sleeve",sleeve,.55f,.19f,10);robinArm.color=new Color(.78f,.45f,.44f);
        hand=Place("Brindle offers open glove",palm,.44f,.35f,12);
        robinHand=Place("Robin's reaching glove",palm,.36f,.30f,12);
        blade=Place("Brindle reaches toward weapon",sword,.25f,1.05f,10);
        robinBlade=Place("Robin reaches toward weapon",sword,.23f,.96f,10);
        paper=Place("Receipt travels from guard to Brindle",receiptArt,.58f,.39f,12);
        folded=Place("Receipt folds in Brindle's glove",receiptArt,.58f,.42f,12);
        ladder=Place("Background ladder at the pipe",rung,.8f,3f,1);
        bell=Place("Silent visual bell vibration",wave,1.15f,.53f,11);
        remoteRipple=Place("Silent distant splash indication",wave,1.55f,.50f,11);
        brindlePose=Place("Scenic Brindle at ladder",original.sprite,original.bounds.size.x,original.bounds.size.y,5);
        brindlePose.flipX=original.flipX;brindlePose.color=original.color;
        warrant=Stage.warrant?.GetComponent<SpriteRenderer>();receipt=Stage.receipt?.GetComponent<SpriteRenderer>();
        if(warrant!=null){warrant.sprite=parchment;Size(warrant,.54f,.36f);}
        if(receipt!=null){receipt.sprite=receiptArt;Size(receipt,.53f,.36f);}
        ready=true;Hide();
    }
    void LateUpdate()
    {
        if(!ready||talk==null||Time.timeScale<=0)return;
        if(hero==null)hero=FindAnyObjectByType<JonCharacterController>();
        if(beat!=talk.ActiveBeatId||line!=talk.ActiveLineId){beat=talk.ActiveBeatId;line=talk.ActiveLineId;age=0;}
        age+=Time.deltaTime;Hide();
        if(beat==null||hero==null||Stage.FinishedBeat)return;
        Vector3 r=hero.transform.position;
        // The conversation root remains precisely on its authored interaction
        // point. Stage the rendered officer apart from Robin so neither is
        // hidden behind the other, and keep paperwork below the officer's face.
        Vector3 poseAt=castAt+new Vector3(1.05f,-.08f,0);
        Vector3 b=poseAt+new Vector3(-.48f,-.36f,0);
        Vector3 rHand=r+new Vector3(.42f,-.06f,0);
        original.enabled=false;Show(brindlePose,poseAt,0);
        ladder.enabled=true;ladder.transform.position=guardAt+new Vector3(1.32f,.16f,0);
        if(warrant!=null)warrant.transform.position=poseAt+new Vector3(-.60f,-.53f,0);
        if(receipt!=null)receipt.transform.position=poseAt+new Vector3(.52f,-.48f,0);
        float Q(float seconds)=>Mathf.Clamp01(age/seconds);
        if(beat=="the-replacement")
        {
            if(line=="01")
            {
                float q=Q(.55f);Show(blade,b+new Vector3(-.08f,-.40f,0),Mathf.Lerp(-38,8,q));Show(robinBlade,r+new Vector3(-.62f,-.22f,0),Mathf.Lerp(38,-8,q));
                Show(hand,b+new Vector3(-.12f,-.22f,0),-10);Show(robinHand,r+new Vector3(-.4f,-.25f,0),10);
                ReachedWeapons|=q>.95f;
            }
            if(line=="05")
            {
                float q=Q(.6f);Show(hand,Vector3.Lerp(b,b+new Vector3(-.67f,.08f,0),q),0);
                OfferedHand|=q>.95f;
            }
            if(line=="06")
            {
                float q=Q(.75f);Show(hand,Vector3.Lerp(rHand,b,q),10);
                if(warrant!=null)warrant.transform.position=Vector3.Lerp(rHand,b,q);
                Show(bell,Stage.grate.position+new Vector3(0,3.65f,0),0);bell.color=new Color(.93f,.77f,.46f,1-q*.65f);
                WarrantTaken|=q>.95f;
            }
            if(line=="09"){Show(hand,b,-10);}
            if(line=="10")
            {
                float q=Q(.78f);Show(paper,Vector3.Lerp(guardAt+new Vector3(-.4f,-.65f,0),b+new Vector3(.7f,-.28f,0),q),Mathf.Lerp(0,-18,q));
                if(receipt!=null)receipt.enabled=q>=.99f;paper.enabled=q<.99f;
                Show(hand,b+new Vector3(.55f,-.28f,0),-15);ReceiptSlid|=q>.95f;
            }
            if(line=="12")
            {
                float q=Q(.65f);Show(folded,b+new Vector3(.55f,-.18f,0),Mathf.Lerp(-18,22,q));Size(folded,Mathf.Lerp(.58f,.28f,q),.42f);
                Show(hand,b+new Vector3(.42f,-.2f,0),-15);
                if(receipt!=null)receipt.enabled=false;ReceiptFolded|=q>.95f;
            }
            if(line=="13")
            {
                float q=Q(.6f);Show(remoteRipple,guardAt+new Vector3(2.8f,-1.11f,0),0);remoteRipple.color=new Color(.60f,.89f,.95f,1-q*.65f);
            }
        }
        if(beat=="the-hinge")
        {
            if(line=="01"){float q=Q(.62f);Show(hand,Vector3.Lerp(b,rHand,q),0);if(warrant!=null)warrant.transform.position=Vector3.Lerp(b,rHand,q);WarrantReturned|=q>.95f;}
            if(line=="04"||line=="05"||line=="06"||line=="07")
            {
                float q=line=="04"?Q(.65f):1;Vector3 at=Vector3.Lerp(poseAt,guardAt+new Vector3(.7f,.08f,0),q);original.enabled=false;Show(brindlePose,at,0);ReachedLadder|=q>.95f;
                if(line=="07"){float h=Q(.65f);Show(hand,at+new Vector3(-.65f-.48f*h,.12f,0),0);FinalPalm|=h>.95f;}
            }
        }
        if(hand.enabled){Vector3 shoulder=brindlePose.transform.position+new Vector3(-.35f,-.32f,0);Join(arm,shoulder,hand.transform.position);}
        if(robinHand.enabled)Join(robinArm,r+new Vector3(-.15f,-.15f,0),robinHand.transform.position);
    }
    static void Join(SpriteRenderer s,Vector3 a,Vector3 b){Vector3 d=b-a;Show(s,(a+b)*.5f,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg);Size(s,Mathf.Max(.16f,d.magnitude),.19f);}
    void Hide(){foreach(var s in new[]{hand,robinHand,arm,robinArm,blade,robinBlade,paper,ladder,bell,folded,remoteRipple,brindlePose})if(s!=null)s.enabled=false;if(original!=null)original.enabled=true;if(receipt!=null)receipt.enabled=true;}
    static void Show(SpriteRenderer s,Vector3 at,float angle){s.enabled=true;s.transform.position=at;s.transform.rotation=Quaternion.Euler(0,0,angle);}
    static void Size(SpriteRenderer s,float w,float h){if(s.sprite==null)return;s.transform.localScale=new Vector3(w/Mathf.Max(.01f,s.sprite.bounds.size.x),h/Mathf.Max(.01f,s.sprite.bounds.size.y),1);}
    SpriteRenderer Place(string n,Sprite sprite,float w,float h,int order){var g=new GameObject(n);g.transform.SetParent(Stage.transform,false);var s=g.AddComponent<SpriteRenderer>();s.sprite=sprite;s.sortingLayerName="NPCs";s.sortingOrder=order;Size(s,w,h);s.enabled=false;return s;}
    Sprite Make(string n,int w,int h,Func<int,int,Color> color){var t=new Texture2D(w,h,TextureFormat.RGBA32,false){name=n,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};var a=new Color[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++)a[y*w+x]=color(x,y);t.SetPixels(a);t.Apply(false,true);var s=Sprite.Create(t,new Rect(0,0,w,h),new Vector2(.5f,.5f),16);generated.Add(s);generated.Add(t);return s;}
    static bool E(int x,int y,int cx,int cy,int rx,int ry)=>Mathf.Pow((x-cx)/(float)rx,2)+Mathf.Pow((y-cy)/(float)ry,2)<=1;
    static Color C(string hex){ColorUtility.TryParseHtmlString(hex,out Color c);return c;}
    void OnDisable(){Hide();}
    void OnDestroy(){foreach(var a in generated)if(a!=null)Destroy(a);}
}
