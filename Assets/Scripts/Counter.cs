using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Counter : MonoBehaviour
{
    public TextMeshProUGUI numberText;
    int cnt;

    public GameObject rainParticle; // Rain particle system
    public TMP_Text buttonText;

    private bool isRaining = false; // Initially set to not raining

    // Audio clip for rain sound (passed as input)
    public AudioClip rainSound; 

    private AudioSource rainAudioSource; // To manage rain sound

    // UI Text component on the button
    public void ToggleRain()
    {
        if (rainParticle != null)
        {
            rainParticle.SetActive(!rainParticle.activeSelf); // Toggle rain particles
        }

        // Play/Stop rain sound
        if (rainSound != null)
        {
            if (!isRaining) // If rain is starting, play sound
            {
                PlayRainSound(rainSound);
            }
            else // If rain is stopping, stop sound
            {
                StopRainSound();
            }
        }

        isRaining = !isRaining; // Toggle the rain status
    }

    // Method to play the rain sound
    private void PlayRainSound(AudioClip clip)
    {
        if (rainAudioSource == null)
        {
            // Create a new AudioSource if it doesn't exist
            rainAudioSource = gameObject.AddComponent<AudioSource>();
            rainAudioSource.clip = clip;
            rainAudioSource.loop = true; // Loop rain sound
        }
        
        // Play the sound if it's not already playing
        if (!rainAudioSource.isPlaying)
        {
            rainAudioSource.Play();
        }
    }

    // Method to stop the rain sound
    private void StopRainSound()
    {
        if (rainAudioSource != null && rainAudioSource.isPlaying)
        {
            rainAudioSource.Stop();
        }
    }

    public void ButtonPressed()
    {
        cnt++;
        numberText.text = cnt.ToString();
    }

    // Start is called before the first frame update
    void Start()
    {
        // Ensure rain is off initially
        if (rainParticle != null)
        {
            rainParticle.SetActive(false); // Disable rain particles
        }

        // Ensure no rain sound is playing initially
        if (rainAudioSource != null && rainAudioSource.isPlaying)
        {
            rainAudioSource.Stop(); // Stop the sound if it's somehow already playing
        }

        // Set initial state to not raining
        isRaining = false;
    }

    // Update is called once per frame
    void Update()
    {
        // You can add other logic in the Update method if needed
    }

    [SerializeField] private string newSceneForm = "Form";

    public void FormButtonOnClick()
    {
        SceneManager.LoadScene(newSceneForm);
    }

}
