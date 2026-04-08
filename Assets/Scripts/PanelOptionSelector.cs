using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelOptionSelector : MonoBehaviour
{
    [SerializeField]
    Toggle panelOption;

    private void OnEnable() {
        panelOption.isOn = true;
    }

    private void OnDisable() {
        panelOption.isOn = false;
    }
}
