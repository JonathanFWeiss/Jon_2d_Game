using UnityEngine;

/// <summary>Small original procedural pixel-art textures for existing attack
/// renderers. These never add colliders or change warning, damage or trajectory.</summary>
public static class OriginalAttackArt
{
    static Sprite flame,glass;
    public static Sprite FlameStreak()
    {
        if(flame!=null)return flame;
        const int N=48;
        var t=new Texture2D(N,N,TextureFormat.RGBA32,false){name="Gold-white exhaust flame",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        var px=new Color32[N*N];
        for(int y=0;y<N;y++)for(int x=0;x<N;x++)
        {
            float v=y/(N-1f),u=(x-(N-1)*.5f)/((N-1)*.5f);
            float bend=.13f*Mathf.Sin(v*18)+.07f*Mathf.Sin(v*39);
            float width=.12f+.76f*Mathf.Pow(v,.32f)+.12f*Mathf.Sin(v*25);
            float ratio=Mathf.Abs(u-bend)/Mathf.Max(.1f,width);
            if(ratio>1f)continue;
            float fade=Mathf.Clamp01(v*10f)*Mathf.Clamp01((1.03f-v)*16f);
            Color32 c=ratio<.25f?new Color32(255,252,213,255):ratio<.53f?new Color32(255,220,128,255):ratio<.78f?new Color32(255,151,55,223):new Color32(227,79,22,153);
            c.a=(byte)(c.a*fade);px[y*N+x]=c;
        }
        t.SetPixels32(px);t.Apply(false,true);flame=Sprite.Create(t,new Rect(0,0,N,N),new Vector2(.5f,.5f),N);flame.name="Original exhaust flame streak";return flame;
    }
    public static Sprite LampGlass()
    {
        if(glass!=null)return glass;
        const int N=28;var t=new Texture2D(N,N,TextureFormat.RGBA32,false){name="Signal lamp beveled lens",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};var px=new Color32[N*N];
        for(int y=0;y<N;y++)for(int x=0;x<N;x++)
        {
            float dx=x-13.5f,dy=y-13.5f,r=Mathf.Sqrt(dx*dx+dy*dy);if(r>13.2f)continue;
            byte v=(byte)(r>11.5f?85:r>10f?175:Mathf.Clamp(217+dx*(-2)+dy*2,80,255));px[y*N+x]=new Color32(v,v,v,255);
            if(dx<-3&&dx>-8&&dy>4&&dy<8)px[y*N+x]=new Color32(255,255,255,255);
        }
        t.SetPixels32(px);t.Apply(false,true);glass=Sprite.Create(t,new Rect(0,0,N,N),new Vector2(.5f,.5f),N);glass.name="Original signal lens";return glass;
    }
}
/// <summary>Small variation only within the existing marked exhaust lane.</summary>
public sealed class ExhaustStreakMotion:MonoBehaviour
{
    Vector3 rest,scale;float seed;
    void Awake(){rest=transform.localPosition;scale=transform.localScale;seed=rest.x*21f;}
    void LateUpdate()
    {
        if(Time.timeScale<=0)return;
        float pulse=Mathf.Sin(Time.time*30f+seed);
        transform.localPosition=rest+Vector3.right*.013f*pulse;
        transform.localScale=new Vector3(scale.x*(1+.13f*pulse),scale.y,scale.z);
    }
}
