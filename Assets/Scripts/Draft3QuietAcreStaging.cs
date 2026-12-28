using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Source-03 scenic acting, only at the original Quiet Acre Pip.
/// The handmade pixel scenery has no collider, audio, EnemyBase, reward or input.</summary>
[DisallowMultipleComponent]
public sealed class Draft3QuietAcreStaging : MonoBehaviour
{
    PersistentConversation conversation;
    SpriteRenderer pip, crow;
    readonly List<SpriteRenderer> stringPieces=new List<SpriteRenderer>();
    readonly List<UnityEngine.Object> generated=new List<UnityEngine.Object>();
    bool idleFacing, reacting;
    float reactionAge=10;
    Vector3 crowPerch;
    public bool IsReacting=>reacting;
    public float StringPull{get;private set;}
    public bool PipLooksAtCrow=>pip!=null&&!pip.flipX;
    public Vector3 CrowPosition=>crow==null?Vector3.zero:crow.transform.position;

    void Start()
    {
        conversation=GetComponent<PersistentConversation>();
        pip=GetComponentInChildren<SpriteRenderer>();
        if(conversation==null||pip==null){enabled=false;return;}
        idleFacing=pip.flipX;
        // Original ground is y=1; scenery is intentionally behind actors.
        var fence=Pixels("Quiet Acre original broken fence",45,23,(x,y)=>{
            bool post=(x>=3&&x<=7)||(x>=36&&x<=40);
            bool rail=(x>=5&&x<=39&&((y>=7&&y<=10)||(y>=15&&y<=18)));
            if(!((post&&y<=21)||rail))return Color.clear;
            if((post&&(x==3||x==40||y==21))||(rail&&(y==7||y==15)))return C("#332E26");
            if((post&&(x==4||x==37))||y==18)return C("#8F7756");
            return ((x+y*3)%9==0)?C("#564631"):C("#6C583D");
        });
        Spawn("Quiet Acre fence (scenic only)",fence,new Vector3(-70.65f,1.78f,0),-1);
        var bird=Pixels("Quiet Acre original perched crow",23,20,(x,y)=>{
            // Left-facing head, folded wing and angular tail.
            bool body=Ellipse(x,y,13,8,7,5),head=Ellipse(x,y,8,14,5,5);
            bool tail=x>=16&&x<=22&&y>=6&&y<=10&&y<=17-x/2;
            bool beak=x<=5&&x>=0&&y>=12&&y<=15&&y>=15-x/2;
            bool feet=(x==11||x==15)&&y>=0&&y<=4;
            if(feet)return C("#605246");
            if(beak)return y==14?C("#9C8F70"):C("#4F4C42");
            if(!(body||head||tail))return Color.clear;
            if(x==6&&y==15)return C("#E6CA85");
            if(Ellipse(x,y,14,9,4,3))return y>=10?C("#4D5355"):C("#333B3F");
            if(y>=15&&x>=7&&x<=10)return C("#51595B");
            return C("#20282C");
        });
        crowPerch=new Vector3(-70.8f,2.84f,0);
        crow=Spawn("Quiet Acre perched crow (not an enemy)",bird,crowPerch,1);
        var thread=Pixels("Quiet Acre linen thread pixel",1,1,(x,y)=>Color.white);
        for(int i=0;i<3;i++){var r=Spawn("Linen thread segment "+i,thread,crowPerch,2);r.color=C("#D9C79D");stringPieces.Add(r);}
        var shield=Pixels("Abandoned battlefield shield",25,13,(x,y)=>{
            if(!Ellipse(x,y,12,6,12,6))return Color.clear;
            if(!Ellipse(x,y,12,6,10,4))return C("#77796E");
            if(Ellipse(x,y,12,6,3,2))return C("#A8A091");
            return x<12?C("#734E3B"):C("#584438");
        });
        var shaft=Pixels("Abandoned arrow and broken shaft",24,5,(x,y)=>{
            if(x>=18&&Mathf.Abs(y-2)<=Mathf.Max(0,(23-x)/2))return C("#9DA39B");
            if(x<4&&Mathf.Abs(y-2)<=1)return C("#D7D3BE");
            return y==2?C("#897456"):Color.clear;
        });
        var butter=Pixels("Butter spatter",25,7,(x,y)=>{
            if(Ellipse(x,y,11,3,8,2)||Ellipse(x,y,22,1,2,1)||Ellipse(x,y,2,5,2,1))return (x+y)%5==0?C("#F4D997"):C("#D3B65D");
            return Color.clear;
        });
        Spawn("Abandoned shield in grass",shield,new Vector3(-76.15f,1.31f,0),-1);
        Spawn("Abandoned arrow in grass",shaft,new Vector3(-72.1f,1.15f,0),-1).transform.localRotation=Quaternion.Euler(0,0,-7);
        Spawn("Butter spatter in grass",butter,new Vector3(-68.75f,1.16f,0),-1);
        DrawString(0);
    }
    void LateUpdate()
    {
        if(conversation==null||pip==null||crow==null||Time.timeScale<=0)return;
        bool line=conversation.ActiveBeatId=="the-quiet-acre"&&conversation.ActiveLineId=="06";
        if(line&&!reacting)reactionAge=0;
        reacting=line||reactionAge<1.05f;
        reactionAge+=Time.deltaTime;
        // Pip faces the knight during the five spoken lines, and looks east
        // toward the fence at the scripted action. Keep the glance briefly
        // if the player immediately advances, then restore the original pose.
        if(conversation.ActiveBeatId=="the-quiet-acre"||reacting)pip.flipX=!reacting;
        else pip.flipX=idleFacing;
        float pull=reacting?Mathf.Pow(Mathf.Clamp01(Mathf.Sin(reactionAge*8f)),2):.12f*Mathf.Max(0,Mathf.Sin(Time.time*1.2f));
        DrawString(pull);
    }
    void DrawString(float pull)
    {
        StringPull=pull;
        crow.transform.position=crowPerch+new Vector3(-.12f*pull,-.06f*pull,0);
        crow.transform.localRotation=Quaternion.Euler(0,0,11*pull);
        var mouth=crow.transform.TransformPoint(new Vector3(-.62f,.22f,0));
        var a=mouth;var b=mouth+new Vector3(-.19f,-.19f-.10f*pull,0);
        var c=mouth+new Vector3(-.05f,-.38f-.12f*pull,0);
        var d=new Vector3(-71.12f,2.22f,0);
        Segment(stringPieces[0],a,b);Segment(stringPieces[1],b,c);Segment(stringPieces[2],c,d);
    }
    static void Segment(SpriteRenderer piece,Vector3 a,Vector3 b)
    {
        Vector3 line=b-a;piece.transform.position=(a+b)*.5f;
        piece.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(line.y,line.x)*Mathf.Rad2Deg);
        piece.transform.localScale=new Vector3(line.magnitude*16f,.70f,1);
    }
    SpriteRenderer Spawn(string name,Sprite sprite,Vector3 position,int order)
    {
        var g=new GameObject(name);g.transform.SetParent(transform,false);g.transform.position=position;
        var r=g.AddComponent<SpriteRenderer>();r.sprite=sprite;r.sortingLayerName="Ground Structure";r.sortingOrder=order;return r;
    }
    Sprite Pixels(string name,int w,int h,Func<int,int,Color> color)
    {
        var t=new Texture2D(w,h,TextureFormat.RGBA32,false){name=name,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        var data=new Color[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++)data[y*w+x]=color(x,y);
        t.SetPixels(data);t.Apply(false,true);
        var s=Sprite.Create(t,new Rect(0,0,w,h),new Vector2(.5f,.5f),16);s.name=name;
        generated.Add(s);generated.Add(t);return s;
    }
    static bool Ellipse(int x,int y,int cx,int cy,int rx,int ry)=>Mathf.Pow((x-cx)/(float)rx,2)+Mathf.Pow((y-cy)/(float)ry,2)<=1;
    static Color C(string hex){ColorUtility.TryParseHtmlString(hex,out Color c);return c;}
    void OnDestroy(){foreach(var asset in generated)if(asset!=null)Destroy(asset);}
}


