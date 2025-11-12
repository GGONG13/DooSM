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
        if (!useInspectorTest) return;
        Apply(rhLampDistMm, lhLampDistMm);
    }

    /// <summary>
    /// RH / LH Lamp 거리(mm)를 받아 LH/RH 축 기준 X축 회전으로 전체 OVHG 기울이기
    /// </summary>
    public void Apply(float rhLampMm, float lhLampMm)
    {
        // 문서 로직: RH + LH 합의 부호로 어느 쪽으로 기울어지는지 결정
        // sum > 0f: LH 방향으로 기울어짐, sum < 0f: RH 방향으로 기울어짐
        float sum = rhLampMm + lhLampMm;

        // OVHG 기울임 연출 (이 로직은 그대로 유지)
        float n = (toleranceMm > 0f) ? Mathf.Clamp(sum / toleranceMm, -1f, 1f) : 0f;
        float tiltDeg = n * maxTiltDegAtTolerance;

        bool useLhPivot = sum >= 0f;
        ComputeTiltPose(useLhPivot, tiltDeg, out Vector3 targetPos, out Quaternion targetRot);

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

        // 🌟🌟🌟 색상 피드백 로직 수정 🌟🌟🌟
        // LH 오차(lhLampMm)와 RH 오차(rhLampMm)를 각각 전달하여 
        // TiltColorFeedback이 독립적으로 처리하도록 합니다.
        colorFeedback?.Apply(lhLampMm, rhLampMm, toleranceMm);
        // 🌟🌟🌟 로직 수정 완료 🌟🌟🌟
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