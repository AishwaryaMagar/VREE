using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using TMPro;
using CandyCoded.env;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

[System.Serializable]
public class FormData
{
    public string inspectorID;
    public List<string> constructionTypes;
    public string otherConstructionType;
    public List<string> occupancyTypes;
    public string otherOccupancyType;
    public string conditionCollapse;
    public string conditionLeaning;
    public string conditionRacking;
    public string conditionFalling;
    public string conditionSlope;
    public string conditionOther;
    public string conditionOtherType;
    public string estimatedDamage;
    public string evaluationComments;
    public string postingType;
    public string postingPlacard;
    public string barricade;
    public List<string> detailedEvaluationTypes;
    public string otherDetailedEvaluation;
    public string otherRecommendations;
    public string furtherActionsComments;
}

public class SubmitForm : MonoBehaviour
{
    /* Form Input Fields */
    [SerializeField]
    TMP_InputField inspectorID;

    [SerializeField]
    ToggleGroup constructionType;
    [SerializeField]
    TMP_InputField otherConstructionType;
    [SerializeField]
    ToggleGroup occupancyType;
    [SerializeField]
    TMP_InputField otherOccupancyType;

    [SerializeField]
    ToggleGroup conditionCollapse;
    [SerializeField]
    ToggleGroup conditionLeaning;
    [SerializeField]
    ToggleGroup conditionRacking;
    [SerializeField]
    ToggleGroup conditionFalling;
    [SerializeField]
    ToggleGroup conditionSlope;
    [SerializeField]
    ToggleGroup conditionOther;
    [SerializeField]
    TMP_InputField conditionOtherType;
    [SerializeField]
    ToggleGroup estimatedDamage;
    [SerializeField]
    TMP_InputField evaluationComments;

    [SerializeField]
    ToggleGroup posting;
    [SerializeField]
    TMP_InputField postingPlacard;

    [SerializeField]
    TMP_InputField barricade;
    [SerializeField]
    ToggleGroup detailedEvaluation;
    [SerializeField]
    TMP_InputField otherDetailedEvaluation;
    [SerializeField]
    TMP_InputField otherRecommendations;
    [SerializeField]
    TMP_InputField furtherActionsComments;

    /* Text value for Review Panel */
    [SerializeField]
    TMP_Text inspectorIDValue;

    [SerializeField]
    TMP_Text constructionTypeValue;
    [SerializeField]
    TMP_Text occupancyTypeValue;

    [SerializeField]
    TMP_Text conditionCollapseValue;
    [SerializeField]
    TMP_Text conditionLeaningValue;
    [SerializeField]
    TMP_Text conditionRackingValue;
    [SerializeField]
    TMP_Text conditionFallingValue;
    [SerializeField]
    TMP_Text conditionSlopeValue;
    [SerializeField]
    TMP_Text conditionOtherTypeValue;
    [SerializeField]
    TMP_Text conditionOtherValue;
    [SerializeField]
    TMP_Text estimatedDamageValue;
    [SerializeField]
    TMP_Text evaluationCommentsValue;

    [SerializeField]
    TMP_Text postingValue;
    [SerializeField]
    TMP_Text postingPlacardValue;

    [SerializeField]
    TMP_Text barricadeValue;
    [SerializeField]
    TMP_Text detailedEvaluationValue;
    [SerializeField]
    TMP_Text otherRecommendationsValue;
    [SerializeField]
    TMP_Text furtherActionsCommentsValue;

    /* Environment variables for form data and sending form */
    private string URL;

    private string FIELD_INSPECTOR_ID;

    private string FIELD_BUILDING_DESCRIPTION__CONSTRUCTION_TYPE;
    private string FIELD_BUILDING_DESCRIPTION__OTHER_CONSTRUCTION_TYPE;
    private string FIELD_BUILDING_DESCRIPTION__OCCUPANCY_TYPE;
    private string FIELD_BUILDING_DESCRIPTION__OTHER_OCCUPANCY_TYPE;

    private string FIELD_EVALUATION__CONDITIONS__COLLAPSE;
    private string FIELD_EVALUATION__CONDITIONS__LEANING;
    private string FIELD_EVALUATION__CONDITIONS__RACKING;
    private string FIELD_EVALUATION__CONDITIONS__FALLING;
    private string FIELD_EVALUATION__CONDITIONS__SLOPE;
    private string FIELD_EVALUATION__CONDITIONS__OTHER_TYPE;
    private string FIELD_EVALUATION__CONDITIONS__OTHER;
    private string FIELD_EVALUATION__ESTIMATED_DAMAGE;
    private string FIELD_EVALUATION__COMMENTS;

    private string FIELD_POSTING__POSTING;
    private string FIELD_POSTING__PLACARD;

    private string FIELD_ACTIONS__BARRICADES;
    private string FIELD_ACTIONS__DETAILED;
    private string FIELD_ACTIONS__OTHER_DETAILED;
    private string FIELD_ACTIONS__OTHER;
    private string FIELD_ACTIONS__COMMENTS;

    // DropDown GameObject that needs to be hidden upon submit
    [SerializeField] private GameObject dropdownGameObject;

    private static bool gameRestarted = false; // Static variable to track if the game has started

    // the form itself
    private FormData formdata;

    /* Parse and set environment variables */
    private void Awake()
    {
        URL = env.TryParseEnvironmentVariable("GOOGLE_URL", out string url) ? url : "";
        FIELD_INSPECTOR_ID = env.TryParseEnvironmentVariable("FIELD_INSPECTOR_ID", out string s1) ? s1 : "";

        FIELD_BUILDING_DESCRIPTION__CONSTRUCTION_TYPE = env.TryParseEnvironmentVariable("FIELD_BUILDING_DESCRIPTION__CONSTRUCTION_TYPE", out string s2) ? s2 : "";
        FIELD_BUILDING_DESCRIPTION__OTHER_CONSTRUCTION_TYPE = env.TryParseEnvironmentVariable("FIELD_BUILDING_DESCRIPTION__OTHER_CONSTRUCTION_TYPE", out string s19) ? s19 : "";
        FIELD_BUILDING_DESCRIPTION__OCCUPANCY_TYPE = env.TryParseEnvironmentVariable("FIELD_BUILDING_DESCRIPTION__OCCUPANCY_TYPE", out string s3) ? s3 : "";
        FIELD_BUILDING_DESCRIPTION__OTHER_OCCUPANCY_TYPE = env.TryParseEnvironmentVariable("FIELD_BUILDING_DESCRIPTION__OTHER_OCCUPANCY_TYPE", out string s20) ? s20 : "";

        FIELD_EVALUATION__CONDITIONS__COLLAPSE = env.TryParseEnvironmentVariable("FIELD_EVALUATION__CONDITIONS__COLLAPSE", out string s4) ? s4 : "";
        FIELD_EVALUATION__CONDITIONS__LEANING = env.TryParseEnvironmentVariable("FIELD_EVALUATION__CONDITIONS__LEANING", out string s5) ? s5 : "";
        FIELD_EVALUATION__CONDITIONS__RACKING = env.TryParseEnvironmentVariable("FIELD_EVALUATION__CONDITIONS__RACKING", out string s6) ? s6 : "";
        FIELD_EVALUATION__CONDITIONS__FALLING = env.TryParseEnvironmentVariable("FIELD_EVALUATION__CONDITIONS__FALLING", out string s7) ? s7 : "";
        FIELD_EVALUATION__CONDITIONS__SLOPE = env.TryParseEnvironmentVariable("FIELD_EVALUATION__CONDITIONS__SLOPE", out string s8) ? s8 : "";
        FIELD_EVALUATION__CONDITIONS__OTHER_TYPE = env.TryParseEnvironmentVariable("FIELD_EVALUATION__CONDITIONS__OTHER_TYPE", out string s9) ? s9 : "";
        FIELD_EVALUATION__CONDITIONS__OTHER = env.TryParseEnvironmentVariable("FIELD_EVALUATION__CONDITIONS__OTHER", out string s10) ? s10 : "";
        FIELD_EVALUATION__ESTIMATED_DAMAGE = env.TryParseEnvironmentVariable("FIELD_EVALUATION__ESTIMATED_DAMAGE", out string s11) ? s11 : "";
        FIELD_EVALUATION__COMMENTS = env.TryParseEnvironmentVariable("FIELD_EVALUATION__COMMENTS", out string s12) ? s12 : "";

        FIELD_POSTING__POSTING = env.TryParseEnvironmentVariable("FIELD_POSTING__POSTING", out string s13) ? s13 : "";
        FIELD_POSTING__PLACARD = env.TryParseEnvironmentVariable("FIELD_POSTING__PLACARD", out string s14) ? s14 : "";

        FIELD_ACTIONS__BARRICADES = env.TryParseEnvironmentVariable("FIELD_ACTIONS__BARRICADES", out string s15) ? s15 : "";
        FIELD_ACTIONS__DETAILED = env.TryParseEnvironmentVariable("FIELD_ACTIONS__DETAILED", out string s16) ? s16 : "";
        FIELD_ACTIONS__OTHER_DETAILED = env.TryParseEnvironmentVariable("FIELD_ACTIONS__OTHER_DETAILED", out string s21) ? s21 : "";
        FIELD_ACTIONS__OTHER = env.TryParseEnvironmentVariable("FIELD_ACTIONS__OTHER", out string s17) ? s17 : "";
        FIELD_ACTIONS__COMMENTS = env.TryParseEnvironmentVariable("FIELD_ACTIONS__COMMENTS", out string s18) ? s18 : "";
    }

    private void Start()
    {
        // Check if the game has already started (in a different scene)
        if (!gameRestarted)
        {
            // Reset the saved data file
            ResetSavedData();
            // Set the flag to indicate that the game has started
            gameRestarted = true;
        }

        // TODO: Look into why this JSON loading function is not working on some machines
        // and maybe discuss whether this step is necessary. Do we really need to come back to this form later after quitting the app?
        // as a workaround for now, we disable this function and make a new instance of formData anyway
        this.formdata = new FormData();
        // Load saved game data when the game starts
        // LoadData();
    }

    private void ResetSavedData()
    {
        string filePath = Application.persistentDataPath + "/formData.json";

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }

    public void OnValueChanged()
    {
        // Automatically save data as soon as the user types something
        SaveData();
    }

    public void SaveData()
    {
        // TODO: can we make it 1 instance only?
        // FormData formData = new FormData();
        FormData formData = this.formdata;

        // Handle textBox fields
        formData.inspectorID = inspectorID.text;
        formData.otherConstructionType = otherConstructionType.text;
        formData.otherOccupancyType = otherOccupancyType.text;
        formData.conditionOtherType = conditionOtherType.text;
        formData.evaluationComments = evaluationComments.text;
        formData.postingPlacard = postingPlacard.text;
        formData.barricade = barricade.text;
        formData.otherDetailedEvaluation = otherDetailedEvaluation.text;
        formData.otherRecommendations = otherRecommendations.text;
        formData.furtherActionsComments = furtherActionsComments.text;

        // Handle checkbox values
        formData.constructionTypes = HandleCheckbox(constructionType);
        formData.occupancyTypes = HandleCheckbox(occupancyType);
        formData.detailedEvaluationTypes = HandleCheckbox(detailedEvaluation);

        // Handle radio button values
        formData.conditionCollapse = HandleRadioButton(conditionCollapse);
        formData.conditionLeaning = HandleRadioButton(conditionLeaning);
        formData.conditionRacking = HandleRadioButton(conditionRacking);
        formData.conditionFalling = HandleRadioButton(conditionFalling);
        formData.conditionSlope = HandleRadioButton(conditionSlope);
        formData.conditionOther = HandleRadioButton(conditionOther);
        formData.estimatedDamage = HandleRadioButton(estimatedDamage);
        formData.postingType = HandleRadioButton(posting);

        string jsonData = JsonUtility.ToJson(formData);

        // Save to a file (e.g., in the persistent data path)
        try
        {
            // Debug.Log($"Saving to {Application.persistentDataPath + "/formData.json"}");
            System.IO.File.WriteAllText(Application.persistentDataPath + "/formData.json", jsonData);
        }
        catch (Exception e)
        {
            Debug.LogError($"Save failed: {e.GetType().Name}, {e.Message}");
        }

    }

    public void LoadData()
    {
        string filePath = Application.persistentDataPath; // + "/formData.json";

        if (!System.IO.File.Exists(filePath))
        {
            Debug.LogError($"Path to /formData.json ({filePath}) does not exist!");
            this.formdata = new FormData(); // make a new form if there's no save
            return;
        }

        // load from save if it exists
        filePath += "/formData.json";
        Debug.Log($"Reading save from {filePath}");
        string jsonData = System.IO.File.ReadAllText(filePath);
        FormData formData = JsonUtility.FromJson<FormData>(jsonData);

        this.formdata = formData;

        // Populate UI textBox elements
        inspectorID.text = formData.inspectorID;
        otherConstructionType.text = formData.otherConstructionType;
        otherOccupancyType.text = formData.otherOccupancyType;
        conditionOtherType.text = formData.conditionOtherType;
        evaluationComments.text = formData.evaluationComments;
        postingPlacard.text = formData.postingPlacard;
        barricade.text = formData.barricade;
        otherDetailedEvaluation.text = formData.otherDetailedEvaluation;
        otherRecommendations.text = formData.otherRecommendations;
        furtherActionsComments.text = formData.furtherActionsComments;

        // Handle checkbox values
        LoadCheckboxValues(constructionType, formData.constructionTypes);
        LoadCheckboxValues(occupancyType, formData.occupancyTypes);
        LoadCheckboxValues(detailedEvaluation, formData.detailedEvaluationTypes);

        // Handle radio button values
        LoadRadioButtonValue(conditionCollapse, formData.conditionCollapse);
        LoadRadioButtonValue(conditionLeaning, formData.conditionLeaning);
        LoadRadioButtonValue(conditionRacking, formData.conditionRacking);
        LoadRadioButtonValue(conditionFalling, formData.conditionFalling);
        LoadRadioButtonValue(conditionSlope, formData.conditionSlope);
        LoadRadioButtonValue(conditionOther, formData.conditionOther);
        LoadRadioButtonValue(estimatedDamage, formData.estimatedDamage);
        LoadRadioButtonValue(posting, formData.postingType);
    }

    // Load checkbox values
    void LoadCheckboxValues(ToggleGroup checkboxGroup, List<string> selectedOptions)
    {
        Toggle[] toggles = checkboxGroup.GetComponentsInChildren<Toggle>();

        foreach (Toggle toggle in toggles)
        {
            string optionText = toggle.GetComponentInChildren<Text>().text;
            toggle.isOn = selectedOptions.Contains(optionText);
        }
    }

    // Load radio button value
    void LoadRadioButtonValue(ToggleGroup radioButtonGroup, string selectedOption)
    {
        Toggle[] toggles = radioButtonGroup.GetComponentsInChildren<Toggle>();

        foreach (Toggle toggle in toggles)
        {
            string optionText = toggle.GetComponentInChildren<Text>().text;
            toggle.isOn = optionText.Equals(selectedOption);
        }
    }

    /* Coroutine to submit form */
    public void Submit()
    {
        // Disable or hide the dropdown GameObject
        dropdownGameObject.SetActive(false);
        StartCoroutine(Post(inspectorID.text,
                            HandleCheckbox(constructionType),
                            otherConstructionType.text,
                            HandleCheckbox(occupancyType),
                            otherOccupancyType.text,
                            HandleRadioButton(conditionCollapse),
                            HandleRadioButton(conditionLeaning),
                            HandleRadioButton(conditionRacking),
                            HandleRadioButton(conditionFalling),
                            HandleRadioButton(conditionSlope),
                            HandleRadioButton(conditionOther),
                            conditionOtherType.text,
                            HandleRadioButton(estimatedDamage),
                            evaluationComments.text,
                            HandleRadioButton(posting),
                            postingPlacard.text,
                            barricade.text,
                            HandleCheckbox(detailedEvaluation),
                            otherDetailedEvaluation.text,
                            otherRecommendations.text,
                            furtherActionsComments.text
                            ));
    }

    /* Format POST request with form data to send */
    IEnumerator Post(string inspectorID,
                    List<string> constructionTypes,
                    string otherConstructionType,
                    List<string> occupancyTypes,
                    string otherOccupancyType,
                    string conditionCollapse,
                    string conditionLeaning,
                    string conditionRacking,
                    string conditionFalling,
                    string conditionSlope,
                    string conditionOther,
                    string conditionOtherType,
                    string estimatedDamage,
                    string evaluationComments,
                    string postingType,
                    string postingPlacard,
                    string barricade,
                    List<string> detailedEvaluationTypes,
                    string otherDetailedEvaluation,
                    string otherRecommendations,
                    string furtherActionsComments)
    {
        // Create a form object for sending form data to the Google Form/Sheets
        WWWForm form = new();
        form.AddField(FIELD_INSPECTOR_ID, inspectorID);

        foreach (var item in constructionTypes)
        {
            form.AddField(FIELD_BUILDING_DESCRIPTION__CONSTRUCTION_TYPE, item);
        }
        form.AddField(FIELD_BUILDING_DESCRIPTION__OTHER_CONSTRUCTION_TYPE, otherConstructionType);

        foreach (var item in occupancyTypes)
        {
            form.AddField(FIELD_BUILDING_DESCRIPTION__OCCUPANCY_TYPE, item);
        }
        form.AddField(FIELD_BUILDING_DESCRIPTION__OTHER_OCCUPANCY_TYPE, otherOccupancyType);

        form.AddField(FIELD_EVALUATION__CONDITIONS__COLLAPSE, conditionCollapse);
        form.AddField(FIELD_EVALUATION__CONDITIONS__LEANING, conditionLeaning);
        form.AddField(FIELD_EVALUATION__CONDITIONS__RACKING, conditionRacking);
        form.AddField(FIELD_EVALUATION__CONDITIONS__FALLING, conditionFalling);
        form.AddField(FIELD_EVALUATION__CONDITIONS__SLOPE, conditionSlope);
        form.AddField(FIELD_EVALUATION__CONDITIONS__OTHER, conditionOther);
        form.AddField(FIELD_EVALUATION__CONDITIONS__OTHER_TYPE, conditionOtherType);
        form.AddField(FIELD_EVALUATION__ESTIMATED_DAMAGE, estimatedDamage);
        form.AddField(FIELD_EVALUATION__COMMENTS, evaluationComments);

        form.AddField(FIELD_POSTING__POSTING, postingType);
        form.AddField(FIELD_POSTING__PLACARD, postingPlacard);

        form.AddField(FIELD_ACTIONS__BARRICADES, barricade);
        foreach (var item in detailedEvaluationTypes)
        {
            form.AddField(FIELD_ACTIONS__DETAILED, item);
        }
        form.AddField(FIELD_ACTIONS__OTHER_DETAILED, otherDetailedEvaluation);

        form.AddField(FIELD_ACTIONS__OTHER, otherRecommendations);
        form.AddField(FIELD_ACTIONS__COMMENTS, furtherActionsComments);

        // Create a UnityWebRequest configured to send form data to a server via HTTP POST
        using UnityWebRequest www = UnityWebRequest.Post(URL, form);
        // Wait for UnityWebRequest to finish communicating with the remote server
        yield return www.SendWebRequest();

        // Check if request got sent successfully
        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.Log($"Error: {www.error}\n");
        }
        else
        {
            Debug.Log("Form upload complete!");
        }
    }

    // Display filled form (formData) for review before submission
    // TODO: Instead of tolerating null strings, should we implement form value check at each step?
    public void ComposeReviewPage()
    {

        FormData form = this.formdata;

        // handles those "other" checkboxes
        if (!String.IsNullOrEmpty(form.otherConstructionType))
        {
            form.constructionTypes.Add(form.otherConstructionType);
        }
        if (!String.IsNullOrEmpty(form.otherOccupancyType))
        {
            form.occupancyTypes.Add(form.otherOccupancyType);
        }
        if (!String.IsNullOrEmpty(form.otherDetailedEvaluation))
        {
            form.detailedEvaluationTypes.Add(form.otherDetailedEvaluation);
        }

        // Set text for Review panel
        inspectorIDValue.text = form.inspectorID;
        constructionTypeValue.text = string.Join(", ", form.constructionTypes ?? Enumerable.Empty<string>());
        occupancyTypeValue.text = string.Join(", ", form.occupancyTypes ?? Enumerable.Empty<string>());
        conditionCollapseValue.text = form.conditionCollapse;
        conditionLeaningValue.text = form.conditionLeaning;
        conditionRackingValue.text = form.conditionRacking;
        conditionFallingValue.text = form.conditionFalling;
        conditionSlopeValue.text = form.conditionSlope;
        conditionOtherTypeValue.text = String.IsNullOrEmpty(form.conditionOtherType) ? "None" : form.conditionOtherType;
        conditionOtherValue.text = form.conditionOther;
        estimatedDamageValue.text = form.estimatedDamage;
        evaluationCommentsValue.text = String.IsNullOrEmpty(form.evaluationComments) ? "None" : form.evaluationComments;
        postingValue.text = form.postingType;
        postingPlacardValue.text = String.IsNullOrEmpty(form.postingPlacard) ? "None" : form.postingPlacard;
        barricadeValue.text = String.IsNullOrEmpty(form.barricade) ? "None" : form.barricade;
        detailedEvaluationValue.text = string.Join(", ", form.detailedEvaluationTypes ?? Enumerable.Empty<string>());
        otherRecommendationsValue.text = String.IsNullOrEmpty(form.otherRecommendations) ? "None" : form.otherRecommendations;
        furtherActionsCommentsValue.text = String.IsNullOrEmpty(form.furtherActionsComments) ? "None" : form.furtherActionsComments;
    }

    /* Process and format input from checkbox */
    List<string> HandleCheckbox(ToggleGroup checkboxGroup)
    {
        Toggle[] toggles = checkboxGroup.GetComponentsInChildren<Toggle>();
        List<string> selectedOptions = new();

        foreach (Toggle toggle in toggles)
        {
            if (toggle.isOn)
            {
                string optionText = toggle.GetComponentInChildren<Text>().text;

                //if (!optionText.Equals("Other"))
                //{
                selectedOptions.Add(optionText);
                //}
            }
        }

        return selectedOptions;
    }

    /* Process and format input from radio button */
    string HandleRadioButton(ToggleGroup radioButtonGroup)
    {
        Toggle[] toggles = radioButtonGroup.GetComponentsInChildren<Toggle>();
        string optionText = "";

        foreach (Toggle toggle in toggles)
        {
            if (toggle.isOn)
            {
                optionText = toggle.GetComponentInChildren<Text>().text;
            }
        }

        return optionText;
    }

    public void Close()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
        Debug.Log("Application is closed!");
    }

    public void Play()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }
}
