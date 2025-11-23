using UnityEngine;
using System.Collections;

public class TiltFromLampDistances : MonoBehaviour
{
    [Header("전체 OVHG 루트 (통째로 움직일 대상)")]
    public Transform ovhgRoot;          // 예: OVHG_Root 또는 OVHG_Pivot

    [Header("LH / RH 브라켓 축 (Empty Axis)")]
    public Transform bracketLhAxis;     // BracketLH_Axis
    public Transform bracketRhAxis;     // BracketRH_Axis

    [Header("테스트 모드 (JSON 오기 전까지 인스펙터에서 입력)")]
    public bool useInspectorTest = true;
    [Tooltip("OVHG 기울어짐에 따른 RH LAMP 거리 치수 (mm)")]
    public float rhLampDistMm = 0f;
    [Tooltip("OVHG 기울어짐에 따른 LH LAMP 거리 치수 (mm)")]
    public float lhLampDistMm = 0f;

    [Header("표현 세팅")]
    [Tooltip("도면 공차(mm). 표에 따르면 ±10mm")]
    public float toleranceMm = 10f;
    [Tooltip("공차 한계(±tolerance)일 때 몇 도까지 기울일지(연출용)")]
    public float maxTiltDegAtTolerance = 3f;

    [Header("색상 피드백 (강도)")]
    public TiltColorFeedback colorFeedback;
    public bool ease = true;
    public float easeDuration = 0.25f;

    private Vector3 _basePos;
    private Quaternion _baseRot;

    [Header("설정")]
    [Tooltip("체크하면 회전 방향을 반대로 (위로 안 들리고 아래로 꺼지면 체크)")]
    public bool reverseDir = false; // 기본값 false

    // 기준 포즈에서의 LH/RH 축 로컬 위치·방향
    private Vector3 _lhLocalPos;
    private Vector3 _rhLocalPos;
    private Vector3 _lhLocalAxisDir;
    private Vector3 _rhLocalAxisDir;

    private Coroutine _easeCo;

    private void Awake()
    {
        if (ovhgRoot == null || bracketLhAxis == null || bracketRhAxis == null)
        {
            Debug.LogError("[TiltFromLampDistances] ovhgRoot / LH / RH 축이 비어있습니다.");
            enabled = false;
            return;
        }

        // 기준 포즈 저장 (씬에서 처음 배치된 상태)
        _basePos = ovhgRoot.position;
        _baseRot = ovhgRoot.rotation;

        // 기준 포즈 기준으로 LH/RH 축 로컬 값 저장
        _lhLocalPos = ovhgRoot.InverseTransformPoint(bracketLhAxis.position);
        _rhLocalPos = ovhgRoot.InverseTransformPoint(bracketRhAxis.position);

        _lhLocalAxisDir = ovhgRoot.InverseTransformDirection(bracketLhAxis.right); // X축
        _rhLocalAxisDir = ovhgRoot.InverseTransformDirection(bracketRhAxis.right); // X축
    }

    private void Update()
    {
        if (!useInspectorTest)
        {
            return;   // UI에서 제어할 때는 여기 안 탐
        }

        Apply(rhLampDistMm, lhLampDistMm);
        Debug.Log($"RH 값 {rhLampDistMm}");
        Debug.Log($"LH 값 {lhLampDistMm}");
    }

    /// <summary>
    /// RH / LH Lamp 거리(mm)를 받아 LH/RH 축 기준 X축 회전으로 전체 OVHG 기울이기
    /// </summary>
    public void Apply(float rhLampMm, float lhLampMm)
    {
        float sum = rhLampMm + lhLampMm;

        // 1. 기울기 양(Magnitude) 계산 (절대값 사용)
        float n = (toleranceMm > 0f) ? Mathf.Clamp(sum / toleranceMm, -1f, 1f) : 0f;
        // 순수하게 '얼마나' 기울여야 하는지 각도의 크기만 구합니다.
        float angleMagnitude = Mathf.Abs(n * maxTiltDegAtTolerance);

        // 움직일 값이 없으면 리턴 (최적화)
        if (angleMagnitude < 0.001f)
        {
            ResetTilt();
            return;
        }

        // 2. 피벗 및 회전 방향 결정 (핵심 로직)
        bool isLeftHigher = sum >= 0f; // 합이 양수면 왼쪽이 높아야 함(Left Up)

        // [중요] 왼쪽이 높아야 하면 -> 축은 '오른쪽'이어야 함 (반대!)
        bool useLhPivot = !isLeftHigher;

        // 3. 회전 각도 적용
        // 축이 바뀌었으므로, 위로 들어 올리려면 회전 방향(부호)을 잘 따져야 합니다.
        // 상황에 따라 +/-가 다를 수 있으므로 reverseDir로 통제합니다.

        // 기본 논리: 
        // 왼쪽이 들려야 함(isLeftHigher) -> 오른쪽 축 기준 -> 시계 반대 방향(?) 
        // 오른쪽이 들려야 함(!isLeftHigher) -> 왼쪽 축 기준 -> 시계 방향(?)
        // 서로 반대 부호

        float finalTiltDeg = isLeftHigher ? angleMagnitude : -angleMagnitude;

        // 만약 방향이 거꾸로라서 바닥으로 파고들면 인스펙터에서 reverseDir을 켜세요
        if (reverseDir) finalTiltDeg *= -1f;

        ComputeTiltPose(useLhPivot, finalTiltDeg, out Vector3 targetPos, out Quaternion targetRot);

        if (!ease || easeDuration <= 0f)
        {
            ovhgRoot.position = targetPos;
            ovhgRoot.rotation = targetRot;
        }
        else
        {
            if (_easeCo != null) StopCoroutine(_easeCo);
            _easeCo = StartCoroutine(EaseMoveRotate(targetPos, targetRot, easeDuration));
        }

        colorFeedback?.Apply(lhLampMm, rhLampMm, toleranceMm);
    }
    /// <summary>
    /// 기준 포즈(_basePos/_baseRot)에서 LH 또는 RH 축 기준 X축 회전 적용한 최종 위치/회전 계산
    /// </summary>
    private void ComputeTiltPose(bool useLhPivot, float tiltDeg,
                                 out Vector3 targetPos, out Quaternion targetRot)
    {
        // 1) 기준 포즈에서 LH/RH 축의 월드 위치/방향 재계산
        Vector3 localPos = useLhPivot ? _lhLocalPos : _rhLocalPos;
        Vector3 localAxisDir = useLhPivot ? _lhLocalAxisDir : _rhLocalAxisDir;

        Vector3 pivotWorldPos = _basePos + _baseRot * localPos;
        Vector3 axisWorldDir = _baseRot * localAxisDir;   // X축 방향 (월드)

        // 2) 기준 포즈의 OVHG 위치를 축 기준 벡터로 변환
        Vector3 fromPivotToRoot = _basePos - pivotWorldPos;

        // 3) 쿼터니언 회전
        Quaternion q = Quaternion.AngleAxis(tiltDeg, axisWorldDir);

        // 4) 위치/회전 결과
        Vector3 rotatedOffset = q * fromPivotToRoot;
        targetPos = pivotWorldPos + rotatedOffset;
        targetRot = q * _baseRot;
    }

    private IEnumerator EaseMoveRotate(Vector3 targetPos, Quaternion targetRot, float duration)
    {
        Vector3 startPos = ovhgRoot.position;
        Quaternion startRot = ovhgRoot.rotation;

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / duration);
            float s = k * k * (3f - 2f * k); // Smoothstep Easing

            ovhgRoot.position = Vector3.Lerp(startPos, targetPos, s);
            ovhgRoot.rotation = Quaternion.Slerp(startRot, targetRot, s);

            yield return null;
        }

        ovhgRoot.position = targetPos;
        ovhgRoot.rotation = targetRot;
        _easeCo = null;
    }

    public void ResetTilt()
    {
        if (_easeCo != null) StopCoroutine(_easeCo);
        ovhgRoot.position = _basePos;
        ovhgRoot.rotation = _baseRot;
    }
}