using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_ObjectToggle : MonoBehaviour
{
    public Toggle toggleFrame;
    public Toggle toggleCow;
    public Toggle toggleOhg;

    public GameObject Frameonoff;
    public GameObject Cowonoff;
    public GameObject Ohgonoff;

    private void Start()
    {
        toggleFrame.onValueChanged.AddListener(OnFrameToggle);
        toggleCow.onValueChanged.AddListener(OnCowToggle);
        toggleOhg.onValueChanged.AddListener(OnOhgToggle);

        // 초기 UI 상태 반영
        OnFrameToggle(toggleFrame.isOn);
        OnCowToggle(toggleCow.isOn);
        OnOhgToggle(toggleOhg.isOn);
    }

    private void OnFrameToggle(bool isOn)
    {
        if (Frameonoff != null)
        {
            Frameonoff.SetActive(isOn);
        }
    }

    private void OnCowToggle(bool isOn)
    {
        if (Cowonoff != null)
        {
            Cowonoff.SetActive(isOn);
        }
    }

    private void OnOhgToggle(bool isOn)
    {
        if (Ohgonoff != null)
        {
            Ohgonoff.SetActive(isOn);
        }
    }
}
