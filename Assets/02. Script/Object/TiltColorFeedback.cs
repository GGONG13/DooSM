using System.Collections.Generic;
using UnityEngine;

public class TiltColorFeedback : MonoBehaviour
{
    [Header("LH 쪽 렌더러들")]
    public List<MeshRenderer> leftRenderers = new List<MeshRenderer>();

    [Header("RH 쪽 렌더러들")]
    public List<MeshRenderer> rightRenderers = new List<MeshRenderer>();

    [Header("색상 설정")]
    // 오차 범위 내의 중립 색상 (회색)
    [SerializeField] private Color normalColor = new Color(0.85f, 0.85f, 0.85f, 0.5f);
    // 양수 오차 경고 색상 (파란색)
    [SerializeField] private Color positiveColor = Color.blue;
    // 음수 오차 경고 색상 (빨간색)
    [SerializeField] private Color negativeColor = Color.red;

    [Header("그라데이션 설정")]
    [Tooltip("공차 대비 몇 배의 오차에서 최대 경고색(t=1.0)이 나올지 결정합니다.")]
    [SerializeField] private float maxWarningMultiplier = 2f;

    // URP의 _BaseColor 속성 ID 캐싱
    private MaterialPropertyBlock _mpb;
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    private void Awake()
    {
        // MaterialPropertyBlock 초기화
        _mpb = new MaterialPropertyBlock();
    }

    /// <summary>
    /// lhDeviationMm: LH 브라켓의 오차. 양수/음수 모두 경고 유발.
    /// rhDeviationMm: RH 브라켓의 오차. 양수/음수 모두 경고 유발.
    /// toleranceMm: 공차.
    /// </summary>
    public void Apply(float lhDeviationMm, float rhDeviationMm, float toleranceMm)
    {
        // 공차 배수 계산
        float maxWarningDeviation = toleranceMm * maxWarningMultiplier;

        // --- 1. LH 브라켓 색상 로직 ---
        Color finalColorLH = normalColor;

        if (toleranceMm > 0f)
        {
            float absLh = Mathf.Abs(lhDeviationMm);

            if (absLh > toleranceMm)
            {
                // 오차가 공차 초과일 때 t 계산 (0.0에서 1.0)
                float tLh = Mathf.InverseLerp(toleranceMm, maxWarningDeviation, absLh);
                tLh = Mathf.Clamp01(tLh);

                if (lhDeviationMm > 0f)
                {
                    // 양수 오차: 중립색 -> 파란색 그라데이션
                    finalColorLH = Color.Lerp(normalColor, positiveColor, tLh);
                }
                else // lhDeviationMm < 0f
                {
                    // 음수 오차: 중립색 -> 빨간색 그라데이션
                    finalColorLH = Color.Lerp(normalColor, negativeColor, tLh);
                }
            }
        }
        SetColor(leftRenderers, finalColorLH);


        // --- 2. RH 브라켓 색상 로직 ---
        Color finalColorRH = normalColor;

        if (toleranceMm > 0f)
        {
            float absRh = Mathf.Abs(rhDeviationMm);

            if (absRh > toleranceMm)
            {
                // 오차가 공차 초과일 때 t 계산 (0.0에서 1.0)
                float tRh = Mathf.InverseLerp(toleranceMm, maxWarningDeviation, absRh);
                tRh = Mathf.Clamp01(tRh);

                if (rhDeviationMm > 0f)
                {
                    // 양수 오차: 중립색 -> 파란색 그라데이션
                    finalColorRH = Color.Lerp(normalColor, positiveColor, tRh);
                }
                else // rhDeviationMm < 0f
                {
                    // 음수 오차: 중립색 -> 빨간색 그라데이션
                    finalColorRH = Color.Lerp(normalColor, negativeColor, tRh);
                }
            }
        }
        SetColor(rightRenderers, finalColorRH);
    }

    // MaterialPropertyBlock을 사용하여 URP의 _BaseColor를 설정
    private void SetColor(List<MeshRenderer> renderers, Color c)
    {
        for (int i = 0; i < renderers.Count; i++)
        {
            var r = renderers[i];
            if (r == null) continue;

            r.GetPropertyBlock(_mpb);
            _mpb.SetColor(BaseColorId, c);
            r.SetPropertyBlock(_mpb);
        }
    }
}