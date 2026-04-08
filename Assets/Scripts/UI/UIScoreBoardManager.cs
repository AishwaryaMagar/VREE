using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UIScoreBoardManager : MonoBehaviour, IUIObserver
{
    /* group score display. each group has their own subpanel */
    /* map of group name -> subpanel controller */
    private readonly Dictionary<string, ScorePanelController> subPanelsMap = new();

    /* subpanel prefab */
    [Header("Reference to Subpanel Prefab (Look for Prefabs/UI/VRScoreSubPanel)")]
    [SerializeField] private GameObject subPanelPrefab;

    /* reference to parent panels: outdoors / indoors / general progress panel */
    [Header("References to UI Panels (Outdoors / Indoors)")]
    [SerializeField] private GameObject outdoorsPanel;
    [SerializeField] private GameObject indoorsPanel;

    [Header("References to UI Panels (General Progress)")]
    [SerializeField] private ScorePanelController allPanel;
    [SerializeField] private ScorePanelController allMandatoryPanel;

    [Header("Reference to VRScorePanel Animation")]
    [SerializeField] private Animation vrScorePanelAnimation;

    /* temp: prompt to toggle vignette */
    [Header("*TEMP* Reference to the background of Vignette Toggle Prompt")]
    [SerializeField] private Image vignetteTogglePromptBG;

    void OnEnable()
    {
        // Debug.Log($"UIScoreBoardManager enabled: {this.gameObject.name}");
        GameManager.instance.AddScoreObserver(this);

        // restore / build panel with the score data
        // GameManager.instance.RestoreUIScore();
        BuildScoreBoard(GameManager.instance.GetScoreData());
    }

    void OnDisable()
    {
        // Debug.Log($"UIScoreBoardManager disabled: {this.gameObject.name}");
        GameManager.instance.RemoveScoreObserver(this);
    }

    /* update total score and total mandatory score display */
    public void UpdateTotalScore(int newScore, int maxScore)
    {
        // allScore.text = $"{newScore}";
        // allMaxScore.text = $"/ {maxScore}";
        allPanel.UpdateScore(newScore);
        allPanel.UpdateMaxScore(maxScore);
    }

    public void UpdateTotalMandatoryScore(int newScore, int maxScore)
    {
        // allMandatoryScore.text = $"{newScore}";
        // allMandatoryMaxScore.text = $"/ {maxScore}";
        allMandatoryPanel.UpdateScore(newScore);
        allMandatoryPanel.UpdateMaxScore(maxScore);
    }

    // update subpanel score based on the incoming update on mandatory score
    public void UpdateMandatoryScore(string group, int newScore)
    {
        // find the corresponding subpanel and update the score
        if (!subPanelsMap.ContainsKey(group))
        {
            // Debug.LogError($"VRScoreSubpanel not found for group: {group}");
            return;
        }
        subPanelsMap[group].UpdateScore(newScore);
    }

    /* Score panel building and controlling */

    // builds the panel. 
    // this should only happen when the scoreboard is enabled
    public void BuildScoreBoard(ScoreData data)
    {
        //Debug.Log($"BuildScorePanel: {data}");

        // add and init subpanels for each group

        // outdoors
        data.MandatoryExteriorDamages.Keys.ToList<string>().ForEach(group =>
        {
            AddSubPanel(group, data.MandatoryExteriorScores[group], data.MandatoryExteriorMaxScores[group], false);
        });

        // indoors
        data.MandatoryInteriorDamages.Keys.ToList<string>().ForEach(group =>
        {
            AddSubPanel(group, data.MandatoryInteriorScores[group], data.MandatoryInteriorMaxScores[group], true);
        });

        // all panel and all mandatory panel
        UpdateTotalScore(data.AllScore, data.AllMaxScore);
        UpdateTotalMandatoryScore(data.MandatoryTotalScore, data.MandatoryMaxTotalScore);

        // toggle indoors / outdoors panel based on player's location
        UpdatePlayerInBuilding(GameManager.instance.IsPlayerIndoors());
    }

    // instantiate a subpanel for a group, attach it to the parent panel,
    // then add it to the subPanels map
    public void AddSubPanel(string groupName, int score, int maxScore, bool isIndoors = false)
    {
        // if a subpanel for this group already exists, don't add it again
        // restore its state instead
        if (subPanelsMap.ContainsKey(groupName))
        {
            subPanelsMap[groupName].Initialize(groupName, score, maxScore);
            return;
        }

        // Debug.Log($"Adding new SubPanel: {groupName}, {score}, {maxScore}, {isIndoors}");

        // debug: force untagged group to be outdoors
        if (groupName.ToLower() == "untagged") isIndoors = false;

        // make a new subpanel and attach it to the parent panel (indoors / outdoors)
        GameObject parentPanel = isIndoors ? indoorsPanel : outdoorsPanel;
        GameObject subPanel = Instantiate(subPanelPrefab, parentPanel.transform);

        // initialize the subpanel's states
        ScorePanelController subPanelController = subPanel.GetComponent<ScorePanelController>();
        subPanelController.Initialize(groupName, score, maxScore);

        // register the subpanel to the map
        subPanelsMap.Add(groupName, subPanelController);
    }

    // toggles between indoors and outdoors panel based on whether the player's in the building or not
    public void UpdatePlayerInBuilding(bool inBuilding)
    {
        if (inBuilding)
        {
            // indoorsPanel.SetActive(true);
            // outdoorsPanel.SetActive(false);
            vrScorePanelAnimation.Play("VRScorePanelOutToIn");
        }
        else
        {
            // indoorsPanel.SetActive(false);
            // outdoorsPanel.SetActive(true);
            vrScorePanelAnimation.Play("VRScorePanelInToOut");
        }
    }
}
