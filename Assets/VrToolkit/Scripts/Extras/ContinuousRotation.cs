using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContinuousRotation : MonoBehaviour
{
    public float rotSpeedX = 0.0f;
    public float rotSpeedY = 50.0f;
    public float rotSpeedZ = 0.0f;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(new Vector3(rotSpeedX, rotSpeedY, rotSpeedZ) * Time.deltaTime);
    }
}
