using UnityEngine;

public class BracketColorFeedback : MonoBehaviour
{
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Color colorNegative = Color.red;
    [SerializeField] private Color colorPositive = Color.blue;
    [SerializeField] private Color colorNeutral  = Color.gray;
    [SerializeField] private string colorProperty = "_BaseColor";
    [SerializeField] private Material templateMaterial; // URP/Lit 머티리얼

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private MaterialPropertyBlock _mpb;

    private void Awake()
    {
        if (targetRenderer == null)
        {
            targetRenderer = GetComponent<Renderer>();
        }

        if (templateMaterial != null)
        {
            var shader = templateMaterial.shader;
            if (shader == null || !shader.name.Contains("Universal Render Pipeline"))
            {
                Debug.LogError("templateMaterial은 URP 셰이더여야 합니다.");
            }
            else
            {
                var runtimeMat = new Material(templateMaterial);
                targetRenderer.sharedMaterial = runtimeMat;
            }
        }

        _mpb = new MaterialPropertyBlock();
    }
    public void ApplySignedDeviation(float deviationMm, float toleranceMm)
    {
        // 오차의 절대값 계산
        float absDeviation = Mathf.Abs(deviationMm);

        // 허용 오차보다 작거나 같으면 중립 색상으로 설정
        if (absDeviation <= toleranceMm)
        {
            SetColor(colorNeutral);
            return;
        }

        // --- 그라데이션 로직 시작 ---

        // 1. 최대 경고 색상이 나타날 기준 오차 값 설정 (선택 사항)
        //    이 값을 벗어날수록 색상 변화 속도가 느려집니다.
        //    예시: 허용 오차의 2배를 최대 경고 지점(1.0)으로 설정
        float maxWarningDeviation = toleranceMm * 2f;

        // 2. 보간 비율(t) 계산
        //    t = 0.0일 때 중립 색상, t = 1.0일 때 경고 색상
        float t = 0f;

        if (absDeviation > toleranceMm)
        {
            // 허용 오차(toleranceMm)를 넘어선 부분의 비율을 계산
            // Mathf.InverseLerp를 사용하면 (toleranceMm)이 0에, (maxWarningDeviation)이 1에 대응되는 t 값을 얻을 수 있습니다.
            t = Mathf.InverseLerp(toleranceMm, maxWarningDeviation, absDeviation);

            // 비율 t를 0.0과 1.0 사이로 클램프 (최대 경고 지점을 넘어가도 1.0 유지)
            t = Mathf.Clamp01(t);
        }

        // 3. 방향에 따라 최종 색상 보간
        Color targetColor;
        if (deviationMm > 0f)
        {
            // 양의 오차 (상한 초과) : 중립(회색)에서 긍정(파랑)으로 보간
            targetColor = Color.Lerp(colorNeutral, colorPositive, t);
        }
        else // deviationMm < 0f
        {
            // 음의 오차 (하한 초과) : 중립(회색)에서 부정(빨강)으로 보간
            targetColor = Color.Lerp(colorNeutral, colorNegative, t);
        }

        SetColor(targetColor);

        // --- 그라데이션 로직 종료 ---
    }
    private void SetColor(Color c)
    {
        targetRenderer.GetPropertyBlock(_mpb);
        _mpb.SetColor(BaseColorId, c);
        targetRenderer.SetPropertyBlock(_mpb);
    }

    public void SetNeutral()  => SetColor(colorNeutral);
    public void SetPositive() => SetColor(colorPositive);
    public void SetNegative() => SetColor(colorNegative);
/*
    public void ApplySignedDeviation(float deviationMm, float toleranceMm)
    {
        if (Mathf.Abs(deviationMm) <= toleranceMm)
        {
            SetNeutral();
        }
        else if (deviationMm > 0f)
        {
            SetPositive(); // 상한 초과(+) → 파랑
        }
        else
        {
            SetNegative(); // 하한 초과(-) → 빨강
        }
    }*/
}
