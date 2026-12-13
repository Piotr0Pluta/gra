Shader "Game/DrzewoWiatr"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (1,1,1,1)
        _SilaWiatru ("Sila Wiatru", Float) = 0.15
        _PredkoscWiatru ("Predkosc Wiatru", Float) = 1.5
        _CzestotliwoscWiatru ("Czestotliwosc Wiatru", Float) = 0.35
        _WysokoscPnia ("Wysokosc Pnia", Float) = 2
        _WysokoscDrzewa ("Wysokosc Drzewa", Float) = 6
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _SilaWiatru;
                float _PredkoscWiatru;
                float _CzestotliwoscWiatru;
                float _WysokoscPnia;
                float _WysokoscDrzewa;
            CBUFFER_END

            UNITY_INSTANCING_BUFFER_START(Drzewo)
            UNITY_INSTANCING_BUFFER_END(Drzewo)

            float3 WindPosition(float3 posOS)
            {
                float denominator = max(_WysokoscDrzewa - _WysokoscPnia, 0.001);
                float maska = saturate((posOS.y - _WysokoscPnia) / denominator);
                maska *= maska;
                float3 posWS = TransformObjectToWorld(posOS);
                float faza = dot(posWS.xz, float2(0.7, 0.3)) * _CzestotliwoscWiatru + _Time.y * _PredkoscWiatru;
                float2 ruch = float2(sin(faza), cos(faza * 0.8) * 0.5);
                float harmoniczny = sin(faza * 2.1 + posOS.y * 0.7) * 0.12;
                posWS.xz += (ruch + float2(harmoniczny, harmoniczny * 0.6)) * _SilaWiatru * maska;
                return TransformWorldToObject(posWS);
            }

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                float3 displacedOS = WindPosition(input.positionOS.xyz);
                VertexPositionInputs positionInputs = GetVertexPositionInputs(displacedOS);
                output.positionHCS = positionInputs.positionCS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.color = input.color;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Light mainLight = GetMainLight();
                half3 normalWS = normalize(input.normalWS);
                half3 albedo = input.color.rgb * _BaseColor.rgb;
                half3 ambient = SampleSH(normalWS);
                half diffuse = saturate(dot(normalWS, normalize(mainLight.direction)));
                half3 lighting = ambient + mainLight.color * diffuse;
                return half4(albedo * lighting, input.color.a * _BaseColor.a);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex DepthVert
            #pragma fragment DepthFrag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _SilaWiatru;
                float _PredkoscWiatru;
                float _CzestotliwoscWiatru;
                float _WysokoscPnia;
                float _WysokoscDrzewa;
            CBUFFER_END

            UNITY_INSTANCING_BUFFER_START(DrzewoDepth)
            UNITY_INSTANCING_BUFFER_END(DrzewoDepth)

            float3 WindPositionDepth(float3 posOS)
            {
                float denominator = max(_WysokoscDrzewa - _WysokoscPnia, 0.001);
                float maska = saturate((posOS.y - _WysokoscPnia) / denominator);
                maska *= maska;
                float3 posWS = TransformObjectToWorld(posOS);
                float faza = dot(posWS.xz, float2(0.7, 0.3)) * _CzestotliwoscWiatru + _Time.y * _PredkoscWiatru;
                float2 ruch = float2(sin(faza), cos(faza * 0.8) * 0.5);
                float harmoniczny = sin(faza * 2.1 + posOS.y * 0.7) * 0.12;
                posWS.xz += (ruch + float2(harmoniczny, harmoniczny * 0.6)) * _SilaWiatru * maska;
                return TransformWorldToObject(posWS);
            }

            Varyings DepthVert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                output.positionHCS = TransformObjectToHClip(WindPositionDepth(input.positionOS.xyz));
                return output;
            }

            half4 DepthFrag(Varyings input) : SV_TARGET
            {
                return 0;
            }
            ENDHLSL
        }
    }
    FallBack Off
}
