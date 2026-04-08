using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public TaskHandler taskHandler;

    public PauseManager pauseManager;
    public GameObject MainMenuPanel;
    // Start is called before the first frame update
    public void CloseMainMenuPanel()
    {
        if(MainMenuPanel != null) {
            if(MainMenuPanel.activeSelf) {
                pauseManager.isPaused = true;
                pauseManager.TogglePause(false);
                MainMenuPanel.SetActive(false);
            }
        }
    }

    // Update is called once per frame
    public void RedirectToMainMenu()
    {
        if (taskHandler.SaveDataToPrefs()) {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
        } else {
            Debug.Log("ERROR: Failed to save data before redirection");
        }
    }
    public void RedirectToMainMenuAssess()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 2);
    }
}
