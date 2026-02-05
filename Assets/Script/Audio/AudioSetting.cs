using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioSetting : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;

    public AudioClip selectSound;

    [SerializeField] private bool LoopOn = false;

    public void SoundON()
    {
        musicSource.clip = selectSound;
        musicSource.Play();
    }

    public void Start()
    {
        if (LoopOn)
        {
            musicSource.clip = selectSound;
            musicSource.Play();
        }
    }
}
