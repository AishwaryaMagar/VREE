using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class WTHIsTheCharCollidingWith : MonoBehaviour
{
    private CharacterController _charController;

    private void Awake()
    {
        _charController = GetComponent<CharacterController>();
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Debug.Log($"Collided with {hit.gameObject.name}");
    }
}
