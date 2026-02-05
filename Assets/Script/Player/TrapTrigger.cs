using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrapTrigger : MonoBehaviour
{
    public Transform spawnPoint; // Trascina qui il punto di spawn del personaggio
    public LayerMask trapLayer; // Imposta il LayerMask per le trappole
    public Animator animScenaSiperio;
    public bool IsBackToCheckPoint = true; // variabile richiamata in playermovement e nel oggetto sipario morte

    private void Update()
    {
        if (IsTouchingTrap())
        {
            animScenaSiperio.SetBool("IsDeath", true);
        }
    }
    //richiamata nello script scena morte
    public void ReturnToSpawn()
    {
        transform.position = spawnPoint.position;
        transform.rotation = Quaternion.Euler(0f, 0f, 0f); // Imposta la rotazione Z a 0
    }

    public bool IsTouchingTrap()
    {
        bool colliders = Physics2D.OverlapCircle(transform.position, 0.1f, trapLayer);
        if (colliders)
        {
            IsBackToCheckPoint = false;
            transform.rotation = Quaternion.Euler(0f, 0f, 0f); // Imposta la rotazione Z a 0
            return true;
        }
        return false;
    }
}
