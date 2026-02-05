using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;

    public AudioClip WalkAudio;
    public AudioClip JumpAudio;
    public AudioClip DashAudio;
    public AudioClip DeathAudio;


    public void WalkSoundOn()
    {
        musicSource.PlayOneShot(WalkAudio);
    }

    public void JumpSoundOn()
    {
        musicSource.PlayOneShot(JumpAudio);
    }
    public void DashSoundOn()
    {
        musicSource.PlayOneShot(DashAudio);
    }
    //idle
    public void SoundOff()
    {
       // musicSource.Stop();
    }
    public void DeathSoundOn()
    {
        musicSource.PlayOneShot(DeathAudio);
    }
}
