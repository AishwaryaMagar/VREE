using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollideShowForever : MonoBehaviour
{
    public GameObject SelectedObject;
    public GameObject CollideTrigger;

    void Start()
    {
        SelectedObject.SetActive(false);
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider player)
    {
        if (player.gameObject.tag == "Player")
        {
            SelectedObject.SetActive(true);
            Destroy(CollideTrigger);
        }
    }
}
