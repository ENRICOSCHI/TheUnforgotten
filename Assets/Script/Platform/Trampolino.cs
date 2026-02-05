using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trampolino : MonoBehaviour
{
    public float bounceForce = 10f;
    public Animator anim;

    private GameObject player;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            player = collision.gameObject;
            anim.SetBool("IsActive", true);
        }    
    }
    void Spingi()
    {
        player.GetComponent<Rigidbody2D>().AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);
        anim.SetBool("IsActive", false);
    }
}
