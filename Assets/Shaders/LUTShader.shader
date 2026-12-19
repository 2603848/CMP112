Shader "Custom/LUTShader"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        	Lighting Off
	        Cull [Off]
	        ZTest [unity_GUIZTestMode]
	        ZWrite Off
	        Fog { Mode Off }
	        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            static const int LUT_TABLE_SIZE = 8;
            float4 _FromColours[LUT_TABLE_SIZE];
            float4 _ToColours[LUT_TABLE_SIZE];
            int _NumColours;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _BaseMap_ST;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                return OUT;
            }
            bool Approx(float x, float y)
            {
                float4 dist = abs(x - y);
                return dist <= 0.004; 
            }
            half4 frag(Varyings IN) : SV_Target
            {
                float4 colour = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv);
                for (int i = 0; i < _NumColours; i++)
                { 
                    //if (_FromColours[i].r == colour.r && _FromColours[i].g == colour.g && _FromColours[i].b == colour.b)
                    if (Approx(colour.r, _FromColours[i].r) && Approx(colour.g ,_FromColours[i].g) && Approx(colour.b ,_FromColours[i].b))
                    {
                        return _ToColours[i];
                    }
                }
                return (colour);
            }
            ENDHLSL
        }
    }
}
