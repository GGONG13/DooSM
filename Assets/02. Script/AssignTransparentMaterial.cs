using System.Collections.Generic;
using UnityEngine;

public class AssignTransparentMaterial : MonoBehaviour
{
    [Header("이 재질을 복제해서 모든 렌더러에 붙입니다.")]
    public Material baseTransparentMaterial;   // URP/Lit(Transparent) 또는 Standard(Fade)

    [Header("대상 루트들(자식까지 전부 적용)")]
    public List<Transform> targets = new List<Transform>();

    [Header("파이프라인 선택")]
    public bool usingURP = true; // Built-in이면 false

    private readonly List<Material> _instanced = new List<Material>();

    private void Awake()
    {
        if (baseTransparentMaterial == null)
        {
            Debug.LogError("[AssignTransparentMaterial] baseTransparentMaterial이 비어있습니다.");
            return;
        }

        foreach (var t in targets)
        {
            if (t == null) continue;

            var renderers = t.GetComponentsInChildren<Renderer>(true);
            foreach (var r in renderers)
            {
                if (r == null) continue;

                // 공유재질 수정 방지: 새 인스턴스 생성
                var mats = r.materials;
                for (int i = 0; i < mats.Length; i++)
                {
                    var inst = new Material(baseTransparentMaterial);
                    _instanced.Add(inst);

                    if (!usingURP)
                        ForceStandardFade(inst); // Built-in일 때 강제로 Fade 세팅

                    mats[i] = inst;
                }
                r.materials = mats;
            }
        }
    }

    private void OnDestroy()
    {
        // 생성한 인스턴스 정리(에디터 플레이 모드 종료 시 깔끔하게)
        foreach (var m in _instanced)
        {
            if (m != null) Destroy(m);
        }
        _instanced.Clear();
    }

    /// <summary>
    /// Built-in Standard용: 강제로 Fade 블렌딩/키워드 설정
    /// </summary>
    private void ForceStandardFade(Material m)
    {
        if (m.shader == null || m.shader.name != "Standard") return;

        m.SetFloat("_Mode", 2f); // 2 = Fade
        m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.SetInt("_ZWrite", 0);
        m.DisableKeyword("_ALPHATEST_ON");
        m.EnableKeyword("_ALPHABLEND_ON");
        m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
    }
}
