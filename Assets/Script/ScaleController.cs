using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScaleController : MonoBehaviour
{
    public Slider scaleSlider;
    public float scaleFactor = 0.5f;  // -1~1 기준 얼마나 변화할지 (0.5면 최대 1.5배, 최소 0.5배)

    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
        scaleSlider.onValueChanged.AddListener(UpdateScale);
    }

    void UpdateScale(float sliderValue)
    {
        float scaleAmount = 1f + (sliderValue * scaleFactor);
        transform.localScale = originalScale * scaleAmount;
    }
}
