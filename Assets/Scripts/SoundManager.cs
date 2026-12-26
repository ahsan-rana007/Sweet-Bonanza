using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioSource backAudio;
    public AudioSource buttonClick;
    public AudioSource onMatch;
    private bool toggleButton;
    // Start is called before the first frame update
    void Start()
    {
        //DontDestroyOnLoad(this.gameObject);
        backAudio.Play();
    }
    
    public void PlayAudio()
    {
        backAudio.volume = 0.2f;
        buttonClick.volume = 1f;
        onMatch.volume = 1f;
    }

    public void StopAudio()
    {
        backAudio.volume = 0;
        buttonClick.volume = 0f;
        onMatch.volume = 0f;
    }

    public void soundOnOff()
    {
        toggleButton = !toggleButton;

        if(toggleButton)
        {
            StopAudio();
        }
        else
        {
            PlayAudio();
        }
    }

    public void ButtonClick()
    {
        buttonClick.Play();
    }

    public void onMatchSound()
    {
        onMatch.Play();
    }
}
