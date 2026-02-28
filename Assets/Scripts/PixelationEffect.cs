using UnityEngine;

/// <summary>
/// 像素化后处理效果 - 将3D渲染结果转换为像素艺术风格
/// </summary>
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class PixelationEffect : MonoBehaviour
{
    [Header("像素化设置")]
    [Tooltip("像素大小")]
    [Range(1, 32)]
    public int pixelSize = 4;
    
    [Tooltip("调色板大小")]
    [Range(2, 16)]
    public int paletteSize = 8;
    
    [Tooltip("是否启抖动")]
    public bool enableDithering = true;
    
    [Tooltip("抖动强度")]
    [Range(0f, 1f)]
    public float ditherStrength = 0.5f;
    
    [Header("颜色调整")]
    [Tooltip("对比度")]
    [Range(0.5f, 2f)]
    public float contrast = 1f;
    
    [Tooltip("饱和度")]
    [Range(0f, 2f)]
    public float saturation = 1f;
    
    private Shader pixelationShader;
    private Material pixelationMaterial;
    
    void OnEnable()
    {
        pixelationShader = Shader.Find("Hidden/PixelationPostProcess");
        
        if (pixelationShader != null)
        {
            pixelationMaterial = new Material(pixelationShader);
        }
        else
        {
            Debug.LogWarning("未找到像素化后处理Shader");
        }
    }
    
    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (pixelationMaterial == null)
        {
            Graphics.Blit(source, destination);
            return;
        }
        
        // 设置Shader参数
        pixelationMaterial.SetInt("_PixelSize", pixelSize);
        pixelationMaterial.SetInt("_PaletteSize", paletteSize);
        pixelationMaterial.SetFloat("_Contrast", contrast);
        pixelationMaterial.SetFloat("_Saturation", saturation);
        pixelationMaterial.SetInt("_EnableDithering", enableDithering ? 1 : 0);
        pixelationMaterial.SetFloat("_DitherStrength", ditherStrength);
        
        // 应用后处理
        Graphics.Blit(source, destination, pixelationMaterial);
    }
}
