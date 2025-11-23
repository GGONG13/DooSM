using UnityEngine;

public class ViewportCameraController : MonoBehaviour
{
    [Header("피킹 & 회전")]
    public LayerMask hitLayerMask = ~0;
    public float orbitSpeed = 6f;
    public float minPitch = -80f;
    public float maxPitch = 85f;

    [Header("줌")]
    public float minDistance = 1f;           // 더 가까이 보고 싶으면 ↓ 줄이기 (예: 0.3f)
    public float maxDistance = 40f;          // 더 멀리 보고 싶으면 ↑ 키우기
    public float scrollZoomSensitivity = 0.2f; // 휠 한 칸당 줌 속도

    [Header("팬")]
    public float panSpeed = 0.0025f;

    [Header("프리셋 뷰")]
    public float presetLerpDuration = 0.3f;
    public Transform defaultTarget;          // 프레임/OVHG 중심에 둔 빈 오브젝트

    private float yaw;
    private float pitch = 20f;

    private float distance;
    private float zoom01 = 0.5f;             // 0 = 가장 멀리, 1 = 가장 가까이

    private Vector3 pivot;
    private Camera cam;

    // 프리셋용 보간 상태
    private bool isLerpingPreset;
    private float presetLerpTime;
    private float startYaw;
    private float startPitch;
    private float targetYaw;
    private float targetPitch;

    private void Start()
    {
        cam = Camera.main;
        if (cam == null)
        {
            cam = GetComponent<Camera>();
        }

        if (defaultTarget != null)
        {
            pivot = defaultTarget.position;
        }
        else
        {
            pivot = Vector3.zero;
        }

        // 초기 줌 값
        zoom01 = 0.5f;
        UpdateDistanceFromZoom01();
    }


    private void LateUpdate()
    {
        // 마우스 조작 들어오면 프리셋 보간 중지
        if (Input.GetMouseButtonDown(0) ||
            Input.GetMouseButtonDown(1) ||
            Input.GetMouseButtonDown(2))
        {
            isLerpingPreset = false;
        }

        HandleOrbit();
        HandlePan();
        HandleZoomByScroll();

        if (isLerpingPreset)
        {
            UpdatePresetLerp();
        }

        UpdateCameraTransform();
    }


    private void HandleOrbit()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (Physics.Raycast(cam.ScreenPointToRay(Input.mousePosition),
                out RaycastHit hit, 200f, hitLayerMask))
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
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }
    }

    private void HandlePan()
    {
        if (Input.GetMouseButton(2))
        {
            float mx = Input.GetAxis("Mouse X");
            float my = Input.GetAxis("Mouse Y");

            Vector3 right = cam.transform.right;
            Vector3 up = cam.transform.up;

            Vector3 move = (-right * mx - up * my) * (distance * panSpeed);
            pivot += move;
        }
    }

    private void UpdateDistanceFromZoom01()
    {
        distance = Mathf.Lerp(maxDistance, minDistance, zoom01);
    }
    private void HandleZoomByScroll()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.001f)
        {
            // 휠 위로 = 줌 인, 아래 = 줌 아웃
            zoom01 += scroll * scrollZoomSensitivity;
            zoom01 = Mathf.Clamp01(zoom01);
            UpdateDistanceFromZoom01();
        }
    }

    private void UpdateCameraTransform()
    {
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 dir = rot * Vector3.back * distance;

        transform.position = pivot + dir;
        transform.rotation = rot;
    }
    public void SetPresetView(string key)
    {
        if (defaultTarget != null)
        {
            pivot = defaultTarget.position;
        }
        switch (key)
        {
            case "Front":
                targetYaw = 0f;
                targetPitch = 20f;
                break;
            case "Left":
                targetYaw = -90f;
                targetPitch = 20f;
                break;
            case "Right":
                targetYaw = 90f;
                targetPitch = 20f;
                break;
            case "Top":
                targetYaw = 0f;
                targetPitch = 90f;
                break;
            default:
                Debug.LogWarning($"알 수 없는 프리셋 키: {key}");
                return;
        }

        // 현재 각도에서 목표 각도로 부드럽게 보간 시작
        startYaw = yaw;
        startPitch = pitch;
        presetLerpTime = 0f;
        isLerpingPreset = true;
    }

    private void UpdatePresetLerp()
    {
        presetLerpTime += Time.deltaTime;
        float t = Mathf.Clamp01(presetLerpTime / presetLerpDuration);

        yaw = Mathf.LerpAngle(startYaw, targetYaw, t);
        pitch = Mathf.LerpAngle(startPitch, targetPitch, t);

        if (t >= 1f)
        {
            isLerpingPreset = false;
        }
    }

    public void SetZoom01(float value)
    {
        zoom01 = Mathf.Clamp01(value);
        UpdateDistanceFromZoom01();
    }
    public float GetZoom01()
    {
        return zoom01;
    }
}
