using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class OnButtonPress : MonoBehaviour
{
    // this is for binding an InputAction to some events we want to trigger

    public InputAction act = null;

    // button pressed/released
    public UnityEvent OnButtonPressed = new();
    public UnityEvent OnButtonReleased = new();

    // listen / unlisten to the events on enable / disable
    private void OnEnable()
    {
        act.Enable();
        act.started += Pressed;
        act.canceled += Released;
    }

    private void OnDisable()
    {
        act.Disable();
        act.started -= Pressed;
        act.canceled -= Released;
    }

    // press / release events
    private void Pressed(InputAction.CallbackContext ctx)
    {
        // Debug.Log("Pressed");
        OnButtonPressed.Invoke();
    }

    private void Released(InputAction.CallbackContext ctx)
    {
        // Debug.Log("Released");
        OnButtonReleased.Invoke();
    }


}
