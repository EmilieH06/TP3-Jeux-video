
Shader "Custom/URP/UnfoggedGlow"
{
    Properties
    {
        _GlowColor ("Glow Color", Color) = (1, 0.5, 0.1, 1)
        _GlowIntensity ("Glow Intensity", Range(0, 10)) = 3
        _GlowPower ("Glow Falloff", Range(0.5, 8)) = 2
        _GlowCenter ("Glow Center", Vector) = (0, 0, 0, 0)
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
        }

        Pass
        {
            Name "UnfoggedGlow"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha One
            ZWrite Off
            ZTest LEqual
            Cull Back

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _GlowColor;
                float _GlowIntensity;
                float _GlowPower;
                float4 _GlowCenter;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;

                output.positionWS =
                    TransformObjectToWorld(input.positionOS.xyz);

                output.positionHCS =
                    TransformWorldToHClip(output.positionWS);

                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float distanceFromLight =
                    distance(input.positionWS, _GlowCenter.xyz);

                float radius = 0.5;

                float glow = saturate(
                    1.0 - distanceFromLight / radius
                );

                glow = pow(glow, _GlowPower);

                half3 color = _GlowColor.rgb * _GlowIntensity;

                return half4(color, glow);
            }

            ENDHLSL
        }
    }
}
