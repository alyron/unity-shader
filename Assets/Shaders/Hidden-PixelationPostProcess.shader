Shader "Hidden/PixelationPostProcess"
{
    Properties
    {
        _MainTex ("纹理", 2D) = "white" {}
    }
    
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        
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
            float4 _MainTex_TexelSize;
            int _PixelSize;
            int _PaletteSize;
            float _Contrast;
            float _Saturation;
            int _EnableDithering;
            float _DitherStrength;
            
            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }
            
            // Bayer矩阵 (4x4)
            float4x4 BayerMatrix = float4x4(
                0.0 / 16.0, 8.0 / 16.0, 2.0 / 16.0, 10.0 / 16.0,
                12.0 / 16.0, 4.0 / 16.0, 14.0 / 16.0, 6.0 / 16.0,
                3.0 / 16.0, 11.0 / 16.0, 1.0 / 16.0, 9.0 / 16.0,
                15.0 / 16.0, 7.0 / 16.0, 13.0 / 16.0, 5.0 / 16.0
            );
            
            // 像素化
            float2 Pixelate(float2 uv, float pixelSize)
            {
                float2 pixelUV = uv * _ScreenParams.xy / pixelSize;
                pixelUV = floor(pixelUV) / (_ScreenParams.xy / pixelSize);
                return pixelUV;
            }
            
            // 颜色量化
            float3 QuantizeColors(float3 color, float levels)
            {
                return floor(color * levels + 0.5) / levels;
            }
            
            // 饱和度调整
            float3 AdjustSaturation(float3 color, float saturation)
            {
                float gray = dot(color, float3(0.299, 0.587, 0.114));
                return lerp(float3(gray, gray, gray), color, saturation);
            }
            
            // 对比度调整
            float3 AdjustContrast(float3 color, float contrast)
            {
                return (color - 0.5) * contrast + 0.5;
            }
            
            // 抖动效果
            float3 Dither(float3 color, float2 uv)
            {
                if (_EnableDithering == 0) return color;
                
                // 计算Bayer矩阵位置
                int2 pixelPos = int2(uv * _ScreenParams.xy) % 4;
                float bayerValue = BayerMatrix[pixelPos.x][pixelPos.y];
                
                // 应用抖动
                float ditherAmount = (bayerValue - 0.5) * _DitherStrength / _PaletteSize;
                return color + ditherAmount;
            }
            
            fixed4 frag(v2f i) : SV_Target
            {
                // 像素化UV
                float2 pixelUV = Pixelate(i.uv, _PixelSize);
                
                // 采样
                float4 col = tex2D(_MainTex, pixelUV);
                
                // 应用对比度
                col.rgb = AdjustContrast(col.rgb, _Contrast);
                
                // 应用饱和度
                col.rgb = AdjustSaturation(col.rgb, _Saturation);
                
                // 应用抖动
                col.rgb = Dither(col.rgb, i.uv);
                
                // 颜色量化
                col.rgb = saturate(col.rgb);
                col.rgb = QuantizeColors(col.rgb, _PaletteSize);
                
                return col;
            }
            ENDCG
        }
    }
}
