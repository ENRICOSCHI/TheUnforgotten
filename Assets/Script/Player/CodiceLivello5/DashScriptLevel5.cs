using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DashScriptLevel5 : MonoBehaviour
{
    private TrailRenderer tr;
    private Rigidbody2D rb;
    public PlayerMovementLevel5 PlayerMovementReference;
    [Header("Dashing")]
    [SerializeField] private float _dashingVelocity = 14f;
    [SerializeField] private float _dashingTime = 0.5f;
    [SerializeField] private float _dashCooldown = 1.0f; // Aggiunto il cooldown
    private Vector2 _dashingDir;
    public bool isDashing;
    private bool canDash = true;
    private bool isCooldown = false; // Variabile per gestire il cooldown
    public UnlockDashScript referenceScript;

    [Header("Animator UI Dash")]
    [SerializeField] Animator animDashUI;

    void Start()
    {
        tr = GetComponent<TrailRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (referenceScript.canDashUnlocked)
        {
            var dashingInput = Input.GetButtonDown("Dash");

            if (!isCooldown && dashingInput && canDash)
            {
                isDashing = true;
                canDash = false;
                isCooldown = true; // Attiva il cooldown
                tr.emitting = true;
                _dashingDir = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
                if (_dashingDir == Vector2.zero)
                {
                    _dashingDir = new Vector2(transform.localScale.x, 0);
                }
                animDashUI.SetBool("Load", true);
                StartCoroutine(StopDashing());
                Invoke("DashCooldown", _dashCooldown);
            }

            if (isDashing)
            {
                rb.velocity = _dashingDir.normalized * _dashingVelocity;
                return;
            }

            if (PlayerMovementReference.isGrounded)
            {
                canDash = true;
            }
        }  
    }

    private IEnumerator StopDashing()
    {
        yield return new WaitForSeconds(_dashingTime);
        tr.emitting = false;
        isDashing = false;
    }

    private void DashCooldown()
    {
        animDashUI.SetBool("Load", false);
        isCooldown = false; // Resetta il cooldown
    }
}
