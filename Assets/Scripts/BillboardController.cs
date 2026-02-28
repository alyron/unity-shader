using UnityEngine;

/// <summary>
/// Billboard控制器 - 让3D对象始终面向摄像机，呈现2D效果
/// </summary>
public class BillboardController : MonoBehaviour
{
    [Header("Billboard设置")]
    [Tooltip("目标摄像机")]
    public Camera targetCamera;
    
    [Tooltip("锁定X轴旋转")]
    public bool lockX = false;
    
    [Tooltip("锁定Y轴旋转")]
    public bool lockY = false;
    
    [Tooltip("锁定Z轴旋转")]
    public bool lockZ = false;
    
    [Tooltip("翻转朝向")]
    public bool flipDirection = false;
    
    private Vector3 originalRotation;
    
    void Start()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;
            
        originalRotation = transform.eulerAngles;
    }
    
    void LateUpdate()
    {
        if (targetCamera == null) return;
        
        Vector3 direction = targetCamera.transform.position - transform.position;
        
        if (flipDirection)
            direction = -direction;
            
        // 计算朝向
        Quaternion rotation = Quaternion.LookRotation(direction, Vector3.up);
        
        // 应用轴锁定
        Vector3 euler = rotation.eulerAngles;
        
        if (lockX) euler.x = originalRotation.x;
        if (lockY) euler.y = originalRotation.y;
        if (lockZ) euler.z = originalRotation.z;
        
        transform.eulerAngles = euler;
    }
}
