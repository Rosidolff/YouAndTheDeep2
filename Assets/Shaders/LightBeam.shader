// Visible beam of the submarine head light: a fan of triangles that starts at the lamp.
// UV x is the position across the full beam (0 and 1 are its free edges): the free edges fade softly,
// while an edge cut by the visor of the lamp sits inside that range and stays hard, like a shadow of the hull.
// UV y goes along the beam: the light fades with the distance, and it also fades where it meets the floor or a wall.
Shader "YouAndTheDeep/LightBeam"
{
    Properties
    {
        _Color ("Color (alpha = strength)", Color) = (1, 0.85, 0.6, 0.22)
        _EdgeWidth ("Soft Edge Width", Range(0.01, 0.5)) = 0.25
        _LengthFade ("Length Fade", Range(0.2, 4)) = 1.3
        _DepthFade ("Depth Fade Distance", Float) = 1.5
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend One One
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _EdgeWidth;
                half _LengthFade;
                float _DepthFade;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 screenPos : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs positions = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = positions.positionCS;
                output.uv = input.uv;
                output.screenPos = ComputeScreenPos(positions.positionCS);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // Soft only near the free edges of the beam
                half across = smoothstep(0.0, _EdgeWidth, input.uv.x) * smoothstep(0.0, _EdgeWidth, 1.0 - input.uv.x);

                // Strong at the lamp, fading with the distance
                half along = pow(saturate(1.0 - input.uv.y), _LengthFade);

                // Fade where the beam meets the floor or a wall
                float2 screenUV = input.screenPos.xy / input.screenPos.w;
                float sceneDepth = LinearEyeDepth(SampleSceneDepth(screenUV), _ZBufferParams);
                half depthFade = saturate((sceneDepth - input.screenPos.w) / _DepthFade);

                half strength = _Color.a * across * along * depthFade;
                return half4(_Color.rgb * strength, 0);
            }
            ENDHLSL
        }
    }
}
