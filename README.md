# Unity 3D转2D卡通动画渲染系统

一个专为Unity设计的Shader系统，将3D模型渲染为2D卡通动画风格。支持多种卡通渲染效果、描边、像素化、赛璐璐动画等功能。

---

## 目录

- [项目简介](#项目简介)
- [功能特性](#功能特性)
- [项目结构](#项目结构)
- [设计架构](#设计架构)
- [Shader详解](#shader详解)
- [脚本详解](#脚本详解)
- [使用指南](#使用指南)
- [示例代码](#示例代码)
- [性能优化](#性能优化)
- [常见问题](#常见问题)

---

## 项目简介

本项目提供了一套完整的解决方案，用于将Unity中的3D模型渲染为2D卡通动画风格。核心技术基于可编程渲染管线（Shader），通过多Pass渲染、光照计算、颜色分层等技术实现卡通效果。

### 适用场景

- 🎮 2D风格游戏开发
- 🎬 动画制作与渲染
- 🖼️ 美术风格化项目
- 📱 移动端卡通游戏
- 🎨 独立游戏开发

---

## 功能特性

### 核心功能

| 功能 | 描述 |
|------|------|
| 🎭 卡通渲染 | 支持多层颜色分层，实现经典卡通效果 |
| ✏️ 描边效果 | 基于法线的描边技术，可调宽度和颜色 |
| 🎨 像素化 | 实时像素化处理，支持调色板量化 |
| 🎬 赛璐璐动画 | 传统动画帧播放系统 |
| 🖼️ Billboard | 3D对象始终面向相机，呈现2D效果 |
| 📷 2D视图 | 正交相机配置，优化2D渲染 |

### 渲染风格

- **Classic** - 经典卡通风格，鲜艳颜色，明显描边
- **Anime** - 日式动漫风格，柔和过渡，细腻描边
- **Comic** - 美式漫画风格，强对比，粗描边
- **Retro** - 复古风格，像素感
- **Minimalist** - 极简风格，少颜色，无描边

---

## 项目结构

```
Assets/
│
├── Shaders/                           # Shader文件目录
│   ├── ToonShader.shader              # 卡通渲染主Shader
│   ├── PixelArtShader.shader          # 像素艺术Shader
│   ├── OutlineShader.shader           # 描边专用Shader
│   ├── CelAnimationShader.shader      # 赛璐璐动画Shader
│   └── Hidden-PixelationPostProcess.shader  # 后处理Shader
│
├── Scripts/                           # 脚本目录
│   ├── AnimationController.cs         # 动画系统控制器
│   ├── BillboardController.cs         # Billboard控制器
│   ├── ToonAnimationController.cs     # Toon参数控制器
│   ├── PixelationEffect.cs            # 像素化后处理
│   ├── RampTextureGenerator.cs        # 渐变纹理生成
│   ├── SpriteAnimator.cs              # 精灵动画播放
│   ├── ToonShaderExample.cs           # 风格预设示例
│   ├── TwoDRenderer.cs                # 2D相机控制
│   │
│   ├── Editor/                        # 编辑器扩展
│   │   └── ShaderMenuItems.cs         # 菜单工具
│   │
│   ├── ToonShaderRuntime.asmdef       # 运行时程序集定义
│   └── Editor/ToonShaderEditor.asmdef # 编辑器程序集定义
│
├── Materials/                         # 材质目录（使用时创建）
├── Textures/                          # 纹理目录（使用时创建）
└── Scenes/                            # 场景目录（使用时创建）
```

---

## 设计架构

### 整体架构图

```
┌─────────────────────────────────────────────────────────────────┐
│                        应用层 (Application)                      │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐          │
│  │AnimationCtrl │  │BillboardCtrl │  │ TwoDRenderer │          │
│  └──────────────┘  └──────────────┘  └──────────────┘          │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                      控制层 (Controller)                         │
│  ┌────────────────────┐  ┌────────────────────┐                │
│  │ToonAnimationCtrl   │  │ PixelationEffect   │                │
│  │ - 参数控制          │  │ - 后处理控制        │                │
│  │ - 实时更新          │  │ - 像素化处理        │                │
│  └────────────────────┘  └────────────────────┘                │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                      渲染层 (Rendering)                          │
│  ┌─────────────────────────────────────────────────────────┐   │
│  │                    Shader Pipeline                       │   │
│  │  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌─────────┐ │   │
│  │  │Outline   │→ │  Base    │→ │  Toon    │→ │ Output  │ │   │
│  │  │  Pass    │  │  Pass    │  │ Lighting │  │         │ │   │
│  │  └──────────┘  └──────────┘  └──────────┘  └─────────┘ │   │
│  └─────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                      数据层 (Data)                               │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐          │
│  │  Material    │  │   Texture    │  │   Ramp Map   │          │
│  │  Properties  │  │   Assets     │  │   Gradient   │          │
│  └──────────────┘  └──────────────┘  └──────────────┘          │
└─────────────────────────────────────────────────────────────────┘
```

### 渲染管线流程

```
3D模型输入
    │
    ▼
┌─────────────────┐
│  几何处理阶段    │
│  - 顶点变换      │
│  - 法线计算      │
│  - 描边扩展      │
└─────────────────┘
    │
    ▼
┌─────────────────┐
│  光照计算阶段    │
│  - NdotL计算    │
│  - 阈值分层      │
│  - 颜色量化      │
└─────────────────┘
    │
    ▼
┌─────────────────┐
│  后处理阶段      │
│  - 像素化        │
│  - 调色板量化    │
│  - 抖动处理      │
└─────────────────┘
    │
    ▼
2D卡通输出
```

### 核心设计思想

#### 1. 多Pass渲染架构

采用双Pass渲染策略：

```
Pass 1: OUTLINE (描边)
    - Cull Front (正面剔除，只渲染背面)
    - 沿法线方向扩展顶点
    - 输出纯色描边

Pass 2: BASE (主体)
    - Cull Back (背面剔除，正常渲染)
    - 应用卡通光照
    - 输出最终颜色
```

#### 2. 卡通光照模型

```hlsl
// 传统光照
color = NdotL * diffuseColor

// 卡通光照
cel = floor(NdotL * levels) / levels  // 离散化
color = rampTexture.Sample(cel)        // 查找渐变
```

#### 3. 材质属性块优化

使用 `MaterialPropertyBlock` 实现材质实例化，避免创建多个材质：

```csharp
MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();
renderer.GetPropertyBlock(propertyBlock);
propertyBlock.SetFloat("_OutlineWidth", 0.02f);
renderer.SetPropertyBlock(propertyBlock);
```

---

## Shader详解

### 1. ToonShader.shader - 卡通渲染Shader

#### 功能说明

核心卡通渲染Shader，实现经典Toon Shading效果。支持描边、颜色分层、渐变纹理。

#### 属性参数

| 属性名 | 类型 | 默认值 | 说明 |
|--------|------|--------|------|
| `_MainTex` | 2D | white | 主纹理 |
| `_Color` | Color | (1,1,1,1) | 主颜色 |
| `_RampTex` | 2D | white | 渐变纹理 |
| `_OutlineColor` | Color | (0,0,0,1) | 描边颜色 |
| `_OutlineWidth` | Range(0,0.1) | 0.02 | 描边宽度 |
| `_ShadowStrength` | Range(0,1) | 0.5 | 阴影强度 |
| `_CelLevels` | Range(1,10) | 3 | 卡通层级数 |

#### 渲染流程

```hlsl
// 1. 描边Pass
v2f vert(appdata v)
{
    float3 norm = normalize(v.normal);
    float3 pos = v.vertex.xyz + norm * _OutlineWidth;  // 沿法线扩展
    o.pos = UnityObjectToClipPos(float4(pos, 1.0));
    return o;
}

// 2. 光照计算
half4 LightingToon(SurfaceOutput s, half3 lightDir, ...)
{
    half NdotL = dot(normal, lightDir);
    
    // 卡通分层
    half cel = floor(NdotL * _CelLevels) / _CelLevels;
    
    // 渐变纹理采样
    half3 rampColor = tex2D(_RampTex, half2(cel, 0.5)).rgb;
    
    return half4(diffuse * rampColor, 1.0);
}
```

#### 核心技术点

1. **描边技术** - 基于顶点法线的外扩描边
2. **颜色分层** - 使用floor函数离散化光照值
3. **渐变纹理** - 通过纹理查找实现自定义光照曲线

---

### 2. PixelArtShader.shader - 像素艺术Shader

#### 功能说明

将3D渲染结果实时转换为像素艺术风格，支持像素大小调节和调色板量化。

#### 属性参数

| 属性名 | 类型 | 默认值 | 说明 |
|--------|------|--------|------|
| `_MainTex` | 2D | white | 主纹理 |
| `_Color` | Color | (1,1,1,1) | 主颜色 |
| `_PixelSize` | Range(1,32) | 4 | 像素大小 |
| `_PaletteSize` | Range(2,16) | 8 | 调色板颜色数 |

#### 像素化算法

```hlsl
// 像素化UV坐标
float2 Pixelate(float2 uv, float pixelSize)
{
    // 将屏幕坐标除以像素大小
    float2 pixelUV = uv * _ScreenParams.xy / pixelSize;
    
    // 取整实现像素化
    pixelUV = floor(pixelUV) / (_ScreenParams.xy / pixelSize);
    
    return pixelUV;
}

// 颜色量化（减少颜色数量）
float3 QuantizeColors(float3 color, float levels)
{
    return floor(color * levels) / levels;
}
```

---

### 3. OutlineShader.shader - 描边Shader

#### 功能说明

专注于高质量描边效果，支持多种描边参数调节。

#### 属性参数

| 属性名 | 类型 | 默认值 | 说明 |
|--------|------|--------|------|
| `_OutlineColor` | Color | (0,0,0,1) | 描边颜色 |
| `_OutlineWidth` | Range(0,0.1) | 0.015 | 描边宽度 |
| `_OutlineZOffset` | Range(-1,1) | -0.001 | Z轴偏移（解决深度冲突） |

#### 描边技术原理

```
原始模型           描边效果
  ┌───┐            ╔═══╗
  │   │            ║┌───┐║
  │   │     →      ║│   │║
  │   │            ║└───┘║
  └───┘            ╚═══╝
  
技术：沿法线方向向外扩展顶点
```

```hlsl
v2f vert(appdata v)
{
    float3 norm = normalize(v.normal);
    float3 outlinePos = v.vertex.xyz + norm * _OutlineWidth;
    
    // Z偏移避免深度冲突
    outlinePos.z += _OutlineZOffset;
    
    o.pos = UnityObjectToClipPos(float4(outlinePos, 1.0));
    return o;
}
```

---

### 4. CelAnimationShader.shader - 赛璐璐动画Shader

#### 功能说明

集成帧动画播放功能，支持UV动画、描边、卡通着色的完整动画系统。

#### 属性参数

| 属性名 | 类型 | 默认值 | 说明 |
|--------|------|--------|------|
| `_AnimationFrameCount` | Float | 4 | 动画帧数 |
| `_AnimationSpeed` | Range(0.1,30) | 5 | 动画速度 |
| `_IsAnimating` | Float | 1 | 是否播放动画 |
| `_ShadowColor` | Color | (0.6,0.6,0.6,1) | 阴影颜色 |
| `_HighlightColor` | Color | (1.2,1.2,1.2,1) | 高光颜色 |

#### 帧动画UV计算

```hlsl
// 动画UV偏移（垂直排列的精灵图）
float2 animatedUV = i.uv;

if (_IsAnimating > 0.5)
{
    // 根据时间计算当前帧
    float frameIndex = floor(_Time.y * _AnimationSpeed);
    frameIndex = fmod(frameIndex, _AnimationFrameCount);
    
    // 垂直偏移UV
    animatedUV.y = (animatedUV.y + frameIndex) / _AnimationFrameCount;
}
```

#### 卡通颜色分层

```hlsl
// 三层颜色系统
if (NdotL < _ShadowThreshold)
{
    finalColor = col.rgb * _ShadowColor.rgb;  // 阴影层
}
else if (NdotL > _HighlightThreshold)
{
    finalColor = col.rgb * _HighlightColor.rgb;  // 高光层
}
else
{
    finalColor = col.rgb;  // 中间调
}
```

---

### 5. Hidden-PixelationPostProcess.shader - 后处理Shader

#### 功能说明

全屏后处理效果，实现像素化、调色板量化、抖动效果。

#### 属性参数

| 属性名 | 类型 | 默认值 | 说明 |
|--------|------|--------|------|
| `_PixelSize` | Int | 4 | 像素大小 |
| `_PaletteSize` | Int | 8 | 调色板大小 |
| `_Contrast` | Float | 1 | 对比度 |
| `_Saturation` | Float | 1 | 饱和度 |
| `_EnableDithering` | Int | 1 | 是否启抖动 |
| `_DitherStrength` | Float | 0.5 | 抖动强度 |

#### Bayer抖动矩阵

```hlsl
// 4x4 Bayer矩阵（用于有序抖动）
float4x4 BayerMatrix = float4x4(
    0.0/16.0,  8.0/16.0,  2.0/16.0, 10.0/16.0,
   12.0/16.0,  4.0/16.0, 14.0/16.0,  6.0/16.0,
    3.0/16.0, 11.0/16.0,  1.0/16.0,  9.0/16.0,
   15.0/16.0,  7.0/16.0, 13.0/16.0,  5.0/16.0
);
```

---

## 脚本详解

### 1. AnimationController.cs - 动画系统控制器

#### 功能说明

管理帧动画播放，支持多动画片段切换、帧率控制、循环播放。

#### 核心代码

```csharp
public class AnimationController : MonoBehaviour
{
    [Header("动画设置")]
    public int frameRate = 12;              // 帧率
    public bool loop = true;                 // 循环
    public AnimationClip[] animationClips;   // 动画片段数组
    
    private int currentFrame = 0;
    private float frameTimer = 0f;
    
    void Update()
    {
        float frameInterval = 1f / frameRate;
        frameTimer += Time.deltaTime;
        
        if (frameTimer >= frameInterval)
        {
            frameTimer = 0f;
            currentFrame++;
            
            if (currentFrame >= clip.frameCount)
            {
                if (loop) currentFrame = 0;
                else currentFrame = clip.frameCount - 1;
            }
            
            UpdateAnimationFrame();
        }
    }
    
    public void PlayAnimation(int clipIndex)
    {
        currentClipIndex = clipIndex;
        currentFrame = 0;
    }
}
```

#### 使用场景

- 角色动作切换（站立、行走、攻击）
- UI动画效果
- 特效动画播放

---

### 2. BillboardController.cs - Billboard控制器

#### 功能说明

让3D对象始终面向摄像机，呈现2D精灵效果。

#### 核心代码

```csharp
public class BillboardController : MonoBehaviour
{
    public Camera targetCamera;
    public bool lockX, lockY, lockZ;  // 轴锁定
    
    void LateUpdate()
    {
        Vector3 direction = targetCamera.transform.position - transform.position;
        Quaternion rotation = Quaternion.LookRotation(direction, Vector3.up);
        
        Vector3 euler = rotation.eulerAngles;
        if (lockX) euler.x = originalRotation.x;
        if (lockY) euler.y = originalRotation.y;
        if (lockZ) euler.z = originalRotation.z;
        
        transform.eulerAngles = euler;
    }
}
```

#### 使用场景

- 树木、草地等始终面向相机的对象
- 粒子效果
- 2D角色在3D场景中

---

### 3. ToonAnimationController.cs - Toon参数控制器

#### 功能说明

实时控制Shader参数，支持动画开关、速度调节、视觉效果微调。

#### 核心代码

```csharp
[ExecuteInEditMode]  // 编辑器模式下也运行
public class ToonAnimationController : MonoBehaviour
{
    // Shader属性ID（缓存提高性能）
    private static readonly int IsAnimatingID = Shader.PropertyToID("_IsAnimating");
    private static readonly int AnimationSpeedID = Shader.PropertyToID("_AnimationSpeed");
    
    public bool isAnimating = true;
    public float animationSpeed = 5f;
    public float outlineWidth = 0.01f;
    
    private MaterialPropertyBlock propertyBlock;
    
    void Update()
    {
        UpdateProperties();
    }
    
    void UpdateProperties()
    {
        renderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetFloat(IsAnimatingID, isAnimating ? 1f : 0f);
        propertyBlock.SetFloat(AnimationSpeedID, animationSpeed);
        propertyBlock.SetFloat(OutlineWidthID, outlineWidth);
        renderer.SetPropertyBlock(propertyBlock);
    }
}
```

#### 性能优化点

- 使用 `Shader.PropertyToID` 缓存属性ID
- 使用 `MaterialPropertyBlock` 避免材质克隆

---

### 4. PixelationEffect.cs - 像素化后处理

#### 功能说明

相机后处理组件，将整个画面转换为像素艺术风格。

#### 核心代码

```csharp
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class PixelationEffect : MonoBehaviour
{
    public int pixelSize = 4;
    public int paletteSize = 8;
    
    private Material pixelationMaterial;
    
    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        pixelationMaterial.SetInt("_PixelSize", pixelSize);
        pixelationMaterial.SetInt("_PaletteSize", paletteSize);
        
        // 应用后处理
        Graphics.Blit(source, destination, pixelationMaterial);
    }
}
```

---

### 5. RampTextureGenerator.cs - 渐变纹理生成器

#### 功能说明

运行时或编辑器下生成渐变纹理，用于Toon Shader的光照渐变。

#### 核心代码

```csharp
public class RampTextureGenerator : MonoBehaviour
{
    public Gradient gradient;
    public int width = 256;
    
    public Texture2D GenerateRampTexture()
    {
        Texture2D texture = new Texture2D(width, 1);
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;
        
        for (int x = 0; x < width; x++)
        {
            float t = (float)x / (width - 1);
            Color color = gradient.Evaluate(t);
            texture.SetPixel(x, 0, color);
        }
        
        texture.Apply();
        return texture;
    }
}
```

#### 渐变纹理用途

```
渐变纹理示例：
暗─────────────────────────────亮
│                              │
└──────────────────────────────┘
    ↑                      ↑
  阴影区                  高光区
  
用途：通过NdotL值采样渐变纹理，
     实现自定义的光照过渡效果
```

---

### 6. SpriteAnimator.cs - 精灵动画播放器

#### 功能说明

在3D空间中播放2D精灵动画，支持多动画状态管理。

#### 核心代码

```csharp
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
    
    public AnimationData[] animations;
    private int currentAnimationIndex = 0;
    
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
    }
}
```

---

### 7. ToonShaderExample.cs - 风格预设

#### 功能说明

提供多种预设卡通风格，一键应用。

#### 预设风格

```csharp
public enum ToonStyle
{
    Classic,    // 经典卡通
    Anime,      // 日式动漫
    Comic,      // 美式漫画
    Retro,      // 复古风格
    Minimalist  // 极简风格
}

public void ApplyStyle(ToonStyle targetStyle)
{
    switch (targetStyle)
    {
        case ToonStyle.Anime:
            mat.SetFloat("_OutlineWidth", 0.008f);      // 细描边
            mat.SetFloat("_CelLevels", 4f);             // 多层次
            mat.SetFloat("_ShadowStrength", 0.3f);      // 柔和阴影
            break;
            
        case ToonStyle.Comic:
            mat.SetFloat("_OutlineWidth", 0.03f);       // 粗描边
            mat.SetFloat("_CelLevels", 2f);             // 少层次
            mat.SetFloat("_ShadowStrength", 0.6f);      // 强对比
            break;
    }
}
```

---

### 8. TwoDRenderer.cs - 2D相机控制器

#### 功能说明

配置正交相机，优化2D渲染效果。

#### 核心代码

```csharp
[RequireComponent(typeof(Camera))]
public class TwoDRenderer : MonoBehaviour
{
    public bool useOrthographic = true;
    public float orthographicSize = 5f;
    public Transform target;
    
    void Start()
    {
        Camera cam = GetComponent<Camera>();
        cam.orthographic = useOrthographic;
        cam.orthographicSize = orthographicSize;
    }
    
    void LateUpdate()
    {
        // 平滑跟随目标
        Vector3 targetPos = target.position + offset;
        transform.position = Vector3.Lerp(
            transform.position, 
            targetPos, 
            followSmoothness * Time.deltaTime
        );
    }
}
```

---

### 9. ShaderMenuItems.cs - 编辑器菜单工具

#### 功能说明

提供快速创建材质和纹理的菜单命令。

#### 菜单命令

```csharp
// 菜单路径：Tools/Toon Shader/

[MenuItem("Tools/Toon Shader/创建卡通材质")]
static void CreateToonMaterial() { ... }

[MenuItem("Tools/Toon Shader/创建像素艺术材质")]
static void CreatePixelArtMaterial() { ... }

[MenuItem("Tools/Toon Shader/生成渐变纹理")]
static void GenerateRampTexture() { ... }
```

---

## 使用指南

### 快速开始

#### 步骤1：创建材质

```
方法1：菜单创建
Unity菜单 → Tools → Toon Shader → 创建卡通材质

方法2：项目窗口创建
右键 → Create → Material → 选择Shader
```

#### 步骤2：配置材质

```
1. 选择材质
2. 在Inspector中设置：
   - 主纹理 (MainTex)
   - 主颜色 (Color)
   - 描边宽度 (Outline Width)
   - 卡通层级 (Cel Levels)
```

#### 步骤3：应用到模型

```
1. 选择3D模型
2. 将材质拖拽到模型上
3. 调整参数预览效果
```

#### 步骤4：添加控制脚本

```
1. 选择模型对象
2. Add Component → Toon Animation Controller
3. 调整动画参数
```

### 完整工作流示例

#### 创建一个卡通角色

```csharp
// 1. 创建角色GameObject
GameObject character = GameObject.CreatePrimitive(PrimitiveType.Capsule);
character.name = "CartoonCharacter";

// 2. 创建材质
Material toonMaterial = new Material(Shader.Find("Custom/ToonShader"));
toonMaterial.SetColor("_Color", Color.white);
toonMaterial.SetFloat("_OutlineWidth", 0.015f);
toonMaterial.SetColor("_OutlineColor", Color.black);

// 3. 应用材质
character.GetComponent<Renderer>().material = toonMaterial;

// 4. 添加动画控制
ToonAnimationController animCtrl = character.AddComponent<ToonAnimationController>();
animCtrl.animationSpeed = 8f;
animCtrl.outlineWidth = 0.015f;

// 5. 添加Billboard（可选）
character.AddComponent<BillboardController>();

// 6. 配置相机
Camera mainCam = Camera.main;
mainCam.orthographic = true;
mainCam.orthographicSize = 5f;
```

#### 应用不同风格

```csharp
ToonShaderExample styleExample = character.AddComponent<ToonShaderExample>();
styleExample.style = ToonShaderExample.ToonStyle.Anime;
styleExample.ApplyStyle(ToonShaderExample.ToonStyle.Anime);
```

---

## 示例代码

### 示例1：角色动画系统

```csharp
using UnityEngine;

public class CharacterAnimation : MonoBehaviour
{
    public AnimationController animController;
    
    void Start()
    {
        // 播放站立动画
        animController.PlayAnimation(0);
    }
    
    void Update()
    {
        // 根据输入切换动画
        if (Input.GetKey(KeyCode.W))
        {
            animController.PlayAnimation(1);  // 行走
        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            animController.PlayAnimation(2);  // 跳跃
        }
        else
        {
            animController.PlayAnimation(0);  // 站立
        }
    }
}
```

### 示例2：动态调整Shader参数

```csharp
using UnityEngine;

public class DynamicShaderControl : MonoBehaviour
{
    public Renderer targetRenderer;
    public float minOutline = 0.005f;
    public float maxOutline = 0.03f;
    
    private MaterialPropertyBlock propBlock;
    
    void Start()
    {
        propBlock = new MaterialPropertyBlock();
    }
    
    void Update()
    {
        // 根据时间动态调整描边
        float outline = Mathf.Lerp(minOutline, maxOutline, 
                                   Mathf.PingPong(Time.time, 1f));
        
        targetRenderer.GetPropertyBlock(propBlock);
        propBlock.SetFloat("_OutlineWidth", outline);
        targetRenderer.SetPropertyBlock(propBlock);
    }
}
```

### 示例3：场景风格切换

```csharp
using UnityEngine;

public class SceneStyleSwitcher : MonoBehaviour
{
    public ToonShaderExample[] allCharacters;
    private int currentStyleIndex = 0;
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            currentStyleIndex = (currentStyleIndex + 1) % 5;
            
            ToonShaderExample.ToonStyle style = 
                (ToonShaderExample.ToonStyle)currentStyleIndex;
            
            foreach (var character in allCharacters)
            {
                character.ApplyStyle(style);
            }
        }
    }
}
```

### 示例4：像素化后处理

```csharp
using UnityEngine;

public class PixelationController : MonoBehaviour
{
    public PixelationEffect pixelationEffect;
    
    public void SetPixelSize(int size)
    {
        pixelationEffect.pixelSize = size;
    }
    
    public void SetPaletteSize(int size)
    {
        pixelationEffect.paletteSize = size;
    }
    
    // 运行时动态调整
    void Update()
    {
        if (Input.GetKey(KeyCode.UpArrow))
        {
            pixelationEffect.pixelSize = 
                Mathf.Max(1, pixelationEffect.pixelSize - 1);
        }
        
        if (Input.GetKey(KeyCode.DownArrow))
        {
            pixelationEffect.pixelSize = 
                Mathf.Min(32, pixelationEffect.pixelSize + 1);
        }
    }
}
```

---

## 性能优化

### 优化建议

#### 1. 使用MaterialPropertyBlock

```csharp
// ❌ 不推荐：创建材质实例
material.SetFloat("_OutlineWidth", 0.02f);
renderer.material = material;  // 创建材质副本

// ✅ 推荐：使用PropertyBlock
MaterialPropertyBlock block = new MaterialPropertyBlock();
renderer.GetPropertyBlock(block);
block.SetFloat("_OutlineWidth", 0.02f);
renderer.SetPropertyBlock(block);  // 不创建副本
```

#### 2. 缓存Shader属性ID

```csharp
// ❌ 每帧都查找字符串
material.SetFloat("_OutlineWidth", value);

// ✅ 缓存ID
private static readonly int OutlineWidthID = Shader.PropertyToID("_OutlineWidth");
material.SetFloat(OutlineWidthID, value);
```

#### 3. LOD优化

```csharp
// 根据距离简化Shader
if (distanceToCamera > farDistance)
{
    // 使用简化Shader
    material.shader = Shader.Find("Custom/SimpleToon");
}
```

#### 4. 批处理优化

```csharp
// 使用相同材质的物体可以被批处理
// 确保材质实例共享，而不是每个物体创建副本
Material sharedMaterial = new Material(toonShader);
foreach (var obj in objects)
{
    obj.renderer.sharedMaterial = sharedMaterial;
}
```

### 性能指标参考

| 渲染模式 | 三角面数 | Draw Calls | 帧率影响 |
|----------|----------|------------|----------|
| 标准渲染 | 10K | 1 | 低 |
| Toon Shader | 10K | 2 | 中 |
| Toon + Outline | 10K | 2 | 中 |
| 像素化后处理 | - | 1 | 低-中 |
| 完整流程 | 10K | 3 | 中 |

---

## 常见问题

### Q1: 描边有断裂怎么办？

```
原因：模型法线不连续或模型边缘过于尖锐

解决方案：
1. 导入模型时设置Smoothing Angle
2. 使用模型软件平滑法线
3. 增加Outline Z Offset参数
```

### Q2: 卡通效果分层不够明显？

```
解决方案：
1. 增加Cel Levels参数（建议3-5）
2. 调整Shadow Strength
3. 使用渐变纹理（Ramp Texture）自定义过渡
```

### Q3: 像素化效果锯齿严重？

```
解决方案：
1. 启用抖动（Dithering）
2. 调整抖动强度
3. 降低调色板大小
```

### Q4: 动画播放不流畅？

```
解决方案：
1. 调整Animation Speed参数
2. 增加帧率（Frame Rate）
3. 检查纹理导入设置（Filter Mode = Point）
```

### Q5: 材质在多个物体上表现不一致？

```
原因：使用了material属性而非sharedMaterial

解决方案：
// 共享材质
renderer.sharedMaterial = toonMaterial;

// 或使用MaterialPropertyBlock
renderer.SetPropertyBlock(propertyBlock);
```

### Q6: 如何在URP/HDRP中使用？

```
当前Shader基于Built-in渲染管线

URP适配：
1. 修改Tags: "RenderPipeline" = "UniversalPipeline"
2. 使用URP的Lighting函数
3. 替换UnityCG.cginc为URP库

HDRP适配：
1. 使用Shader Graph重新创建
2. 或转换为HDRP的Lit Shader
```

---

## 技术支持

### 版本要求

- Unity 2019.4 或更高版本
- 支持 Built-in 渲染管线
- 支持 Windows / macOS / Linux / iOS / Android

### 扩展开发

如需自定义扩展，可以：

1. **修改Shader** - 在现有Shader基础上添加新功能
2. **创建新脚本** - 继承现有控制器类
3. **添加新风格** - 在ToonShaderExample中添加预设

### 贡献指南

欢迎提交问题和改进建议！

---

## 许可证

MIT License

Copyright (c) 2024

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
