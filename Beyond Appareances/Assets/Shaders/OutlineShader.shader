Shader "Custom/OutlineShaderGlow"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _OutlineColor ("Outline Color", Color) = (1,1,0,1)
        _OutlineSize ("Outline Size", Range(0,5)) = 1
        _OutlineEnabled ("Outline Enabled", Float) = 0
        _GlowStrength ("Glow Strength", Range(0,2)) = 1
        _GlowSpeed ("Glow Speed", Range(0,10)) = 2
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        Lighting Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;

            fixed4 _OutlineColor;
            float _OutlineSize;
            float _OutlineEnabled;

            float _GlowStrength;
            float _GlowSpeed;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 texCol = tex2D(_MainTex, i.uv) * _Color;

                if (texCol.a < 0.1)
                {
                    if (_OutlineEnabled > 0.5)
                    {
                        float2 offset = _OutlineSize / _ScreenParams.xy;
                        float alphaN = 0.0;

                        alphaN += tex2D(_MainTex, i.uv + float2(offset.x, 0)).a;
                        alphaN += tex2D(_MainTex, i.uv - float2(offset.x, 0)).a;
                        alphaN += tex2D(_MainTex, i.uv + float2(0, offset.y)).a;
                        alphaN += tex2D(_MainTex, i.uv - float2(0, offset.y)).a;

                             if (alphaN > 0.0)
                             {
                                 float glow = (sin(_Time.y * _GlowSpeed) * 0.5 + 0.5) * _GlowStrength;
                                 return _OutlineColor * (1 + glow * 0.5);
                             }
                    }
                    discard;
                }

                return texCol;
            }
            ENDCG
        }
    }
}
