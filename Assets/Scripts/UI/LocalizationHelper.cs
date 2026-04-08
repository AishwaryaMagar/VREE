using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LocalizationHelper : MonoBehaviour
{
    [Tooltip("The image icons for each options in the dropdown list ")]
    public Sprite[] images;

    // List to hold the dropdown option names
    public List<string> optionNames = new List<string> { "Select an Option", "Main Menu", "Reset Position", "Form", "Exit" };

    private TMP_Dropdown dropDown; // Reference to the TextMesh Pro Dropdown

    // public PauseManager pauseManager;
    public GameObject ExitPanel;
    public GameObject MainMenuPanel;

    public TaskHandler taskHandler;

    Vector3[] defaultPos;
    Vector3[] defaultScale;
    Quaternion[] defaultRot;

    Transform[] models;

    void Start()
    {
        // Find the TextMesh Pro Dropdown component on the same GameObject
        dropDown = GetComponentInChildren<TMP_Dropdown>();
        if (dropDown != null)
        {
            // Clear any existing options, just in case
            dropDown.ClearOptions();

            // Create the option list
            List<TMP_Dropdown.OptionData> imageItems = new List<TMP_Dropdown.OptionData>();

            for (int i = 0; i < optionNames.Count; i++)
            {
                // Add the option to the list
                var imageOption = new TMP_Dropdown.OptionData(optionNames[i], images[i]);
                imageItems.Add(imageOption);
            }

            // Add the options to the TextMesh Pro Dropdown
            dropDown.AddOptions(imageItems);

            // Find GameObjects with Model tag Player for PlayerCapsule
            GameObject[] tempModels = GameObject.FindGameObjectsWithTag("Player");

            // Create pos, scale, and rot, Transform array size based on the number of Objects found
            defaultPos = new Vector3[tempModels.Length];
            defaultScale = new Vector3[tempModels.Length];
            defaultRot = new Quaternion[tempModels.Length];

            models = new Transform[tempModels.Length];

            // Get the original pos, scale, and rot of each Object on the transform
            for (int i = 0; i < tempModels.Length; i++)
            {
                models[i] = tempModels[i].GetComponent<Transform>();

                defaultPos[i] = models[i].position;
                defaultScale[i] = models[i].localScale;
                defaultRot[i] = models[i].rotation;
            }

            // Debug.Log the defaultPos array (for demonstration purposes)
            for (int i = 0; i < defaultPos.Length; i++)
            {
                Debug.Log("Default Position " + i + ": " + defaultPos[i]);
            }

            // Add an event listener for option selection
            dropDown.onValueChanged.AddListener(OnOptionSelected);
        }
        else
        {
            Debug.LogError("TextMesh Pro Dropdown component not found!");
        }
    }

    // Callback when an option is selected
    void OnOptionSelected(int optionIndex)
    {
        Debug.Log("Selected option: " + optionNames[optionIndex]);
        // Perform your action based on the selected option
        if (optionNames[optionIndex] == "Form")
        {
            PauseManager.instance.isPaused = false;
            PauseManager.instance.SetupPause();
            taskHandler.SaveDataToPrefs();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        if (optionNames[optionIndex] == "Main Menu")
        {
            PauseManager.instance.isPaused = false;
            PauseManager.instance.SetupPause();
            MainMenuPanel.SetActive(true);
            dropDown.value = 0;
            // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
        }
        if (optionNames[optionIndex] == "Reset Position")
        {
            // Restore the original pos, scale, and rot of each GameObject
            for (int i = 0; i < models.Length; i++)
            {
                models[i].position = defaultPos[i];
                models[i].localScale = defaultScale[i];
                models[i].rotation = defaultRot[i];

                // Log the position of each GameObject after the reset
                Debug.Log("Reset Position " + i + ": " + models[i].position);

                // Set the dropdown value back to 0 (the default option)
                dropDown.value = 0;
            }
        }
        if (optionNames[optionIndex] == "Exit")
        {
            PauseManager.instance.isPaused = false;
            PauseManager.instance.SetupPause();
            ExitPanel.SetActive(true);
            dropDown.value = 0;
        }
    }
}