using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TalkScriptLevel11 : MonoBehaviour
{
    [Header("Parte giocatore")]
    [SerializeField] private GameObject backGroundChatPlayer;
    [SerializeField] private Image imagePlayer;
    [SerializeField] private TextMeshProUGUI textPlayer;

    [Header("Parte scheletro")]
    [SerializeField] private GameObject backGroundChatScheletro;
    [SerializeField] private Image imageScheletro;
    [SerializeField] private TextMeshProUGUI textScheletro;

    [Header("Premi F per continuare")]
    [SerializeField] private TextMeshProUGUI Ftext;

    [Header("Blur animazione")]
    [SerializeField] private Animator animatorBlur;

    private int dialogueIndex = 0;
    private bool isTalking = false;

    void Start()
    {
        isTalking = true;
        Ftext.gameObject.SetActive(true);
        ShowDialogue();    
    }
    void Update()
    {
        if (isTalking && Input.GetKeyDown(KeyCode.F))
        {
            if (dialogueIndex < 9) // discorsi presenti nella scena
            {
                ShowDialogue();
            }
            else
            {
                EndDialog();
            }
        }
    }

    private void ShowDialogue()
    {
        switch (dialogueIndex)
        {
            case 0:
                ShowSlimeDialogue("Non pensavo arrivassi fin qui.");
                break;

            case 1:
                ShowPlayerDialogue("...");
                break;

            case 2:
                ShowSlimeDialogue("Che c'è non mi riconosci?");
                break;

            case 3:
                ShowPlayerDialogue("Perchè hai preso Marco!?");
                break;

            case 4:
                ShowSlimeDialogue("Oh, allora vedo che hai capito chi sono...");
                break;

            case 5:
                ShowSlimeDialogue("Beh si, io sono la morte, ma tranquillo, non sono qui per la tua anima, anzi, forse non sono nemmeno qui.");
                break;

            case 6:
                ShowSlimeDialogue("Forse sarai tu stesso a venire da me.");
                break;

            case 7:
                ShowPlayerDialogue("Io non verrò mai da te!");
                break;

            case 8:
                ShowSlimeDialogue("AHAHAHAHAHAHAHA, ma non ti mancava Marco?");
                break;

            case 9:
                EndDialog();
                break;

            default:
                EndDialog();
                break;
        }

        dialogueIndex++;
    }

    private void EndDialog()
    {
        HideAllUI();
        Ftext.gameObject.SetActive(false);
        animatorBlur.SetBool("IsBluring", true);
    }

    private void ShowPlayerDialogue(string text)
    {
        HideAllUI();
        PlayerObject(true);
        textPlayer.text = text;
    }

    private void ShowSlimeDialogue(string text)
    {
        HideAllUI();
        SlimeObject(true);
        textScheletro.text = text;
    }

    private void HideAllUI()
    {
        PlayerObject(false);
        SlimeObject(false);
    }

    private void SlimeObject(bool action)
    {
        textScheletro.gameObject.SetActive(action);
        backGroundChatScheletro.SetActive(action);
        imageScheletro.gameObject.SetActive(action);
    }

    private void PlayerObject(bool action)
    {
        textPlayer.gameObject.SetActive(action);
        backGroundChatPlayer.SetActive(action);
        imagePlayer.gameObject.SetActive(action);
    }
}
