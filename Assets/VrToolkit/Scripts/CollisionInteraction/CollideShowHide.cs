using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollideShowHide : MonoBehaviour
{
    // Public variable to declare an object to be shown or hidden
    public GameObject SelectedObject;

    // Start is called before the first frame update
    void Start()
    {
        SelectedObject.SetActive(false);
    }

    // Function called when a player enters the trigger cllider
    void OnTriggerEnter(Collider player)
    {
        if (player.gameObject.tag == "Player")
        {
            SelectedObject.SetActive(true);
        }
    }

    // Function called when a player exits the trigger collider
    void OnTriggerExit(Collider player)
    {
        if (player.gameObject.tag == "Player")
        {
            SelectedObject.SetActive(false);
        }
    }

}
