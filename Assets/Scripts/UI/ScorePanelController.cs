using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/* controls a subpanel that displays the progress of each group of damage */

public class ScorePanelController : MonoBehaviour
{
    [Header ("References to UI Elements")]
    [SerializeField] private TMP_Text groupNameLabel;
    [SerializeField] private TMP_Text groupScore;
    [SerializeField] private TMP_Text groupMaxScore;
    // [SerializeField] private Toggle groupCompleteToggle;
    // [SerializeField] private Sprite groupCompleteSprite;
    // [SerializeField] private Sprite groupDefaultSprite;

    [Header ("SubPanel Styling")]
    [SerializeField] private Color groupCompleteColor;
    [SerializeField] private Color groupDefaultColor;

    private string groupName = "Default";
    private int score = 0;
    private int maxScore = 0;

    public void Initialize(string groupName, int score, int maxScore)
    {
        this.groupName = groupName;
        this.score = score;
        this.maxScore = maxScore;
        
        Restore();

        // debug: color as red if group name is untagged
        if (groupName.ToLower() == "untagged")
        {
            DebugColorPanelAsRed();
        }
    }

    // update all the UI elements at once
    // this is mainly used when the panel is enabled
    private void Restore(){
        UpdateGroupName(groupName);
        UpdateMaxScore(maxScore);
        UpdateScore(score);
    }

    public void UpdateScore(int newScore)
    {
        score = newScore;
        groupScore.text = $"{score}";

        // set group complete btw
        SetGroupComplete(score == maxScore);
    }

    public void UpdateMaxScore(int newMaxScore)
    {
        maxScore = newMaxScore;
        groupMaxScore.text = $"{maxScore}";

        // set group complete (in case of max score change)
        SetGroupComplete(score == maxScore);
    }

    public void UpdateGroupName(string newGroupName)
    {
        groupName = newGroupName;
        groupNameLabel.text = groupName;
    }

    // changes the color of the subpanel to indicate if the group is complete
    // should be only called when updating score display
    private void SetGroupComplete(bool complete = false){
        // groupCompleteToggle.isOn = complete;
        // groupCompleteToggle.image.sprite = complete ? groupCompleteSprite : groupCompleteToggle.image.sprite;
        this.gameObject.GetComponent<Image>().color = complete ? groupCompleteColor : groupDefaultColor;
    }

    // this is mainly for coloring those groupped as "untagged"
    // as we're not supposed to see untagged dmgs in the game
    private void DebugColorPanelAsRed()
    {
        this.gameObject.GetComponent<Image>().color = Color.red;
    }
}
