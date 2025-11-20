using UnityEngine;

public class DrawGizmo : MonoBehaviour
{
    [Header("기울기 데이터 출처")]
    public TiltFromLampDistances tiltSource;

    [Header("라인 높이 (월드 단위)")]
    public float lineHeight = 2.0f;

    [Header("이상 라인 옆으로 밀어내기 오프셋 (m 단위)")]
    public float deviationSideOffset = 0.03f;

    public Transform GizmoGuide;

    // === 통합된 단일 라인 렌더러로 변경 ===
    private LineRenderer _normalLine; // 흰색 기준선 (LH/RH 통합)
    private LineRenderer _currentLine; // 녹색 현재선 (LH/RH 통합)

    private bool _baseCaptured;
    private Vector3 _baseDir; // 기준 방향 통합

    private void Awake()
    {
        if (tiltSource == null)
        {
            tiltSource = GetComponent<TiltFromLampDistances>();
        }

        // 라인 렌더러를 하나만 나오게 수정
        _normalLine = CreateLineRenderer("Normal_Line", Color.white, 0.015f);
        _currentLine = CreateLineRenderer("Current_Line", Color.green, 0.02f);
    }

    private LineRenderer CreateLineRenderer(string name, Color color, float width)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(transform);
        go.transform.localPosition = Vector3.zero;
        go.transform.localRotation = Quaternion.identity;

        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.startWidth = width;
        lr.endWidth = width;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = color;
        lr.endColor = color;
        lr.useWorldSpace = true;

        return lr;
    }

    private void Update()
    {
        if (tiltSource == null)
        {
            return;
        }

        TryCaptureBase();

        // 1. LH와 RH 중 절댓값이 큰 '이상 값'을 선택 (더 많이 기울어진 쪽)
        float lhDist = tiltSource.lhLampDistMm;
        float rhDist = tiltSource.rhLampDistMm;

        float selectedDistMm = 0f;

        if (Mathf.Abs(lhDist) >= Mathf.Abs(rhDist))
        {
            selectedDistMm = lhDist;
        }
        else
        {
            selectedDistMm = rhDist;
        }

        // 2. 통합된 하나의 UpdateAxis 함수 호출
        UpdateAxis(
            GizmoGuide,
            _normalLine,
            _currentLine,
            _baseDir,
            selectedDistMm
        );
    }

    private void TryCaptureBase()
    {
        if (_baseCaptured || tiltSource == null)
        {
            return;
        }

        // LH와 RH 모두 0mm일 때를 기준으로 캡처
        bool isBaseState =
            Mathf.Approximately(tiltSource.lhLampDistMm, 0f) &&
            Mathf.Approximately(tiltSource.rhLampDistMm, 0f);

        if (!isBaseState)
        {
            return;
        }

        if (GizmoGuide != null)
        {
            _baseDir = GizmoGuide.up; // 하나의 _baseDir에 저장
        }

        _baseCaptured = true;
    }

    private void UpdateAxis(
        Transform axis,
        LineRenderer normalLine,
        LineRenderer currentLine,
        Vector3 baseDir,
        float lampDistMm)
    {
        if (axis == null)
        {
            if (normalLine != null)
            {
                normalLine.enabled = false;
            }

            if (currentLine != null)
            {
                currentLine.enabled = false;
            }

            return;
        }

        Vector3 origin = axis.position;

        // 기준 방향: 캡처된 값이 있으면 그거, 없으면 현재 up 임시 사용
        Vector3 normalDir = (_baseCaptured && baseDir != Vector3.zero)
            ? baseDir
            : axis.up;

        // === 흰색 기준 라인: 항상 표시 ===
        if (normalLine != null)
        {
            normalLine.enabled = true;
            normalLine.positionCount = 2;
            normalLine.SetPosition(0, origin);
            normalLine.SetPosition(1, origin + normalDir * lineHeight);
        }

        // === 초록 라인: lampDist가 0이 아니면, 값에 비례해 기울이기 ===
        if (currentLine == null)
        {
            return;
        }

        if (Mathf.Approximately(lampDistMm, 0f))
        {
            currentLine.enabled = false;
            return;
        }

        // 1) lampDist → [-1,1] 정규화
        float t = 0f;
        if (!Mathf.Approximately(tiltSource.toleranceMm, 0f))
        {
            // t = Mathf.Clamp(lampDistMm / tiltSource.toleranceMm, -1f, 1f);
            // === 수정: 클램핑 제거 ===
            t = lampDistMm / tiltSource.toleranceMm;
        }

        // 2) 정규화 값을 각도로 매핑
        float angleDeg = t * tiltSource.maxTiltDegAtTolerance;

        // 3) 기준 방향을 해당 각도로 회전 (기울기 방향축은 axis.right 기준)
        Vector3 tiltAxis = axis.right; // 필요하면 forward로 바꿔보기
        Quaternion tiltRot = Quaternion.AngleAxis(angleDeg, tiltAxis);
        Vector3 deviatedDir = tiltRot * normalDir;

        // 4) 흰색에서 옆으로 조금 빼서 그리기
        Vector3 sideOffset = axis.right.normalized * deviationSideOffset;

        currentLine.enabled = true;
        currentLine.positionCount = 2;
        currentLine.SetPosition(0, origin + sideOffset);
        currentLine.SetPosition(1, origin + sideOffset + deviatedDir * lineHeight);
    }
}
