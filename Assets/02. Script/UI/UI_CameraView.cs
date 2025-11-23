using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_CameraView : MonoBehaviour
{
    public ViewportCameraController cameraController;

    public Slider rotationSlider;
    public Slider zoomSlider;
    //public TextMeshProUGUI zoomLabel; // "50%" 이런거 표시용

    public Button frontViewButton;
    public Button topViewButton;
    public Button angle45Button;
    public Button angleMinus45Button;

/*    public Button zoom100Button;
    public Button zoom75Button;
    public Button zoom50Button;
    public Button zoom25Button;*/

    private void Start()
    {
        //rotationSlider.onValueChanged.AddListener(cameraController.SetRotation);
        if (zoomSlider != null)
        {
            zoomSlider.minValue = 0f;
            zoomSlider.maxValue = 1f;

            // 카메라 현재 줌 상태로 초기값 설정
            zoomSlider.value = cameraController.GetZoom01();

            zoomSlider.onValueChanged.AddListener(OnZoomSliderChanged);

            // 시작할 때 라벨도 한 번 갱신
            // UpdateZoomLabel(zoomSlider.value);
        }

        frontViewButton.onClick.AddListener(() => cameraController.SetPresetView("Front"));
        topViewButton.onClick.AddListener(() => cameraController.SetPresetView("Top"));
        angle45Button.onClick.AddListener(() => cameraController.SetPresetView("Left"));
        angleMinus45Button.onClick.AddListener(() => cameraController.SetPresetView("Right"));

/*        zoom100Button.onClick.AddListener(() => cameraController.SetZoomPercent(100f));
        zoom75Button.onClick.AddListener(() => cameraController.SetZoomPercent(75f));
        zoom50Button.onClick.AddListener(() => cameraController.SetZoomPercent(50f));
        zoom25Button.onClick.AddListener(() => cameraController.SetZoomPercent(25f));*/
    }
    private void OnZoomSliderChanged(float value)
    {
        cameraController.SetZoom01(value);
       // UpdateZoomLabel(value);
    }

/*    private void UpdateZoomLabel(float value)
    {
        if (zoomLabel == null)
        {
            return;
        }

        int percent = Mathf.RoundToInt(value * 100f);
        zoomLabel.text = $"{percent}%";
    }*/
}
