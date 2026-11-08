Shader "Custom/URPCheckerboardLit"
{
    Properties
    {
        [Header(Checkerboard Settings)]
        _ColorA ("Color A", Color) = (1, 1, 1, 1)
        _ColorB ("Color B", Color) = (0.1, 0.1, 0.1, 1)
        _GridCount ("Grid Count (X, Y)", Vector) = (3, 3, 0, 0)
        [Toggle(_ADAPT_SCALE)] _AdaptScale ("Adapt To Transform Scale (Maintain Square)", Float) = 0

        [Header(Lighting Settings)]
        _Smoothness ("Smoothness", Range(0, 1)) = 0.5
    }

    SubShader
    {
        Tags 
        { 
            "RenderType" = "Opaque" 
            "RenderPipeline" = "UniversalPipeline" 
            "Queue" = "Geometry" 
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            // URP 光照與陰影關鍵字
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_instancing
            #pragma shader_feature_local _ADAPT_SCALE

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS   : POSITION;
                float3 normalOS     : NORMAL;
                float2 uv           : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS   : SV_POSITION;
                float3 positionWS   : TEXCOORD0;
                float3 normalWS     : TEXCOORD1;
                float2 uv           : TEXCOORD2;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _ColorA;
                float4 _ColorB;
                float4 _GridCount;
                half _Smoothness;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);

                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);

                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.normalWS = normInputs.normalWS;
                output.uv = input.uv;

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);

                float2 uv = input.uv;

                #if defined(_ADAPT_SCALE)
                // 取得物件在世界空間中的 Transform 縮放比例 (X, Y)
                float scaleX = length(float3(unity_ObjectToWorld._m00, unity_ObjectToWorld._m10, unity_ObjectToWorld._m20));
                float scaleY = length(float3(unity_ObjectToWorld._m01, unity_ObjectToWorld._m11, unity_ObjectToWorld._m21));
                float2 scale = max(float2(scaleX, scaleY), 0.0001);

                // 依長寬比調整 UV，保持格子為正方形
                uv *= (scale / min(scale.x, scale.y));
                #endif

                // 3x3 棋盤格運算
                float2 grid = floor(uv * _GridCount.xy);
                float checker = step(0.25, frac((grid.x + grid.y) * 0.5));
                half3 albedo = lerp(_ColorA.rgb, _ColorB.rgb, checker);

                // 光照計算
                float3 normalWS = normalize(input.normalWS);
                float3 viewDirWS = SafeNormalize(GetCameraPositionWS() - input.positionWS);

                // 主光源 (含陰影)
                float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                Light mainLight = GetMainLight(shadowCoord);
                half NdotL = saturate(dot(normalWS, mainLight.direction));
                half3 directLighting = mainLight.color * (mainLight.distanceAttenuation * mainLight.shadowAttenuation * NdotL);

                // 環境光 (Spherical Harmonics)
                half3 ambient = SampleSH(normalWS);

                // 額外光源 (點光源 / 聚光燈)
                half3 additionalLighting = 0;
                #if defined(_ADDITIONAL_LIGHTS)
                uint lightCount = GetAdditionalLightsCount();
                for (uint i = 0u; i < lightCount; ++i)
                {
                    Light addLight = GetAdditionalLight(i, input.positionWS);
                    half addNdotL = saturate(dot(normalWS, addLight.direction));
                    additionalLighting += addLight.color * (addLight.distanceAttenuation * addLight.shadowAttenuation * addNdotL);
                }
                #endif

                // 鏡面高光 (Blinn-Phong)
                half3 halfDir = SafeNormalize(mainLight.direction + viewDirWS);
                half spec = pow(saturate(dot(normalWS, halfDir)), exp2(10.0 * _Smoothness + 1.0)) * _Smoothness;
                half3 specularLighting = mainLight.color * spec * mainLight.shadowAttenuation;

                half3 finalColor = albedo * (ambient + directLighting + additionalLighting) + specularLighting;

                return half4(finalColor, 1.0);
            }
            ENDHLSL
        }

        // 支援投射陰影與深度圖
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }
}