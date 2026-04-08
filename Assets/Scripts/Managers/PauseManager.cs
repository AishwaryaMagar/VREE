using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public bool isPaused = false;
    // public Canvas pauseScreenCanvas;
    // // public Image grayOverlay;
    // public TMP_Dropdown menuDropdown;
    // public GameObject HelpPanel;
    // public GameObject ExitPanel;

    private bool isDropdownOpen = false;
    private bool loadedFromButton = false; // New variable to track scene loading source

    public static PauseManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        Debug.Log($"PauseManager Start, isPaused: {this.isPaused}");

        // Initialize the pause state based on the source of scene loading
        // if (loadedFromButton)
        // {
        //     isPaused = false; // If loaded from a button click, start with the game running
        //     Time.timeScale = 1;
        // }
        // else
        // {
        //     // If not loaded from a button click, initialize based on PlayerPrefs
        //     isPaused = PlayerPrefs.GetInt("isPaused", 0) == 1;
        //     Time.timeScale = isPaused ? 0 : 1;
        // }

        // InitPauseUI();
        SetupPause();
    }

    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause(true);
        }
        else if ((Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) && Input.GetKeyDown(KeyCode.H) ||
        (Input.GetKey(KeyCode.LeftCommand) || Input.GetKey(KeyCode.RightCommand)) && Input.GetKeyDown(KeyCode.H))
        {
            TogglePause(false);
        }
    }

    public void TogglePause(bool withDropDown)
    {
        this.isPaused = !this.isPaused;
        Debug.Log($"TogglePause: {this.isPaused}");
        SetupPause();
    }

    public void SetupPause(){ // for actually handling the pause state
        Time.timeScale = this.isPaused ? 0 : 1; // Pause or resume time based on the pause state
        if (UIPauseMenuManager.instance) UIPauseMenuManager.instance.SetupPauseUI();
    }

    public void TogglePauseGeneral() // the hell is this for? just to NOT take care of the dropdown???
    {
        TogglePause(false); // we'll deal with this later...
        return;
        // isPaused = !isPaused;

        // if (isPaused)
        // {
        //     Time.timeScale = 0; // Pause time
        //     if (pauseScreenCanvas != null)
        //     {
        //         pauseScreenCanvas.enabled = true; // Show the pause screen canvas
        //     }
        // }
        // else
        // {
        //     Time.timeScale = 1; // Resume time
        //     if (pauseScreenCanvas != null)
        //     {
        //         pauseScreenCanvas.enabled = false; // Hide the pause screen canvas
        //     }
        // }
    }

    // Handle scene changes
    // private void OnEnable()
    // {
    //     // Debug.Log($"(pausemngr enabled) isPaused: {this.isPaused}");
    //     // SetupPause();
    //     // SceneManager.sceneLoaded += OnSceneLoaded;
    // }

    // private void OnDisable()
    // {
    //     // Debug.Log($"(pausemngr disabled) isPaused: {this.isPaused}");
    //     // SetupPause();
    //     // SceneManager.sceneLoaded -= OnSceneLoaded;
    // }

    // private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    // {
    //     SetupPause();
    //     // Check the source of scene loading
    //     // if (mode == LoadSceneMode.Single)
    //     // {
    //     //     // If loaded from a button click, set the flag to true
    //     //     loadedFromButton = true;
    //     // }
    //     // else
    //     // {
    //     //     // If loaded from elsewhere, set the flag to false
    //     //     loadedFromButton = false;
    //     // }

    //     // Reset the pause state based on the source of scene loading
    //     // if (loadedFromButton)
    //     // {
    //     //     isPaused = false;
    //     //     Time.timeScale = 1;
    //     // }
    //     // else
    //     // {
    //     //     // If not loaded from a button click, initialize based on PlayerPrefs
    //     //     isPaused = PlayerPrefs.GetInt("isPaused", 0) == 1;
    //     //     Time.timeScale = isPaused ? 0 : 1;
    //     // }        

    //     // Hide the pause screen and gray overlay in the new scene
    //     // if (pauseScreenCanvas != null)
    //     // {
    //     //     pauseScreenCanvas.enabled = isPaused;
    //     // }
    // }
}
