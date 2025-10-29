using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;           // 카메라가 중심으로 회전할 타겟
    public float orbitSpeed = 5f;      // 마우스 드래그 속도
    public float zoomSpeed = 10f;      // 휠 줌 속도
    public float minDistance = 2f;     // 최소 거리
    public float maxDistance = 20f;    // 최대 거리

    private float _distance;
    private Vector3 _currentRotation;
    private Camera _camera;

    private void Start()
    {
        _camera = Camera.main;
        _distance = Vector3.Distance(transform.position, target.position);
        _currentRotation = transform.eulerAngles;
    }

    private void LateUpdate()
    {
        HandleOrbit();
        HandleZoom();
    }

    private void HandleOrbit()
    {
        if (Input.GetMouseButton(0)) // 마우스 좌클릭 드래그
        {
            float mouseX = Input.GetAxis("Mouse X") * orbitSpeed;
            float mouseY = Input.GetAxis("Mouse Y") * orbitSpeed;

            _currentRotation.x -= mouseY;
            _currentRotation.y += mouseX;

            Quaternion rotation = Quaternion.Euler(_currentRotation.x, _currentRotation.y, 0);
            Vector3 direction = rotation * Vector3.back * _distance;
            transform.position = target.position + direction;
            transform.LookAt(target);
        }
    }

    private void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        _distance -= scroll * zoomSpeed;
        _distance = Mathf.Clamp(_distance, minDistance, maxDistance);

        Quaternion rotation = Quaternion.Euler(_currentRotation.x, _currentRotation.y, 0);
        Vector3 direction = rotation * Vector3.back * _distance;
        transform.position = target.position + direction;
    }

    // 외부에서 클릭했을 때 포커스 이동용 함수
    public void MoveToTarget(Vector3 focusPoint)
    {
        target.position = focusPoint;
    }
}