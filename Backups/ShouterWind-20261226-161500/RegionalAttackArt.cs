using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Drawn fluid and scanner effects. All positioning follows the
/// existing authoritative cast/attack phase; never supplies damage or physics.</summary>
public sealed class RegionalAttackArt:MonoBehaviour
{
    public enum Kind{Steam,Ripple,Scanner,Spark,SyrupDrop}
    static readonly Dictionary<Kind,Sprite[]> cache=new();
    SpriteRenderer display;Sprite[] frames;float start;float fps;bool transient;float lifetime;
    public Kind AttackKind{get;private set;}
    public Sprite CurrentSprite=>display!=null?display.sprite:null;
    public static Sprite Warm(Kind k)=>Frames(k)[0];
    public static RegionalAttackArt Attach(Transform parent,Kind k,Vector3 localScale,Vector3 localOffset,int order,float rate=16)
    {
        var go=new GameObject("Original "+k+" attack effect");if(parent!=null)go.transform.SetParent(parent,false);
        go.transform.localPosition=localOffset;go.transform.localScale=localScale;var a=go.AddComponent<RegionalAttackArt>();
        a.AttackKind=k;a.frames=Frames(k);a.start=Time.time;a.fps=rate;a.display=go.AddComponent<SpriteRenderer>();a.display.sprite=a.frames[0];a.display.sortingLayerName="Foreground";a.display.sortingOrder=order;return a;
    }
    public static void Impact(Vector3 where,bool syrup)
    {
        var a=Attach(null,syrup?Kind.SyrupDrop:Kind.Spark,Vector3.one*.9f,where,11,18);a.transient=true;a.lifetime=.34f;
        Destroy(a.gameObject,a.lifetime);
    }
    void LateUpdate(){if(display==null||frames==null)return;float age=Mathf.Max(0,Time.time-start);display.sprite=frames[Mathf.FloorToInt(age*fps)%frames.Length];if(transient){display.color=new Color(1,1,1,Mathf.Clamp01(1-age/lifetime));transform.localScale=Vector3.one*(.9f+age*2.2f);}}
    const int N=64;
    static Color32 Col(int x,byte a=255)=>new((byte)(x>>16),(byte)(x>>8),(byte)x,a);
    static Sprite[] Frames(Kind k)
    {
        if(cache.TryGetValue(k,out var existing)&&existing[0]!=null)return existing;
        var result=new Sprite[6];for(int f=0;f<6;f++)
        {
            float phi=f*Mathf.PI*2/6;var c=new Color32[N*N];
            for(int y=0;y<N;y++)for(int x=0;x<N;x++)
            {
                float u=x-31.5f,v=y-31.5f,r=Mathf.Sqrt(u*u+v*v);float a=Mathf.Atan2(v,u);Color32 p=default;
                if(k==Kind.Steam)
                {
                    float z=y/63f;float width=13+7*z+4*Mathf.Sin(z*9+phi);float bend=3*Mathf.Sin(z*15-phi)+2*Mathf.Sin(z*29+phi);
                    float dx=Mathf.Abs(u-bend);if(dx<width&&y>1&&y<62){float t=1-dx/width;byte opacity=(byte)Mathf.Clamp((int)(70+145*t),0,255);p=Col(t>.7f?0xffefbb:t>.34f?0xf6c881:0xc47f55,opacity);if(Mathf.Abs(Mathf.Sin(u*.34f+z*22-phi))>.91f&&t>.38f)p=Col(0xfff7df,205);}
                    if(dx>width-5&&dx<width+4&&Mathf.Sin(z*36+phi)>.75f)p=Col(0xdfb991,110);
                }
                else if(k==Kind.Ripple)
                {
                    float crest=27+1.2f*Mathf.Sin(a*9+phi);float distance=Mathf.Abs(r-crest);
                    if(distance<2.25f)p=Col(distance<.8f?0xffe19b:0xde8f40,(byte)(distance<1.3f?245:155));
                    float bubbles=Mathf.Sin(a*17+phi)*Mathf.Sin(a*7-phi);if(r>23&&r<31&&bubbles>.73f)p=Col(0xfff2be,200);if(r>23&&r<24&&Mathf.Sin(a*11+phi)>.54f)p=Col(0xc88b48,135);
                }
                else if(k==Kind.Scanner)
                {
                    float d=Mathf.Max(Mathf.Abs(u),Mathf.Abs(v));float sweep=8+f*4.2f;float dash=Mathf.Sin((u+v)*.6f+phi);
                    if(d>28&&d<31&&dash>-.2f)p=Col(0xffb44d,210);
                    if(Mathf.Abs(d-sweep)<1.1f&&d<30)p=Col(0xffdf9a,185);
                    if((Mathf.Abs(u)<3||Mathf.Abs(v)<3)&&d<26&&d>7&&Mathf.Sin(d*.55f-phi)>.3f)p=Col(0xf0ad4e,130);
                }
                else
                {
                    float spread=5+f*4.1f;
                    for(int i=0;i<7;i++)
                    {
                        float t=i*2*Mathf.PI/7+.12f;float px=Mathf.Cos(t)*spread,py=Mathf.Sin(t)*spread;float d=Vector2.Distance(new Vector2(u,v),new Vector2(px,py));
                        if(d<(k==Kind.SyrupDrop?4.2f:2.5f)-f*.26f)p=Col(k==Kind.SyrupDrop?(d<1.7f?0xffdf8d:0xc77a31):(d<1?0xfff4c1:0xefac52));
                    }
                }
                c[y*N+x]=p;
            }
            var t2=new Texture2D(N,N,TextureFormat.RGBA32,false){name="Original "+k+" FX "+f,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};t2.SetPixels32(c);t2.Apply(false,true);
            result[f]=Sprite.Create(t2,new Rect(0,0,N,N),new Vector2(.5f,.5f),N,0,SpriteMeshType.FullRect);result[f].name=t2.name;
        }
        cache[k]=result;return result;
    }
}

/// <summary>Uses the existing original spike/syrup art. Only the rendered
/// copy rotates or stretches; the real projectile collider and body remain.</summary>
public sealed class ProjectileFlightArt:MonoBehaviour
{
    SpriteRenderer source,copy;Rigidbody2D body;float age,lifetime;bool syrup,impacted;
    public bool Syrup=>syrup;public SpriteRenderer Rendered=>copy;public float VisualAngle=>copy!=null?copy.transform.localEulerAngles.z:0;
    public static void Install(SyrupBallProjectile projectile,bool isSyrup,float life)
    {
        var sr=projectile.GetComponentsInChildren<SpriteRenderer>(true);SpriteRenderer original=null;
        foreach(var s in sr)if(s.enabled&&s.sprite!=null){original=s;break;}
        if(original==null||projectile.GetComponent<ProjectileFlightArt>()!=null)return;
        var a=projectile.gameObject.AddComponent<ProjectileFlightArt>();a.source=original;a.body=projectile.GetComponent<Rigidbody2D>();a.syrup=isSyrup;a.lifetime=life;
        RegionalAttackArt.Warm(isSyrup?RegionalAttackArt.Kind.SyrupDrop:RegionalAttackArt.Kind.Spark);
        var o=new GameObject(isSyrup?"Original syrup flight skin":"Original spike ball flight skin");o.transform.SetParent(original.transform,false);
        a.copy=o.AddComponent<SpriteRenderer>();a.copy.sprite=original.sprite;a.copy.sharedMaterial=original.sharedMaterial;a.copy.sortingLayerID=original.sortingLayerID;a.copy.sortingOrder=original.sortingOrder;a.copy.color=original.color;a.copy.flipX=original.flipX;a.copy.flipY=original.flipY;
        original.enabled=false;
    }
    void LateUpdate()
    {
        if(copy==null)return;age+=Time.deltaTime;float phase=age*19;
        var speed=body!=null?body.linearVelocity:Vector2.zero;
        copy.transform.localRotation=Quaternion.Euler(0,0,syrup?Mathf.Atan2(speed.y,speed.x)*Mathf.Rad2Deg+7*Mathf.Sin(phase):age*360);
        copy.transform.localScale=syrup?new Vector3(1.08f+.06f*Mathf.Sin(phase),.94f-.06f*Mathf.Sin(phase),1):Vector3.one;
        var color=source!=null?source.color:Color.white;float fade=Mathf.Clamp01((lifetime-age)/.15f);color.a*=fade;copy.color=color;
    }
    public void Contact(){if(impacted)return;impacted=true;RegionalAttackArt.Impact(transform.position,syrup);}
}
