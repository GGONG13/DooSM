using UnityEngine;

public class FrameBracketTestDriver : MonoBehaviour
{
    [Header("LH/RH 브라켓 오브젝트")]
    public Transform bracketLH;
    public Transform bracketRH;

    [Header("LH/RH 색 피드백 컨트롤러")]
    public BracketColorFeedback bracketLHColorSigned;
    public BracketColorFeedback bracketRHColorSigned;
    public float colorToleranceMm = 1f; // 363±1, 420.5±1이면 1로 두면 됨

    [Header("기준 도면값 (Nominal) mm")]
    public float lhNominalHeightMm = 363.0f;
    public float rhNominalHeightMm = 363.0f;
    public float lhNominalHalfWidthMm = 420.5f;
    public float rhNominalHalfWidthMm = 420.5f;

    [Header("측정값 (Measured) mm - 인스펙터에서 테스트용으로 조절")]
    public float lhMeasuredHeightMm = 363.0f;
    public float rhMeasuredHeightMm = 363.0f;
    public float lhMeasuredHalfWidthMm = 420.5f;
    public float rhMeasuredHalfWidthMm = 420.5f;

    [Header("mm → Unity 이동 배율 (1mm 편차당 얼마나 움직일지)")]
    public float heightScale = 0.01f;
    public float widthScale = 0.01f;

    // 기준 포즈 (월드 기준)
    private Vector3 bracketLHBaseWorldPos;
    private Vector3 bracketRHBaseWorldPos;


    private void Awake()
    {
        if (bracketLH != null)
            bracketLHBaseWorldPos = bracketLH.position;

        if (bracketRH != null)
            bracketRHBaseWorldPos = bracketRH.position;
    }

    private void Update()
    {
        float lhHeightDevMm = lhMeasuredHeightMm - lhNominalHeightMm;
        float rhHeightDevMm = rhMeasuredHeightMm - rhNominalHeightMm;
        float lhHalfWidthDevMm = lhMeasuredHalfWidthMm - lhNominalHalfWidthMm;
        float rhHalfWidthDevMm = rhMeasuredHalfWidthMm - rhNominalHalfWidthMm;

        // LH 위치 반영 (월드 좌표 기준)
        if (bracketLH != null)
        {
            float y = bracketLHBaseWorldPos.y + lhHeightDevMm * heightScale;
            float z = bracketLHBaseWorldPos.z - lhHalfWidthDevMm * widthScale; // ✅ 월드 Z로 이동 (LH는 -)
            Vector3 worldPos = new Vector3(
                bracketLHBaseWorldPos.x, // X는 고정
                y,
                z
            );
            bracketLH.position = worldPos;
        }

        // RH 위치 반영 (월드 좌표 기준)
        if (bracketRH != null)
        {
            float y = bracketRHBaseWorldPos.y + rhHeightDevMm * heightScale;
            float z = bracketRHBaseWorldPos.z + rhHalfWidthDevMm * widthScale; // ✅ 월드 Z로 이동 (RH는 +)
            Vector3 worldPos = new Vector3(
                bracketRHBaseWorldPos.x, // X는 고정
                y,
                z
            );
            bracketRH.position = worldPos;
        }

        // 색상 피드백
        float lhWorstDev = Mathf.Abs(lhHeightDevMm) >= Mathf.Abs(lhHalfWidthDevMm)
            ? lhHeightDevMm : lhHalfWidthDevMm;
        float rhWorstDev = Mathf.Abs(rhHeightDevMm) >= Mathf.Abs(rhHalfWidthDevMm)
            ? rhHeightDevMm : rhHalfWidthDevMm;

        // ✅ 드라이버에서 SetNeutral 같은 걸 직접 호출하지 말고,
        //    반드시 컴포넌트의 public 메서드로 호출
        if (bracketLHColorSigned != null)
        {
            bracketLHColorSigned.ApplySignedDeviation(lhWorstDev, colorToleranceMm);
        }
        if (bracketRHColorSigned != null)
        {
            bracketRHColorSigned.ApplySignedDeviation(rhWorstDev, colorToleranceMm);
        }

    }

}
