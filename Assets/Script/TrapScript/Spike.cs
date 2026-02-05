using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spike : MonoBehaviour
{
    [SerializeField] private Animator SpikeAnimator;
    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the colliding object has a specific tag
        if (other.CompareTag("Player"))
        {
            SpikeAnimator.SetBool("SetTrapOn", true);   
        }
    }

    void GiveDamage()
    {
        gameObject.layer = LayerMask.NameToLayer("Trappole");
        gameObject.tag = "Trap";
    }
    void NoDamage()
    {
        gameObject.layer = LayerMask.NameToLayer("Piattaforma");
        gameObject.tag = "Piattaforma";
        SpikeAnimator.SetBool("SetTrapOn", false);
    }
}
