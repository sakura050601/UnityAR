Shader "Custom/OcclusionShader"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white"
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Tags { "Queue" = "Geometry-1" }
        ZWrite On
        ZTest LEqual
        ColorMask 0

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; };

            struct v2f { float4 vertex : SV_POSITION; };

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                return fixed4(0.0, 0.0, 0.0, 0.0);
            }
            ENDCG

        }
        // HLSLPROGRAM

        // #pragma vertex vert
        // #pragma fragment frag

        // #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        // struct Attributes
        // {
            // float4 positionOS : POSITION;
            // float2 uv : TEXCOORD0;
        // };

        // struct Varyings
        // {
            // float4 positionHCS : SV_POSITION;
            // float2 uv : TEXCOORD0;
        // };

        // TEXTURE2D(_BaseMap);
        // SAMPLER(sampler_BaseMap);

        // CBUFFER_START(UnityPerMaterial)
        // half4 _BaseColor;
        // float4 _BaseMap_ST;
        // CBUFFER_END

        // Varyings vert(Attributes IN)
        // {
            // Varyings OUT;
            // OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
            // OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
            // return OUT;
        // }

        // half4 frag(Varyings IN) : SV_Target
        // {
            // half4 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;
            // return color;
        // }
        // ENDHLSL
    }
}
