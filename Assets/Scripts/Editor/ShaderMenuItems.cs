using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;

/// <summary>
/// 编辑器工具 - 快速创建Toon Shader材质
/// </summary>
public class ToonShaderMenuItems : MonoBehaviour
{
    [MenuItem("Tools/Toon Shader/创建卡通材质", false, 1)]
    static void CreateToonMaterial()
    {
        Material mat = new Material(Shader.Find("Custom/ToonShader"));
        mat.name = "New Toon Material";
        
        string path = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (string.IsNullOrEmpty(path))
        {
            path = "Assets/Materials";
        }
        else if (!System.IO.Directory.Exists(path))
        {
            path = System.IO.Path.GetDirectoryName(path);
        }
        
        string assetPath = AssetDatabase.GenerateUniqueAssetPath(path + "/New Toon Material.mat");
        AssetDatabase.CreateAsset(mat, assetPath);
        AssetDatabase.SaveAssets();
        
        Selection.activeObject = mat;
        Debug.Log($"已创建卡通材质: {assetPath}");
    }
    
    [MenuItem("Tools/Toon Shader/创建像素艺术材质", false, 2)]
    static void CreatePixelArtMaterial()
    {
        Material mat = new Material(Shader.Find("Custom/PixelArtShader"));
        mat.name = "New Pixel Art Material";
        
        string path = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (string.IsNullOrEmpty(path))
        {
            path = "Assets/Materials";
        }
        else if (!System.IO.Directory.Exists(path))
        {
            path = System.IO.Path.GetDirectoryName(path);
        }
        
        string assetPath = AssetDatabase.GenerateUniqueAssetPath(path + "/New Pixel Art Material.mat");
        AssetDatabase.CreateAsset(mat, assetPath);
        AssetDatabase.SaveAssets();
        
        Selection.activeObject = mat;
        Debug.Log($"已创建像素艺术材质: {assetPath}");
    }
    
    [MenuItem("Tools/Toon Shader/创建描边材质", false, 3)]
    static void CreateOutlineMaterial()
    {
        Material mat = new Material(Shader.Find("Custom/OutlineShader"));
        mat.name = "New Outline Material";
        
        string path = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (string.IsNullOrEmpty(path))
        {
            path = "Assets/Materials";
        }
        else if (!System.IO.Directory.Exists(path))
        {
            path = System.IO.Path.GetDirectoryName(path);
        }
        
        string assetPath = AssetDatabase.GenerateUniqueAssetPath(path + "/New Outline Material.mat");
        AssetDatabase.CreateAsset(mat, assetPath);
        AssetDatabase.SaveAssets();
        
        Selection.activeObject = mat;
        Debug.Log($"已创建描边材质: {assetPath}");
    }
    
    [MenuItem("Tools/Toon Shader/创建赛璐璐动画材质", false, 4)]
    static void CreateCelAnimationMaterial()
    {
        Material mat = new Material(Shader.Find("Custom/CelAnimationShader"));
        mat.name = "New Cel Animation Material";
        
        string path = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (string.IsNullOrEmpty(path))
        {
            path = "Assets/Materials";
        }
        else if (!System.IO.Directory.Exists(path))
        {
            path = System.IO.Path.GetDirectoryName(path);
        }
        
        string assetPath = AssetDatabase.GenerateUniqueAssetPath(path + "/New Cel Animation Material.mat");
        AssetDatabase.CreateAsset(mat, assetPath);
        AssetDatabase.SaveAssets();
        
        Selection.activeObject = mat;
        Debug.Log($"已创建赛璐璐动画材质: {assetPath}");
    }
    
    [MenuItem("Tools/Toon Shader/生成渐变纹理", false, 10)]
    static void GenerateRampTexture()
    {
        // 创建渐变纹理
        int width = 256;
        Texture2D texture = new Texture2D(width, 1, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;
        
        // 创建渐变
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(new Color(0.5f, 0.5f, 0.5f), 0.0f),
                new GradientColorKey(Color.white, 1.0f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(1.0f, 0.0f),
                new GradientAlphaKey(1.0f, 1.0f)
            }
        );
        
        for (int x = 0; x < width; x++)
        {
            float t = (float)x / (width - 1);
            texture.SetPixel(x, 0, gradient.Evaluate(t));
        }
        
        texture.Apply();
        
        // 保存
        string path = "Assets/Textures/RampTextures/DefaultRamp.png";
        if (!System.IO.Directory.Exists("Assets/Textures/RampTextures"))
        {
            System.IO.Directory.CreateDirectory("Assets/Textures/RampTextures");
        }
        
        byte[] bytes = texture.EncodeToPNG();
        System.IO.File.WriteAllBytes(path, bytes);
        AssetDatabase.ImportAsset(path);
        
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        Debug.Log($"已创建渐变纹理: {path}");
    }
}
#endif
