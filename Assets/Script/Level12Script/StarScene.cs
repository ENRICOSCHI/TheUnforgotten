using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarScene : MonoBehaviour
{
    public Animator animatorScreenBlur;
    public GameObject Evento;
    public PlayerMovement ScriptPlayer;

    void Start()
    {
        if (PlayerPrefs.HasKey("AnimazioneLivello12"))
            Destroy(Evento);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ScriptPlayer.DisableControls();
            animatorScreenBlur.SetBool("IsBluring", true);    
        }
    }
    public void FineAnimazione()
    {
        ScriptPlayer.EnableControls();
        Evento.SetActive(false); 
    }
    public void SalvaAnimazione()
    {
        PlayerPrefs.SetInt("AnimazioneLivello12", 1);
    }
}
