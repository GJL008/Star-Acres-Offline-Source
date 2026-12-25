Shader "Nyanko/Alpha Blended" {
Properties {
 _MainTex ("Atlas Texture", 2D) = "white" { }
 _AlphaTex ("Alpha Texture", 2D) = "white" { }
 _MainColor ("Add Color", Color) = (0,0,0,0)
}
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler2D _AlphaTex;
            float4 _AlphaTex_ST;
            half4 _MainColor;
            struct Varyings
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR0;
                float2 maskUV : TEXCOORD1;
            };
            Varyings vert(appdata_full v)
            {
                Varyings o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.color = v.color;
                o.maskUV = TRANSFORM_TEX(v.texcoord, _AlphaTex);
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                half4 c = tex2D(_MainTex, i.uv);
                c.a = tex2D(_AlphaTex, i.maskUV).r;
                c *= i.color;
                c.rgb += _MainColor.rgb;
                return c;
            }
            ENDCG
        }
    }
    Fallback Off
}
