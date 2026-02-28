using UnityEngine;

/// <summary>
/// 2D视图相机控制器 - 用于渲染3D场景为2D效果
/// </summary>
[RequireComponent(typeof(Camera))]
public class TwoDRenderer : MonoBehaviour
{
    [Header("相机设置")]
    [Tooltip("是否使用正交投影")]
    public bool useOrthographic = true;
    
    [Tooltip("正交相机大小")]
    public float orthographicSize = 5f;
    
    [Tooltip("相机距离")]
    public float cameraDistance = 10f;
    
    [Header("目标设置")]
    [Tooltip("目标物体")]
    public Transform target;
    
    [Tooltip("是否自动跟随")]
    public bool autoFollow = true;
    
    [Tooltip("跟随平滑度")]
    public float followSmoothness = 5f;
    
    [Header("背景设置")]
    [Tooltip("背景颜色")]
    public Color backgroundColor = new Color(0.5f, 0.7f, 0.9f);
    
    [Tooltip("是否清除深度")]
    public bool clearDepth = true;
    
    private Camera cam;
    private Vector3 offset;
    
    void Start()
    {
        cam = GetComponent<Camera>();
        
        // 配置相机
        cam.orthographic = useOrthographic;
        cam.orthographicSize = orthographicSize;
        cam.backgroundColor = backgroundColor;
        cam.clearFlags = CameraClearFlags.SolidColor;
        
        // 如果没有目标，创建一个默认目标
        if (target == null)
        {
            GameObject defaultTarget = new GameObject("CameraTarget");
            defaultTarget.transform.position = Vector3.zero;
            target = defaultTarget.transform;
        }
        
        // 计算偏移
        offset = transform.position - target.position;
        
        // 设置相机位置
        if (useOrthographic)
        {
            transform.position = target.position + new Vector3(0, 0, -cameraDistance);
        }
    }
    
    void LateUpdate()
    {
        if (!autoFollow || target == null) return;
        
        // 平滑跟随
        Vector3 targetPos;
        if (useOrthographic)
        {
            targetPos = target.position + new Vector3(0, 0, -cameraDistance);
        }
        else
        {
            targetPos = target.position + offset;
        }
        
        transform.position = Vector3.Lerp(transform.position, targetPos, followSmoothness * Time.deltaTime);
        
        // 确保相机朝向目标
        transform.LookAt(target);
    }
    
    /// <summary>
    /// 设置目标
    /// </summary>
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
    
    /// <summary>
    /// 设置正交大小
    /// </summary>
    public void SetOrthographicSize(float size)
    {
        orthographicSize = size;
        if (cam != null && cam.orthographic)
        {
            cam.orthographicSize = size;
        }
    }
    
    /// <summary>
    /// 切换投影模式
    /// </summary>
    public void ToggleProjection()
    {
        useOrthographic = !useOrthographic;
        cam.orthographic = useOrthographic;
        
        if (useOrthographic)
        {
            cam.orthographicSize = orthographicSize;
        }
    }
    
    void OnValidate()
    {
        if (cam == null)
            cam = GetComponent<Camera>();
            
        if (cam != null)
        {
            cam.orthographic = useOrthographic;
            cam.orthographicSize = orthographicSize;
            cam.backgroundColor = backgroundColor;
        }
    }
}
