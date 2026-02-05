using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TalkScript : MonoBehaviour
{
    [Header("UI giocatore")]
    [SerializeField] private GameObject hideUI; // nascondi UI

    [Header("Background scena")]
    [SerializeField] private GameObject sceneBackground;

    [Header("Parte giocatore")]
    [SerializeField] private Image backGroundChatPlayer;
    [SerializeField] private Image imagePlayer;
    [SerializeField] private TextMeshProUGUI textPlayer;

    [Header("Parte slime")]
    [SerializeField] private Image backGroundChatSlime;
    [SerializeField] private Image imageSlime;
    [SerializeField] private TextMeshProUGUI textSlime;

    [Header("Premi F per continuare")]
    [SerializeField] private TextMeshProUGUI Ftext;

    [Header("Chiudi evento")]
    [SerializeField] private GameObject EventoObject;

    [Header("Disattiva pulsante salva")]
    [SerializeField] private Button puslante;



    private int dialogueIndex = 0;
    private bool isTalking = false;

    void Start()
    {
        HideAllUI();
        sceneBackground.SetActive(false);
        Ftext.gameObject.SetActive(false);
        puslante.interactable = true;
    }
    void Update()
    {
        if (isTalking && Input.GetKeyDown(KeyCode.F))
        {
            if (dialogueIndex < 8) // Cambiato il valore per includere tutti i dialoghi
            {
                ShowDialogue();
            }
            else
            {
                EndDialog();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            puslante.interactable = false;
            Time.timeScale = 0f;
            isTalking = true;
            sceneBackground.SetActive(true);
            hideUI.SetActive(false);
            Ftext.gameObject.SetActive(true);
            ShowDialogue();
        }
    }

    private void ShowDialogue()
    {
        switch (dialogueIndex)
        {
            case 0:
                ShowSlimeDialogue("Finalmente hai deciso di affrontarmi di persona.");
                break;

            case 1:
                ShowPlayerDialogue("Si, è arrivato il momento di affrontarti. Sei la rappresentazione della mia paura, di rimanere solo e di non trovare più una felicità senza il mio amico; ma devo superarti per andare avanti.");
                break;

            case 2:
                ShowSlimeDialogue("Tu non potrai sconfiggermi! La paura che provi è parte di te, non puoi eliminarmi.");
                break;

            case 3:
                ShowPlayerDialogue("So che sei una parte di me, ma non posso permettere che questa paura mi controlli. Devo superarla.");
                break;

            case 4:
                ShowSlimeDialogue("Temi la solitudine, la paura di non essere felice da solo, se mi distruggi, non farai che rafforzare quei timori.");
                break;

            case 5:
                ShowPlayerDialogue("Forse hai ragione, ma devo dimostrare a me stesso che posso superare questo ostacolo. Non voglio essere più prigioniero di questa paura.");
                break;

            case 6:
                ShowSlimeDialogue("Se mi sconfiggi, non sparirò del tutto. Saprò sempre come tornare.");
                break;

            case 7:
                ShowPlayerDialogue("Lo so. Ma devo imparare a convivere con questa paura, a superarla quando riapparirà. È tempo di affrontare questo momento.");
                break;

            case 8:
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
        sceneBackground.SetActive(false);
        hideUI.SetActive(true);
        Ftext.gameObject.SetActive(false);  
        Time.timeScale = 1f;
        EventoObject.SetActive(false);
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
        textSlime.text = text;
    }

    private void HideAllUI()
    {
        PlayerObject(false);
        SlimeObject(false);
    }

    private void SlimeObject(bool action)
    {
        textSlime.gameObject.SetActive(action);
        backGroundChatSlime.gameObject.SetActive(action);
        imageSlime.gameObject.SetActive(action);
    }

    private void PlayerObject(bool action)
    {
        textPlayer.gameObject.SetActive(action);
        backGroundChatPlayer.gameObject.SetActive(action);
        imagePlayer.gameObject.SetActive(action);
    }
}
