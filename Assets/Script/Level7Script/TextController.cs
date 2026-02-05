using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class TextController : MonoBehaviour
{
    public Animator animTestoScenaIniziale;
    public GameObject TastoE;
    private bool controlloGenerale=true;
    [SerializeField] private PlayableDirector PlayableDirectorReference;
    void Start()
    {
        if (PlayerPrefs.HasKey("AnimazioneLevel7"))
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayableDirectorReference.Play();
            controlloGenerale= false;
            StartCoroutine(DelayedTutorialE(9f)); 
        }
    }
    private void ShowText()
    {
        animTestoScenaIniziale.SetBool("ShowText", true);
    }
    private IEnumerator DelayedTutorialE(float delayTime)
    {
        Invoke("ShowText", 3f);
        yield return new WaitForSeconds(delayTime);
        TutorialE();
    }

    public void TutorialE()
    {
        TastoE.SetActive(true);
    }
    void Update()
    {
        if (!controlloGenerale)
        {
            if (Input.GetKey(KeyCode.E))
            {
                TastoE.SetActive(false);
                PlayerPrefs.SetString("AnimazioneLevel7", "trigerato");
                Destroy(gameObject);
            }
        }
    }
}
