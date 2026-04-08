using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitConfirmation : MonoBehaviour
{

    public GameManager GameManager;
    public GameObject ExitPanel;
    public PauseManager pauseManager;
    public void ClosePanel() {
        if(ExitPanel != null) {
            if(ExitPanel.activeSelf) {
                pauseManager.isPaused = true;
                pauseManager.TogglePause(false);
                ExitPanel.SetActive(false);
            }
        }
    }


    public void RedirectToMain() {
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
        if (GameManager) GameManager.ResetGameData(); // GameManager could be null if exit panel is called from the assessment form
#if UNITY_EDITOR
        Debug.Log("Exited Play Mode in Unity Editor.");
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Debug.Log("Application is quit!");
        Application.Quit();
#endif
        Debug.Log("Application is closed!");
    }
}
