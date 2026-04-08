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

[System.Serializable]
public class StudyFormData
{
    public string evaluationId;
    public string numberOfWindows;
    public string numberOfBalconies;
    public string numberOfStairways;
    public string numberOfParkingEntrances;
    public string numberOfEntryWays;
    public string nameOfAllDamages;
    public string locationOfLargestC3;
    public string nameOfAllCrackDamages;
    public string numberOfFacadeDamagesFront;
    public string numberOfFacadeDamagesBack;
    public string numberOfFacadeDamagesLeft;
    public string numberOfFacadeDamagesRight;
    public string numberOfHorizontalCrackDamagesFront;
    public string numberOfHorizontalCrackDamagesBack;
    public string numberOfHorizontalCrackDamagesLeft;
    public string numberOfHorizontalCrackDamagesRight;
    public string numberOfDiagonalCrackDamagesFront;
    public string numberOfDiagonalCrackDamagesBack;
    public string numberOfDiagonalCrackDamagesLeft;
    public string numberOfDiagonalCrackDamagesRight;
    public string numberOfGlassCrackDamagesFront;
    public string numberOfGlassCrackDamagesBack;
    public string numberOfGlassCrackDamagesLeft;
    public string numberOfGlassCrackDamagesRight;
}

[System.Serializable]
public class StudyFormTimeData
{

    /* Start/End time tracking */
    public string exploreNumWindowsStartTime;
    public string exploreNumWindowsEndTime;
    public string exploreNumBalconiesStartTime;
    public string exploreNumBalconiesEndTime;
    public string exploreNumStairwaysStartTime;
    public string exploreNumStairwaysEndTime;
    public string exploreNumEntrywaysStartTime;
    public string exploreNumEntrywaysEndTime;
    public string exploreNumAllDamagesStartTime;
    public string exploreNumAllDamagesEndTime;
    public string exploreNumParkingEntryStartTime;
    public string exploreNumParkingEntryEndTime;
    public string explorelargestC3StartTime;
    public string explorelargestC3EndTime;
    public string exploreAllCracksStartTime;
    public string exploreAllCracksEndTime;
    public string exploreAllGlassStartTime;
    public string exploreAllGlassEndTime;
    public string exploreAllFacadeStartTime;
    public string exploreAllFacadeEndTime;
    public string exploreAllDiagonalStartTime;
    public string exploreAllDiagonalEndTime;
    public string exploreAllHorizontalStartTime;
    public string exploreAllHorizontalEndTime;
}

public class StudyForm : MonoBehaviour
{
    /* Form Input Fields */
    [SerializeField]
    TMP_InputField evaluationId;

    // Explore Tasks
    [SerializeField]
    TMP_InputField numberOfWindows;
    [SerializeField]
    TMP_InputField numberOfBalconies;
    [SerializeField]
    TMP_InputField numberOfStairways;
    [SerializeField]
    TMP_InputField numberOfParkingEntrances;
    [SerializeField]
    TMP_InputField numberOfEntryWays;
    [SerializeField]
    TMP_InputField nameOfAllDamages;

    // Domain Tasks
    [SerializeField]
    ToggleGroup locationOfLargestC3;
    [SerializeField]
    TMP_InputField nameOfAllCrackDamages;

    [SerializeField]
    TMP_InputField numberOfFacadeDamagesFront;
    [SerializeField]
    TMP_InputField numberOfFacadeDamagesBack;
    [SerializeField]
    TMP_InputField numberOfFacadeDamagesLeft;
    [SerializeField]
    TMP_InputField numberOfFacadeDamagesRight;

    [SerializeField]
    TMP_InputField numberOfHorizontalCrackDamagesFront;
    [SerializeField]
    TMP_InputField numberOfHorizontalCrackDamagesBack;
    [SerializeField]
    TMP_InputField numberOfHorizontalCrackDamagesLeft;
    [SerializeField]
    TMP_InputField numberOfHorizontalCrackDamagesRight;

    [SerializeField]
    TMP_InputField numberOfDiagonalCrackDamagesFront;
    [SerializeField]
    TMP_InputField numberOfDiagonalCrackDamagesBack;
    [SerializeField]
    TMP_InputField numberOfDiagonalCrackDamagesLeft;
    [SerializeField]
    TMP_InputField numberOfDiagonalCrackDamagesRight;

    [SerializeField]
    TMP_InputField numberOfGlassCrackDamagesFront;
    [SerializeField]
    TMP_InputField numberOfGlassCrackDamagesBack;
    [SerializeField]
    TMP_InputField numberOfGlassCrackDamagesLeft;
    [SerializeField]
    TMP_InputField numberOfGlassCrackDamagesRight;

    /* Start/End time tracking */
    private DateTime exploreNumWindowsStartTime;
    private DateTime exploreNumWindowsEndTime;
    private DateTime exploreNumBalconiesStartTime;
    private DateTime exploreNumBalconiesEndTime;
    private DateTime exploreNumStairwaysStartTime;
    private DateTime exploreNumStairwaysEndTime;
    private DateTime exploreNumEntrywaysStartTime;
    private DateTime exploreNumEntrywaysEndTime;
    private DateTime exploreNumAllDamagesStartTime;
    private DateTime exploreNumAllDamagesEndTime;
    private DateTime exploreNumParkingEntryStartTime;
    private DateTime exploreNumParkingEntryEndTime;
    private DateTime explorelargestC3StartTime;
    private DateTime explorelargestC3EndTime;
    private DateTime exploreAllCracksStartTime;
    private DateTime exploreAllCracksEndTime;
    private DateTime exploreAllGlassStartTime;
    private DateTime exploreAllGlassEndTime;
    private DateTime exploreAllFacadeStartTime;
    private DateTime exploreAllFacadeEndTime;
    private DateTime exploreAllDiagonalStartTime;
    private DateTime exploreAllDiagonalEndTime;
    private DateTime exploreAllHorizontalStartTime;
    private DateTime exploreAllHorizontalEndTime;

    /* Environment variables for form data and sending form */
    private string URL;
    private string FIELD_EVALUATION_ID;

    // Explore Tasks
    private string FIELD_EXPLORE__NUM_WINDOWS;
    private string FIELD_EXPLORE__NUM_WINDOWS_START;
    private string FIELD_EXPLORE__NUM_WINDOWS_END;

    private string FIELD_EXPLORE__NUM_BALCONIES;
    private string FIELD_EXPLORE__NUM_BALCONIES_START;
    private string FIELD_EXPLORE__NUM_BALCONIES_END;

    private string FIELD_EXPLORE__NUM_STAIRWAYS;
    private string FIELD_EXPLORE__NUM_STAIRWAYS_START;
    private string FIELD_EXPLORE__NUM_STAIRWAYS_END;

    private string FIELD_EXPLORE__NUM_PARKING_ENTRANCES;
    private string FIELD_EXPLORE__NUM_PARKING_ENTRANCES_START;
    private string FIELD_EXPLORE__NUM_PARKING_ENTRANCES_END;

    private string FIELD_EXPLORE__NUM_ENTRY_WAYS;
    private string FIELD_EXPLORE__NUM_ENTRY_WAYS_START;
    private string FIELD_EXPLORE__NUM_ENTRY_WAYS_END;

    private string FIELD_EXPLORE__ALL_DAMAGES_NAME;
    private string FIELD_EXPLORE__ALL_DAMAGES_NAME_START;
    private string FIELD_EXPLORE__ALL_DAMAGES_NAME_END;

    // Domain Tasks
    private string FIELD_DOMAIN__LOCATION_LARGEST_C3;
    private string FIELD_DOMAIN__LOCATION_LARGEST_C3_START;
    private string FIELD_DOMAIN__LOCATION_LARGEST_C3_END;

    private string FIELD_DOMAIN__ALL_CRACKS_NAME;
    private string FIELD_DOMAIN__ALL_CRACKS_NAME_START;
    private string FIELD_DOMAIN__ALL_CRACKS_NAME_END;

    private string FIELD_DOMAIN__NUM_DAMAGES__FACADE_FRONT;
    private string FIELD_DOMAIN__NUM_DAMAGES__FACADE_BACK;
    private string FIELD_DOMAIN__NUM_DAMAGES__FACADE_LEFT;
    private string FIELD_DOMAIN__NUM_DAMAGES__FACADE_RIGHT;
    private string FIELD_DOMAIN__NUM_DAMAGES__FACADE_ALL_START;
    private string FIELD_DOMAIN__NUM_DAMAGES__FACADE_ALL_END;

    private string FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_FRONT;
    private string FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_BACK;
    private string FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_LEFT;
    private string FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_RIGHT;
    private string FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_ALL_START;
    private string FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_ALL_END;

    private string FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_FRONT;
    private string FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_BACK;
    private string FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_LEFT;
    private string FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_RIGHT;
    private string FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_ALL_START;
    private string FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_ALL_END;

    private string FIELD_DOMAIN__NUM_DAMAGES__GLASS_FRONT;
    private string FIELD_DOMAIN__NUM_DAMAGES__GLASS_BACK;
    private string FIELD_DOMAIN__NUM_DAMAGES__GLASS_LEFT;
    private string FIELD_DOMAIN__NUM_DAMAGES__GLASS_RIGHT;
    private string FIELD_DOMAIN__NUM_DAMAGES__GLASS_ALL_START;
    private string FIELD_DOMAIN__NUM_DAMAGES__GLASS_ALL_END;

    // Time Taken for each task field
    private string FIELD_EXPLORE__TIME_TAKEN_WINDOWS;
    private string FIELD_EXPLORE__TIME_TAKEN_BALCONIES;
    private string FIELD_EXPLORE__TIME_TAKEN_STAIRWAYS;
    private string FIELD_EXPLORE__TIME_TAKEN_ENTRYWAYS;
    private string FIELD_EXPLORE__TIME_TAKEN_PARKING;
    private string FIELD_EXPLORE__TIME_TAKEN_ALLDAMAGE;
    private string FIELD_EXPLORE__TIME_TAKEN_LARGESTC3;
    private string FIELD_EXPLORE__TIME_TAKEN_ALLCRACKS;
    private string FIELD_EXPLORE__TIME_TAKEN_FACADE;
    private string FIELD_EXPLORE__TIME_TAKEN_HORIZONTAL;
    private string FIELD_EXPLORE__TIME_TAKEN_DIAGONAL;
    private string FIELD_EXPLORE__TIME_TAKEN_GLASS;

    private static bool gameRestarted = false; // Static variable to track if the game has started

    /* Parse and set environment variables */
    private void Awake()
    {
        // Assign default min value to start and end time initially
        exploreNumWindowsStartTime = exploreNumWindowsEndTime =
        exploreNumBalconiesStartTime = exploreNumBalconiesEndTime =
        exploreNumStairwaysStartTime = exploreNumStairwaysEndTime =
        exploreNumEntrywaysStartTime = exploreNumEntrywaysEndTime =
        exploreNumParkingEntryStartTime = exploreNumParkingEntryEndTime =
        explorelargestC3StartTime = explorelargestC3EndTime =
        exploreAllCracksStartTime = exploreAllCracksEndTime =
        exploreAllFacadeStartTime = exploreAllFacadeEndTime =
        exploreAllHorizontalStartTime = exploreAllHorizontalEndTime =
        exploreAllDiagonalStartTime = exploreAllDiagonalEndTime =
        exploreAllGlassStartTime = exploreAllGlassEndTime =
        exploreNumAllDamagesStartTime = exploreNumAllDamagesEndTime = DateTime.MinValue;

        URL = env.TryParseEnvironmentVariable("GOOGLE_STUDY_URL", out string url) ? url : "";
        FIELD_EVALUATION_ID = env.TryParseEnvironmentVariable("FIELD_EVALUATION_ID", out string s1) ? s1 : "";

        // Explore tasks
        FIELD_EXPLORE__NUM_WINDOWS = env.TryParseEnvironmentVariable("FIELD_EXPLORE__NUM_WINDOWS", out string s2) ? s2 : "";
        FIELD_EXPLORE__NUM_WINDOWS_START = env.TryParseEnvironmentVariable("FIELD_EXPLORE__NUM_WINDOWS_START", out string s3) ? s3 : "";
        FIELD_EXPLORE__NUM_WINDOWS_END = env.TryParseEnvironmentVariable("FIELD_EXPLORE__NUM_WINDOWS_END", out string s4) ? s4 : "";

        FIELD_EXPLORE__NUM_BALCONIES = env.TryParseEnvironmentVariable("FIELD_EXPLORE__NUM_BALCONIES", out string s5) ? s5 : "";
        FIELD_EXPLORE__NUM_BALCONIES_START = env.TryParseEnvironmentVariable("FIELD_EXPLORE__NUM_BALCONIES_START", out string s6) ? s6 : "";
        FIELD_EXPLORE__NUM_BALCONIES_END = env.TryParseEnvironmentVariable("FIELD_EXPLORE__NUM_BALCONIES_END", out string s7) ? s7 : "";

        FIELD_EXPLORE__NUM_STAIRWAYS = env.TryParseEnvironmentVariable("FIELD_EXPLORE__NUM_STAIRWAYS", out string s8) ? s8 : "";
        FIELD_EXPLORE__NUM_STAIRWAYS_START = env.TryParseEnvironmentVariable("FIELD_EXPLORE__NUM_STAIRWAYS_START", out string s9) ? s9 : "";
        FIELD_EXPLORE__NUM_STAIRWAYS_END = env.TryParseEnvironmentVariable("FIELD_EXPLORE__NUM_STAIRWAYS_END", out string s10) ? s10 : "";

        FIELD_EXPLORE__NUM_PARKING_ENTRANCES = env.TryParseEnvironmentVariable("FIELD_EXPLORE__NUM_PARKING_ENTRANCES", out string s11) ? s11 : "";
        FIELD_EXPLORE__NUM_PARKING_ENTRANCES_START = env.TryParseEnvironmentVariable("FIELD_EXPLORE__NUM_PARKING_ENTRANCES_START", out string s12) ? s12 : "";
        FIELD_EXPLORE__NUM_PARKING_ENTRANCES_END = env.TryParseEnvironmentVariable("FIELD_EXPLORE__NUM_PARKING_ENTRANCES_END", out string s13) ? s13 : "";

        FIELD_EXPLORE__NUM_ENTRY_WAYS = env.TryParseEnvironmentVariable("FIELD_EXPLORE__NUM_ENTRY_WAYS", out string s14) ? s14 : "";
        FIELD_EXPLORE__NUM_ENTRY_WAYS_START = env.TryParseEnvironmentVariable("FIELD_EXPLORE__NUM_ENTRY_WAYS_START", out string s15) ? s15 : "";
        FIELD_EXPLORE__NUM_ENTRY_WAYS_END = env.TryParseEnvironmentVariable("FIELD_EXPLORE__NUM_ENTRY_WAYS_END", out string s16) ? s16 : "";

        FIELD_EXPLORE__ALL_DAMAGES_NAME = env.TryParseEnvironmentVariable("FIELD_EXPLORE__ALL_DAMAGES_NAME", out string s17) ? s17 : "";
        FIELD_EXPLORE__ALL_DAMAGES_NAME_START = env.TryParseEnvironmentVariable("FIELD_EXPLORE__ALL_DAMAGES_NAME_START", out string s18) ? s18 : "";
        FIELD_EXPLORE__ALL_DAMAGES_NAME_END = env.TryParseEnvironmentVariable("FIELD_EXPLORE__ALL_DAMAGES_NAME_END", out string s19) ? s19 : "";

        // Domain tasks
        FIELD_DOMAIN__LOCATION_LARGEST_C3 = env.TryParseEnvironmentVariable("FIELD_DOMAIN__LOCATION_LARGEST_C3", out string s20) ? s20 : "";
        FIELD_DOMAIN__LOCATION_LARGEST_C3_START = env.TryParseEnvironmentVariable("FIELD_DOMAIN__LOCATION_LARGEST_C3_START", out string s21) ? s21 : "";
        FIELD_DOMAIN__LOCATION_LARGEST_C3_END = env.TryParseEnvironmentVariable("FIELD_DOMAIN__LOCATION_LARGEST_C3_END", out string s22) ? s22 : "";

        FIELD_DOMAIN__ALL_CRACKS_NAME = env.TryParseEnvironmentVariable("FIELD_DOMAIN__ALL_CRACKS_NAME", out string s23) ? s23 : "";
        FIELD_DOMAIN__ALL_CRACKS_NAME_START = env.TryParseEnvironmentVariable("FIELD_DOMAIN__ALL_CRACKS_NAME_START", out string s24) ? s24 : "";
        FIELD_DOMAIN__ALL_CRACKS_NAME_END = env.TryParseEnvironmentVariable("FIELD_DOMAIN__ALL_CRACKS_NAME_END", out string s25) ? s25 : "";

        FIELD_DOMAIN__NUM_DAMAGES__FACADE_FRONT = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__FACADE_FRONT", out string s26) ? s26 : "";
        FIELD_DOMAIN__NUM_DAMAGES__FACADE_BACK = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__FACADE_BACK", out string s27) ? s27 : "";
        FIELD_DOMAIN__NUM_DAMAGES__FACADE_LEFT = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__FACADE_LEFT", out string s28) ? s28 : "";
        FIELD_DOMAIN__NUM_DAMAGES__FACADE_RIGHT = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__FACADE_RIGHT", out string s29) ? s29 : "";
        FIELD_DOMAIN__NUM_DAMAGES__FACADE_ALL_START = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__FACADE_ALL_START", out string s30) ? s30 : "";
        FIELD_DOMAIN__NUM_DAMAGES__FACADE_ALL_END = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__FACADE_ALL_END", out string s31) ? s31 : "";

        FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_FRONT = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_FRONT", out string s32) ? s32 : "";
        FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_BACK = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_BACK", out string s33) ? s33 : "";
        FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_LEFT = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_LEFT", out string s34) ? s34 : "";
        FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_RIGHT = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_RIGHT", out string s35) ? s35 : "";
        FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_ALL_START = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_ALL_START", out string s36) ? s36 : "";
        FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_ALL_END = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_ALL_END", out string s37) ? s37 : "";

        FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_FRONT = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_FRONT", out string s38) ? s38 : "";
        FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_BACK = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_BACK", out string s39) ? s39 : "";
        FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_LEFT = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_LEFT", out string s40) ? s40 : "";
        FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_RIGHT = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_RIGHT", out string s41) ? s41 : "";
        FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_ALL_START = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_ALL_START", out string s42) ? s42 : "";
        FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_ALL_END = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_ALL_END", out string s43) ? s43 : "";

        FIELD_DOMAIN__NUM_DAMAGES__GLASS_FRONT = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__GLASS_FRONT", out string s44) ? s44 : "";
        FIELD_DOMAIN__NUM_DAMAGES__GLASS_BACK = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__GLASS_BACK", out string s45) ? s45 : "";
        FIELD_DOMAIN__NUM_DAMAGES__GLASS_LEFT = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__GLASS_LEFT", out string s46) ? s46 : "";
        FIELD_DOMAIN__NUM_DAMAGES__GLASS_RIGHT = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__GLASS_RIGHT", out string s47) ? s47 : "";
        FIELD_DOMAIN__NUM_DAMAGES__GLASS_ALL_START = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__GLASS_ALL_START", out string s48) ? s48 : "";
        FIELD_DOMAIN__NUM_DAMAGES__GLASS_ALL_END = env.TryParseEnvironmentVariable("FIELD_DOMAIN__NUM_DAMAGES__GLASS_ALL_END", out string s49) ? s49 : "";

        // New fields for time taken
        FIELD_EXPLORE__TIME_TAKEN_WINDOWS = env.TryParseEnvironmentVariable("FIELD_EXPLORE__TIME_TAKEN_WINDOWS", out string s50) ? s50 : "";
        FIELD_EXPLORE__TIME_TAKEN_BALCONIES = env.TryParseEnvironmentVariable("FIELD_EXPLORE__TIME_TAKEN_BALCONIES", out string s51) ? s51 : "";
        FIELD_EXPLORE__TIME_TAKEN_STAIRWAYS = env.TryParseEnvironmentVariable("FIELD_EXPLORE__TIME_TAKEN_STAIRWAYS", out string s52) ? s52 : "";
        FIELD_EXPLORE__TIME_TAKEN_ENTRYWAYS = env.TryParseEnvironmentVariable("FIELD_EXPLORE__TIME_TAKEN_ENTRYWAYS", out string s53) ? s53 : "";
        FIELD_EXPLORE__TIME_TAKEN_PARKING = env.TryParseEnvironmentVariable("FIELD_EXPLORE__TIME_TAKEN_PARKING", out string s54) ? s54 : "";
        FIELD_EXPLORE__TIME_TAKEN_ALLDAMAGE = env.TryParseEnvironmentVariable("FIELD_EXPLORE__TIME_TAKEN_ALLDAMAGE", out string s55) ? s55 : "";
        FIELD_EXPLORE__TIME_TAKEN_LARGESTC3 = env.TryParseEnvironmentVariable("FIELD_EXPLORE__TIME_TAKEN_LARGESTC3", out string s56) ? s56 : "";
        FIELD_EXPLORE__TIME_TAKEN_ALLCRACKS = env.TryParseEnvironmentVariable("FIELD_EXPLORE__TIME_TAKEN_ALLCRACKS", out string s57) ? s57 : "";
        FIELD_EXPLORE__TIME_TAKEN_FACADE = env.TryParseEnvironmentVariable("FIELD_EXPLORE__TIME_TAKEN_FACADE", out string s58) ? s58 : "";
        FIELD_EXPLORE__TIME_TAKEN_HORIZONTAL = env.TryParseEnvironmentVariable("FIELD_EXPLORE__TIME_TAKEN_HORIZONTAL", out string s59) ? s59 : "";
        FIELD_EXPLORE__TIME_TAKEN_DIAGONAL = env.TryParseEnvironmentVariable("FIELD_EXPLORE__TIME_TAKEN_DIAGONAL", out string s60) ? s60 : "";
        FIELD_EXPLORE__TIME_TAKEN_GLASS = env.TryParseEnvironmentVariable("FIELD_EXPLORE__TIME_TAKEN_GLASS", out string s61) ? s61 : "";
    }

    private void Start()
    {
        // Check if the game has already started (in a different scene)
        if (!gameRestarted)
        {
            // Reset the saved data file
            ResetSavedData();
            ResetSavedTimeData();
            // Set the flag to indicate that the game has started
            gameRestarted = true;
        }

        // Load saved game data when the game starts
        LoadTimeData();
        LoadData();
    }

    private void ResetSavedData()
    {
        string filePath = Application.persistentDataPath + "/studyFormData.json";

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }

    private void ResetSavedTimeData()
    {
        string filePath = Application.persistentDataPath + "/studyFormTimeData.json";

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
        StudyFormData formData = new StudyFormData();

        // Handle textBox fields
        formData.evaluationId = evaluationId.text;
        formData.numberOfBalconies = numberOfBalconies.text;
        formData.numberOfWindows = numberOfWindows.text;
        formData.numberOfEntryWays = numberOfEntryWays.text;
        formData.numberOfParkingEntrances = numberOfParkingEntrances.text;
        formData.numberOfStairways = numberOfStairways.text;
        formData.nameOfAllDamages = nameOfAllDamages.text;
        formData.nameOfAllCrackDamages = nameOfAllCrackDamages.text;
        formData.numberOfHorizontalCrackDamagesBack = numberOfHorizontalCrackDamagesBack.text;
        formData.numberOfHorizontalCrackDamagesFront = numberOfHorizontalCrackDamagesFront.text;
        formData.numberOfHorizontalCrackDamagesLeft = numberOfHorizontalCrackDamagesLeft.text;
        formData.numberOfHorizontalCrackDamagesRight = numberOfHorizontalCrackDamagesRight.text;
        formData.numberOfDiagonalCrackDamagesBack = numberOfDiagonalCrackDamagesBack.text;
        formData.numberOfDiagonalCrackDamagesFront = numberOfDiagonalCrackDamagesFront.text;
        formData.numberOfDiagonalCrackDamagesLeft = numberOfDiagonalCrackDamagesLeft.text;
        formData.numberOfDiagonalCrackDamagesRight = numberOfDiagonalCrackDamagesRight.text;
        formData.numberOfGlassCrackDamagesBack = numberOfGlassCrackDamagesBack.text;
        formData.numberOfGlassCrackDamagesFront = numberOfGlassCrackDamagesFront.text;
        formData.numberOfGlassCrackDamagesLeft = numberOfGlassCrackDamagesLeft.text;
        formData.numberOfGlassCrackDamagesRight = numberOfGlassCrackDamagesRight.text;
        formData.numberOfFacadeDamagesBack = numberOfFacadeDamagesBack.text;
        formData.numberOfFacadeDamagesFront = numberOfFacadeDamagesFront.text;
        formData.numberOfFacadeDamagesLeft = numberOfFacadeDamagesLeft.text;
        formData.numberOfFacadeDamagesRight = numberOfFacadeDamagesRight.text;

        // Handle radio values
        formData.locationOfLargestC3 = handleRadioButton(locationOfLargestC3);

        string jsonData = JsonUtility.ToJson(formData);

        // Save to a file (e.g., in the persistent data path)
        System.IO.File.WriteAllText(Application.persistentDataPath + "/studyFormData.json", jsonData);
    }

    public void SaveTimeData()
    {
        StudyFormTimeData formData = new StudyFormTimeData();

        formData.exploreAllCracksEndTime = exploreAllCracksEndTime.ToString("HH:mm:ss");
        formData.exploreAllCracksStartTime = exploreAllCracksStartTime.ToString("HH:mm:ss");
        formData.exploreAllDiagonalEndTime = exploreAllDiagonalEndTime.ToString("HH:mm:ss");
        formData.exploreAllDiagonalStartTime = exploreAllDiagonalStartTime.ToString("HH:mm:ss");
        formData.exploreAllFacadeEndTime = exploreAllFacadeEndTime.ToString("HH:mm:ss");
        formData.exploreAllFacadeStartTime = exploreAllFacadeStartTime.ToString("HH:mm:ss");
        formData.exploreAllGlassEndTime = exploreAllGlassEndTime.ToString("HH:mm:ss");
        formData.exploreAllGlassStartTime = exploreAllGlassStartTime.ToString("HH:mm:ss");
        formData.exploreAllHorizontalEndTime = exploreAllHorizontalEndTime.ToString("HH:mm:ss");
        formData.exploreAllHorizontalStartTime = exploreAllHorizontalStartTime.ToString("HH:mm:ss");
        formData.explorelargestC3EndTime = explorelargestC3EndTime.ToString("HH:mm:ss");
        formData.explorelargestC3StartTime = explorelargestC3StartTime.ToString("HH:mm:ss");
        formData.exploreNumAllDamagesEndTime = exploreNumAllDamagesEndTime.ToString("HH:mm:ss");
        formData.exploreNumAllDamagesStartTime = exploreNumAllDamagesStartTime.ToString("HH:mm:ss");
        formData.exploreNumBalconiesEndTime = exploreNumBalconiesEndTime.ToString("HH:mm:ss");
        formData.exploreNumBalconiesStartTime = exploreNumBalconiesStartTime.ToString("HH:mm:ss");
        formData.exploreNumEntrywaysEndTime = exploreNumEntrywaysEndTime.ToString("HH:mm:ss");
        formData.exploreNumEntrywaysStartTime = exploreNumEntrywaysStartTime.ToString("HH:mm:ss");
        formData.exploreNumParkingEntryEndTime = exploreNumParkingEntryEndTime.ToString("HH:mm:ss");
        formData.exploreNumParkingEntryStartTime = exploreNumParkingEntryStartTime.ToString("HH:mm:ss");
        formData.exploreNumStairwaysEndTime = exploreNumStairwaysEndTime.ToString("HH:mm:ss");
        formData.exploreNumStairwaysStartTime = exploreNumStairwaysStartTime.ToString("HH:mm:ss");
        formData.exploreNumWindowsEndTime = exploreNumWindowsEndTime.ToString("HH:mm:ss");
        formData.exploreNumWindowsStartTime = exploreNumWindowsStartTime.ToString("HH:mm:ss");

        string jsonData = JsonUtility.ToJson(formData);

        // Save to a file (e.g., in the persistent data path)
        System.IO.File.WriteAllText(Application.persistentDataPath + "/studyFormTimeData.json", jsonData);
    }

    public void LoadData()
    {
        string filePath = Application.persistentDataPath + "/studyFormData.json";

        if (System.IO.File.Exists(filePath))
        {
            string jsonData = System.IO.File.ReadAllText(filePath);
            StudyFormData formData = JsonUtility.FromJson<StudyFormData>(jsonData);
            evaluationId.text = formData.evaluationId;
            numberOfBalconies.text = formData.numberOfBalconies;
            numberOfWindows.text = formData.numberOfWindows;
            numberOfEntryWays.text = formData.numberOfEntryWays;
            numberOfParkingEntrances.text = formData.numberOfParkingEntrances;
            numberOfStairways.text = formData.numberOfStairways;
            nameOfAllDamages.text = formData.nameOfAllDamages;
            nameOfAllCrackDamages.text = formData.nameOfAllCrackDamages;
            numberOfHorizontalCrackDamagesBack.text = formData.numberOfHorizontalCrackDamagesBack;
            numberOfHorizontalCrackDamagesFront.text = formData.numberOfHorizontalCrackDamagesFront;
            numberOfHorizontalCrackDamagesLeft.text = formData.numberOfHorizontalCrackDamagesLeft;
            numberOfHorizontalCrackDamagesRight.text = formData.numberOfHorizontalCrackDamagesRight;
            numberOfDiagonalCrackDamagesBack.text = formData.numberOfDiagonalCrackDamagesBack;
            numberOfDiagonalCrackDamagesFront.text = formData.numberOfDiagonalCrackDamagesFront;
            numberOfDiagonalCrackDamagesLeft.text = formData.numberOfDiagonalCrackDamagesLeft;
            numberOfDiagonalCrackDamagesRight.text = formData.numberOfDiagonalCrackDamagesRight;
            numberOfGlassCrackDamagesBack.text = formData.numberOfGlassCrackDamagesBack;
            numberOfGlassCrackDamagesFront.text = formData.numberOfGlassCrackDamagesFront;
            numberOfGlassCrackDamagesLeft.text = formData.numberOfGlassCrackDamagesLeft;
            numberOfGlassCrackDamagesRight.text = formData.numberOfGlassCrackDamagesRight;
            numberOfFacadeDamagesBack.text = formData.numberOfFacadeDamagesBack;
            numberOfFacadeDamagesFront.text = formData.numberOfFacadeDamagesFront;
            numberOfFacadeDamagesLeft.text = formData.numberOfFacadeDamagesLeft;
            numberOfFacadeDamagesRight.text = formData.numberOfFacadeDamagesRight;

            // Handle radio button values
            LoadRadioButtonValue(locationOfLargestC3, formData.locationOfLargestC3);
        }
    }

    public void LoadTimeData()
    {

        string filePath = Application.persistentDataPath + "/studyFormTimeData.json";

        if (System.IO.File.Exists(filePath))
        {
            string jsonData = System.IO.File.ReadAllText(filePath);
            StudyFormTimeData formData = JsonUtility.FromJson<StudyFormTimeData>(jsonData);

            exploreAllCracksEndTime = DateTime.Parse(formData.exploreAllCracksEndTime);
            exploreAllCracksStartTime = DateTime.Parse(formData.exploreAllCracksStartTime);
            exploreAllDiagonalEndTime = DateTime.Parse(formData.exploreAllDiagonalEndTime);
            exploreAllDiagonalStartTime = DateTime.Parse(formData.exploreAllDiagonalStartTime);
            exploreAllFacadeEndTime = DateTime.Parse(formData.exploreAllFacadeEndTime);
            exploreAllFacadeStartTime = DateTime.Parse(formData.exploreAllFacadeStartTime);
            exploreAllGlassEndTime = DateTime.Parse(formData.exploreAllGlassEndTime);
            exploreAllGlassStartTime = DateTime.Parse(formData.exploreAllGlassStartTime);
            exploreAllHorizontalEndTime = DateTime.Parse(formData.exploreAllHorizontalEndTime);
            exploreAllHorizontalStartTime = DateTime.Parse(formData.exploreAllHorizontalStartTime);
            explorelargestC3EndTime = DateTime.Parse(formData.explorelargestC3EndTime);
            explorelargestC3StartTime = DateTime.Parse(formData.explorelargestC3StartTime);
            exploreNumAllDamagesEndTime = DateTime.Parse(formData.exploreNumAllDamagesEndTime);
            exploreNumAllDamagesStartTime = DateTime.Parse(formData.exploreNumAllDamagesStartTime);
            exploreNumBalconiesEndTime = DateTime.Parse(formData.exploreNumBalconiesEndTime);
            exploreNumBalconiesStartTime = DateTime.Parse(formData.exploreNumBalconiesStartTime);
            exploreNumEntrywaysEndTime = DateTime.Parse(formData.exploreNumEntrywaysEndTime);
            exploreNumEntrywaysStartTime = DateTime.Parse(formData.exploreNumEntrywaysStartTime);
            exploreNumParkingEntryEndTime = DateTime.Parse(formData.exploreNumParkingEntryEndTime);
            exploreNumParkingEntryStartTime = DateTime.Parse(formData.exploreNumParkingEntryStartTime);
            exploreNumStairwaysEndTime = DateTime.Parse(formData.exploreNumStairwaysEndTime);
            exploreNumStairwaysStartTime = DateTime.Parse(formData.exploreNumStairwaysStartTime);
            exploreNumWindowsEndTime = DateTime.Parse(formData.exploreNumWindowsEndTime);
            exploreNumWindowsStartTime = DateTime.Parse(formData.exploreNumWindowsStartTime);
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

    private void OnButtonClicked(string task, bool isStart)
    {
        DateTime startTime;
        DateTime endTime = DateTime.Now;

        switch (task)
        {
            case "exploreNumWindows":
                startTime = isStart ? DateTime.Now : exploreNumWindowsStartTime;
                exploreNumWindowsStartTime = startTime;
                exploreNumWindowsEndTime = endTime;
                break;

            case "exploreNumBalconies":
                startTime = isStart ? DateTime.Now : exploreNumBalconiesStartTime;
                exploreNumBalconiesStartTime = startTime;
                exploreNumBalconiesEndTime = endTime;
                break;

            case "exploreNumStairways":
                startTime = isStart ? DateTime.Now : exploreNumStairwaysStartTime;
                exploreNumStairwaysStartTime = startTime;
                exploreNumStairwaysEndTime = endTime;
                break;

            case "exploreNumParkingEntry":
                startTime = isStart ? DateTime.Now : exploreNumParkingEntryStartTime;
                exploreNumParkingEntryStartTime = startTime;
                exploreNumParkingEntryEndTime = endTime;
                break;

            case "exploreNumEntryways":
                startTime = isStart ? DateTime.Now : exploreNumEntrywaysStartTime;
                exploreNumEntrywaysStartTime = startTime;
                exploreNumEntrywaysEndTime = endTime;
                break;

            case "exploreNumAllDamages":
                startTime = isStart ? DateTime.Now : exploreNumAllDamagesStartTime;
                exploreNumAllDamagesStartTime = startTime;
                exploreNumAllDamagesEndTime = endTime;
                break;

            case "exploreLargestC3":
                startTime = isStart ? DateTime.Now : explorelargestC3StartTime;
                explorelargestC3StartTime = startTime;
                explorelargestC3EndTime = endTime;
                break;

            case "exploreAllCracks":
                startTime = isStart ? DateTime.Now : exploreAllCracksStartTime;
                exploreAllCracksStartTime = startTime;
                exploreAllCracksEndTime = endTime;
                break;

            case "exploreAllFacade":
                startTime = isStart ? DateTime.Now : exploreAllFacadeStartTime;
                exploreAllFacadeStartTime = startTime;
                exploreAllFacadeEndTime = endTime;
                break;

            case "exploreAllHorizontal":
                startTime = isStart ? DateTime.Now : exploreAllHorizontalStartTime;
                exploreAllHorizontalStartTime = startTime;
                exploreAllHorizontalEndTime = endTime;
                break;

            case "exploreAllDiagonal":
                startTime = isStart ? DateTime.Now : exploreAllDiagonalStartTime;
                exploreAllDiagonalStartTime = startTime;
                exploreAllDiagonalEndTime = endTime;
                break;

            case "exploreAllGlass":
                startTime = isStart ? DateTime.Now : exploreAllGlassStartTime;
                exploreAllGlassStartTime = startTime;
                exploreAllGlassEndTime = endTime;
                break;

            default:
                Debug.LogError("Unknown task: " + task);
                return;
        }
    }

    public void OnExploreNumWindowsStartButtonClicked()
    {
        OnButtonClicked("exploreNumWindows", true);
        SaveTimeData();
    }

    public void OnExploreNumWindowsEndButtonClicked()
    {
        OnButtonClicked("exploreNumWindows", false);
        SaveTimeData();
    }

    public void OnExploreNumBalconiesStartButtonClicked()
    {
        OnButtonClicked("exploreNumBalconies", true);
        SaveTimeData();
    }

    public void OnExploreNumBalconiesEndButtonClicked()
    {
        OnButtonClicked("exploreNumBalconies", false);
        SaveTimeData();
    }

    public void OnExploreNumStairwaysStartButtonClicked()
    {
        OnButtonClicked("exploreNumStairways", true);
        SaveTimeData();
    }

    public void OnExploreNumStairwaysEndButtonClicked()
    {
        OnButtonClicked("exploreNumStairways", false);
        SaveTimeData();
    }

    public void OnExploreNumParkingEntryStartButtonClicked()
    {
        OnButtonClicked("exploreNumParkingEntry", true);
        SaveTimeData();
    }

    public void OnExploreNumParkingEntryEndButtonClicked()
    {
        OnButtonClicked("exploreNumParkingEntry", false);
        SaveTimeData();
    }

    public void OnExploreNumEntrywaysStartButtonClicked()
    {
        OnButtonClicked("exploreNumEntryways", true);
        SaveTimeData();
    }

    public void OnExploreNumEntrywaysEndButtonClicked()
    {
        OnButtonClicked("exploreNumEntryways", false);
        SaveTimeData();
    }

    public void OnExploreNumAllDamagesStartButtonClicked()
    {
        OnButtonClicked("exploreNumAllDamages", true);
        SaveTimeData();
    }

    public void OnExploreNumAllDamagesEndButtonClicked()
    {
        OnButtonClicked("exploreNumAllDamages", false);
        SaveTimeData();
    }

    public void OnExploreLargestC3StartButtonClicked()
    {
        OnButtonClicked("exploreLargestC3", true);
        SaveTimeData();
    }

    public void OnExploreLargestC3EndButtonClicked()
    {
        OnButtonClicked("exploreLargestC3", false);
        SaveTimeData();
    }

    public void OnExploreAllCracksStartButtonClicked()
    {
        OnButtonClicked("exploreAllCracks", true);
        SaveTimeData();
    }

    public void OnExploreAllCracksEndButtonClicked()
    {
        OnButtonClicked("exploreAllCracks", false);
        SaveTimeData();
    }

    public void OnExploreAllFacadeStartButtonClicked()
    {
        OnButtonClicked("exploreAllFacade", true);
        SaveTimeData();
    }

    public void OnExploreAllFacadeEndButtonClicked()
    {
        OnButtonClicked("exploreAllFacade", false);
        SaveTimeData();
    }

    public void OnExploreAllDiagonalStartButtonClicked()
    {
        OnButtonClicked("exploreAllDiagonal", true);
        SaveTimeData();
    }

    public void OnExploreAllDiagonalEndButtonClicked()
    {
        OnButtonClicked("exploreAllDiagonal", false);
        SaveTimeData();
    }

    public void OnExploreAllHorizontalStartButtonClicked()
    {
        OnButtonClicked("exploreAllHorizontal", true);
        SaveTimeData();
    }

    public void OnExploreAllHorizontalEndButtonClicked()
    {
        OnButtonClicked("exploreAllHorizontal", false);
        SaveTimeData();
    }

    public void OnExploreAllGlassStartButtonClicked()
    {
        OnButtonClicked("exploreAllGlass", true);
        SaveTimeData();
    }

    public void OnExploreAllGlassEndButtonClicked()
    {
        OnButtonClicked("exploreAllGlass", false);
        SaveTimeData();
    }

    /* Coroutine to submit form */
    public void Submit()
    {
        StartCoroutine(Post(evaluationId.text,
                            numberOfWindows.text,
                            numberOfBalconies.text,
                            numberOfStairways.text,
                            numberOfParkingEntrances.text,
                            numberOfEntryWays.text,
                            nameOfAllDamages.text,
                            handleRadioButton(locationOfLargestC3),
                            nameOfAllCrackDamages.text,
                            numberOfFacadeDamagesFront.text,
                            numberOfFacadeDamagesBack.text,
                            numberOfFacadeDamagesLeft.text,
                            numberOfFacadeDamagesRight.text,
                            numberOfHorizontalCrackDamagesFront.text,
                            numberOfHorizontalCrackDamagesBack.text,
                            numberOfHorizontalCrackDamagesLeft.text,
                            numberOfHorizontalCrackDamagesRight.text,
                            numberOfDiagonalCrackDamagesFront.text,
                            numberOfDiagonalCrackDamagesBack.text,
                            numberOfDiagonalCrackDamagesLeft.text,
                            numberOfDiagonalCrackDamagesRight.text,
                            numberOfGlassCrackDamagesFront.text,
                            numberOfGlassCrackDamagesBack.text,
                            numberOfGlassCrackDamagesLeft.text,
                            numberOfGlassCrackDamagesRight.text,
                            exploreNumWindowsStartTime.ToString("HH:mm:ss"),
                            exploreNumWindowsEndTime.ToString("HH:mm:ss"),
                            exploreNumBalconiesStartTime.ToString("HH:mm:ss"),
                            exploreNumBalconiesEndTime.ToString("HH:mm:ss"),
                            exploreNumStairwaysStartTime.ToString("HH:mm:ss"),
                            exploreNumStairwaysEndTime.ToString("HH:mm:ss"),
                            exploreNumParkingEntryStartTime.ToString("HH:mm:ss"),
                            exploreNumParkingEntryEndTime.ToString("HH:mm:ss"),
                            exploreNumEntrywaysStartTime.ToString("HH:mm:ss"),
                            exploreNumEntrywaysEndTime.ToString("HH:mm:ss"),
                            exploreNumAllDamagesStartTime.ToString("HH:mm:ss"),
                            exploreNumAllDamagesEndTime.ToString("HH:mm:ss"),
                            explorelargestC3StartTime.ToString("HH:mm:ss"),
                            explorelargestC3EndTime.ToString("HH:mm:ss"),
                            exploreAllCracksStartTime.ToString("HH:mm:ss"),
                            exploreAllCracksEndTime.ToString("HH:mm:ss"),
                            exploreAllFacadeStartTime.ToString("HH:mm:ss"),
                            exploreAllFacadeEndTime.ToString("HH:mm:ss"),
                            exploreAllHorizontalStartTime.ToString("HH:mm:ss"),
                            exploreAllHorizontalEndTime.ToString("HH:mm:ss"),
                            exploreAllDiagonalStartTime.ToString("HH:mm:ss"),
                            exploreAllDiagonalEndTime.ToString("HH:mm:ss"),
                            exploreAllGlassStartTime.ToString("HH:mm:ss"),
                            exploreAllGlassEndTime.ToString("HH:mm:ss")
                            ));
    }

    /* Format POST request with form data to send */
    IEnumerator Post(string evaluationId,
                    string numberOfWindows,
                    string numberOfBalconies,
                    string numberOfStairways,
                    string numberOfParkingEntrances,
                    string numberOfEntryWays,
                    string nameOfAllDamages,
                    string locationOfLargestC3,
                    string nameOfAllCrackDamages,
                    string numberOfFacadeDamagesFront,
                    string numberOfFacadeDamagesBack,
                    string numberOfFacadeDamagesLeft,
                    string numberOfFacadeDamagesRight,
                    string numberOfHorizontalCrackDamagesFront,
                    string numberOfHorizontalCrackDamagesBack,
                    string numberOfHorizontalCrackDamagesLeft,
                    string numberOfHorizontalCrackDamagesRight,
                    string numberOfDiagonalCrackDamagesFront,
                    string numberOfDiagonalCrackDamagesBack,
                    string numberOfDiagonalCrackDamagesLeft,
                    string numberOfDiagonalCrackDamagesRight,
                    string numberOfGlassCrackDamagesFront,
                    string numberOfGlassCrackDamagesBack,
                    string numberOfGlassCrackDamagesLeft,
                    string numberOfGlassCrackDamagesRight,
                    string exploreNumWindowsStartTime,
                    string exploreNumWindowsEndTime,
                    string exploreNumBalconiesStartTime,
                    string exploreNumBalconiesEndTime,
                    string exploreNumStairwaysStartTime,
                    string exploreNumStairwaysEndTime,
                    string exploreNumParkingEntryStartTime,
                    string exploreNumParkingEntryEndTime,
                    string exploreNumEntrywaysStartTime,
                    string exploreNumEntrywaysEndTime,
                    string exploreNumAllDamagesStartTime,
                    string exploreNumAllDamagesEndTime,
                    string exploreLargestC3StartTime,
                    string exploreLargestC3EndTime,
                    string exploreAllCracksStartTime,
                    string exploreAllCracksEndTime,
                    string exploreAllFacadeStartTime,
                    string exploreAllFacadeEndTime,
                    string exploreAllHorizontalStartTime,
                    string exploreAllHorizontalEndTime,
                    string exploreAllDiagonalStartTime,
                    string exploreAllDiagonalEndTime,
                    string exploreAllGlassStartTime,
                    string exploreAllGlassEndTime
                    )
    {
        // Create a form object for sending form data to the Google Form/Sheets
        WWWForm form = new WWWForm();
        form.AddField(FIELD_EVALUATION_ID, evaluationId);

        // Explore tasks
        form.AddField(FIELD_EXPLORE__NUM_WINDOWS, numberOfWindows);
        form.AddField(FIELD_EXPLORE__NUM_WINDOWS_START, exploreNumWindowsStartTime);
        form.AddField(FIELD_EXPLORE__NUM_WINDOWS_END, exploreNumWindowsEndTime);

        form.AddField(FIELD_EXPLORE__NUM_BALCONIES, numberOfBalconies);
        form.AddField(FIELD_EXPLORE__NUM_BALCONIES_START, exploreNumBalconiesStartTime);
        form.AddField(FIELD_EXPLORE__NUM_BALCONIES_END, exploreNumBalconiesEndTime);

        form.AddField(FIELD_EXPLORE__NUM_STAIRWAYS, numberOfStairways);
        form.AddField(FIELD_EXPLORE__NUM_STAIRWAYS_START, exploreNumStairwaysStartTime);
        form.AddField(FIELD_EXPLORE__NUM_STAIRWAYS_END, exploreNumStairwaysEndTime);

        form.AddField(FIELD_EXPLORE__NUM_PARKING_ENTRANCES, numberOfParkingEntrances);
        form.AddField(FIELD_EXPLORE__NUM_PARKING_ENTRANCES_START, exploreNumParkingEntryStartTime);
        form.AddField(FIELD_EXPLORE__NUM_PARKING_ENTRANCES_END, exploreNumParkingEntryEndTime);

        form.AddField(FIELD_EXPLORE__NUM_ENTRY_WAYS, numberOfEntryWays);
        form.AddField(FIELD_EXPLORE__NUM_ENTRY_WAYS_START, exploreNumEntrywaysStartTime);
        form.AddField(FIELD_EXPLORE__NUM_ENTRY_WAYS_END, exploreNumEntrywaysEndTime);

        form.AddField(FIELD_EXPLORE__ALL_DAMAGES_NAME, nameOfAllDamages);
        form.AddField(FIELD_EXPLORE__ALL_DAMAGES_NAME_START, exploreNumAllDamagesStartTime);
        form.AddField(FIELD_EXPLORE__ALL_DAMAGES_NAME_END, exploreNumAllDamagesEndTime);

        // Domain tasks
        form.AddField(FIELD_DOMAIN__LOCATION_LARGEST_C3, locationOfLargestC3);
        form.AddField(FIELD_DOMAIN__LOCATION_LARGEST_C3_START, exploreLargestC3StartTime);
        form.AddField(FIELD_DOMAIN__LOCATION_LARGEST_C3_END, exploreLargestC3EndTime);

        form.AddField(FIELD_DOMAIN__ALL_CRACKS_NAME, nameOfAllCrackDamages);
        form.AddField(FIELD_DOMAIN__ALL_CRACKS_NAME_START, exploreAllCracksStartTime);
        form.AddField(FIELD_DOMAIN__ALL_CRACKS_NAME_END, exploreAllCracksEndTime);

        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__FACADE_FRONT, numberOfFacadeDamagesFront);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__FACADE_BACK, numberOfFacadeDamagesBack);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__FACADE_LEFT, numberOfFacadeDamagesLeft);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__FACADE_RIGHT, numberOfFacadeDamagesRight);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__FACADE_ALL_START, exploreAllFacadeStartTime);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__FACADE_ALL_END, exploreAllFacadeEndTime);

        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_FRONT, numberOfHorizontalCrackDamagesFront);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_BACK, numberOfHorizontalCrackDamagesBack);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_LEFT, numberOfHorizontalCrackDamagesLeft);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_RIGHT, numberOfHorizontalCrackDamagesRight);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_ALL_START, exploreAllHorizontalStartTime);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_ALL_END, exploreAllHorizontalEndTime);

        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_FRONT, numberOfDiagonalCrackDamagesFront);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_BACK, numberOfDiagonalCrackDamagesBack);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_LEFT, numberOfDiagonalCrackDamagesLeft);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_RIGHT, numberOfDiagonalCrackDamagesRight);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_ALL_START, exploreAllDiagonalStartTime);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_ALL_END, exploreAllDiagonalEndTime);

        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__GLASS_FRONT, numberOfGlassCrackDamagesFront);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__GLASS_BACK, numberOfGlassCrackDamagesBack);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__GLASS_LEFT, numberOfGlassCrackDamagesLeft);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__GLASS_RIGHT, numberOfGlassCrackDamagesRight);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__GLASS_ALL_START, exploreAllGlassStartTime);
        form.AddField(FIELD_DOMAIN__NUM_DAMAGES__GLASS_ALL_END, exploreAllGlassEndTime);

        // Time taken calculation for all tasks
        TimeSpan timeTakenWindows = DateTime.Parse(exploreNumWindowsEndTime) - DateTime.Parse(exploreNumWindowsStartTime);
        TimeSpan timeTakenBalconies = DateTime.Parse(exploreNumBalconiesEndTime) - DateTime.Parse(exploreNumBalconiesStartTime);
        TimeSpan timeTakenStairways = DateTime.Parse(exploreNumStairwaysEndTime) - DateTime.Parse(exploreNumStairwaysStartTime);
        TimeSpan timeTakenEntryways = DateTime.Parse(exploreNumEntrywaysEndTime) - DateTime.Parse(exploreNumEntrywaysStartTime);
        TimeSpan timeTakenParking = DateTime.Parse(exploreNumParkingEntryEndTime) - DateTime.Parse(exploreNumParkingEntryStartTime);
        TimeSpan timeTakenAllDamage = DateTime.Parse(exploreNumAllDamagesEndTime) - DateTime.Parse(exploreNumAllDamagesStartTime);
        TimeSpan timeTakenLargestC3 = DateTime.Parse(exploreLargestC3EndTime) - DateTime.Parse(exploreLargestC3StartTime);
        TimeSpan timeTakenAllCracks = DateTime.Parse(exploreAllCracksEndTime) - DateTime.Parse(exploreAllCracksStartTime);
        TimeSpan timeTakenFacade = DateTime.Parse(exploreAllFacadeEndTime) - DateTime.Parse(exploreAllFacadeStartTime);
        TimeSpan timeTakenHorizontal = DateTime.Parse(exploreAllHorizontalEndTime) - DateTime.Parse(exploreAllHorizontalStartTime);
        TimeSpan timeTakenDiagonal = DateTime.Parse(exploreAllDiagonalEndTime) - DateTime.Parse(exploreAllDiagonalStartTime);
        TimeSpan timeTakenGlass = DateTime.Parse(exploreAllGlassEndTime) - DateTime.Parse(exploreAllGlassStartTime);

        // Adding time taken fields to form
        form.AddField(FIELD_EXPLORE__TIME_TAKEN_WINDOWS, FormatTimeSpan(timeTakenWindows));
        form.AddField(FIELD_EXPLORE__TIME_TAKEN_BALCONIES, FormatTimeSpan(timeTakenBalconies));
        form.AddField(FIELD_EXPLORE__TIME_TAKEN_STAIRWAYS, FormatTimeSpan(timeTakenStairways));
        form.AddField(FIELD_EXPLORE__TIME_TAKEN_ENTRYWAYS, FormatTimeSpan(timeTakenEntryways));
        form.AddField(FIELD_EXPLORE__TIME_TAKEN_PARKING, FormatTimeSpan(timeTakenParking));
        form.AddField(FIELD_EXPLORE__TIME_TAKEN_ALLDAMAGE, FormatTimeSpan(timeTakenAllDamage));
        form.AddField(FIELD_EXPLORE__TIME_TAKEN_LARGESTC3, FormatTimeSpan(timeTakenLargestC3));
        form.AddField(FIELD_EXPLORE__TIME_TAKEN_ALLCRACKS, FormatTimeSpan(timeTakenAllCracks));
        form.AddField(FIELD_EXPLORE__TIME_TAKEN_FACADE, FormatTimeSpan(timeTakenFacade));
        form.AddField(FIELD_EXPLORE__TIME_TAKEN_HORIZONTAL, FormatTimeSpan(timeTakenHorizontal));
        form.AddField(FIELD_EXPLORE__TIME_TAKEN_DIAGONAL, FormatTimeSpan(timeTakenDiagonal));
        form.AddField(FIELD_EXPLORE__TIME_TAKEN_GLASS, FormatTimeSpan(timeTakenGlass));

        // Create a UnityWebRequest configured to send form data to a server via HTTP POST
        using (UnityWebRequest www = UnityWebRequest.Post(URL, form))
        {
            // Wait for UnityWebRequest to finish communicating with the remote server
            yield return www.SendWebRequest();

            // Check if request got sent successfully
            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.Log(www.error);
            }
            else
            {
                Debug.Log("StudyForm upload complete!");
            }
        }
    }

    // Helper method to format TimeSpan to a human-readable string
    private string FormatTimeSpan(TimeSpan timeSpan)
    {
        if (timeSpan.TotalDays >= 1)
        {
            return $"{(int)timeSpan.TotalDays}d {timeSpan.Hours}h {timeSpan.Minutes}m {timeSpan.Seconds}s {timeSpan.Milliseconds}ms";
        }
        else if (timeSpan.TotalHours >= 1)
        {
            return $"{(int)timeSpan.TotalHours}h {timeSpan.Minutes}m {timeSpan.Seconds}s {timeSpan.Milliseconds}ms";
        }
        else if (timeSpan.TotalMinutes >= 1)
        {
            return $"{(int)timeSpan.TotalMinutes}m {timeSpan.Seconds}s {timeSpan.Milliseconds}ms";
        }
        else if (timeSpan.TotalSeconds >= 1)
        {
            return $"{(int)timeSpan.TotalSeconds}s {timeSpan.Milliseconds}ms";
        }
        else
        {
            return $"{timeSpan.Milliseconds}ms";
        }
    }

    /* Process and format input from radio button */
    string handleRadioButton(ToggleGroup radioButtonGroup)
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

}
