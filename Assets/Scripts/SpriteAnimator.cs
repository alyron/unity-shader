using UnityEngine;

/// <summary>
/// 精灵动画播放器 - 用于在3D空间中播放2D精灵动画
/// </summary>
public class SpriteAnimator : MonoBehaviour
{
    [System.Serializable]
    public class AnimationData
    {
        public string animationName;
        public Sprite[] frames;
        public float frameRate = 12f;
        public bool loop = true;
    }
    
    [Header("动画数据")]
    [Tooltip("动画列表")]
    public AnimationData[] animations;
    
    [Header("渲染设置")]
    [Tooltip("精灵渲染器")]
    public SpriteRenderer spriteRenderer;
    
    [Tooltip("是否自动播放")]
    public bool autoPlay = true;
    
    [Tooltip("默认动画索引")]
    public int defaultAnimationIndex = 0;
    
    private int currentAnimationIndex = 0;
    private int currentFrame = 0;
    private float frameTimer = 0f;
    private bool isPlaying = false;
    
    void Start()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
            
        if (autoPlay && animations.Length > 0)
        {
            PlayAnimation(defaultAnimationIndex);
        }
    }
    
    void Update()
    {
        if (!isPlaying || animations.Length == 0) return;
        
        AnimationData currentAnim = animations[currentAnimationIndex];
        
        if (currentAnim.frames == null || currentAnim.frames.Length == 0) return;
        
        // 更新帧计时器
        float frameInterval = 1f / currentAnim.frameRate;
        frameTimer += Time.deltaTime;
        
        if (frameTimer >= frameInterval)
        {
            frameTimer = 0f;
            currentFrame++;
            
            // 检查是否到达动画末尾
            if (currentFrame >= currentAnim.frames.Length)
            {
                if (currentAnim.loop)
                {
                    currentFrame = 0;
                }
                else
                {
                    currentFrame = currentAnim.frames.Length - 1;
                    isPlaying = false;
                }
            }
            
            UpdateFrame();
        }
    }
    
    void UpdateFrame()
    {
        if (spriteRenderer != null && animations.Length > currentAnimationIndex)
        {
            AnimationData currentAnim = animations[currentAnimationIndex];
            if (currentAnim.frames != null && currentFrame < currentAnim.frames.Length)
            {
                spriteRenderer.sprite = currentAnim.frames[currentFrame];
            }
        }
    }
    
    /// <summary>
    /// 播放指定动画
    /// </summary>
    public void PlayAnimation(int animationIndex)
    {
        if (animationIndex < 0 || animationIndex >= animations.Length) return;
        
        currentAnimationIndex = animationIndex;
        currentFrame = 0;
        frameTimer = 0f;
        isPlaying = true;
        
        UpdateFrame();
    }
    
    /// <summary>
    /// 播放指定名称的动画
    /// </summary>
    public void PlayAnimation(string animationName)
    {
        for (int i = 0; i < animations.Length; i++)
        {
            if (animations[i].animationName == animationName)
            {
                PlayAnimation(i);
                return;
            }
        }
        
        Debug.LogWarning($"未找到动画: {animationName}");
    }
    
    /// <summary>
    /// 暂停动画
    /// </summary>
    public void Pause()
    {
        isPlaying = false;
    }
    
    /// <summary>
    /// 恢复动画
    /// </summary>
    public void Resume()
    {
        isPlaying = true;
    }
    
    /// <summary>
    /// 停止动画
    /// </summary>
    public void Stop()
    {
        isPlaying = false;
        currentFrame = 0;
        frameTimer = 0f;
    }
    
    /// <summary>
    /// 获取当前动画名称
    /// </summary>
    public string GetCurrentAnimationName()
    {
        if (animations.Length > currentAnimationIndex)
        {
            return animations[currentAnimationIndex].animationName;
        }
        return "";
    }
    
    /// <summary>
    /// 获取当前帧索引
    /// </summary>
    public int GetCurrentFrame()
    {
        return currentFrame;
    }
}
