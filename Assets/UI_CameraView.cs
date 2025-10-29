using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_CameraView : MonoBehaviour
{
    public CameraViewController cameraController;

    public Slider rotationSlider;
    public Slider zoomSlider;

    public Button frontViewButton;
    public Button topViewButton;
    public Button angle45Button;
    public Button angleMinus45Button;

    public Button zoom100Button;
    public Button zoom75Button;
    public Button zoom50Button;
    public Button zoom25Button;

    private void Start()
    {
        rotationSlider.onValueChanged.AddListener(cameraController.SetRotation);
        zoomSlider.onValueChanged.AddListener(cameraController.SetZoom);

        frontViewButton.onClick.AddListener(() => cameraController.SetViewAnglePreset("Front"));
        topViewButton.onClick.AddListener(() => cameraController.SetViewAnglePreset("Top"));
        angle45Button.onClick.AddListener(() => cameraController.SetViewAnglePreset("45"));
        angleMinus45Button.onClick.AddListener(() => cameraController.SetViewAnglePreset("-45"));

        zoom100Button.onClick.AddListener(() => cameraController.SetZoomByRatio(100f));
        zoom75Button.onClick.AddListener(() => cameraController.SetZoomByRatio(75f));
        zoom50Button.onClick.AddListener(() => cameraController.SetZoomByRatio(50f));
        zoom25Button.onClick.AddListener(() => cameraController.SetZoomByRatio(25f));
    }
}
