using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseClickDetector : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // 0 rappresenta il click sinistro, 1 il click destro
        {
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);

            if (hit.collider != null)
            {
                // Se l'oggetto è stato cliccato, hit.collider contiene il riferimento all'oggetto cliccato
                Debug.Log("Hai cliccato su: " + hit.collider.gameObject.name);
                // Puoi eseguire altre azioni qui in base all'oggetto cliccato
            }
        }
    }
}
