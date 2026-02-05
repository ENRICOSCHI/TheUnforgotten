using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public partial class PlayerMovement : MonoBehaviour
{
    //variabile attiva e disattiva movimento
    private bool canMouve = true;

    [Header("Variabili generali Player")]
    [SerializeField]
    private float moveSpeed = 2f;
    [SerializeField]
    private float jumpForce = 3f;
    [SerializeField]
    private int maxJumps = 1;
    [SerializeField]
    private float wallJumpForce = 5f;
    [Header("Vari richiami")]
    public Transform groundCheck;
    public LayerMask groundLayer;
    public Animator animator;
    public DashScript DashScirptReferences;//riferimento allo script dash
    public AttackScript AttackScriptReference; //riferimento allo script attacco

    private bool isFacingRight = true;
    public bool isGrounded;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private float moveDirection = 0f;
    private bool isCrouching = false;
    private int jumpsRemaining; // Numero di salti rimanenti
    public TrapTrigger trapTriggerReference; //riferimento allo script per morte
    private bool isJumping; // Indica se il personaggio è in fase di salto

    //slide variables
    public bool isTouchingFront;
    [Header("Slide variables")]
    public Transform frontCheck;
    public Transform frontCheck2;
    public float distanceTouchingFront = 0.077f;
    bool wallSliding;
    public float wallSlidingSpeed;

    //wall jump variables
    private bool IsWallJumping;
    [Header("Wall jump variabili")]
    public float xWallForce;
    public float yWallForce;
    public float wallJumpTime;

    //zona attacco
    [Header("Zona Attacco")]
    public GameObject AttackChecker;
    public float xOffset = 1.0f; // Imposta il valore appropriato per l'offset
    public AttackScript GiocatoreAttacco;

    //vita giocatore
    [Header("Vita giocatore")]
    public PlayerLife LifeRefence;

    //particle system per la polvere
    [Header("Particelle polvere")]
    [SerializeField] private ParticleSystem dust;

    private enum MovementState { idle, moving, jumping, falling, crouch, slideDown, slideUp, wallJump, death, attack1, attack2, attack3 }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        CheckMovement();
    }
   
    private void UpdateAnimationState()
    {
        MovementState state;
        //move
        if (moveDirection != 0f)
        {
            state = MovementState.moving;
        }
        else
        {
            state = MovementState.idle;
        }
        //jump
        if (rb.velocity.y > .1f)
        {
            state = MovementState.jumping;      
        }
        else if (rb.velocity.y < -.1f)
        {
            state = MovementState.falling;
        }
        //crouch
        if (isCrouching)
        {
            state = MovementState.crouch;
        }
        //wallJump
        if (IsWallJumping)
        {
            state = MovementState.wallJump;
        }
        //combattimento
        if (AttackScriptReference.currentAttackCounter == 1)
        {
            state = MovementState.attack1;
        }else if(AttackScriptReference.currentAttackCounter == 2)
        {
            state = MovementState.attack2;
        }
        else if(AttackScriptReference.currentAttackCounter == 3)
        {
            state = MovementState.attack3;
        }
        //morte
        if (trapTriggerReference.IsTouchingTrap() || LifeRefence.isDeath)
        {
            canMouve = false;
            state = MovementState.death;
            StartCoroutine(PusaMorte());
            canMouve = true;
        }
        //Non deve muoversi per animazione in esecuzione
        if (!canMouve)
        {
            state = MovementState.idle;
        }
        animator.SetInteger("state", (int)state);
    }
    private void FlipCharacter()
    {
        isFacingRight = !isFacingRight;
        //flip allo sprite
        spriteRenderer.flipX = !spriteRenderer.flipX;
        //flip zona attacco
        if (isFacingRight)
        {
            // Posiziona a destra del personaggio
            AttackChecker.transform.position = new Vector3(transform.position.x + xOffset, transform.position.y, transform.position.z);
        }
        else
        {
            // Posiziona a sinistra del personaggio
            AttackChecker.transform.position = new Vector3(transform.position.x - xOffset, transform.position.y, transform.position.z);
        }
    }
    void SetWallJumpingFalse()
    {
        // Movimento orizzontale
        moveDirection = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(moveDirection * moveSpeed, rb.velocity.y); // Manteniamo la velocità verticale
        IsWallJumping =false;
    }
    IEnumerator PusaMorte()
    {
        rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY;
        yield return new WaitForSeconds(1.5f); // Mette in pausa il codice per 2 secondi
        GiocatoreAttacco.StaiFermo();
    }
    public void EnableControls()
    {
        canMouve = true;
    }
    public void DisableControls()
    {
        canMouve = false;
    }

    void CreaDust()
    {
        dust.Play();
    }
}