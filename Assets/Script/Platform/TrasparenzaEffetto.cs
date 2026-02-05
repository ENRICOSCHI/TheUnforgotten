using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrasparenzaEffetto : MonoBehaviour
{
    public string playerTag = "Player"; // Tag del GameObject del Player
    public float transparentAlpha = 0.5f; // Valore alpha per la trasparenza

    private bool isTransparent = false;
    private Color originalColor;
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            SetTransparency(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            SetTransparency(false);
        }
    }

    private void SetTransparency(bool transparent)
    {
        if (spriteRenderer != null)
        {
            Color newColor = transparent ? new Color(originalColor.r, originalColor.g, originalColor.b, transparentAlpha) : originalColor;
            spriteRenderer.color = newColor;
            isTransparent = transparent;
        }
    }
}
