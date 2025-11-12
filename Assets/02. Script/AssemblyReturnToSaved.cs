using System.Collections;
using UnityEngine;

public class AssemblySequenceAtOrigin : MonoBehaviour
{
    [Header("Parts (로컬 0,0,0이 홈 포즈)")]
    public Transform ovhg;
    public Transform cowl;
    public Transform frame;

    [Header("조립 애니메이션 옵션")]
    public float moveTime = 1.0f;
    public AnimationCurve ease = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public float fadeTime = 1.0f;          // 디졸브 페이드 시간
    public bool fadeWithMove = true;       // 이동과 동시에 페이드

    [Header("Scatter Offsets (로컬 기준)")]
    public Vector3 ovhgOffset = new Vector3(1.2f, 0.6f, -2.0f);
    public Vector3 cowlOffset = new Vector3(-1.4f, 0.7f, -2.2f);
    public Vector3 frameOffset = new Vector3(0.0f, 0.5f, 2.6f);

    [Header("Hotkeys")]
    public bool useHotkey = true;
    public KeyCode nextKey = KeyCode.Space;
    public KeyCode scatterKey = KeyCode.S;
    public KeyCode resetKey = KeyCode.R;

    private int currentStep = 0;
    private bool isBusy = false;

    private void Update()
    {
        if (!useHotkey || isBusy) return;

        if (Input.GetKeyDown(nextKey))
            NextStep();
        if (Input.GetKeyDown(scatterKey))
            Scatter();
        if (Input.GetKeyDown(resetKey))
            ResetAllImmediate();
    }

    // ---------------------- 공개 메서드 ----------------------

    public void NextStep()
    {
        if (isBusy) return;

        if (currentStep == 0)
            StartCoroutine(Step0_OvhgThenCowl());
        else if (currentStep == 1)
            StartCoroutine(Step1_Frame());
        else
            Debug.Log("[Assembly] 모든 단계 완료");
    }

    public void Scatter()
    {
        SetLocalPose(ovhg, ovhgOffset);
        SetLocalPose(cowl, cowlOffset);
        SetLocalPose(frame, frameOffset);

        // 흩어질 때 불투명도 0으로 초기화
        SetOpacity(ovhg, 0f);
        SetOpacity(cowl, 0f);
        SetOpacity(frame, 0f);

        currentStep = 0;
        Debug.Log("[Assembly] Scatter 완료");
    }

    public void ResetAllImmediate()
    {
        SetLocalPose(ovhg, Vector3.zero);
        SetLocalPose(cowl, Vector3.zero);
        SetLocalPose(frame, Vector3.zero);
        SetOpacity(ovhg, 1f);
        SetOpacity(cowl, 1f);
        SetOpacity(frame, 1f);
        currentStep = 0;
        Debug.Log("[Assembly] 즉시 홈으로 리셋");
    }

    // ---------------------- 단계별 ----------------------

    private IEnumerator Step0_OvhgThenCowl()
    {
        isBusy = true;

        // OVHG, COWL은 순차적으로 페이드인 & 이동
        yield return MoveAndFadeIn(ovhg);
        yield return MoveAndFadeIn(cowl);

        currentStep = 1;
        isBusy = false;
    }

    private IEnumerator Step1_Frame()
    {
        isBusy = true;
        yield return MoveAndFadeIn(frame);
        currentStep = 2;
        isBusy = false;
        Debug.Log("[Assembly] 모든 조립 단계 완료");
    }

    // ---------------------- 이동/페이드 로직 ----------------------

    private IEnumerator MoveAndFadeIn(Transform t)
    {
        // 위치/회전 준비
        Vector3 startPos = t.localPosition;
        Quaternion startRot = t.localRotation;

        Vector3 targetPos = Vector3.zero;
        Quaternion targetRot = Quaternion.identity;

        float time = Mathf.Max(0.01f, moveTime);
        float elapsed = 0f;

        // 페이드 시작
        StartCoroutine(FadeRoutine(t, 0f, 1f, fadeTime));

        while (elapsed < time)
        {
            elapsed += Time.deltaTime;
            float k = Mathf.Clamp01(elapsed / time);
            float e = ease.Evaluate(k);

            t.localPosition = Vector3.Lerp(startPos, targetPos, e);
            t.localRotation = Quaternion.Slerp(startRot, targetRot, e);

            yield return null;
        }

        t.localPosition = targetPos;
        t.localRotation = targetRot;
    }

    private IEnumerator FadeRoutine(Transform t, float from, float to, float duration)
    {
        // 렌더러 목록 캐싱
        Renderer[] renderers = t.GetComponentsInChildren<Renderer>();
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float ratio = Mathf.Clamp01(elapsed / duration);
            float alpha = Mathf.Lerp(from, to, ratio);
            foreach (var r in renderers)
                SetAlpha(r, alpha);
            yield return null;
        }

        foreach (var r in renderers)
            SetAlpha(r, to);
    }

    private void SetAlpha(Renderer r, float alpha)
    {
        if (r == null || r.material == null) return;

        Material mat = r.material;
        if (mat.HasProperty("_Color"))
        {
            Color c = mat.color;
            c.a = alpha;
            mat.color = c;
        }
    }

    private void SetOpacity(Transform t, float alpha)
    {
        Renderer[] renderers = t.GetComponentsInChildren<Renderer>();
        foreach (var r in renderers)
            SetAlpha(r, alpha);
    }

    private void SetLocalPose(Transform t, Vector3 pos)
    {
        t.localPosition = pos;
        t.localRotation = Quaternion.identity;
    }
}

