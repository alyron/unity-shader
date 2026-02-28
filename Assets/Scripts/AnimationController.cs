using UnityEngine;

/// <summary>
/// 卡通动画控制器 - 控制3D模型以2D动画方式渲染
/// </summary>
public class AnimationController : MonoBehaviour
{
    [Header("动画设置")]
    [Tooltip("动画帧率")]
    public int frameRate = 12;
    
    [Tooltip("是否循环播放")]
    public bool loop = true;
    
    [Tooltip("动画片段列表")]
    public AnimationClip[] animationClips;
    
    [Header("渲染设置")]
    [Tooltip("目标渲染器")]
    public Renderer targetRenderer;
    
    [Tooltip("是否使用2D视图")]
    public bool use2DView = true;
    
    [Tooltip("摄像机距离")]
    public float cameraDistance = 5f;
    
    private int currentFrame = 0;
    private float frameTimer = 0f;
    private MaterialPropertyBlock propertyBlock;
    private int currentClipIndex = 0;
    
    void Start()
    {
        if (targetRenderer == null)
            targetRenderer = GetComponent<Renderer>();
            
        propertyBlock = new MaterialPropertyBlock();
        
        // 设置正交相机（如果需要）
        if (use2DView && Camera.main != null)
        {
            Camera.main.orthographic = true;
            Camera.main.orthographicSize = cameraDistance;
        }
    }
    
    void Update()
    {
        if (animationClips.Length == 0) return;
        
        // 计算帧间隔时间
        float frameInterval = 1f / frameRate;
        frameTimer += Time.deltaTime;
        
        if (frameTimer >= frameInterval)
        {
            frameTimer = 0f;
            currentFrame++;
            
            AnimationClip clip = animationClips[currentClipIndex];
            
            if (currentFrame >= clip.frameCount)
            {
                if (loop)
                {
                    currentFrame = 0;
                }
                else
                {
                    currentFrame = clip.frameCount - 1;
                }
            }
            
            UpdateAnimationFrame();
        }
    }
    
    void UpdateAnimationFrame()
    {
        // 更新材质属性
        targetRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetFloat("_CurrentFrame", currentFrame);
        targetRenderer.SetPropertyBlock(propertyBlock);
    }
    
    /// <summary>
    /// 播放指定动画片段
    /// </summary>
    public void PlayAnimation(int clipIndex)
    {
        if (clipIndex >= 0 && clipIndex < animationClips.Length)
        {
            currentClipIndex = clipIndex;
            currentFrame = 0;
            frameTimer = 0f;
        }
    }
    
    /// <summary>
    /// 暂停动画
    /// </summary>
    public void Pause()
    {
        enabled = false;
    }
    
    /// <summary>
    /// 恢复动画
    /// </summary>
    public void Resume()
    {
        enabled = true;
    }
}

/// <summary>
/// 动画片段数据
/// </summary>
[System.Serializable]
public class AnimationClip
{
    [Tooltip("动画名称")]
    public string name;
    
    [Tooltip("动画纹理序列")]
    public Texture[] frames;
    
    [Tooltip("帧数")]
    public int frameCount { get { return frames != null ? frames.Length : 0; } }
}
