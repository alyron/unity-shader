Shader "Custom/PixelArtShader"
{
    Properties
    {
        _MainTex ("主纹理", 2D) = "white" {}
        _Color ("主颜色", Color) = (1, 1, 1, 1)
        _PixelSize ("像素大小", Range(1, 32)) = 4
        _PaletteSize ("调色板大小", Range(2, 16)) = 8
    }
    
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 100
        
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            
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
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;
            float _PixelSize;
            float _PaletteSize;
            
            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }
            
            // 像素化函数
            float2 Pixelate(float2 uv, float pixelSize)
            {
                float2 pixelUV = uv * _ScreenParams.xy / pixelSize;
                pixelUV = floor(pixelUV) / (_ScreenParams.xy / pixelSize);
                return pixelUV;
            }
            
            // 调色板量化
            float3 QuantizeColors(float3 color, float levels)
            {
                return floor(color * levels) / levels;
            }
            
            fixed4 frag(v2f i) : SV_Target
            {
                // 像素化UV
                float2 pixelUV = Pixelate(i.uv, _PixelSize);
                
                // 采样纹理
                float4 col = tex2D(_MainTex, pixelUV) * _Color;
                
                // 颜色量化 (减少颜色数量)
                col.rgb = QuantizeColors(col.rgb, _PaletteSize);
                
                return col;
            }
            ENDCG
        }
    }
    
    Fallback "Diffuse"
}
