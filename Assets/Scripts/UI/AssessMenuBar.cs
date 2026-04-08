using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Linq;

public class AssessMenuBar : MonoBehaviour
{
    [Tooltip("The image icons for each options in the dropdown list ")]
    public Sprite[] images;

    // List to hold the dropdown option names
    public List<string> optionNames; // = new List<string> { "Select an Option", "Main Menu", "Back To App", "Exit App" };
    private TMP_Dropdown dropDown; // Reference to the TextMesh Pro Dropdown

    public GameObject ExitPanel;
    public GameObject MainMenuPanel;
    public PauseManager pauseManager;

    void Start()
    {
        // Find the TextMesh Pro Dropdown component within itself
        dropDown = GetComponentInChildren<TMP_Dropdown>();
        if (!dropDown)
        {
            Debug.LogError("TextMesh Pro Dropdown component not found!");
            return;
        }

        // Create the options list
        List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>();
        for (int i = 0; i < optionNames.Count; i++)
        {
            // Add individual options to the list
            var op = new TMP_Dropdown.OptionData(optionNames[i], images[i]);
            options.Add(op);
        }
        dropDown.AddOptions(options);

        // Add an event listener for option selection
        dropDown.onValueChanged.AddListener(OnOptionSelected);
    }

    // Callback when an option is selected
    void OnOptionSelected(int optionIndex)
    {
        Debug.Log($"Selected: {optionIndex} - {optionNames[optionIndex]}");

        switch (optionNames[optionIndex]) // so we get to scramble the list in the editor...?
        {
            case "Main Menu":
                MainMenuPanel.SetActive(true);
                break;
            case "Back To App":
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
                break;
            case "Exit App":
                ExitPanel.SetActive(true);
                break;
            default:
                break;
        }

        dropDown.value = 0; // so we get to click on the options again
        // pauseManager.isPaused = true;
        // pauseManager.TogglePause(false);
        // I guess these gets reset by the modals?
    }
}