using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

public class UIToggleVRScoreBoard : MonoBehaviour
{
    public GameObject ScoreBoard;
    public GameObject Tunneling;

    private bool showScoreBoard = false;
    private bool showTunneling = false;

    // TEMP: ref to vignette toggle prompt bg
    [Header("TEMP: Vignette Toggle Prompt")]
    [SerializeField] private Image vignetteTogglePromptBG;
    [SerializeField] private Color vignetteActivateColor;
    [SerializeField] private Color vignetteDeactivateColor;


    // Start is called before the first frame update
    void Start()
    {
        showScoreBoard = ScoreBoard.activeSelf;
        ScoreBoard.SetActive(showScoreBoard);

        showTunneling = Tunneling.activeSelf;
        Tunneling.SetActive(showTunneling);

        // colorize vignette toggle prompt bg
        vignetteTogglePromptBG.color = showTunneling ? vignetteActivateColor : vignetteDeactivateColor;
    }

    public void ToggleScoreBoard()
    {
        showScoreBoard = !showScoreBoard;
        // Debug.Log("ScoreBoard: " + showScoreBoard);
        ScoreBoard.SetActive(showScoreBoard);
    }

    public void ToggleTunneling()
    {
        showTunneling = !showTunneling;
        // Debug.Log("Tunneling: " + showTunneling);
        Tunneling.SetActive(showTunneling);

        // colorize vignette toggle prompt bg
        vignetteTogglePromptBG.color = showTunneling ? vignetteActivateColor : vignetteDeactivateColor;
    }
}
