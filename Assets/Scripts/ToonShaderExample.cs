using UnityEngine;

/// <summary>
/// Toon Shader示例预设配置
/// 演示如何快速设置卡通渲染效果
/// </summary>
public class ToonShaderExample : MonoBehaviour
{
    [Header("预设风格")]
    public ToonStyle style = ToonStyle.Classic;
    
    public enum ToonStyle
    {
        Classic,        // 经典卡通
        Anime,          // 日式动漫
        Comic,          // 美式漫画
        Retro,          // 复古风格
        Minimalist      // 极简风格
    }
    
    [Header("自动配置")]
    [Tooltip("目标渲染器")]
    public Renderer targetRenderer;
    
    void Start()
    {
        if (targetRenderer == null)
            targetRenderer = GetComponent<Renderer>();
            
        ApplyStyle(style);
    }
    
    public void ApplyStyle(ToonStyle targetStyle)
    {
        if (targetRenderer == null) return;
        
        Material mat = targetRenderer.material;
        
        switch (targetStyle)
        {
            case ToonStyle.Classic:
                SetupClassicStyle(mat);
                break;
                
            case ToonStyle.Anime:
                SetupAnimeStyle(mat);
                break;
                
            case ToonStyle.Comic:
                SetupComicStyle(mat);
                break;
                
            case ToonStyle.Retro:
                SetupRetroStyle(mat);
                break;
                
            case ToonStyle.Minimalist:
                SetupMinimalistStyle(mat);
                break;
        }
    }
    
    void SetupClassicStyle(Material mat)
    {
        // 经典卡通风格 - 鲜艳颜色，明显描边
        mat.SetFloat("_OutlineWidth", 0.02f);
        mat.SetColor("_OutlineColor", Color.black);
        mat.SetFloat("_ShadowStrength", 0.4f);
        mat.SetFloat("_CelLevels", 3f);
    }
    
    void SetupAnimeStyle(Material mat)
    {
        // 日式动漫风格 - 柔和过渡，细腻描边
        mat.SetFloat("_OutlineWidth", 0.008f);
        mat.SetColor("_OutlineColor", new Color(0.2f, 0.2f, 0.2f, 1f));
        mat.SetFloat("_ShadowStrength", 0.3f);
        mat.SetFloat("_CelLevels", 4f);
    }
    
    void SetupComicStyle(Material mat)
    {
        // 美式漫画风格 - 强对比，粗描边
        mat.SetFloat("_OutlineWidth", 0.03f);
        mat.SetColor("_OutlineColor", Color.black);
        mat.SetFloat("_ShadowStrength", 0.6f);
        mat.SetFloat("_CelLevels", 2f);
    }
    
    void SetupRetroStyle(Material mat)
    {
        // 复古风格 - 像素感
        mat.SetFloat("_OutlineWidth", 0.015f);
        mat.SetColor("_OutlineColor", new Color(0.1f, 0.1f, 0.1f, 1f));
        mat.SetFloat("_ShadowStrength", 0.5f);
        mat.SetFloat("_CelLevels", 3f);
    }
    
    void SetupMinimalistStyle(Material mat)
    {
        // 极简风格 - 少颜色，无描边
        mat.SetFloat("_OutlineWidth", 0f);
        mat.SetFloat("_ShadowStrength", 0.7f);
        mat.SetFloat("_CelLevels", 2f);
    }
}
