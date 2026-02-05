using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class StartTimeline : MonoBehaviour
{

    [SerializeField] private PlayableDirector PlayableDirectorReference;
    [SerializeField] private GameObject Testo1Testo2;

    // Start is called before the first frame update
    void Start()
    {
        if (PlayerPrefs.HasKey("AnimazioneLevel8"))
        {
            Destroy(gameObject);
            Destroy(Testo1Testo2);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayableDirectorReference.Play();
            PlayerPrefs.SetString("AnimazioneLevel8", "trigerato");
            Invoke("DestroyObject", 10.5f);
            
        }
    }
    private void DestroyObject()
    {
        Destroy(gameObject);
    }
}
