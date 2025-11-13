using UnityEngine;

public class DrawGizmo : MonoBehaviour
{
    [Header("기울기 데이터 출처")]
    public TiltFromLampDistances tiltSource;

    [Header("라인 높이 (월드 단위)")]
    public float lineHeight = 2.0f;

    [Header("이상 라인 옆으로 밀어내기 오프셋 (m 단위)")]
    public float deviationSideOffset = 0.03f;

    private LineRenderer _lhNormal;
    private LineRenderer _lhCurrent;
    private LineRenderer _rhNormal;
    private LineRenderer _rhCurrent;

    private bool _baseCaptured;
    private Vector3 _lhBaseDir;
    private Vector3 _rhBaseDir;

    private void Awake()
    {
        if (tiltSource == null)
        {
            tiltSource = GetComponent<TiltFromLampDistances>();
        }

        _lhNormal = CreateLineRenderer("LH_Normal", Color.white, 0.015f);
        _lhCurrent = CreateLineRenderer("LH_Current", Color.green, 0.02f);

        _rhNormal = CreateLineRenderer("RH_Normal", Color.white, 0.015f);
        _rhCurrent = CreateLineRenderer("RH_Current", Color.green, 0.02f);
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

        UpdateAxis(
            tiltSource.bracketLhAxis,
            _lhNormal,
            _lhCurrent,
            _lhBaseDir,
            tiltSource.lhLampDistMm
        );

        UpdateAxis(
            tiltSource.bracketRhAxis,
            _rhNormal,
            _rhCurrent,
            _rhBaseDir,
            tiltSource.rhLampDistMm
        );
    }

    private void TryCaptureBase()
    {
        if (_baseCaptured || tiltSource == null)
        {
            return;
        }

        bool isBaseState =
            Mathf.Approximately(tiltSource.lhLampDistMm, 0f) &&
            Mathf.Approximately(tiltSource.rhLampDistMm, 0f);

        if (!isBaseState)
        {
            return;
        }

        if (tiltSource.bracketLhAxis != null)
        {
            _lhBaseDir = tiltSource.bracketLhAxis.up;
        }

        if (tiltSource.bracketRhAxis != null)
        {
            _rhBaseDir = tiltSource.bracketRhAxis.up;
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
            t = Mathf.Clamp(lampDistMm / tiltSource.toleranceMm, -1f, 1f);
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
