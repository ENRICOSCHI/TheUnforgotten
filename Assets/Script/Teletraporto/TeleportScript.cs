using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeleportScript : MonoBehaviour
{
    [SerializeField]
    private Transform puntoDiSpostamento;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Teletrasporto"))
        {
            transform.position = puntoDiSpostamento.position;
        }
    }
}
