using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class GameManager : UISubject
{
    /* 
    keeps the player's score and clicked damage
    we query this for any question regarding the player's score */
    private ScoreData m_scoreData;

    /* is the player in the building? 
    this is mainly for toggling between indoor / outdoor score panels */
    private bool m_isPlayerInBuilding = false;

    /* Static instance to be referenced by other components */
    public static GameManager instance;
    private void Awake()
    {
        if (instance == null) // make a new one if there's none
        {
            Debug.Log("GameManager instance created");
            m_scoreData = gameObject.AddComponent<ScoreData>();

            instance = this;
        }
        else // if there's already an instance, destroy this one
        {
            Debug.Log("GameManager instance already exists, destroying this one");
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject); // persist between scenes
    }

    // attempt: limit fps to 90
    private void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 72;
    }

    /* register clickable damages to scoredata when they're instantiated */
    public void RegisterDamage(GameObject o)
    {
        DamageProperties dp = o.GetComponent<DamageProperties>();
        m_scoreData.RegisterDamage(o.name.GetHashCode(), dp.GetGroup(), dp.isMandatory, dp.isIndoors);
    }

    /* handle damage clicking */
    public void HandleClick(GameObject obj)
    {
        // who's the damage getting clicked?
        // we identify with the gameobject's name's hash 
        // since the object id gets changed when the scene loads
        int hashedDmgName = obj.name.GetHashCode();

        // do nothing if the damage is already clicked
        if (IsDamageClicked(hashedDmgName)) return;

        // register click to score data
        DamageProperties dp = obj.GetComponent<DamageProperties>();
        m_scoreData.OnClickedDamage(hashedDmgName, dp.GetGroup(), dp.isMandatory, dp.isIndoors);

        // update UI scoreboard displays
        UpdateUITotalScore();
        UpdateUIMandatoryScore(dp.GetGroup(), dp.isIndoors);
        UpdateUITotalMandatoryScore();

        // play a sound effect based on whether it's a mandatory damage
        PlaySoundEffect(dp);
    }

    /* is the damage clicked already? */
    public bool IsDamageClicked(int hash)
    {
        return m_scoreData.AllClickedDamages.Contains(hash);
    }

    /* make the sound manager play the correct / wrong sfx */
    private void PlaySoundEffect(DamageProperties dp)
    {
        if (dp.isMandatory)
        {
            SoundManager.instance.PlayCorrectSound();
        }
        else
        {
            SoundManager.instance.PlayWrongSound();
        }
    }

    /* update player in building or not */
    public void UpdatePlayerIndoors(bool inBuilding){
        m_isPlayerInBuilding = inBuilding;
        UpdatePlayerInBuilding(m_isPlayerInBuilding);
    }

    public bool IsPlayerIndoors()
    {
        return m_isPlayerInBuilding;
    }
    
    /* reset the game data ?? */
    public void ResetGameData()
    {
        // Update UI to reflect the reset data
        // RestoreUIScore();

        // Delete PlayerPrefs data
        PlayerPrefs.DeleteAll();
    }

    /* update UI display */
    public void UpdateUITotalScore()
    {
        this.UpdateTotalScore(m_scoreData.AllScore, m_scoreData.AllMaxScore);
    }

    public void UpdateUIMandatoryScore(string group, bool isIndoors)
    {
        int score = isIndoors ? m_scoreData.MandatoryInteriorScores[group] : m_scoreData.MandatoryExteriorScores[group];
        this.UpdateMandatoryScore(group, score);
    }

    public void UpdateUITotalMandatoryScore()
    {
        this.UpdateTotalMandatoryScore(m_scoreData.MandatoryTotalScore, m_scoreData.MandatoryMaxTotalScore);
    }

    /* give scoredata, in case someone else (like the UI) needs it */
    public ScoreData GetScoreData()
    {
        return m_scoreData;
    }

    // I guess we won't need these if we have DontDestroyOnLoad
    // private void SaveGameData()
    // {
    //     // Serialize and save the game data using PlayerPrefs
    //     PlayerPrefs.SetInt("Score", totalScore);
    //     PlayerPrefs.SetInt("FrontScore", frontScore);
    //     PlayerPrefs.SetInt("BackScore", backScore);
    //     PlayerPrefs.SetInt("LeftScore", leftScore);
    //     PlayerPrefs.SetInt("RightScore", rightScore);

    //     // Save toggle states
    //     PlayerPrefs.SetInt("FrontSideToggle", frontSideToggle.isOn ? 1 : 0);
    //     PlayerPrefs.SetInt("BackSideToggle", backSideToggle.isOn ? 1 : 0);
    //     PlayerPrefs.SetInt("LeftSideToggle", leftSideToggle.isOn ? 1 : 0);
    //     PlayerPrefs.SetInt("RightSideToggle", rightSideToggle.isOn ? 1 : 0);

    //     // Save the slider value
    //     PlayerPrefs.SetFloat("SliderValue", slider.value);

    //     // Save CounterSet data as a JSON string
    //     string counterSetData = JsonUtility.ToJson(Global.CounterSet.ToArray());
    //     PlayerPrefs.SetString("CounterSet", counterSetData);

    //     // Save PlayerPrefs to disk
    //     PlayerPrefs.Save();
    // }

    // private void LoadGameData()
    // {
    //     // Load and deserialize the saved data
    //     totalScore = PlayerPrefs.GetInt("Score", 0);
    //     frontScore = PlayerPrefs.GetInt("FrontScore", 0);
    //     backScore = PlayerPrefs.GetInt("BackScore", 0);
    //     leftScore = PlayerPrefs.GetInt("LeftScore", 0);
    //     rightScore = PlayerPrefs.GetInt("RightScore", 0);

    //     // Load toggle states
    //     frontSideToggle.isOn = PlayerPrefs.GetInt("FrontSideToggle", 0) == 1;
    //     backSideToggle.isOn = PlayerPrefs.GetInt("BackSideToggle", 0) == 1;
    //     leftSideToggle.isOn = PlayerPrefs.GetInt("LeftSideToggle", 0) == 1;
    //     rightSideToggle.isOn = PlayerPrefs.GetInt("RightSideToggle", 0) == 1;

    //     // Load the slider value
    //     slider.value = PlayerPrefs.GetFloat("SliderValue", 0f);

    //     // Load CounterSet data and convert it back to a HashSet
    //     string counterSetData = PlayerPrefs.GetString("CounterSet", "");
    //     if (!string.IsNullOrEmpty(counterSetData))
    //     {
    //         int[] counterSetArray = JsonUtility.FromJson<int[]>(counterSetData);
    //         Global.CounterSet = new HashSet<int>(counterSetArray);
    //     }
    // }
}