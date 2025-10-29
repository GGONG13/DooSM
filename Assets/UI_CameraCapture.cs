using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_CameraCapture : MonoBehaviour
{
    public CameraCaptureController captureController;
    public Button captureButton;

    private void Start()
    {
        captureButton.onClick.AddListener(() => captureController.CaptureScreenshot());
    }
}
