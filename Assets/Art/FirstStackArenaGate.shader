Shader "BreakfastWar/First Stack Arena Gate"
{
    Properties
    {
        _MainTex("Original barrier sprite shape",2D)="white"{}
        _GateMin("World bottom left",Vector)=(0,0,0,0)
        _GateSize("World extent",Vector)=(1,3,0,0)
        _Color("Tint",Color)=(1,1,1,1)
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
            struct Varyings { COMMON_2D_OUTPUTS half4 color:COLOR; float2 world:TEXCOORD4; };
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float4 _GateMin;
                float4 _GateSize;
            CBUFFER_END
            Varyings V(Attributes input)
            {
                SetUpSpriteInstanceProperties();input.positionOS=UnityFlipSprite(input.positionOS,unity_SpriteProps.xy);
                Varyings o=CommonUnlitVertex(input);o.color=input.color*_Color*unity_SpriteColor;
                o.world=TransformObjectToWorld(input.positionOS).xy;return o;
            }
            half4 F(Varyings input):SV_Target
            {
                half alpha=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,input.uv).a*input.color.a;
                // Original dark solid iron silhouette makes the existing physical
                // closed door readable. Bronze inlays form four reinforced ribs.
                float2 p=saturate((input.world-_GateMin.xy)/max(float2(.05,.05),_GateSize.xy));
                p=floor(p*float2(48,110))/float2(48,110);
                float u=frac(p.x*4.0),rib=1-smoothstep(.16,.28,abs(u-.5));
                float rim=step(p.x,.09)+step(.91,p.x)+step(p.y,.055)+step(.945,p.y);
                float crossbar=1-smoothstep(.027,.047,min(abs(p.y-.18),min(abs(p.y-.50),abs(p.y-.82))));
                float joint=saturate(max(rim,crossbar));
                half3 darkIron=half3(.035,.052,.071);
                half3 iron=half3(.15,.20,.24)+half3(.075,.065,.050)*sin(p.y*16+p.x*8);
                half3 bronze=lerp(half3(.18,.095,.047),half3(.44,.29,.12),saturate(1-abs(u-.42)*5));
                half3 c=lerp(darkIron,iron,rib);c=lerp(c,bronze,joint*.9);
                float bolt=(1-smoothstep(.037,.065,abs(u-.5)))*(1-smoothstep(.009,.018,min(abs(p.y-.18),min(abs(p.y-.5),abs(p.y-.82)))));
                c+=half3(.31,.21,.10)*bolt;
                c+=half3(.07,.09,.10)*step(.06,p.x)*step(p.x,.12);
                return half4(c*input.color.rgb,alpha);
            }
            ENDHLSL
        }
    }
}
