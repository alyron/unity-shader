Shader "Custom/OutlineShader"
{
    Properties
    {
        _MainTex ("主纹理", 2D) = "white" {}
        _Color ("主颜色", Color) = (1, 1, 1, 1)
        _OutlineColor ("描边颜色", Color) = (0, 0, 0, 1)
        _OutlineWidth ("描边宽度", Range(0, 0.1)) = 0.015
        _OutlineZOffset ("描边Z偏移", Range(-1, 1)) = -0.001
    }
    
    SubShader
    {
        Tags { "Queue" = "Geometry" "RenderType" = "Opaque" }
        LOD 200
        
        // 描边Pass
        Pass
        {
            Name "OUTLINE"
            Cull Front
            ZWrite On
            ZTest LEqual
            Offset 1, 1
            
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
            float _OutlineZOffset;
            
            v2f vert(appdata v)
            {
                v2f o;
                
                // 沿法线方向扩展顶点
                float3 norm = normalize(v.normal);
                float3 outlinePos = v.vertex.xyz + norm * _OutlineWidth;
                
                // Z偏移避免深度冲突
                outlinePos.z += _OutlineZOffset;
                
                o.pos = UnityObjectToClipPos(float4(outlinePos, 1.0));
                return o;
            }
            
            float4 frag(v2f i) : SV_Target
            {
                return _OutlineColor;
            }
            ENDCG
        }
        
        // 主渲染Pass
        Pass
        {
            Name "BASE"
            Cull Back
            ZWrite On
            ZTest LEqual
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
            };
            
            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float3 worldNormal : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
            };
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;
            
            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }
            
            fixed4 frag(v2f i) : SV_Target
            {
                // 基础纹理颜色
                fixed4 col = tex2D(_MainTex, i.uv) * _Color;
                
                // 简单光照
                float3 normal = normalize(i.worldNormal);
                float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
                float NdotL = max(0, dot(normal, lightDir));
                
                // 2D风格平坦光照
                float3 diffuse = col.rgb * (NdotL * 0.5 + 0.5);
                
                return fixed4(diffuse, col.a);
            }
            ENDCG
        }
    }
    
    Fallback "Diffuse"
}
