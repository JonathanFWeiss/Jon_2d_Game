using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Original art bound only to the existing, authoritative attack
/// volumes. Warning geometry is preserved. No collider, timer or damage code.</summary>
public sealed class ThemedBossAttackArt:MonoBehaviour
{
    public enum Kind{Bell,Counterweight,SyrupFront,InkRibbon,CultureWave,Fork}
    static readonly Dictionary<Kind,Sprite[]> cache=new Dictionary<Kind,Sprite[]>();
    SpriteRenderer art;Sprite[] frames;float began;float cadence;
    public Kind AttackKind{get;private set;}
    public Sprite RenderedSprite=>art!=null?art.sprite:null;
    public static Sprite First(Kind kind)=>Frames(kind)[0];
    public static ThemedBossAttackArt Attach(GameObject target,Kind kind,Vector3 scale,Vector3 offset,int order,bool reverse=false,float fps=12)
    {
        var o=new GameObject("Original "+kind+" attack art");o.transform.SetParent(target.transform,false);o.transform.localPosition=offset;o.transform.localScale=scale;
        var a=o.AddComponent<ThemedBossAttackArt>();a.AttackKind=kind;a.frames=Frames(kind);a.began=Time.time;a.cadence=fps;a.art=o.AddComponent<SpriteRenderer>();a.art.sprite=a.frames[0];a.art.sortingLayerName="Foreground";a.art.sortingOrder=order;a.art.flipX=reverse;return a;
    }
    void LateUpdate(){if(frames==null||art==null||frames.Length==0)return;art.sprite=frames[Mathf.FloorToInt(Mathf.Max(0,Time.time-began)*cadence)%frames.Length];}
    const int N=64;
    static Color32 C(uint c,byte a=255)=>new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,a);
    static readonly Color32 Ink=C(0x211c29),Dark=C(0x50343d),Copper=C(0xb76b34),Amber=C(0xe6a04b),Gold=C(0xffd58a),Steel=C(0x52606a),Silver=C(0xa8b1b4),White=C(0xfff2bd),Indigo=C(0x3a224d),Violet=C(0x704187),Lilac=C(0xc390dc),Teal=C(0x69c3b4);
    static Sprite[] Frames(Kind k)
    {
        if(cache.TryGetValue(k,out var arr)&&arr[0]!=null)return arr;
        int count=k==Kind.Counterweight||k==Kind.Bell?4:6;arr=new Sprite[count];
        for(int i=0;i<count;i++)
        {
            var pix=new Color32[N*N];float phase=i*Mathf.PI*2/count;
            for(int y=0;y<N;y++)for(int x=0;x<N;x++)
            {
                float u=x-31.5f,v=y-31.5f,au=Mathf.Abs(u),av=Mathf.Abs(v);Color32 c=default;
                if(k==Kind.Bell)
                {
                    bool handle=v>18&&v<=28&&au<5;bool body=v>-11&&v<20&&au<Mathf.Clamp(24-(v+11)*.44f,10,24);bool skirt=v>=-17&&v<=-9&&au<27;bool clapper=u*u+(v+20)*(v+20)<39;
                    if(handle||body||skirt||clapper)
                    {
                        c=Ink;
                        if(handle&&au<3&&v<27)c=Amber;
                        if(body&&v>-9&&v<18&&au<Mathf.Clamp(22-(v+11)*.44f,8,22)){c=u<-5?Gold:u>8?Copper:Amber;if(v>13||v<-5)c=Copper;if(au<4&&v>0&&v<7)c=Dark;}
                        if(skirt&&av<16&&au<25)c=v<-14?Copper:Gold;
                        if(clapper&&u*u+(v+20)*(v+20)<20)c=Amber;
                        if(body&&u>-17&&u<-12&&v>-3&&v<9)c=White;
                        if(skirt&&i%2==0&&v==-12&&au<22)c=White;
                    }
                }
                else if(k==Kind.Counterweight)
                {
                    bool core=au<28&&av<22&&au+av<46;bool lug=v>19&&v<29&&au<8;
                    if(core||lug){c=Ink;if(core&&au<26&&av<20&&au+av<43){c=v>15||v<-15?Copper:u<-17?Steel:Dark;if(v>17||v<-18)c=Gold;if(au>21)c=Steel;if(au>22&&av>12&&av<17)c=Gold;if(au<13&&av<11){c=Steel;if(au<10&&av<8)c=Dark;if(au<5&&av<4)c=Gold;}if((x+y)%17==0&&av<12&&au>12)c=Silver;}if(lug&&au<5&&v<27)c=Steel;if(i%2==0&&au<3&&v>-.5f&&v<2)c=White;}
                }
                else if(k==Kind.SyrupFront||k==Kind.InkRibbon)
                {
                    float bend=5*Mathf.Sin(v*.12f+phase)+2*Mathf.Sin(v*.27f-phase);
                    float lead=18+5*Mathf.Sin(v*.15f+phase)-Mathf.Pow(av/29,2)*8;
                    float tail=-24+7*Mathf.Sin(v*.11f-phase);
                    bool within=av<29&&u>tail&&u<lead;
                    if(within)
                    {
                        float t=(u-tail)/(lead-tail);bool edge=t<.09f||t>.89f||av>27;
                        if(k==Kind.SyrupFront){c=edge?Gold:t>.70f?Amber:t>.38f?Copper:C(0x854528,220);if(t>.72f&&Mathf.Abs(Mathf.Sin(v*.47f+phase))>.8f)c=White;}
                        else{c=edge?Lilac:t>.73f?Violet:t>.35f?Indigo:C(0x663b86,220);if(t>.76f&&Mathf.Abs(Mathf.Sin(v*.34f+phase))>.82f)c=Gold;}
                        if(t<.7f&&Mathf.Abs(u-bend)<2.3f)c=k==Kind.SyrupFront?Gold:Lilac;
                    }
                    else if(av<30&&u<tail&&u>tail-5&&Mathf.Abs(Mathf.Sin(v*.63f+phase))>.94f)c=k==Kind.SyrupFront?C(0xffcc6d,190):C(0xc390dc,190);
                }
                else if(k==Kind.CultureWave)
                {
                    float h=8+42*Mathf.Exp(-Mathf.Pow((u-8)/17,2)) + 4*Mathf.Sin(u*.35f+phase);
                    float from=-27;
                    if(u>-30&&u<29&&v>=from&&v<from+h){float t=(v-from)/h;c=t>.83f?Gold:t>.68f?Amber:t>.32f?Copper:Dark;if(t>.9f&&Mathf.Sin(u*.4f+phase)>.4f)c=White;if(t<.3f&&Mathf.Sin(u*.7f+phase)>.8f)c=Amber;}
                }
                else
                {
                    float wave=3*Mathf.Sin(u*.16f+phase);bool shaft=v<8+wave&&v>-8+wave&&u>-30&&u<24;bool tooth=(Mathf.Abs(v-17)<4||Mathf.Abs(v+17)<4||av<4)&&u>4&&u<30;
                    if(shaft||tooth){c=Ink;if(shaft&&v<5+wave&&v>-5+wave)c=Steel;if(tooth&&av<24&&u<28)c=Silver;if(tooth&&u>22)c=Gold;if(u<-15&&av<6)c=Copper;}
                }
                pix[y*N+x]=c;
            }
            var tx=new Texture2D(N,N,TextureFormat.RGBA32,false){name="Original "+k+" attack "+i,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};tx.SetPixels32(pix);tx.Apply(false,true);
            var sprite=Sprite.Create(tx,new Rect(0,0,N,N),new Vector2(.5f,.5f),N,0,SpriteMeshType.FullRect);sprite.name=tx.name;arr[i]=sprite;
        }
        cache[k]=arr;return arr;
    }
}
