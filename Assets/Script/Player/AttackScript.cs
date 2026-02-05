using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackScript : MonoBehaviour
{
    public int currentAttackCounter = 0;
    public Animator anim;
    private bool canAttack = true;
    private bool IsMoving;
    private float timeSinceLastAttack = 0f;
    public float resetTimeThreshold = 3f; // Tempo dopo il quale il contatore verr� reimpostato

    public PlayerMovement sr;

    private Rigidbody2D rb;

    public PlayerLife VitaGiocatore;

    //zona attacco
    public GameObject AttackChecker;

    void Start()
    {
        rb = GetComponent<Rigidbody2D> ();
        AttackChecker.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {
        // Incrementa il timer se il giocatore non ha attaccato
        if (canAttack)
        {
            timeSinceLastAttack += Time.deltaTime;
        }

        // Check per l'attacco
        if (Input.GetKeyDown(KeyCode.E) && canAttack && sr.isGrounded/* && !IsMoving*/)
        {
            AttackChecker.SetActive(true);
            rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY; 
            currentAttackCounter++;
            canAttack = false;
            timeSinceLastAttack = 0f;
        }

        // Resetta il contatore se il limite di tempo � stato superato o il giocatore inizia a muoversi
        if (timeSinceLastAttack >= resetTimeThreshold /*|| Input.GetAxis("Horizontal") != 0*/ || currentAttackCounter>=4)
        {
            currentAttackCounter = 0;
            canAttack = true;
        }
      
        /*// Controlla se il giocatore smette di muoversi
        if (Input.GetAxis("Horizontal") ==0)
        {
            IsMoving = false;
        }
        else
        {
            IsMoving = true;
        }*/
    }
    void AnimEnd()
    {
        // Rimuovi il freeze position sull'asse X
        rb.constraints &= ~RigidbodyConstraints2D.FreezePositionX;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        canAttack = true;
        AttackChecker.SetActive(false);
    }

    public void StaiFermo() // funzione richiamata in PlayerMovemente
    {
            rb.constraints &= ~RigidbodyConstraints2D.FreezePositionX;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            canAttack = true;
            AttackChecker.SetActive(false);
    }
}