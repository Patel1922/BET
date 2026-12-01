
Shader "BET/PixelRiverFlow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _FlowSpeed ("Flow Speed", Float) = 1
        _FlowStrength ("Flow Strength", Range(0, 0.02)) = 0.004
        _WaterLine ("Water Line", Range(0, 1)) = 0.60
    }

    SubShader
    {
        Tags
        {
            "RenderType"="Transparent"
            "Queue"="Transparent"
            "RenderPipeline"="UniversalPipeline"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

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

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            float _FlowSpeed;
            float _FlowStrength;
            float _WaterLine;

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionHCS =
                    TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;

                // Only animate the water below the riverbank.
                float waterMask =
                    1.0 - smoothstep(
                        _WaterLine - 0.02,
                        _WaterLine,
                        uv.y
                    );

                // Gentle flowing-water distortion.
                float wave =
                    sin(uv.y * 85.0 + _Time.y * _FlowSpeed)
                    * _FlowStrength;

                wave +=
                    sin(uv.y * 147.0 - _Time.y * _FlowSpeed * 0.7)
                    * _FlowStrength * 0.4;

                uv.x += wave * waterMask;
                uv.x = clamp(uv.x, 0.001, 0.999);

                return SAMPLE_TEXTURE2D(
                    _MainTex,
                    sampler_MainTex,
                    uv
                );
            }
            ENDHLSL
        }
    }
}
