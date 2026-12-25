// The Charger's lane (F08b): draws the sprite as usual, but fades it at both ends of the lane, so it has no hard edge
// in front of the Charger or at the wall. Short lanes get shorter fades, so their middle is always fully shown. Opacity
// fades the whole lane when the warning appears and disappears. ChargerLaneView sets the hidden values. Based on URP's
// "Universal Render Pipeline/2D/Sprite-Unlit-Default" (17.3.0), with the same blending and sprite handling; the
// material's own tint, its ZWrite option and the debug views are left out.
Shader "Dashblade/Lane Fade"
{
    Properties
    {
        [HideInInspector] _MainTex ("Sprite Texture", 2D) = "white" {}
        _FadeLength ("Fade Length (units from the Charger's edge until the lane is fully shown)", Float) = 2
        _EndFadeLength ("End Fade Length (units over which it fades at the wall)", Float) = 0.75
        [HideInInspector] _FadeStart ("Fade Start (units from the Charger's centre: its edge)", Float) = 0.5
        [HideInInspector] _SpriteLength ("Sprite Length", Float) = 1
        [HideInInspector] _LaneLength ("Lane Length", Float) = 1
        [HideInInspector] _Opacity ("Opacity", Float) = 1
    }

    SubShader
    {
        // The fade reads the sprite's own coordinates, which batching on the CPU would replace with world positions.
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "DisableBatching" = "True" }

        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            #pragma vertex LaneVertex
            #pragma fragment LaneFragment

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
                UNITY_SKINNED_VERTEX_INPUTS
            };

            struct Varyings
            {
                COMMON_2D_OUTPUTS
                half4 color : COLOR;
                float fromStart : TEXCOORD7;
            };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"

            #pragma multi_compile_instancing
            #pragma multi_compile _ SKINNED_SPRITE

            CBUFFER_START(UnityPerMaterial)
                float _FadeStart;
                float _FadeLength;
                float _EndFadeLength;
                float _SpriteLength;
                float _LaneLength;
                float _Opacity;
            CBUFFER_END

            Varyings LaneVertex(Attributes input)
            {
                UNITY_SKINNED_VERTEX_COMPUTE(input);
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);

                Varyings o = CommonUnlitVertex(input);
                o.color = input.color * unity_SpriteColor;

                // The sprite's pivot is its centre, and the lane runs along +X.
                o.fromStart = input.positionOS.x + _SpriteLength * 0.5;
                return o;
            }

            half4 LaneFragment(Varyings input) : SV_Target
            {
                half4 colour = input.color * SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);

                float room = max(_LaneLength - _FadeStart, 0.001);
                float startFade = max(min(_FadeLength, room * 0.5), 0.0001);
                float endFade = max(min(_EndFadeLength, room * 0.25), 0.0001);
                colour.a *= smoothstep(0.0, startFade, input.fromStart - _FadeStart);
                colour.a *= smoothstep(0.0, endFade, _LaneLength - input.fromStart);
                colour.a *= _Opacity;
                return colour;
            }
            ENDHLSL
        }
    }
}
