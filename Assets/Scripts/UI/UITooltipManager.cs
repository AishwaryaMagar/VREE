using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class UITooltipManager : MonoBehaviour
{
    public static UITooltipManager instance;
    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(this);
    }

    [SerializeField] private TMP_Text tooltipText;
    [SerializeField] private Animation tooltipAnimation;
    private bool isHoveringSmth = false;
    // private string damageName = "";

    public void ShowTooltip(string text)
    {
        if (isHoveringSmth) return;
        isHoveringSmth = true;
        
        tooltipText.text = text;
        tooltipAnimation.Play("VRToolTipShow", PlayMode.StopAll);
    }

    public void HideTooltip()
    {
        if (!isHoveringSmth) return;
        isHoveringSmth = false;
        tooltipAnimation.Play("VRToolTipHide", PlayMode.StopAll);
    }

}
