// using UnityEngine;
// using UnityEngine.UI;
// using TMPro;   // 👈 ADD THIS

// public class FormHandler : MonoBehaviour
// {
//     public ToggleGroup question1Group;
//     public ToggleGroup question2Group;
//     public ToggleGroup AnswerGroup;

//     public ToggleGroup AnswerGroup1;
//     public ToggleGroup AnswerGroup2;
//     public ToggleGroup AnswerGroup3;
//     public ToggleGroup AnswerGroup4;
//     public ToggleGroup AnswerGroup5;
//     public ToggleGroup FifthAnswerGroup;

//     public TMP_Text resultText;   
//     public TMP_Text result4Text;
    
//     // 👈 CHANGE THIS

//     public void OnNextButtonClicked()
//     {
//         string q1Answer = GetSelectedOption(question1Group);
//         string q2Answer = GetSelectedOption(question2Group);

//         resultText.text =
//             "Question 1: " + q1Answer + "\n" +
//             "Question 2: " + q2Answer;
//     }

//     public void FourthScreenOnNextButtonClicked()
//     {
//         string fourthAnswer = GetSelectedOption(AnswerGroup);

//         result4Text.text =
//             "Question 2: " + fourthAnswer;
//     }

//     public void ThirdScreenOnNextButtonClicked()
//     {
//         string ThirdAnswer1 = GetSelectedOption(AnswerGroup1);
//         string ThirdAnswer2 = GetSelectedOption(AnswerGroup2);
//         string ThirdAnswer3 = GetSelectedOption(AnswerGroup3);
//         string ThirdAnswer4 = GetSelectedOption(AnswerGroup4);
//         string ThirdAnswer5 = GetSelectedOption(AnswerGroup5);
//     }

//     public void FifthScreenOnNextButtonClicked()
//     {
//         string FifthAnswer = GetSelectedOption(FifthAnswerGroup);
//     }

//     private string GetSelectedOption(ToggleGroup group)
// {
//     foreach (Toggle toggle in group.ActiveToggles())
//     {
//         // Toggle labels are normal UI Text
//         Text label = toggle.GetComponentInChildren<Text>();
//         return label != null ? label.text : "Label not found";
//     }
//     return "No option selected";
// }

// }

using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FormHandler : MonoBehaviour
{
    public ToggleGroup question1Group;
    public ToggleGroup question2Group;

    public ToggleGroup AnswerGroup;     // 4th screen

    public ToggleGroup AnswerGroup1;    // 3rd screen
    public ToggleGroup AnswerGroup2;
    public ToggleGroup AnswerGroup3;
    public ToggleGroup AnswerGroup4;
    public ToggleGroup AnswerGroup5;

    public ToggleGroup FifthAnswerGroup;

    public TMP_Text resultText;
    public TMP_Text result4Text;

    // One common data object that we keep updating
    private FormAnswers answers = new FormAnswers();

    private string SavePath => Path.Combine(Application.persistentDataPath, "form_answers.json");

    private void Awake()
    {
        // Optional: load existing answers if file already exists
        LoadAnswers();
    }

    public void SecondScreenOnNextButtonClicked()
    {
        answers.question1 = GetSelectedOption(question1Group);
        answers.question2 = GetSelectedOption(question2Group);

        SaveAnswers();

        // resultText.text =
        //     "Question 1: " + answers.question1 + "\n" +
        //     "Question 2: " + answers.question2;
    }

    public void ThirdScreenOnNextButtonClicked()
    {
        answers.third_q1 = GetSelectedOption(AnswerGroup1);
        answers.third_q2 = GetSelectedOption(AnswerGroup2);
        answers.third_q3 = GetSelectedOption(AnswerGroup3);
        answers.third_q4 = GetSelectedOption(AnswerGroup4);
        answers.third_q5 = GetSelectedOption(AnswerGroup5);

        SaveAnswers();
    }

    public void FourthScreenOnNextButtonClicked()
    {
        answers.fourth_q1 = GetSelectedOption(AnswerGroup);

        SaveAnswers();

        // result4Text.text = "Question 4: " + answers.fourth_q1;
    }

    public void FifthScreenOnNextButtonClicked()
    {
        answers.fifth_q1 = GetSelectedOption(FifthAnswerGroup);

        SaveAnswers();
    }

    private void SaveAnswers()
    {
        answers.lastUpdatedIso = DateTime.UtcNow.ToString("o");

        string json = JsonUtility.ToJson(answers, true);
        File.WriteAllText(SavePath, json);

        Debug.Log("Saved answers to: " + SavePath);
        // On device, you can find it via persistentDataPath.
    }

    private void LoadAnswers()
    {
        if (!File.Exists(SavePath)) return;

        string json = File.ReadAllText(SavePath);
        answers = JsonUtility.FromJson<FormAnswers>(json) ?? new FormAnswers();

        Debug.Log("Loaded answers from: " + SavePath);
    }

    private string GetSelectedOption(ToggleGroup group)
    {
        if (group == null) return "Group not set";

        foreach (Toggle toggle in group.ActiveToggles())
        {
            // Prefer TMP label if present
            TMP_Text tmpLabel = toggle.GetComponentInChildren<TMP_Text>();
            if (tmpLabel != null) return tmpLabel.text;

            // Fallback to legacy UI Text
            Text label = toggle.GetComponentInChildren<Text>();
            if (label != null) return label.text;

            return "Label not found";
        }
        return "No option selected";
    }

    [Serializable]
    private class FormAnswers
    {
        public string question1;
        public string question2;

        // third screen answers
        public string third_q1;
        public string third_q2;
        public string third_q3;
        public string third_q4;
        public string third_q5;

        // fourth screen
        public string fourth_q1;

        // fifth screen
        public string fifth_q1;

        public string lastUpdatedIso;
    }
}
