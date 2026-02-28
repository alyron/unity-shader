using UnityEngine;
using UnityEditor;

/// <summary>
/// 渐变纹理生成器 - 为Toon Shader创建渐变纹理
/// </summary>
public class RampTextureGenerator : MonoBehaviour
{
    [Header("渐变设置")]
    [Tooltip("渐变宽度")]
    public int width = 256;
    
    [Tooltip("渐变高度")]
    public int height = 1;
    
    [Tooltip("渐变颜色键")]
    public Gradient gradient;
    
    [Tooltip("输出路径")]
    public string outputPath = "Assets/Textures/RampTextures/";
    
    [Tooltip("纹理名称")]
    public string textureName = "RampTexture";
    
    void Start()
    {
        if (gradient == null)
        {
            // 创建默认渐变
            gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[] { 
                    new GradientColorKey(Color.gray, 0.0f),
                    new GradientColorKey(Color.white, 1.0f) 
                },
                new GradientAlphaKey[] { 
                    new GradientAlphaKey(1.0f, 0.0f),
                    new GradientAlphaKey(1.0f, 1.0f) 
                }
            );
        }
    }
    
    /// <summary>
    /// 生成渐变纹理
    /// </summary>
    public Texture2D GenerateRampTexture()
    {
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;
        
        for (int x = 0; x < width; x++)
        {
            float t = (float)x / (width - 1);
            Color color = gradient.Evaluate(t);
            
            for (int y = 0; y < height; y++)
            {
                texture.SetPixel(x, y, color);
            }
        }
        
        texture.Apply();
        return texture;
    }
    
#if UNITY_EDITOR
    /// <summary>
    /// 保存渐变纹理
    /// </summary>
    public void SaveRampTexture()
    {
        Texture2D texture = GenerateRampTexture();
        
        // 确保目录存在
        if (!System.IO.Directory.Exists(outputPath))
        {
            System.IO.Directory.CreateDirectory(outputPath);
        }
        
        // 保存为PNG
        byte[] bytes = texture.EncodeToPNG();
        string fullPath = outputPath + textureName + ".png";
        System.IO.File.WriteAllBytes(fullPath, bytes);
        
        AssetDatabase.ImportAsset(fullPath);
        Debug.Log($"渐变纹理已保存至: {fullPath}");
    }
#endif
}

#if UNITY_EDITOR
[CustomEditor(typeof(RampTextureGenerator))]
public class RampTextureGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        
        RampTextureGenerator generator = (RampTextureGenerator)target;
        
        if (GUILayout.Button("生成并保存渐变纹理"))
        {
            generator.SaveRampTexture();
        }
    }
}
#endif
