using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementPlayer : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float jumpForce = 3f;
    public float maxJumps = .5f;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public Animator animator;

    private bool isFacingRight = true;
    public bool isGrounded;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private float moveDirection = 0f;
    private bool isCrouching = false;
    private float jumpsRemaining; // Numero di salti rimanenti
    public ScriptForUnlockDoubleJump ScriptForUnlockDoubleJumpReference;

    //slide variables
    bool isTouchingFront;
    //bool isTouchingFront2;
    public Transform frontCheck;
    public Transform frontCheck2;
    /*public Transform frontCheck3;
    public Transform frontCheck4;*/
    public float distanceTouchingFround;
    bool wallSliding;
    public float wallSlidingSpeed;

    //death variables
    public TrapTrigger trapTriggerReference;

    //dust particle
    [SerializeField] private ParticleSystem dust;

    //Audio
    public PlayerAudio AudioSettings;

    private enum MovementState { idle, moving, jumping, falling, crouch, slideDown, slideUp, wallJump,death }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

    }

    private void Update()
    {
        if (!trapTriggerReference.IsTouchingTrap() && trapTriggerReference.IsBackToCheckPoint)
        {
            if (wallSliding == false)
            {
                // Movimento orizzontale
                moveDirection = Input.GetAxis("Horizontal");
                rb.velocity = new Vector2(moveDirection * moveSpeed, rb.velocity.y); // Manteniamo la velocità verticale
            }
            else if (wallSliding)
            {
                rb.velocity = new Vector2(rb.velocity.x, Mathf.Clamp(rb.velocity.y, -wallSlidingSpeed, float.MaxValue));
            }


            // Specchia lo sprite in base alla direzione del movimento
            if (moveDirection > 0 && !isFacingRight || moveDirection < 0 && isFacingRight)
            {
                FlipCharacter();
                if (isGrounded)
                    CreaDust();
            }

            // Controlla se il personaggio è a contatto con il terreno
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.01f, groundLayer);
            //controlla se il personaggio è a contatto con il muro
            isTouchingFront = Physics2D.OverlapCircle(frontCheck.position, distanceTouchingFround, groundLayer);
            //mi tocca farlo solo perchè non capisco come mai l'oggetto frontCheck non cambia posizione \00/
            if (isTouchingFront == false)
                isTouchingFront = Physics2D.OverlapCircle(frontCheck2.position, distanceTouchingFround, groundLayer);

            /*isTouchingFront2 = Physics2D.OverlapCircle(frontCheck3.position, 0.01f, groundLayer);

            if (isTouchingFront2 == false)
                isTouchingFront2 = Physics2D.OverlapCircle(frontCheck4.position, 0.01f, groundLayer);*/

            if (isTouchingFront && isGrounded == false && moveDirection != 0)
            {
                wallSliding = true;
            }
            else
            {
                wallSliding = false;
            }

            // Salto
            if (isGrounded && Input.GetButtonDown("Jump"))
            {
                CreaDust();
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            }
            //canDoubleJump è un riferimento allo script per sbloccare il doppio salto
            else if (!isGrounded && jumpsRemaining > 0 && Input.GetButtonDown("Jump") && ScriptForUnlockDoubleJumpReference.canDoubleJump)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                jumpsRemaining--;
            }
            // Gestione del double jump
            if (isGrounded)
            {
                jumpsRemaining = maxJumps; // Resetta il numero di salti disponibili quando il personaggio tocca terra
            }
            //crouch
            if (Input.GetKeyDown(KeyCode.S) && moveDirection > -0.5f && moveDirection < 0.5f)
            {
                isCrouching = true;

            }
            else if (Input.GetKeyUp(KeyCode.S) && moveDirection > -0.5f && moveDirection < 0.5f)
            {
                isCrouching = false;
            }
            else if (!Input.GetKeyUp(KeyCode.S) && moveDirection != 0)
            {
                isCrouching = false;
            }
            UpdateAnimationState();
        }
        UpdateAnimationState();
    }
    private void UpdateAnimationState()
    {
        MovementState state;
        //move
        if (moveDirection != 0f)
        {
            //AudioSettings.WalkSoundOn();
            state = MovementState.moving; 
        }
        else
        {
            AudioSettings.SoundOff();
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
            AudioSettings.SoundOff();
            state = MovementState.crouch;
        }
        if (trapTriggerReference.IsTouchingTrap())
        {
            state = MovementState.death;
        }
        animator.SetInteger("state", (int)state);
    }
    private void FlipCharacter()
    {
        isFacingRight = !isFacingRight;
        //flip allo sprite
        spriteRenderer.flipX = !spriteRenderer.flipX;
    }
    void CreaDust()
    {
        dust.Play();
    }
}
