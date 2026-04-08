using UnityEngine;

public class RainController : MonoBehaviour
{
    public ParticleSystem rainEffect;
    public AudioSource rainSound;

    private bool isRaining = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            isRaining = !isRaining;

            if (isRaining)
            {
                rainEffect.Play();
                rainSound.Play();
            }
            else
            {
                rainEffect.Stop();
                rainSound.Stop();
            }
        }
    }
}
