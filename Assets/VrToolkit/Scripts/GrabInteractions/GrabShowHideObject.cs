using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrabShowHideObject : MonoBehaviour
{
    public GameObject ObjectToShow;

    // Start is called before the first frame update
    void Start()
    {
        ObjectToShow.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowMyObject()
    {
        ObjectToShow.SetActive(true);
    }

    public void HideMyObject()
    {
        ObjectToShow.SetActive(false);
    }
}
