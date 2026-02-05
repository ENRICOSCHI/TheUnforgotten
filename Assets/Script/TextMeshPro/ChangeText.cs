using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ChangeText : MonoBehaviour
{
    public KeyCode interactKey = KeyCode.F;
    public TextMeshProUGUI textMesh1;
    public TextMeshProUGUI textMesh2;
    public string[] newTexts1;
    public string[] newTexts2;
    private int currentIndex1 = 0;
    private int currentIndex2 = 0;
    private bool isFunctionActivated = false;
    public Animator anim;
    public GameObject SfonodTesto;

    private void Start()
    {
        UpdateText();
    }

    private void Update()
    {
        if (Input.GetKeyDown(interactKey))
        {
            ChangeTextFunction();
        }
    }

    private void ChangeTextFunction()
    {
        if (!isFunctionActivated)
        {
            if (currentIndex1 < newTexts1.Length - 1)
            {
                currentIndex1++;
            }
             if (currentIndex2 < newTexts2.Length - 1)
            {
                currentIndex2++;
            }
            else
            {
                ActivateFunction();
                return;
            }

            UpdateText();
        }
    }

    private void UpdateText()
    {
        if (textMesh1 != null && newTexts1.Length > 0)
        {
            textMesh1.text = newTexts1[currentIndex1];
        }

        if (textMesh2 != null && newTexts2.Length > 0)
        {
            textMesh2.text = newTexts2[currentIndex2];
        }
    }

    private void ActivateFunction()
    {
        // Do something when the last phrase is displayed
        Debug.Log("Function Activated!");
        isFunctionActivated = true;
        textMesh1.enabled = false; 
        textMesh2.enabled = false;
        SfonodTesto.SetActive(false);
        anim.SetBool("IsEndTime", true);
        interactKey = KeyCode.None; // Disable the "F" key
        
    }
    public void ShowBgText()
    {
        SfonodTesto.SetActive(true);
    }
}
