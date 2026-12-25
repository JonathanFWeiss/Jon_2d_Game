Shader "BreakfastWar/Legacy Terrain Masked"
{
    Properties
    {
        [PerRendererData] _MainTex("Existing shape mask",2D)="white"{}
        _MaskTex("2D lighting mask",2D)="white"{}
        _NormalMap("Normal",2D)="bump"{}
        _SurfaceTex("Original regional surface atlas",2D)="white"{}
        _EdgeTint("Readable original edge tint",Color)=(.8,.83,.75,1)
        _GridOrigin("World grid origin",Vector)=(0,0,0,0)
        _GridStep("World grid spacing",Vector)=(1,1,0,0)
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
            Tags {"LightMode"="Universal2D"}
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/ShapeLightShared.hlsl"
            #pragma vertex SurfaceVertex
            #pragma fragment SurfaceFragment
            #pragma multi_compile_instancing
            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
            };
            struct Varyings
            {
                COMMON_2D_LIT_OUTPUTS
                half4 color : COLOR;
                float2 terrainWorld : TEXCOORD4;
            };
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Lit2DCommon.hlsl"
            TEXTURE2D(_SurfaceTex);
            SAMPLER(sampler_SurfaceTex);
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _EdgeTint;
                float4 _GridOrigin;
                float4 _GridStep;
            CBUFFER_END
            Varyings SurfaceVertex(Attributes input)
            {
                SetUpSpriteInstanceProperties();
                input.positionOS=UnityFlipSprite(input.positionOS,unity_SpriteProps.xy);
                Varyings output=CommonLitVertex(input);
                output.color=input.color*_Color*unity_SpriteColor;
                output.terrainWorld=TransformObjectToWorld(input.positionOS).xy;
                return output;
            }
            half4 SurfaceFragment(Varyings input):SV_Target
            {
                half4 existing=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,input.uv);
                // Existing alpha and sprite mesh are the only visible silhouette.
                // World-aligned texture is sampled from the dark body quadrant of
                // the original regional atlas. Preserve light bevels of slopes
                // instead of imposing an arbitrary flat edge across them.
                float2 localCell=frac((input.terrainWorld-_GridOrigin.xy)/max(abs(_GridStep.xy),.0001));
                float2 bodyUV=localCell*.493+float2(.5035,.5035);
                half3 originalBody=SAMPLE_TEXTURE2D(_SurfaceTex,sampler_SurfaceTex,bodyUV).rgb;
                half luminance=dot(existing.rgb,half3(.2126,.7152,.0722));
                half edge=smoothstep(.38,.73,luminance);
                half3 relief=originalBody*lerp(.62,1.16,luminance);
                half3 recolored=lerp(relief,_EdgeTint.rgb,edge*.86)*input.color.rgb;
                half alpha=existing.a*input.color.a;
                half4 mask=SAMPLE_TEXTURE2D(_MaskTex,sampler_MaskTex,input.uv);
                SurfaceData2D surface;
                InputData2D data;
                InitializeSurfaceData(recolored,alpha,mask,half3(0,0,1),surface);
                InitializeInputData(input.uv,input.lightingUV,data);
                return CombinedShapeLightShared(surface,data);
            }
            ENDHLSL
        }
    }
    Fallback "Universal Render Pipeline/2D/Sprite-Lit-Default"
}
