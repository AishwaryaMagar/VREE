using UnityEngine;

public class Skyboxscript : MonoBehaviour
{
    [Header("Skyboxes")]
    public Material daySkybox;
    public Material nightSkybox;

    /// <summary>
    /// Called by the DayNight Toggle
    /// isNight = true  → Night skybox
    /// isNight = false → Day skybox
    /// </summary>
    public void OnSkyboxToggle(bool isNight)
    {
        RenderSettings.skybox = isNight ? nightSkybox : daySkybox;
        DynamicGI.UpdateEnvironment();
    }
}

