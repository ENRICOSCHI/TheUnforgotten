using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightZoneBack : MonoBehaviour
{
    public bool IsBack = false;
    private SpriteRenderer spriteRenderer;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            IsBack = true;
            spriteRenderer = GetComponent<SpriteRenderer>();
            Color coloreCorrente = spriteRenderer.color;
            coloreCorrente.a = 0.03f;
            spriteRenderer.color = coloreCorrente;
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            IsBack = false;
            spriteRenderer = GetComponent<SpriteRenderer>();
            Color coloreCorrente = spriteRenderer.color;
            coloreCorrente.a = 0f;
            spriteRenderer.color = coloreCorrente;
        }
            

    }
}
