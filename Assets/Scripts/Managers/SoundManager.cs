using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioSource source;
    public AudioClip correctSound;
    public AudioClip clickedSound;

    public static SoundManager instance;
    void Awake(){
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(this);
        }
    }

    public void PlayCorrectSound()
    {
        source.PlayOneShot(correctSound);
    }

    public void PlayWrongSound()
    {   
        source.PlayOneShot(clickedSound);
    }
}
