Shader "Game/WaterLowPoly"
{
    Properties
    {
        _KolorPlytki ("Kolor plytki", Color) = (0.18,0.58,0.64,1)
        _KolorGleboki ("Kolor gleboki", Color) = (0.03,0.20,0.32,1)
        _Predkosc ("Predkosc fal", Float) = 0.8
        _Czestotliwosc ("Czestotliwosc fal", Float) = 0.35
        _Amplituda ("Amplituda fal", Float) = 0.08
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
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 positionOS : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _KolorPlytki;
                half4 _KolorGleboki;
                float _Predkosc;
                float _Czestotliwosc;
                float _Amplituda;
            CBUFFER_END

            float3 WavePosition(float3 positionOS)
            {
                positionOS.y += sin(_Time.y * _Predkosc + positionOS.x * _Czestotliwosc) * _Amplituda;
                return positionOS;
            }

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                float3 displaced = WavePosition(input.positionOS.xyz);
                VertexPositionInputs positionInputs = GetVertexPositionInputs(displaced);
                output.positionHCS = positionInputs.positionCS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.positionOS = displaced;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float puls = 0.5 + 0.5 * sin(_Time.y * _Predkosc * 0.55 + input.positionOS.x * 0.12);
                half3 albedo = lerp(_KolorPlytki.rgb, _KolorGleboki.rgb, puls);
                Light mainLight = GetMainLight();
                half3 normalWS = normalize(input.normalWS);
                half3 ambient = SampleSH(normalWS);
                half diffuse = saturate(dot(normalWS, normalize(mainLight.direction)));
                half3 lighting = ambient + mainLight.color * diffuse;
                return half4(albedo * lighting, 1.0h);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
