Shader "Custom/ToonShader"
{
    Properties
    {
        _MainTex ("主纹理", 2D) = "white" {}
        _Color ("主颜色", Color) = (1, 1, 1, 1)
        _RampTex ("渐变纹理 (RGB)", 2D) = "white" {}
        _OutlineColor ("描边颜色", Color) = (0, 0, 0, 1)
        _OutlineWidth ("描边宽度", Range(0, 0.1)) = 0.02
        _ShadowStrength ("阴影强度", Range(0, 1)) = 0.5
        _CelLevels ("卡通层级", Range(1, 10)) = 3
    }
    
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 200
        
        // 描边Pass
        Pass
        {
            Name "OUTLINE"
            Cull Front
            ZWrite On
            ZTest LEqual
            ColorMask RGB
            Blend SrcAlpha OneMinusSrcAlpha
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };
            
            struct v2f
            {
                float4 pos : SV_POSITION;
            };
            
            float _OutlineWidth;
            float4 _OutlineColor;
            
            v2f vert(appdata v)
            {
                v2f o;
                float3 norm = normalize(v.normal);
                float3 pos = v.vertex.xyz + norm * _OutlineWidth;
                o.pos = UnityObjectToClipPos(float4(pos, 1.0));
                return o;
            }
            
            float4 frag(v2f i) : SV_Target
            {
                return _OutlineColor;
            }
            ENDCG
        }
        
        // 主渲染Pass
        CGPROGRAM
        #pragma surface surf Toon fullforwardshadows
        #pragma target 3.0
        
        sampler2D _MainTex;
        sampler2D _RampTex;
        float4 _Color;
        float _ShadowStrength;
        float _CelLevels;
        
        struct Input
        {
            float2 uv_MainTex;
            float3 worldPos;
        };
        
        half4 LightingToon(SurfaceOutput s, half3 lightDir, half3 viewDir, half atten)
        {
            half3 normal = normalize(s.Normal);
            half NdotL = dot(normal, lightDir);
            
            // 卡通分层
            half cel = floor(NdotL * _CelLevels) / _CelLevels;
            cel = saturate(cel + (1.0 - _ShadowStrength));
            
            // 使用渐变纹理
            half2 rampUV = half2(cel, 0.5);
            half3 rampColor = tex2D(_RampTex, rampUV).rgb;
            
            half3 diffuse = s.Albedo * _LightColor0.rgb * rampColor;
            
            // 环境光
            half3 ambient = UNITY_LIGHTMODEL_AMBIENT.rgb * s.Albedo;
            
            half4 c;
            c.rgb = ambient + diffuse * atten;
            c.a = s.Alpha;
            return c;
        }
        
        void surf(Input IN, inout SurfaceOutput o)
        {
            half4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
            o.Albedo = c.rgb;
            o.Alpha = c.a;
        }
        ENDCG
    }
    
    Fallback "Diffuse"
}
