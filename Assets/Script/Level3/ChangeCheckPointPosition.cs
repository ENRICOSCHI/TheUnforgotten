using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeCheckPointPosition : MonoBehaviour
{
    [Header("Spawn data")]
    public GameObject spawnerPlayer;
    public float x;
    public float y;

    [Header("Animator checkpoint")]
    public Animator CheckTextAnim;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CheckTextAnim.SetBool("SaveCheckPoint", true);
            Vector2 newPosition = new Vector2(x,y);
            spawnerPlayer.transform.position = newPosition;
        }
    }
}
