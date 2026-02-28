using UnityEngine;

/// <summary>
/// Toon动画控制器 - 控制Shader的动画参数
/// </summary>
[ExecuteInEditMode]
public class ToonAnimationController : MonoBehaviour
{
    [Header("动画控制")]
    [Tooltip("是否播放动画")]
    public bool isAnimating = true;
    
    [Tooltip("动画帧数")]
    public int frameCount = 4;
    
    [Tooltip("动画速度")]
    [Range(0.1f, 30f)]
    public float animationSpeed = 5f;
    
    [Header("视觉效果")]
    [Tooltip("描边宽度")]
    [Range(0f, 0.1f)]
    public float outlineWidth = 0.01f;
    
    [Tooltip("描边颜色")]
    public Color outlineColor = Color.black;
    
    [Tooltip("阴影阈值")]
    [Range(0f, 1f)]
    public float shadowThreshold = 0.5f;
    
    [Tooltip("高光阈值")]
    [Range(0f, 1f)]
    public float highlightThreshold = 0.8f;
    
    private Renderer rend;
    private MaterialPropertyBlock propertyBlock;
    
    // Shader属性ID
    private static readonly int IsAnimatingID = Shader.PropertyToID("_IsAnimating");
    private static readonly int AnimationFrameCountID = Shader.PropertyToID("_AnimationFrameCount");
    private static readonly int AnimationSpeedID = Shader.PropertyToID("_AnimationSpeed");
    private static readonly int OutlineWidthID = Shader.PropertyToID("_OutlineWidth");
    private static readonly int OutlineColorID = Shader.PropertyToID("_OutlineColor");
    private static readonly int ShadowThresholdID = Shader.PropertyToID("_ShadowThreshold");
    private static readonly int HighlightThresholdID = Shader.PropertyToID("_HighlightThreshold");
    
    void Start()
    {
        rend = GetComponent<Renderer>();
        propertyBlock = new MaterialPropertyBlock();
        UpdateProperties();
    }
    
    void Update()
    {
        UpdateProperties();
    }
    
    void UpdateProperties()
    {
        if (rend == null) return;
        
        rend.GetPropertyBlock(propertyBlock);
        
        propertyBlock.SetFloat(IsAnimatingID, isAnimating ? 1f : 0f);
        propertyBlock.SetFloat(AnimationFrameCountID, frameCount);
        propertyBlock.SetFloat(AnimationSpeedID, animationSpeed);
        propertyBlock.SetFloat(OutlineWidthID, outlineWidth);
        propertyBlock.SetColor(OutlineColorID, outlineColor);
        propertyBlock.SetFloat(ShadowThresholdID, shadowThreshold);
        propertyBlock.SetFloat(HighlightThresholdID, highlightThreshold);
        
        rend.SetPropertyBlock(propertyBlock);
    }
    
    /// <summary>
    /// 播放动画
    /// </summary>
    public void Play()
    {
        isAnimating = true;
    }
    
    /// <summary>
    /// 暂停动画
    /// </summary>
    public void Pause()
    {
        isAnimating = false;
    }
    
    /// <summary>
    /// 设置动画速度
    /// </summary>
    public void SetSpeed(float speed)
    {
        animationSpeed = Mathf.Clamp(speed, 0.1f, 30f);
    }
}
