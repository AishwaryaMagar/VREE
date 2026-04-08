using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class collision : MonoBehaviour
{
    public AudioSource audioSource; // Reference to Audio Source

    void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "enemy")
        {
            print("ENTER");
            if (!audioSource.isPlaying) // Avoid overlapping sounds
            {
                audioSource.Play();
            }
        }
    }

    void OnTriggerStay(Collider other)
    {
        if(other.gameObject.tag == "enemy")
        {
            print("STAY");
        }
    }

    void OnTriggerExit(Collider other)  // Fixed typo from "OiggerExit" to "OnTriggerExit"
    {
        if(other.gameObject.tag == "enemy")
        {
            print("EXIT");
            if (audioSource.isPlaying) 
            {
                audioSource.Stop(); // Stop audio when exiting
            }
        }
    }
}


// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;

// public class StairClimbingSound : MonoBehaviour
// {
//     public AudioSource climbingAudio; // Climbing sound

//     void OnControllerColliderHit(ControllerColliderHit hit)
//     {
//         if (hit.gameObject.CompareTag("enemy"))
//         {
//             print("Started Climbing Stairs");
//             if (!climbingAudio.isPlaying)
//             {
//                 climbingAudio.Play();
//             }
//         }
//     }

//     void OnTriggerExit(Collider other)
//     {
//         if (other.gameObject.CompareTag("enemy"))
//         {
//             print("Stopped Climbing Stairs");
//             climbingAudio.Stop();
//         }
//     }
// }

