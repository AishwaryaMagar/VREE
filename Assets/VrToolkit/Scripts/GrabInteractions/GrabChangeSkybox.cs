using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrabChangeSkybox : MonoBehaviour
{
    // Public Variables for skybox references
    public Material sky1;
    public Material sky2;

    // Public Method that when called shows a new sky
    public void ShowNewSky()
    {
        RenderSettings.skybox = sky2;
    }

    // Public Method that when called shows the original sky
    public void ShowOldSky()
    {
        RenderSettings.skybox = sky1;
    }
}
