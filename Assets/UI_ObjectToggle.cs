using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_ObjectToggle : MonoBehaviour
{
    public Toggle toggleFrame;
    public Toggle toggleCowlFrame;
    public Toggle toggleOhg;
    public Toggle toggleOhgCowl;

    public ObjectToggleController controller;

    private void Start()
    {
        toggleFrame.onValueChanged.AddListener(isOn => controller.ToggleObject("Frame", isOn));
        toggleCowlFrame.onValueChanged.AddListener(isOn => controller.ToggleObject("Cowl_Frame", isOn));
        toggleOhg.onValueChanged.AddListener(isOn => controller.ToggleObject("OHG", isOn));
        toggleOhgCowl.onValueChanged.AddListener(isOn => controller.ToggleObject("OHG_Cowl", isOn));
    }
}
