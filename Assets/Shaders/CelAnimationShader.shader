Shader "Custom/CelAnimationShader"
{
    Properties
    {
        [Header(动画设置)]
        _MainTex ("主纹理", 2D) = "white" {}
        _Color ("主颜色", Color) = (1, 1, 1, 1)
        _AnimationFrameCount ("动画帧数", Float) = 4
        _AnimationSpeed ("动画速度", Range(0.1, 30)) = 5
        _IsAnimating ("是否播放动画", Float) = 1
        
        [Header(卡通渲染)]
        _ShadowColor ("阴影颜色", Color) = (0.6, 0.6, 0.6, 1)
        _HighlightColor ("高光颜色", Color) = (1.2, 1.2, 1.2, 1)
        _ShadowThreshold ("阴影阈值", Range(0, 1)) = 0.5
        _HighlightThreshold ("高光阈值", Range(0, 1)) = 0.8
        
        [Header(描边)]
        _OutlineColor ("描边颜色", Color) = (0, 0, 0, 1)
        _OutlineWidth ("描边宽度", Range(0, 0.1)) = 0.01
    }
    
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }
        LOD 200
        
        // 描边Pass
        Pass
        {
            Name "OUTLINE"
            Cull Front
            ZWrite On
            ZTest LEqual
            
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
            float4 _ShadowColor;
            float4 _HighlightColor;
            float _ShadowThreshold;
            float _HighlightThreshold;
            float _AnimationFrameCount;
            float _AnimationSpeed;
            float _IsAnimating;
            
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
                // 动画UV偏移
                float2 animatedUV = i.uv;
                
                if (_IsAnimating > 0.5)
                {
                    float frameIndex = floor(_Time.y * _AnimationSpeed);
                    frameIndex = fmod(frameIndex, _AnimationFrameCount);
                    animatedUV.y = (animatedUV.y + frameIndex) / _AnimationFrameCount;
                }
                
                // 基础颜色
                fixed4 col = tex2D(_MainTex, animatedUV) * _Color;
                
                // 光照计算
                float3 normal = normalize(i.worldNormal);
                float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
                float NdotL = dot(normal, lightDir);
                
                // 卡通分层颜色
                float3 finalColor = col.rgb;
                
                if (NdotL < _ShadowThreshold)
                {
                    finalColor = col.rgb * _ShadowColor.rgb;
                }
                else if (NdotL > _HighlightThreshold)
                {
                    finalColor = col.rgb * _HighlightColor.rgb;
                }
                
                return fixed4(finalColor, col.a);
            }
            ENDCG
        }
    }
    
    Fallback "Diffuse"
}
