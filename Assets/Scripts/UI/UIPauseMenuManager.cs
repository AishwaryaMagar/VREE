using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class UIPauseMenuManager : MonoBehaviour{
    public Canvas pauseScreenCanvas;
    // public Image grayOverlay;
    public TMP_Dropdown menuDropdown;
    public GameObject HelpPanel;
    public GameObject ExitPanel;

    // TODO: implement observer pattern for pause menu

    // try instance for now
    public static UIPauseMenuManager instance;

    void Awake(){
        if (instance == null){
            instance = this;
        }else{
            Destroy(this);
        }
    }

    // setup pause menu based on the current state
    public void SetupPauseUI(){
        bool isPaused = PauseManager.instance.isPaused;

        Debug.Log($"SetupPauseUI: isPaused: {isPaused}");

        // setup pause screen and dropdown menu
        pauseScreenCanvas.gameObject.SetActive(isPaused);
        if (isPaused){
            menuDropdown.Show();
        }else{
            menuDropdown.Hide();
        }
    }

    void OnEnable(){
        Debug.Log("UIPauseMenuManager: OnEnable");
        SetupPauseUI();
    }

    void Start(){
        SetupPauseUI();
    }
}