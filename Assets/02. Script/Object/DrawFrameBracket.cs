using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrawFrameBracket : MonoBehaviour
{
    [Header("데이터 출처")]
    public FrameBracketTestDriver bracketDriver;

    [Header("공통 높이 기준 (0 레벨)")]
    [Tooltip("없으면 월드 (0,0,0).position.y 를 기준으로 사용")]
    public Transform heightZeroOrigin;

    [Header("브라켓 Transform (없으면 드라이버에서 자동 할당)")]
    public Transform bracketLh;
    public Transform bracketRh;

    [Header("단위 변환")]
    [Tooltip("1mm 를 몇 Unity 단위로 볼지 (1m = 1단위면 0.001)")]
    public float mmToUnity = 0.001f;

    private LineRenderer _lhNormal;
    private LineRenderer _lhCurrent;
    private LineRenderer _rhNormal;
    private LineRenderer _rhCurrent;

    private void Awake()
    {
        if (bracketDriver == null)
        {
            bracketDriver = GetComponent<FrameBracketTestDriver>();
        }

        if (bracketDriver != null)
        {
            if (bracketLh == null)
            {
                bracketLh = bracketDriver.bracketLH;
            }

            if (bracketRh == null)
            {
                bracketRh = bracketDriver.bracketRH;
            }
        }

        _lhNormal = CreateLineRenderer("LH_Height_Normal", Color.white, 0.015f);
        _lhCurrent = CreateLineRenderer("LH_Height_Current", Color.green, 0.02f);

        _rhNormal = CreateLineRenderer("RH_Height_Normal", Color.white, 0.015f);
        _rhCurrent = CreateLineRenderer("RH_Height_Current", Color.green, 0.02f);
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
        if (bracketDriver == null)
        {
            return;
        }

        // 0 높이 기준 y값
        float zeroY = 0f;
        if (heightZeroOrigin != null)
        {
            zeroY = heightZeroOrigin.position.y;
        }

        // LH
        UpdateHeightLine(
            bracketLh,
            _lhNormal,
            _lhCurrent,
            zeroY,
            bracketDriver.lhNominalHeightMm,
            bracketDriver.lhMeasuredHeightMm
        );

        // RH
        UpdateHeightLine(
            bracketRh,
            _rhNormal,
            _rhCurrent,
            zeroY,
            bracketDriver.rhNominalHeightMm,
            bracketDriver.rhMeasuredHeightMm
        );
    }

    private void UpdateHeightLine(
        Transform bracket,
        LineRenderer normalLine,
        LineRenderer currentLine,
        float zeroY,
        float nominalHeightMm,
        float currentHeightMm)
    {
        if (bracket == null)
        {
            normalLine.enabled = false;
            currentLine.enabled = false;
            return;
        }

        // 브라켓의 X/Z는 유지하고, Y는 공통 기준 zeroY에서 시작
        Vector3 basePos = bracket.position;
        basePos.y = zeroY;

        Vector3 upDir = Vector3.up;

        float nominalUnity = nominalHeightMm * mmToUnity;
        float currentUnity = currentHeightMm * mmToUnity;

        // === 흰색: 도면 기준 높이 ===
        normalLine.enabled = true;
        normalLine.positionCount = 2;
        normalLine.SetPosition(0, basePos);
        normalLine.SetPosition(1, basePos + upDir * nominalUnity);

        // === 초록: 실제 높이 ===
        currentLine.enabled = true;
        currentLine.positionCount = 2;
        currentLine.SetPosition(0, basePos);
        currentLine.SetPosition(1, basePos + upDir * currentUnity);
    }
}
