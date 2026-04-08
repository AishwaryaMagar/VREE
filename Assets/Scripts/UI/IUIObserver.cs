// this observer is used to update the scoreboard based on the player's stats
public interface IUIObserver{
    // update score based on which side of the clicked damage is at
    // public void OnGroupScoreUpdate(int value, string side = null);

    void UpdateTotalScore(int newScore, int maxScore);
    void UpdateMandatoryScore(string group, int newScore);
    void UpdateTotalMandatoryScore(int newScore, int maxScore);

    // update if the player is indoors or not
    void UpdatePlayerInBuilding(bool inBuilding);

    /* for restoring the score display, should be only used when we're returning to the scene */
    void BuildScoreBoard(ScoreData data);

}