using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallPlatform : MonoBehaviour
{
    [SerializeField] private float fallDelay = 1f;
    [SerializeField] private float destroyDelay = 2f;
    [SerializeField] private float respawnDelay = 3f;
    [SerializeField] private Vector2 originalPosition;
    public GameObject left;
    public GameObject right;

    private Rigidbody2D rb;
    private RigidbodyConstraints2D originalConstraints; // Memorizza le constraints originali


    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        originalConstraints = rb.constraints;

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(Fall());
        }
    }

    private IEnumerator Fall()
    {
        Vector2 startingPosition = rb.position; // Memorizza la posizione iniziale

        yield return new WaitForSeconds(fallDelay);
        rb.constraints = originalConstraints; // Ripristina le constraints originali
        rb.bodyType = RigidbodyType2D.Dynamic;
        yield return new WaitForSeconds(destroyDelay);
        left.SetActive(false);
        right.SetActive(false);
        
        yield return new WaitForSeconds(respawnDelay); // Aggiungi un ritardo prima del respawn
        rb.constraints = RigidbodyConstraints2D.FreezePositionY | RigidbodyConstraints2D.FreezeRotation;
        rb.bodyType = RigidbodyType2D.Kinematic;
        // Riattiva la piattaforma e riportala alla sua posizione originale
        left.SetActive(true);
        right.SetActive(true);
        rb.position = startingPosition; // Riposiziona la piattaforma alla posizione iniziale
    }
}
