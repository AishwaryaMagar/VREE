using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
public class XRPlayerProxy : MonoBehaviour
{
    public void OnXRHoverEnter(HoverEnterEventArgs args)
    {
        Debug.Log($"Hover Enter: {args.interactorObject}, {args.interactableObject}");
    }

    public void OnXRSelectEnter(SelectEnterEventArgs args)
    {
        Debug.Log($"Select Enter: {args.interactorObject}, {args.interactableObject}");
    }
}
