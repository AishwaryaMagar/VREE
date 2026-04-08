using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ResetPlayer : MonoBehaviour
{
    Vector3[] defaultPos;
    Vector3[] defaultScale;
    Quaternion[] defaultRot;

    Transform[] models;

    void Start()
    {
        // Call to back up the Transform before moving, scaling or rotating the GameObject
        backUpTransform();
    }

    public void backUpTransform()
    {
        // Find the GameObject with the "Player" tag for PlayerCapsule
        GameObject playerObject = GameObject.FindWithTag("Player");

        if (playerObject != null)
        {
            // Get the Transform of the playerObject
            Transform playerTransform = playerObject.transform;
            // Create arrays to store the default position, scale, and rotation
            defaultPos = new Vector3[] { playerTransform.position };
            defaultScale = new Vector3[] { playerTransform.localScale };
            defaultRot = new Quaternion[] { playerTransform.rotation };

            models = new Transform[] { playerTransform };

            // Debug.Log the default position (for demonstration purposes)
            Debug.Log("Default Position: " + defaultPos[0]);
        }
    }

    // Called when Button is clicked to reset the pos, scale and rot
    public void resetTransform()
    {
        if (models != null && defaultPos != null && defaultScale != null && defaultRot != null)
        {
            // Restore the original position, scale, and rotation of the player GameObject
            for (int i = 0; i < models.Length; i++)
            {
                models[i].position = defaultPos[i];
                models[i].localScale = defaultScale[i];
                models[i].rotation = defaultRot[i];

                // Log the position of the player GameObject after the reset
                Debug.Log("Reset Position: " + models[i].position);
            }
        }
    }
}
