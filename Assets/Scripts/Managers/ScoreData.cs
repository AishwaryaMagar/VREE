using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/* 
    This encapsulates the answer keys (all dmgs in the scene) and the player's statuses 
    Including the answer keys, max scores, player clicking stats, player scores
*/
public class ScoreData : MonoBehaviour
{
    /* Answer keys */

    // holds the hashed dmg names. 
    // mandatory dmgs are grouped by a "group" key
    public HashSet<int> AllDamages { get; private set; } // set of all hashed dmg names
    public Dictionary<string, HashSet<int>> MandatoryExteriorDamages { get; private set; }  // group -> set of hashed dmg names
    public Dictionary<string, HashSet<int>> MandatoryInteriorDamages { get; private set; }  // group -> set of hashed dmg names (for those with isIndoors = true)

    /* max scores */
    // compare against these to track the player's progress
    public int AllMaxScore { get; private set; } // going to be m_allDamages.Count
    public Dictionary<string, int> MandatoryExteriorMaxScores { get; private set; }  // side -> max score
    public Dictionary<string, int> MandatoryInteriorMaxScores { get; private set; }  // side -> max score (for those with isIndoors = true)
    public int MandatoryMaxTotalScore { get; private set; } // going to be MandatoryExteriorMaxScores.Values.Sum() + MandatoryInteriorMaxScores.Values.Sum()

    /* player clicking stats */
    // for checking if a damage is already clicked
    public HashSet<int> AllClickedDamages { get; private set; }  // set of all clicked damages' names

    /* player scores */
    // query these to get the player's current scores instead of the lengths of the maps
    public int AllScore { get; private set; } // # of clicked damages
    public Dictionary<string, int> MandatoryExteriorScores { get; private set; }  // side -> score
    public Dictionary<string, int> MandatoryInteriorScores { get; private set; }  // side -> score (for those with isIndoors = true)
    public int MandatoryTotalScore { get; private set; } // # of clicked mandatory damages

    public ScoreData()
    {
        AllDamages = new HashSet<int>();
        AllClickedDamages = new HashSet<int>();
        
        MandatoryExteriorDamages = new Dictionary<string, HashSet<int>>();
        MandatoryInteriorDamages = new Dictionary<string, HashSet<int>>();
        
        MandatoryExteriorMaxScores = new Dictionary<string, int>();
        MandatoryInteriorMaxScores = new Dictionary<string, int>();
        
        MandatoryExteriorScores = new Dictionary<string, int>();
        MandatoryInteriorScores = new Dictionary<string, int>();

        // init all numbers to 0 for now
        AllScore = 0;
        AllMaxScore = 0;
        MandatoryTotalScore = 0;
        MandatoryMaxTotalScore = 0;
    }

    /* update answer keys and max scores upon dmg registration */
    public void RegisterDamage(int dmgHash, string group = null, bool mandatory = false, bool isIndoors = false)
    {

        // add damage to all dmgs
        AllDamages.Add(dmgHash);
        AllMaxScore = AllDamages.Count;

        // add damage to mandatory dmgs, if they're mandatory and assigned to a group
        // also, decide whether to add to exterior or interior mandatory dmgs
        if (!mandatory || group == null) return;

        Dictionary<string, HashSet<int>> MandatoryDamages = isIndoors ? MandatoryInteriorDamages : MandatoryExteriorDamages;
        Dictionary<string, int> MandatoryScores = isIndoors ? MandatoryInteriorScores : MandatoryExteriorScores;
        Dictionary<string, int> MandatoryMaxScores = isIndoors ? MandatoryInteriorMaxScores : MandatoryExteriorMaxScores;

        // init new group of mandatory damages if it doesn't exist
        if (!MandatoryDamages.ContainsKey(group)){
            MandatoryDamages[group] = new HashSet<int>(); // group -> set of hashed dmg names
        }

        // init new group of player scores if it doesn't exist
        if (!MandatoryScores.ContainsKey(group)){
            MandatoryScores[group] = 0; // group -> player score
        }

        // add dmg to the group, then update the max score of that group
        MandatoryDamages[group].Add(dmgHash);
        MandatoryMaxScores[group] = MandatoryDamages[group].Count;

        // MandatoryTotalScore = MandatoryExteriorScores.Values.Sum() + MandatoryInteriorScores.Values.Sum();
        MandatoryMaxTotalScore += 1;
    }

    // register clicked damages and update player scores
    public void OnClickedDamage(int hashedDmgName, string group = null, bool mandatory = false, bool isIndoors = false)
    {
        // Debug.Log($"OnClickedDamage: {hashedDmgName}, {group}, {mandatory}, {isIndoors}");

        // add to all clicked damages, then update total player score
        if (!AllClickedDamages.Add(hashedDmgName)) return;
        AllScore = AllClickedDamages.Count;

        // update mandatory player scores
        if (!mandatory || group == null) return;
        
        // decide whether to add to exterior or interior mandatory dmgs
        // based on whether the damage is marked as indoors or outdoors
        Dictionary<string, int> MandatoryScores = isIndoors ? MandatoryInteriorScores : MandatoryExteriorScores;
        // Dictionary<string, HashSet<int>> MandatoryDamages = isIndoors ? MandatoryInteriorDamages : MandatoryExteriorDamages;
        MandatoryScores[group] = MandatoryScores[group] + 1;
        
        MandatoryTotalScore += 1;
    }

}