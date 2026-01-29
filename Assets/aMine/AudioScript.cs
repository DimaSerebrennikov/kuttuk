using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioScript : MonoBehaviour
{
    public AudioClip clip1;
    public AudioClip clip2;
    public AudioClip clip3;
    public AudioSource audioSource;
    public void PlayRelevantMusic(float aspect)
    {
        if (aspect > 0.6f)
        {
            audioSource.clip = clip1;
            audioSource.Play();
        }
        else if (aspect < 0.4f)
        {
            audioSource.clip = clip3;
            audioSource.Play();
        }
        else
        {
            audioSource.clip = clip2;
            audioSource.Play();
        }
    }
}
