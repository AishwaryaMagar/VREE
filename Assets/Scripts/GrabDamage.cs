using UnityEngine;
using UnityEngine.XR;

public class VRClickAction : MonoBehaviour
{
    public XRNode inputSource; // Set this to XRNode.RightHand or XRNode.LeftHand in the Inspector

    void Update()
    {
        InputDevice device = InputDevices.GetDeviceAtXRNode(inputSource);
        bool isTriggerPressed = false;
        device.TryGetFeatureValue(CommonUsages.triggerButton, out isTriggerPressed);

        if (isTriggerPressed)
        {
            device.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 devicePosition);
            device.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion deviceRotation);

            RaycastHit hit;
            Ray ray = new Ray(devicePosition, deviceRotation * Vector3.forward);

            if (Physics.Raycast(ray, out hit))
            {
                // Perform an action when the ray hits a collider
                if (hit.collider != null)
                {
                    Renderer renderer = hit.transform.GetComponent<Renderer>();
                    if (renderer != null)
                    {
                        renderer.material.color = Color.red; // Change color to red
                    }
                }
            }
        }
    }
}
