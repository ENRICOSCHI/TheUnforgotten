using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyCollection : MonoBehaviour
{
    public GameObject Key;
    public GameObject doorObject; // Oggetto porta
    public float moveSpeed = 3.0f; // Velocità di movimento della chiave
    public Animator animator;
    public Animator doorAnimator;
    public Animator TextAnimation;
    public Transform playerTransform;

    public bool IsKeyTaken;

    private Rigidbody2D rb; // Riferimento al componente Rigidbody2D della chiave

    void Start()
    {
        if (PlayerPrefs.GetInt("IsKeyTaken") == 1)
        {
            IsKeyTaken = true;
            animator.SetBool("keyTaken", true);
        }
        else
        {
            IsKeyTaken = false;
        }   
        rb = Key.GetComponent<Rigidbody2D>(); // Ottieni il riferimento al Rigidbody2D della chiave
    }
    void Update()
    {
        // Verifica se il tasto "f" è premuto
        if (Input.GetKeyDown(KeyCode.F))
        {
            // Verifica se il giocatore ha preso la chiave e se è vicino all'oggetto porta
            if (IsKeyTaken)
            {
                float distanceToDoor = Vector2.Distance(playerTransform.position, doorObject.transform.position);
                float thresholdDistance = 6.1f;
                if (distanceToDoor <= thresholdDistance)
                {
                    animator.SetBool("keyShow", true);
                    //animazione sblocco chiave "avvio"
                    animator.SetBool("IsOpening", true);
                }
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !IsKeyTaken)
        {
            IsKeyTaken = true;
            animator.SetBool("keyTaken", true);
            TextAnimation.SetBool("KeyTaken", true);
        }
    }
    public void SalvaChiavePresa()
    {
        if (IsKeyTaken)
        {
            PlayerPrefs.SetInt("IsKeyTaken", 1);//setto il bool true nel playerprefs
            PlayerPrefs.Save();
        }
    }

    public void DoorOpening()
    {
        doorAnimator.SetBool("doorOpened",true); 
        //doorObject.SetActive(false);
        Key.SetActive(false);
    }
}

