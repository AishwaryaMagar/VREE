using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageProperties : MonoBehaviour
{
    // properties of a damage to be read by the GM and the UI
    public bool isMandatory = false; // is the damage mandatory to finish the game?
    private String group; // group this damage belongs to i.e. front, back, left, right, B1, 1F...

    // is the damage indoors or outdoors?
    // this is mainly used for the UI to create a corresponding subpanel in the score display
    // which is separated into indoor and outdoor damages
    public bool isIndoors = false;

    public void Awake(){
        group = gameObject.tag;
    }

    public String GetGroup()
    {
        return group;
    }
}
