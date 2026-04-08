// Subjects emits events that can be observed by the observer
// in our case, the observer is the UI score display
// while the subject is the score manager
using System.Collections.Generic;
using UnityEngine;

public abstract class UISubject : MonoBehaviour
{

    // collection of observers
    private HashSet<IUIObserver> _scoreObservers = new HashSet<IUIObserver>();

    public void AddScoreObserver(IUIObserver observer)
    {
        // Debug.Log($"Adding observer: {observer}");
        _scoreObservers.Add(observer);
    }

    public void RemoveScoreObserver(IUIObserver observer)
    {
        // Debug.Log($"Removing observer: {observer}");
        _scoreObservers.Remove(observer);
    }

    // updates with the total count of clicked damages
    protected void UpdateTotalScore(int newScore, int maxScore)
    {
        foreach (IUIObserver o in _scoreObservers)
        {
            o.UpdateTotalScore(newScore, maxScore);
        }
    }
    
    // updates with the count of clicked mandatory damages of a specific group
    protected void UpdateMandatoryScore(string group, int newScore)
    {
        foreach (IUIObserver o in _scoreObservers)
        {
            o.UpdateMandatoryScore(group, newScore);
        }
    }

    // updates with the total count of clicked mandatory damages
    protected void UpdateTotalMandatoryScore(int newScore, int maxScore)
    {
        foreach (IUIObserver o in _scoreObservers)
        {
            o.UpdateTotalMandatoryScore(newScore, maxScore);
        }
    }

    // updates if the player is indoors or not
    protected void UpdatePlayerInBuilding(bool inBuilding)
    {
        foreach (IUIObserver o in _scoreObservers)
        {
            o.UpdatePlayerInBuilding(inBuilding);
        }
    }

    // updates with the entire score data (used when restoring the score display)
    protected void BuildScoreBoard(ScoreData data)
    {
        foreach (IUIObserver o in _scoreObservers)
        {
            o.BuildScoreBoard(data);
        }
    }
}