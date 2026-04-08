using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[Serializable]
public class UserInputData
{
    public List<string> userInputList;
}
public class TaskHandler : MonoBehaviour
{
    public List<GameObject> taskPanels;
    public int currentPanelIndex = 0;

    public GameObject OpenTaskButton;
    public GameObject CloseTaskButton;
    public GameObject SubmissionPanel;
    public GameObject StopPanel;
    public PauseManager pauseManager;

    private int openPanelNumber;

    public void OpenTaskPanel() {

        taskPanels[PlayerPrefs.GetInt("currentPanelIndex", 0)].SetActive(true);
        int cpi = PlayerPrefs.GetInt("currentPanelIndex", 0);
        // Retrieve the JSON string from PlayerPrefs
        try {
            string userInputListJson = PlayerPrefs.GetString("UserInputList", "");

            if (!string.IsNullOrEmpty(userInputListJson))
            {
                UserInputData data = JsonUtility.FromJson<UserInputData>(userInputListJson);
                var inputData = data.userInputList;

                // Populate the input fields
                var inputBoxTransform = taskPanels[cpi].transform.Find("InputBox");
                var optionsTransform = taskPanels[cpi].transform.Find("Options");
                var sidesTransform = taskPanels[cpi].transform.Find("Sides");

                if (inputBoxTransform != null) {

                    var tmpInputField = inputBoxTransform.GetComponentInChildren<TMP_InputField>();
                    if (inputData.Count > 0) {
                        tmpInputField.text = inputData[0];
                    }
                } else if (optionsTransform != null) {

                    var toggleGroup = optionsTransform.GetComponentInChildren<ToggleGroup>();
                    if (toggleGroup != null) {
                        foreach (Toggle toggle in toggleGroup.GetComponentsInChildren<Toggle>()) {
                            string checkboxLabel = toggle.GetComponentInChildren<Text>().text;

                            // Check if the label is present in inputData
                            if (inputData.Contains(checkboxLabel))
                            {
                                // Set the checkbox to true
                                toggle.isOn = true;
                            }
                        }
                    }
                } else if (sidesTransform != null) {
                    int index = 0;
                    foreach (TMP_InputField inputField in sidesTransform.GetComponentsInChildren<TMP_InputField>()) {
                        if (inputData.Count > index) {

                            inputField.text = inputData[index];
                        }
                        index++;
                    }
                }
            }
            PlayerPrefs.DeleteKey("UserInputList");
        } catch (Exception e) {
            // Handle the exception
            Debug.LogError("Error retrieving and parsing JSON: " + e.Message);
        }
        pauseManager.isPaused = false;
        pauseManager.TogglePauseGeneral();
        OpenTaskButton.SetActive(false);
        CloseTaskButton.SetActive(true);
    }

    public void CloseTaskPanel() {
        taskPanels[PlayerPrefs.GetInt("currentPanelIndex", 0)].SetActive(false);
        pauseManager.isPaused = true;
        pauseManager.TogglePauseGeneral();
        OpenTaskButton.SetActive(true);
        CloseTaskButton.SetActive(false);
    }

    public void OpenNextTaskPanel() {
        if (currentPanelIndex < taskPanels.Count - 1) {
            // Close previous panel and open next, update PlayerPrefs to current index
            taskPanels[currentPanelIndex].SetActive(false);
            currentPanelIndex++;
            PlayerPrefs.SetInt("currentPanelIndex", currentPanelIndex);
            taskPanels[currentPanelIndex].SetActive(true);

            // Disable inputs till player presses end
            var inputBoxTransform = taskPanels[currentPanelIndex].transform.Find("InputBox");
            var optionsTransform = taskPanels[currentPanelIndex].transform.Find("Options");
            var sidesTransform = taskPanels[currentPanelIndex].transform.Find("Sides");

            if (inputBoxTransform != null) {
                
                var tmpInputField = inputBoxTransform.GetComponentInChildren<TMP_InputField>();
                if (tmpInputField != null) {
                    tmpInputField.interactable = false;
                }
            } else if (optionsTransform != null) {

                var toggleGroup = optionsTransform.GetComponentInChildren<ToggleGroup>();
                if (toggleGroup != null) {
                    foreach (Toggle toggle in toggleGroup.GetComponentsInChildren<Toggle>()) {
                        toggle.interactable = false;
                    }
                }
            } else if (sidesTransform != null) {
                foreach (TMP_InputField inputField in sidesTransform.GetComponentsInChildren<TMP_InputField>()) {
                    inputField.interactable = false;
                }
            }

        } else {
            taskPanels[currentPanelIndex].SetActive(false);
            currentPanelIndex = 0;
            OpenTaskButton.SetActive(false);
            CloseTaskButton.SetActive(false);
            SubmissionPanel.SetActive(true);
        }
    }

    public void CloseSubmissionPanel() {
        pauseManager.isPaused = true;
        pauseManager.TogglePauseGeneral();
        SubmissionPanel.SetActive(false);
    }

    public void OpenStopPanel() {
        StopPanel.SetActive(true);
    }

    public void CloseStopPanel(){
        StopPanel.SetActive(false);
    }

    public void ExitTask() {
        pauseManager.isPaused = true;
        pauseManager.TogglePauseGeneral();
        StopPanel.SetActive(false);
        taskPanels[PlayerPrefs.GetInt("currentPanelIndex", 0)].SetActive(false);
        OpenTaskButton.SetActive(false);
        CloseTaskButton.SetActive(false);
        PlayerPrefs.DeleteKey("currentPanelIndex");
        PlayerPrefs.DeleteKey("UserInputList");
    }

    public void ToggleStartEndButton() {
        int current = PlayerPrefs.GetInt("currentPanelIndex", 0);
        GameObject activePanel = taskPanels[current];
        pauseManager.isPaused = true;
        pauseManager.TogglePauseGeneral();

        if (current >= 0 && current < taskPanels.Count) {
            GameObject startButton = activePanel.transform.Find("StartButton").gameObject;
            GameObject endButton = activePanel.transform.Find("EndButton").gameObject;

            startButton.SetActive(false);
            endButton.SetActive(true);
        } else {
            Debug.Log("ERROR: Invalid Panel Index");
        }
    }

    public void ToggleEndEnterInput() {
        int current = PlayerPrefs.GetInt("currentPanelIndex", 0);
        GameObject activePanel = taskPanels[current];
        pauseManager.isPaused = false;
        pauseManager.TogglePauseGeneral();

        if (current >= 0 && current < taskPanels.Count) {
            // Disable End Button
            GameObject endButtonObject = activePanel.transform.Find("EndButton").gameObject;
            Button endButton = endButtonObject.GetComponent<Button>();
            if (endButton != null) {
                endButton.interactable = false;
            }
            
            // Enable inputs on end button press
            var inputBoxTransform = taskPanels[current].transform.Find("InputBox");
            var optionsTransform = taskPanels[current].transform.Find("Options");
            var sidesTransform = taskPanels[current].transform.Find("Sides");

            if (inputBoxTransform != null) {
                
                var tmpInputField = inputBoxTransform.GetComponentInChildren<TMP_InputField>();
                if (tmpInputField != null) {
                    tmpInputField.interactable = true;
                }
            } else if (optionsTransform != null) {

                var toggleGroup = optionsTransform.GetComponentInChildren<ToggleGroup>();
                if (toggleGroup != null) {
                    foreach (Toggle toggle in toggleGroup.GetComponentsInChildren<Toggle>()) {
                        toggle.interactable = true;
                    }
                }
            } else if (sidesTransform != null) {
                foreach (TMP_InputField inputField in sidesTransform.GetComponentsInChildren<TMP_InputField>()) {
                    inputField.interactable = true;
                }
            }
        }
    }

    public bool SaveDataToPrefs() {

        int current = PlayerPrefs.GetInt("currentPanelIndex", 0);
        GameObject activePanel = taskPanels[current];
        List<string> userInputList = new List<string>();

        if (current >= 0 && current < taskPanels.Count) {
            
            // Get inputs before exiting
            var inputBoxTransform = taskPanels[current].transform.Find("InputBox");
            var optionsTransform = taskPanels[current].transform.Find("Options");
            var sidesTransform = taskPanels[current].transform.Find("Sides");

            // Inputbox
            if (inputBoxTransform != null) {
                
                var tmpInputField = inputBoxTransform.GetComponentInChildren<TMP_InputField>();
                if (tmpInputField != null) {
                    userInputList.Add(tmpInputField.text);
                }
            } else if (optionsTransform != null) {
                // Checkbox
                var toggleGroup = optionsTransform.GetComponentInChildren<ToggleGroup>();

                if (toggleGroup != null) {
                    foreach (Toggle toggle in toggleGroup.GetComponentsInChildren<Toggle>()) {
                        // If that option is selected
                        if (toggle.isOn) {
                            string selectedOption = toggle.GetComponentInChildren<Text>().text;
                            userInputList.Add(selectedOption);
                        }
                    }
                }
            } else if (sidesTransform != null) {
                // Multiple input fields
                foreach (TMP_InputField inputField in sidesTransform.GetComponentsInChildren<TMP_InputField>()) {
                    userInputList.Add(inputField.text);
                }
            }
        }

        UserInputData data = new UserInputData
        {
            userInputList = userInputList
        };
        string userInputListJson = JsonUtility.ToJson(data);
        PlayerPrefs.SetString("UserInputList", userInputListJson);

        return true;
    }

}
