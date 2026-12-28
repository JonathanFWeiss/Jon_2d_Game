using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Original non-interactive story scenery for source 06. No physics,
/// inventory, actor health, input or save-state writes. Dialogue remains the
/// authority for story progress. All props are newly hand-drawn pixel shapes.</summary>
[DisallowMultipleComponent]
public sealed class Draft3MillerStaging : MonoBehaviour
{
    PersistentConversation talk;
    readonly List<UnityEngine.Object> generated=new();
    readonly List<SpriteRenderer> figures=new(),puffs=new(),rings=new();
    SpriteRenderer portal,hatch,hob,glove,paper,hand,wall,gear,belt,smallGear;
    BrindleDropCaptain captain;
    float woundedScale,hobScale;
    public bool CaptainDeparted{get;private set;}
    public bool SecondEngineAnswered{get;private set;}
    string beat,line;
    float age=0,baseX;
    public int MenThrough{get;private set;}
    public int WhistleWaves{get;private set;}
    public bool HatchOpened{get;private set;}
    public bool HobAtBelt{get;private set;}
    public bool GloveOffered{get;private set;}
    public bool WrapperShown{get;private set;}
    public bool EngineStopped{get;private set;}
    public bool GloveWiped{get;private set;}
    public float StageAge=>age;
    public bool Animating=>age<Minimum(beat,line);
    static float Minimum(string b,string l)=>b=="millhand"?l switch{"01"=>3.4f,"02"=>.85f,"03"=>1.25f,"06"=>.85f,"07"=>1.3f,"08"=>1.1f,_=>0}:b=="wrapper"?l switch{"01"=>1.1f,"03"=>1.1f,"08"=>.9f,_=>0}:0;
    public bool CanAdvance(string b,string l)=>b!=beat||l!=line?Minimum(b,l)==0:!Animating;
    void Start()
    {
        talk=GetComponent<PersistentConversation>();baseX=transform.position.x;
        var pancake=Make("bandaged drop company",38,32,(x,y)=>{
            bool body=E(x,y,19,13,16,10),head=E(x,y,19,22,14,8);
            bool boot=y<7&&(x>=8&&x<=15||x>=23&&x<=30),arm=E(x,y,5,15,4,6)||E(x,y,33,15,4,6);
            if(boot)return C("#392C2C");
            if(!(body||head||arm))return Color.clear;
            if(y>20&&x>8&&x<30&&Mathf.Abs(y-(25+(x-19)/3))<=2)return C("#E0D6B8");
            if(y==19&&(x==13||x==24))return C("#332723");
            if(y<=15&&y%4==0)return C("#865331");
            if(y<=8)return C("#74503A");
            return y>23?C("#E8BE76"):y>14?C("#BC8749"):C("#9E663B");
        });
        var portalArt=Make("rim of the drop portal",72,20,(x,y)=>{
            if(!E(x,y,35,9,35,9))return Color.clear;
            if(!E(x,y,35,9,30,6))return ((x+y)%7==0)?C("#E8C889"):C("#7FAEAC");
            if(!E(x,y,35,9,23,4))return C("#355C67");
            return C("#151D2C");
        });
        var hatchArt=Make("mill flour hatch",49,39,(x,y)=>{
            if(x<2||x>46||y<2||y>36)return Color.clear;
            if(x<6||x>42||y<6||y>32)return C("#4A3631");
            if(x<=9||x>=39||y<=9||y>=29)return C("#9B7954");
            if(y>=18&&y<=20||x==23)return C("#604936");
            if(x>=30&&x<=34&&y>=15&&y<=23)return C("#D1AA60");
            return ((x/7+y/11)%3==0)?C("#806246"):C("#70513A");
        });
        var gloveArt=Make("heavy brass glove",19,25,(x,y)=>{
            bool wrist=x>=4&&x<=14&&y<=7, palm=x>=4&&x<=16&&y>=7&&y<=17,
                fingers=y>=16&&y<=23&&x>=4&&x<=15&&(x-4)%4<3,thumb=x>=1&&x<=4&&y>=8&&y<=15;
            if(!(wrist||palm||fingers||thumb))return Color.clear;
            if(y%5==0||x==4||x==15)return C("#72502D");
            return x<9?C("#DABB73"):C("#A67538");
        });
        var paperArt=Make("two-hole wrapper",24,16,(x,y)=>{
            if(x<1||x>22||y<1||y>14)return Color.clear;
            if(E(x,y,7,11,2,2)||E(x,y,16,11,2,2))return Color.clear;
            if(y==3||y==6&&x>4&&x<17)return C("#A79274");
            return x==1||y==1?C("#B9AA85"):C("#ECE2BD");
        });
        var ringArt=Make("visible whistle ripple",38,28,(x,y)=> E(x,y,18,13,18,13)&&!E(x,y,18,13,15,10)?C("#F2D8A0"):Color.clear);
        var puffArt=Make("flour and engine vapor",24,20,(x,y)=>
            E(x,y,11,9,11,7)||E(x,y,8,13,6,6)||E(x,y,17,12,5,5)?C("#D4D1B6"):Color.clear);
        var handArt=Make("small scenic brass hand",16,12,(x,y)=>
            x>=1&&x<=14&&y>=2&&y<=9?y==2||x==1?C("#704B2C"):C("#D0A369"):Color.clear);
        var brickArt=Make("straight sealed brick courses",64,49,(x,y)=>{
            if(x<2||x>61||y<2||y>46)return Color.clear;
            if(y%9==0||(x+(y/9%2)*7)%14==0)return C("#28272A");
            return ((x/14+y/9)%3)==0?C("#71645B"):C("#5C514C");
        });
        var gearArt=Make("answering engine wheel",28,28,(x,y)=>{
            float d=Vector2.Distance(new Vector2(x,y),new Vector2(13.5f,13.5f));
            if(d>13)return Color.clear;
            if(d<4)return C("#B79255");
            if(d>10||Mathf.Abs(x-13)<2||Mathf.Abs(y-13)<2)return C("#977040");
            return Color.clear;
        });
        captain=FindAnyObjectByType<BrindleDropCaptain>();
        var thrower=FindObjectsByType<Thrower>(FindObjectsInactive.Include,FindObjectsSortMode.None).SelectMany(t=>t.GetComponentsInChildren<SpriteRenderer>(true)).Where(r=>r.sprite!=null&&r.sprite.name.IndexOf("arms down",StringComparison.OrdinalIgnoreCase)>=0).OrderByDescending(r=>r.sprite.bounds.size.y).FirstOrDefault();
        if(thrower!=null)pancake=thrower.sprite;
        woundedScale=1.10f/Mathf.Max(.1f,pancake.bounds.size.y);hobScale=2.05f/Mathf.Max(.1f,pancake.bounds.size.y);
        portal=Spawn("Opened portal",portalArt,-4.1f,1.18f,-1);
        hatch=Spawn("Flour hatch",hatchArt,4.8f,2.24f,-1);
        wall=Spawn("Sealed brick wall",brickArt,5.1f,2.7f,-2);
        gear=Spawn("Larger answering engine",gearArt,5.15f,4.65f,-1);gear.transform.localScale=Vector3.one*1.55f;smallGear=Spawn("First small engine",gearArt,3.55f,2.0f,-1);smallGear.transform.localScale=Vector3.one*.7f;
        hob=Spawn("Hob - scenic only",pancake,4.7f,2,5);hob.transform.localScale=Vector3.one*hobScale;
        glove=Spawn("Bess's brass glove",gloveArt,1.3f,3.25f,7);
        paper=Spawn("Robin's two-hole wrapper",paperArt,.6f,3.15f,7);
        hand=Spawn("Head tap / wall knock",handArt,-4.1f,2.7f,7);
        belt=Spawn("Hob's hand on captain belt",handArt,-3f,2.1f,8);
        for(int i=0;i<12;i++)figures.Add(Spawn("Injured drop soldier "+(i+1),pancake,-4.1f,2,2+i%2));
        for(int i=0;i<3;i++){rings.Add(Spawn("Whistle "+(i+1),ringArt,4.7f,3.9f,5));puffs.Add(Spawn("Flour/engine puff "+(i+1),puffArt,4.8f,2.7f,4));}
        HideAll();
    }
    void LateUpdate()
    {
        if(talk==null||portal==null||Time.timeScale<=0)return;
        string next=talk.ActiveBeatId,id=talk.ActiveLineId;
        if(next!=beat||id!=line){beat=next;line=id;age=0;}
        age+=Time.deltaTime;
        HideAll();
        if(beat=="millhand")
        {
            hatch.enabled=true;hatch.transform.rotation=Quaternion.identity;
            int n=int.TryParse(line,out int num)?num:0;
            if(n==1||n==2)
            {
                float t=n==1?Mathf.Max(0,age-.6f):2.8f+age;
                portal.enabled=true;portal.transform.localScale=new Vector3(Mathf.Clamp01(age*3),1,1);
                float phase=t*3.65f;MenThrough=Mathf.Clamp(Mathf.FloorToInt(phase),0,12);
                for(int i=0;i<12;i++)
                {
                    var s=figures[i];float progress=phase-i;s.enabled=progress<1&&i<Mathf.FloorToInt(phase)+3;
                    if(!s.enabled)continue;
                    float q=Mathf.Clamp01(progress);
                    float wait=Mathf.Max(0,i-phase);
                    s.transform.position=P(-4.1f+wait*1.65f,1.60f-q*.65f);
                    s.transform.localScale=Vector3.one*(woundedScale*(1-q*.7f));s.color=new Color(.89f,.84f,.72f,1-q);
                }
                if(MenThrough<12&&phase>=0){hand.enabled=true;hand.transform.position=P(-4.1f,2.75f-.3f*Mathf.Sin(Mathf.PI*(phase%1)));hand.transform.rotation=Quaternion.identity;}
                if(n==1)for(int i=0;i<3;i++){float r=age-i*.21f;WhistleWaves=Mathf.Max(WhistleWaves,i+(r>=0?1:0));if(r<0||r>.65f)continue;rings[i].enabled=true;rings[i].transform.position=P(4.8f,4.1f+r);rings[i].transform.localScale=Vector3.one*(.28f+1.2f*r);rings[i].color=new Color(1,1,1,1-r/.65f);}
            }
            if(n>=3&&n<=6)
            {
                float q=n==3?Mathf.Clamp01(age/.86f):1;
                hatch.transform.rotation=Quaternion.Euler(0,0,Mathf.Lerp(0,-76,q));HatchOpened|=q>.9f;
                hob.enabled=true;hob.color=Color.white;hob.transform.localScale=Vector3.one*hobScale;
                float h=n==6?Mathf.Clamp01(age/.65f):0;
                hob.transform.position=P(Mathf.Lerp(Mathf.Lerp(4.8f,2.9f,q),-3.25f,h),1.95f+Mathf.Sin(q*Mathf.PI)*1.15f);
                hob.transform.rotation=Quaternion.Euler(0,0,n==3?360*q:0);
                if(n==3)Puffs(age,4.4f,2.2f);
                if(n==6){belt.enabled=true;belt.transform.position=hob.transform.position+new Vector3(-.56f,.16f,0);HobAtBelt|=h>.9f;}
            }
            if(n==7)
            {
                float q=Mathf.Clamp01(age/.58f);portal.enabled=q<1;hob.enabled=q<1;hob.color=new Color(1,1,1,1-q);hob.transform.position=P(-3.25f,1.95f-.7f*q);
                if(captain!=null&&captain.art!=null){var color=captain.art.color;color.a=1-q;captain.art.color=color;CaptainDeparted|=q>.95f;}
                glove.enabled=true;glove.transform.position=P(Mathf.Lerp(1.4f,.5f,q),3.15f+.16f*Mathf.Sin(q*Mathf.PI));glove.transform.rotation=Quaternion.Euler(0,0,-12);GloveOffered|=q>.95f;
            }
            if(n==8){glove.enabled=true;glove.transform.position=P(.5f,3.05f);glove.transform.rotation=Quaternion.identity;smallGear.enabled=true;smallGear.transform.Rotate(0,0,Time.deltaTime*110);Puffs(age,3.55f,2.6f);}
        }
        else if(beat=="wrapper")
        {
            wall.enabled=true;gear.enabled=true;
            int n=int.TryParse(line,out int num)?num:0;
            if(n<3||n==3&&age<.55f){smallGear.enabled=true;smallGear.transform.Rotate(0,0,Time.deltaTime*110);gear.transform.Rotate(0,0,Time.deltaTime*65);Puffs(age%1.3f,5.15f,4.65f);SecondEngineAnswered=true;}
            if(n>=3){EngineStopped|=n>3||age>=.55f;hand.enabled=n==3;hand.transform.position=P(3.7f+.55f*Mathf.Sin(Mathf.Min(age,.55f)*Mathf.PI/.55f),3.0f);hand.transform.rotation=Quaternion.identity;}
            if(n==1||n==2)
            {
                float q=n==1?Mathf.Clamp01(age/.75f):1;
                paper.enabled=true;paper.transform.position=P(Mathf.Lerp(-.7f,1f,q),3.0f+.25f*Mathf.Sin(q*Mathf.PI));
                paper.transform.rotation=Quaternion.Euler(0,0,Mathf.Lerp(-35,12,q));paper.transform.localScale=new Vector3(Mathf.Max(.12f,Mathf.Abs(Mathf.Cos(q*Mathf.PI))),1,1);WrapperShown|=q>.95f;
            }
            if(n>=8){glove.enabled=true;glove.transform.position=P(1.3f,2.25f+.18f*Mathf.Sin(age*10));glove.transform.rotation=Quaternion.Euler(0,0,35*Mathf.Sin(age*7));GloveWiped|=age>.7f;}
        }
    }
    void Puffs(float t,float x,float y)
    {
        for(int i=0;i<3;i++){float q=t-i*.17f;if(q<0||q>1.15f)continue;var s=puffs[i];s.enabled=true;s.transform.position=P(x+.35f*i,y+q*.75f);s.transform.localScale=Vector3.one*(.35f+.7f*q);s.color=new Color(1,1,1,Mathf.Clamp01(1-q));}
    }
    Vector3 P(float x,float y)=>new Vector3(baseX+x,y,0);
    void HideAll(){foreach(var s in figures)s.enabled=false;foreach(var s in rings)s.enabled=false;foreach(var s in puffs)s.enabled=false;foreach(var s in new[]{portal,hatch,hob,glove,paper,hand,wall,gear,belt,smallGear})if(s!=null)s.enabled=false;}
    SpriteRenderer Spawn(string name,Sprite sprite,float x,float y,int order){var g=new GameObject(name);g.transform.SetParent(transform,false);g.transform.position=P(x,y);var s=g.AddComponent<SpriteRenderer>();s.sprite=sprite;s.sortingLayerName="Ground Structure";s.sortingOrder=order;s.enabled=false;return s;}
    Sprite Make(string name,int w,int h,Func<int,int,Color> color){var t=new Texture2D(w,h,TextureFormat.RGBA32,false){name=name,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};var data=new Color[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++)data[y*w+x]=color(x,y);t.SetPixels(data);t.Apply(false,true);var s=Sprite.Create(t,new Rect(0,0,w,h),new Vector2(.5f,.5f),16);s.name=name;generated.Add(s);generated.Add(t);return s;}
    static bool E(int x,int y,int cx,int cy,int rx,int ry)=>Mathf.Pow((x-cx)/(float)rx,2)+Mathf.Pow((y-cy)/(float)ry,2)<=1;
    static Color C(string hex){ColorUtility.TryParseHtmlString(hex,out Color c);return c;}
    void OnDestroy(){foreach(var asset in generated)if(asset!=null)Destroy(asset);}
}

