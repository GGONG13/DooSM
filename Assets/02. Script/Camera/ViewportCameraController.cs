using UnityEngine;

public class ViewportCameraController : MonoBehaviour
{
    public LayerMask hitLayerMask = ~0;   // 피킹할 레이어
    public float orbitSpeed = 6f;
    public float zoomSpeed = 10f;
    public float minDistance = 0.5f;
    public float maxDistance = 50f;
    public float panSpeed = 0.0025f;

    private float yaw;
    private float pitch = 20f;
    private float distance = 10f;

    private Vector3 pivot; // 현재 회전 중심
    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
        if (cam == null) cam = GetComponent<Camera>();
        pivot = Vector3.zero;
    }

    private void LateUpdate()
    {
        HandleOrbit();
        HandlePan();
        HandleZoom();
        UpdateCameraTransform();
    }

    private void HandleOrbit()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // Alt+LMB 또는 그냥 LMB로 회전 시작 시, 마우스가 가리키는 지점을 피벗으로 설정
            if (Physics.Raycast(cam.ScreenPointToRay(Input.mousePosition), out RaycastHit hit, 200f, hitLayerMask))
            {
                pivot = hit.point;
            }
        }

        if (Input.GetMouseButton(0))
        {
            float mx = Input.GetAxis("Mouse X");
            float my = Input.GetAxis("Mouse Y");

            yaw += mx * orbitSpeed;
            pitch -= my * orbitSpeed;
            pitch = Mathf.Clamp(pitch, -80f, 85f);
        }
    }

    private void HandlePan()
    {
        if (Input.GetMouseButton(2)) // 휠 클릭 팬
        {
            float mx = Input.GetAxis("Mouse X");
            float my = Input.GetAxis("Mouse Y");

            Vector3 right = cam.transform.right;
            Vector3 up = cam.transform.up;

            Vector3 move = (-right * mx - up * my) * (distance * panSpeed);
            pivot += move;
        }
    }

    private void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.001f)
        {
            distance -= scroll * zoomSpeed;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }
    }

    private void UpdateCameraTransform()
    {
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0);
        Vector3 dir = rot * Vector3.back * distance;
        transform.position = pivot + dir;
        transform.rotation = rot;
    }
}
