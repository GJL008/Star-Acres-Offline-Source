Shader "ex2D/Alpha Blended (Clipping)" {
Properties {
 _MainTex ("Atlas Texture", 2D) = "white" { }
 _ClipRect ("Rect", Vector) = (0,0,0,0)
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
            float4 _ClipRect;
            float4x4 _ClipMatrix;
            struct Varyings
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR0;
                float2 clipPosition : TEXCOORD1;
            };
            Varyings vert(appdata_full v)
            {
                Varyings o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.color = v.color;
                o.clipPosition = mul(_ClipMatrix, mul(unity_ObjectToWorld, v.vertex)).xy;
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                // exClipping passes a local-space center and full width/height.
                clip(0.5 * _ClipRect.zw - abs(i.clipPosition - _ClipRect.xy));
                return tex2D(_MainTex, i.uv) * i.color;
            }
            ENDCG
        }
    }
    Fallback Off
}
