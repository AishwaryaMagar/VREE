using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollideTimedShowHide : MonoBehaviour
{
    public GameObject SelectedObject;
    public float Timer = 5;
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
            StartCoroutine("WaitForSec");
        }
    }
    IEnumerator WaitForSec()
    {
        yield return new WaitForSeconds(Timer);
        SelectedObject.SetActive(false);

    }
}
