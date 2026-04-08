using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayAudioOnMove : MonoBehaviour
{
    public InputActionProperty playAudioButton; // button that makes audio play

    private AudioSource audioSource; // The audio source to play while moving
    private bool isMoving = false; // a bool that checks if the player was moving

    void Start()
    {
        audioSource = GetComponent<AudioSource>(); // assigns the audio source attached to the game object
    }

    void Update()
    {
        if (playAudioButton.action.ReadValue<Vector2>().magnitude > 0f) // Checks to see if the vallue of the controller input is greater than 0
        {
            if (!isMoving) //checks if the player was already moving
            {
                isMoving = true;
                audioSource.Play();
            }
        }

        else
        {
            if (isMoving)
            {
                isMoving = false;
                audioSource.Pause();
            }
        }
    }

}
