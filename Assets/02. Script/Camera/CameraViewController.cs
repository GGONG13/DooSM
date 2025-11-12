using UnityEngine;

public class CameraViewController : MonoBehaviour
{
    public Transform target; // 회전 기준 타겟
    public float minZoom = 2f;
    public float maxZoom = 20f;

    private float _currentZoom = 10f;
    private float _currentRotationY = 0f;

    private bool _isTopView = false;

    private Camera _camera;

    private void Awake()
    {
        _camera = Camera.main;
    }

    private void LateUpdate()
    {
        if (_isTopView) return; // TopView일 땐 무시

        Quaternion rotation = Quaternion.Euler(20f, _currentRotationY, 0); // 고정된 상단 각도, Y만 회전
        Vector3 direction = rotation * Vector3.back * _currentZoom;

        transform.position = target.position + direction;
        transform.LookAt(target);
    }

    public void SetRotation(float angle)
    {
        _currentRotationY = Mathf.Clamp(angle, -180f, 180f);
    }

    public void SetZoom(float zoom)
    {
        _currentZoom = Mathf.Clamp(zoom, minZoom, maxZoom);
    }

    public void SetViewAnglePreset(string preset)
    {
        _isTopView = false;
        switch (preset)
        {
            case "Front":
                _currentRotationY = 0f;
                break;
            case "Top":
                _isTopView = true;
                transform.position = target.position + Vector3.up * _currentZoom;
                transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                return;
            case "45":
                _currentRotationY = 90f;
                break;
            case "-45":
                _currentRotationY = -90f;
                break;
        }
    }

    public void SetZoomByRatio(float ratioPercent)
    {
        float baseZoom = 10f; // 기준값
        float zoom = baseZoom * (ratioPercent / 100f);
        SetZoom(zoom);
    }
}