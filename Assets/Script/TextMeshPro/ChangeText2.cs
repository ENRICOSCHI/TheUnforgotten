using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ChangeText2 : MonoBehaviour
{
    public TextMeshProUGUI testoMeshPro; // Assicurati di collegare l'oggetto TextMeshPro nell'Inspector

    // Metodo per cambiare il testo
    public void CambiaIlTesto(string nuovoTesto)
    {
        if (testoMeshPro != null)
        {
            testoMeshPro.text = nuovoTesto;
        }
    }
}
