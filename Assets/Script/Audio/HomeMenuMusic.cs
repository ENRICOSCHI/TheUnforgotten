using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HomeMenuMusic : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;

    public AudioClip AdagioMusic;
    // Start is called before the first frame update
    void Start()
    {
        musicSource.clip = AdagioMusic;
        musicSource.Play();
    }
}
