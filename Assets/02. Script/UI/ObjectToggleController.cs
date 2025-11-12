using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectToggleController : MonoBehaviour
{
    private Dictionary<string, GameObject> _objectMap;

    private void Awake()
    {
        _objectMap = new Dictionary<string, GameObject>
        {
            { "Frame", GameObject.Find("Frame") },
            { "Cowl_Frame", GameObject.Find("Cowl_Frame") },
            { "OHG", GameObject.Find("OHG") },
            { "OHG_Cowl", GameObject.Find("OHG_Cowl") }
        };
    }

    public void ToggleObject(string key, bool isVisible)
    {
        if (_objectMap.TryGetValue(key, out GameObject target) && target != null)
        {
            target.SetActive(isVisible);
        }
        else
        {
            Debug.LogWarning($"[ObjectToggleController] '{key}' 오브젝트가 존재하지 않거나 null입니다.");
        }
    }
}
