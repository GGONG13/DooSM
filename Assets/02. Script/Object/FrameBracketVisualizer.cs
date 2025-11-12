using UnityEngine;

public class FrameBracketVisualizer : MonoBehaviour
{
    [Header("LH/RH 브라켓 오브젝트")]
    public Transform bracketLH;
    public Transform bracketRH;

    [Header("mm → Unity 보정 계수")]
    public float heightScale = 0.01f;
    public float widthScale = 0.01f;

    // 기준값 캐싱
    private Vector3 bracketLHBasePos;
    private Vector3 bracketRHBasePos;

    private void Awake()
    {
        // 게임 시작 시점의 로컬 위치를 저장해둠 (기준 상태)
        if (bracketLH != null)
        {
            bracketLHBasePos = bracketLH.localPosition;
        }

        if (bracketRH != null)
        {
            bracketRHBasePos = bracketRH.localPosition;
        }
    }

    // 외부에서 측정값 넣어주면 그걸로 시각화
    public void ApplyBracketValues(
        float lhHeightMm,
        float rhHeightMm,
        float lhHalfWidthMm,
        float rhHalfWidthMm
    )
    {
        if (bracketLH != null)
        {
            Vector3 newPos = bracketLHBasePos;

            // 높이 오차 → Y변위
            newPos.y = bracketLHBasePos.y + lhHeightMm * heightScale;

            // 반분폭 오차 → X변위 (LH니까 음수 방향으로 밀어줄 수도 있음, 이건 나중에 조정 가능)
            newPos.x = bracketLHBasePos.x - lhHalfWidthMm * widthScale;

            bracketLH.localPosition = newPos;
        }

        if (bracketRH != null)
        {
            Vector3 newPos = bracketRHBasePos;
            newPos.y = bracketRHBasePos.y + rhHeightMm * heightScale;
            newPos.x = bracketRHBasePos.x + rhHalfWidthMm * widthScale;
            bracketRH.localPosition = newPos;
        }
    }
}
