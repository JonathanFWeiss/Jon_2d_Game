Shader "BreakfastWar/Legacy Surface Presentation"
{
    Properties
    {
        _MainTex("Existing rectangle shape",2D)="white"{}
        _SurfaceTex("Original slate stone atlas",2D)="white"{}
        _Mode("0 water, 1 concealed stone, 2 fragile stone, 3 lava, 4 spikes, 5 saw, 6 beam",Float)=0
        _TopY("Actual renderer surface height",Float)=0
        _Height("Actual renderer height",Float)=4
        _WallCenterX("Fragile wall center",Float)=0
        _Color("Base tint",Color)=(1,1,1,1)
        _Deep("Fluid deep color",Color)=(.025,.10,.15,.84)
        _Shallow("Fluid shallow color",Color)=(.075,.31,.39,.66)
        _Rim("Surface ripple",Color)=(.39,.72,.76,.78)
        _LocalMinY("Hazard sprite local bottom",Float)=-.5
        _LocalHeight("Hazard sprite local height",Float)=1
        _LocalHalfWidth("Hazard sprite local half width",Float)=.5
        [MaterialToggle] _ZWrite("ZWrite",Float)=0
        [HideInInspector] _RendererColor("RendererColor",Color)=(1,1,1,1)
        [HideInInspector] _AlphaTex("External Alpha",2D)="white"{}
        [HideInInspector] _EnableExternalAlpha("Enable External Alpha",Float)=0
    }
    SubShader
    {
        Tags {"Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline"}
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite [_ZWrite]
        Pass
        {
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #pragma vertex V
            #pragma fragment F
            #pragma multi_compile_instancing
            struct Attributes { COMMON_2D_INPUTS half4 color:COLOR; };
            struct Varyings { COMMON_2D_OUTPUTS half4 color:COLOR; float2 world:TEXCOORD4; float2 localPos:TEXCOORD5; };
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"
            TEXTURE2D(_SurfaceTex); SAMPLER(sampler_SurfaceTex);
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _Deep;
                half4 _Shallow;
                half4 _Rim;
                float _Mode;
                float _TopY;
                float _Height;
                float _WallCenterX;
                float _LocalMinY;
                float _LocalHeight;
                float _LocalHalfWidth;
            CBUFFER_END
            Varyings V(Attributes input)
            {
                SetUpSpriteInstanceProperties();
                input.positionOS=UnityFlipSprite(input.positionOS,unity_SpriteProps.xy);
                Varyings o=CommonUnlitVertex(input);
                o.color=input.color*_Color*unity_SpriteColor;
                o.world=TransformObjectToWorld(input.positionOS).xy;
                o.localPos=input.positionOS.xy;
                return o;
            }
            half4 F(Varyings input):SV_Target
            {
                half alpha=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,input.uv).a*input.color.a;
                if(_Mode>5.5)
                {
                    float u=saturate(abs(input.localPos.x)/max(.01,_LocalHalfWidth));
                    float v=(input.localPos.y-_LocalMinY)/max(.01,_LocalHeight);
                    float signal=.78+.22*sin(v*74-_Time.y*2.1);
                    half3 c=lerp(half3(.15,.11,.30),half3(.56,.94,1),1-smoothstep(.16,.69,u));
                    c=lerp(c,half3(.96,.55,.22),smoothstep(.73,.96,u));
                    return half4(c*signal*input.color.rgb,alpha);
                }
                if(_Mode>4.5)
                {
                    float2 p=float2(input.localPos.x/max(.01,_LocalHalfWidth),(input.localPos.y-_LocalMinY)/max(.01,_LocalHeight)*2-1);
                    float r=length(p);float rings=abs(frac(r*9)-.5);
                    float a=atan2(p.y,p.x);float teeth=step(.2,sin(a*12));
                    half3 c=lerp(half3(.13,.17,.20),half3(.62,.78,.78),smoothstep(.24,.94,r));
                    c+=half3(.11,.15,.17)*(1-smoothstep(.095,.18,rings));
                    c=lerp(c,half3(.97,.49,.13),smoothstep(.29,.41,r)*(1-smoothstep(.48,.55,r))*teeth);
                    c=lerp(c,half3(.94,.99,.95),smoothstep(.81,.98,r)*.76);
                    return half4(saturate(c)*input.color.rgb,alpha);
                }
                if(_Mode>3.5)
                {
                    float t=saturate((input.localPos.y-_LocalMinY)/max(.01,_LocalHeight));
                    float x=floor(input.localPos.x*22)/22;
                    float facet=step(.0,sin(x*22+t*10));
                    half3 steel=lerp(half3(.11,.15,.20),half3(.85,.93,.90),smoothstep(.12,.98,t));
                    steel*=lerp(.78,1,facet);
                    steel=lerp(steel,half3(.74,.30,.075),1-smoothstep(.06,.25,t));
                    return half4(steel*input.color.rgb,alpha);
                }
                if(_Mode>2.5)
                {
                    // Original scalding caramel: angular lava crust islands,
                    // glowing fissures and a stable high-contrast surface lip.
                    float2 p=floor(input.world*16)/16;
                    float depth=max(0,_TopY-p.y);
                    float h=saturate(depth/max(.1,_Height));
                    float2 q=p*float2(1.22,1.75)+float2(.20*sin(p.y*3.5+_Time.y*.33),.13*sin(p.x*2.2));
                    float2 cell=floor(q);float2 f=frac(q);
                    float nearest=10,second=10;
                    [unroll] for(int j=-1;j<=1;j++)
                    {
                        [unroll] for(int i=-1;i<=1;i++)
                        {
                            float2 n=float2(i,j),id=cell+n;
                            float2 site=.13+.74*frac(sin(float2(dot(id,float2(12.9898,78.233)),dot(id,float2(63.7264,10.873))))*43758.5453);
                            float2 delta=n+site-f;float d=dot(delta,delta);
                            if(d<nearest){second=nearest;nearest=d;}else if(d<second){second=d;}
                        }
                    }
                    float fissure=sqrt(second)-sqrt(nearest);
                    float glow=1-smoothstep(.035,.15,fissure);
                    half3 bulk=lerp(half3(.43,.065,.021),half3(.12,.015,.025),h);
                    half3 molten=lerp(bulk,half3(.99,.37,.055),glow*(.88-.40*h));
                    float2 bubbleCell=frac(p*float2(.61,1.12)+float2(0,-_Time.y*.13))-.5;
                    float bubble=1-smoothstep(.10,.17,length(bubbleCell));
                    molten+=half3(.13,.045,.004)*bubble*(1-h);
                    float wave=.045*sin(p.x*2.1+_Time.y*.55);
                    float lip=1-smoothstep(.055,.17,abs(depth-.055-wave));
                    molten=lerp(molten,half3(1,.83,.35),lip*.96);
                    return half4(saturate(molten)*input.color.rgb,alpha*lerp(.94,1,lip));
                }
                // Concealment uses the original stone texture, not a black
                // placeholder. Alpha stays under the existing fade script.
                if(_Mode>.5)
                {
                    float2 tile=frac(input.world);
                    half3 stone=SAMPLE_TEXTURE2D(_SurfaceTex,sampler_SurfaceTex,tile*.493+float2(.5035,.5035)).rgb;
                    if(_Mode>1.5)
                    {
                        float depth=max(0,_TopY-input.world.y);
                        float fissureCenter=_WallCenterX+.12*sin(depth*3.2)+.095*sin(depth*8.1);
                        float secondaryCenter=_WallCenterX+.42*abs(frac(depth*.43)-.5)*2+.07*sin(depth*11);
                        float d=min(abs(input.world.x-fissureCenter),abs(input.world.x-secondaryCenter));
                        half fissure=(1-smoothstep(.025,.075,d));
                        half bevel=smoothstep(.045,.095,d)*(1-smoothstep(.095,.13,d));
                        half3 fragile=lerp(stone*1.15,half3(.017,.025,.038),fissure*.93);
                        fragile+=half3(.26,.30,.39)*bevel*.65;
                        return half4(fragile*input.color.rgb,alpha);
                    }
                    return half4(stone*.66*input.color.rgb,alpha);
                }
                float depth=max(0,_TopY-input.world.y);
                half4 color=lerp(_Shallow,_Deep,saturate(depth/max(.1,_Height)));
                // Stable, pixel-aligned broken ripple bands: no flash and no
                // surface position changes. Each band is cosmetic only.
                float px=floor(input.world.x*12.0)/12.0;
                float phase=sin(px*1.75+_Time.y*.45)*.045;
                float thin=1-smoothstep(.035,.095,abs(depth-.045-phase));
                float broken=step(.32,frac(px*.51+sin(px*.31)*.2));
                half band=(1-smoothstep(.015,.055,abs(frac((depth+phase)*.85)-.12)))*broken*.12;
                color.rgb=lerp(color.rgb,_Rim.rgb,saturate(thin*.82+band));
                color.a=lerp(color.a,_Rim.a,thin*.76);
                return half4(color.rgb*input.color.rgb,color.a*alpha);
            }
            ENDHLSL
        }
    }
}
