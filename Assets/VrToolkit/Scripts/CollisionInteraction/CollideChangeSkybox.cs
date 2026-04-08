using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollideChangeSkybox : MonoBehaviour
{
    // Public Variables for skybox references
    public Material sky1;
    public Material sky2;

    // Function called when a player enters the trigger cllider
    void OnTriggerEnter(Collider player)
    {
        if (player.gameObject.tag == "Player")
        {
            RenderSettings.skybox = sky2;
        }
    }

    // Function called when a player exits the trigger collider
    void OnTriggerExit(Collider player)
    {
        if (player.gameObject.tag == "Player")
        {
            RenderSettings.skybox = sky1;
        }
    }
}
