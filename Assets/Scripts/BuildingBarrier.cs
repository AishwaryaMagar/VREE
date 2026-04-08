using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BuildingBarrier : MonoBehaviour
{
    // updates if the player is in a building or not
    void OnTriggerEnter(Collider other){
        // respond to Player only
        if (!other.CompareTag("Player")) return;

        UpdatePlayerInBuilding(true);
    }

    void OnTriggerExit(Collider other){
        if (!other.CompareTag("Player")) return;

        UpdatePlayerInBuilding(false);
    }
    
    // notifies the GM if the player is in a building or not
    public void UpdatePlayerInBuilding(bool inBuilding)
    {
        GameManager.instance.UpdatePlayerIndoors(inBuilding);
    }

}
