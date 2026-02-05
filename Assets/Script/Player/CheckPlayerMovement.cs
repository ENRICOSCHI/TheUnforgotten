
using UnityEngine;

public partial class PlayerMovement
{
    private void CheckMovement()
    {
        transform.rotation = Quaternion.Euler(0f, 0f, 0f); // Imposta sempre la rotazione Z a 0 --> così si evita di far girare il personaggio e rovinare completamente la telecamera
        if (canMouve)
        {
            if (DashScirptReferences.isDashing)
            {
                return;
            }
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
            isTouchingFront = Physics2D.OverlapCircle(frontCheck.position, distanceTouchingFront, groundLayer);
            //mi tocca farlo solo perchè non capisco come mai l'oggetto frontCheck non cambia posizione \00/
            if (isTouchingFront == false)
                isTouchingFront = Physics2D.OverlapCircle(frontCheck2.position, distanceTouchingFront, groundLayer);

            if (isTouchingFront && isGrounded == false && moveDirection != 0)
            {
                wallSliding = true;
            }
            else
            {
                wallSliding = false;
            }
            if (wallSliding == true && Input.GetButtonDown("Jump"))
            {
                IsWallJumping = true;
                Invoke("SetWallJumpingFalse", wallJumpTime);
            }
            if (IsWallJumping)
            {
                rb.velocity = new Vector2(xWallForce * -moveDirection, yWallForce);
            }

            /*
            //dimostrazione del perchè il doppio salto non funziona 
            if (Input.GetButtonDown("Jump"))
            {
                if (isGrounded)
                {
                    rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                    jumpsRemaining--;
                    isJumping = true;
                    print("isGrounded: " + jumpsRemaining);
                }
                if ( isJumping && !isGrounded && jumpsRemaining > 0 ) //se sta già saltando fai solo un salto aggiuntivo
                {
                    rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                    jumpsRemaining=0;
                    print("if isJumping true: " + jumpsRemaining);
                }
                else if (!isJumping && !isGrounded && jumpsRemaining > 0) // se non sta saltando e sei in aria puoi fare due salti (double jump) 
                {
                    rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                    jumpsRemaining--;
                    print("if isJumping false: " + jumpsRemaining);
                }
                print("before: " + isJumping);
                isJumping = true;
                print("after: " + isJumping);
            }*/



            // Salto
            if (isGrounded && Input.GetButtonDown("Jump"))
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                CreaDust();
                isJumping = true;
            }/*
        else if (!isGrounded && jumpsRemaining > 0 && Input.GetButtonDown("Jump")&& isJumping) //se sta già saltando fai solo un salto aggiuntivo
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            jumpsRemaining-=2;
            print(jumpsRemaining);
        }*/
            else if (!isGrounded && jumpsRemaining > 0 && Input.GetButtonDown("Jump") && !isJumping) // se non sta saltando e sei in aria puoi fare due salti (double jump) 
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                jumpsRemaining--;
            }


            // Gestione del double jump
            if (isGrounded)
            {
                jumpsRemaining = maxJumps; // Resetta il numero di salti disponibili quando il personaggio tocca terra
                isJumping = false;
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
}
