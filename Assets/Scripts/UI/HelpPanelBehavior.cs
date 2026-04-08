using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelpPanelBehavior : MonoBehaviour
{
    public GameObject HelpPanel;
    public PauseManager pauseManager;

    public void OpenPanel()
    {
        if (HelpPanel != null)
        {
            pauseManager.isPaused = false;
            pauseManager.TogglePause(false);
            HelpPanel.SetActive(true);
        }
    }

    public void ClosePanel()
    {
        if (HelpPanel != null)
        {
            pauseManager.isPaused = true;
            pauseManager.TogglePause(false);
            HelpPanel.SetActive(false);
        }
    }
}
