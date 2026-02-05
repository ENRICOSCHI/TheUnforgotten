using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UnlockDashScript : MonoBehaviour
{
    public GameObject wallJumpIcon;
    public GameObject ScrittaF;
    public GameObject ScrittaSblocco;
    public Transform playerTransform;
    public GameObject videoTutorial;
    public GameObject spawnPlayer;
    public TextMeshProUGUI PremiFContinuare;
    int count = 0;
    public bool canDashUnlocked = false;
    [SerializeField] private float x = 5.8f;
    [SerializeField] private float y = -1.7f;

    [Header("UI Dash")]
    public Image uiDashImage;


    void Start()
    {
        if (PlayerPrefs.GetInt("canDashUnlocked") == 1)
            canDashUnlocked = true;
        if(canDashUnlocked)
            wallJumpIcon.SetActive(false);
        ScrittaSblocco.SetActive(false);
        ScrittaF.SetActive(false);
        videoTutorial.SetActive(false);
        PremiFContinuare.gameObject.SetActive(false);
        uiDashImage.enabled = false;
    }

    void Update()
    {
       
        float distanceToDoor = Vector2.Distance(playerTransform.position, wallJumpIcon.transform.position);
        float thresholdDistance = .3f;
        if (Input.GetKeyDown(KeyCode.F) && count == 2)
        {
            UnlockDoubleJump();
        }
        if (distanceToDoor <= thresholdDistance)
        {
            if (count == 0)
                ScrittaF.SetActive(true);
            if (Input.GetKeyDown(KeyCode.F) && count !=2)
            {
                ScrittaF.SetActive(false);
                ScrittaSblocco.SetActive(true);
                count = 1;
                Vector2 newPosition = new Vector2(x, y);
                spawnPlayer.transform.position = newPosition;
                // Attiva la funzione UnlockDoubleJump dopo 5 secondi
                Invoke("Count2", 1f);
            }
        }
        else
        {
            ScrittaF.SetActive(false);
        } 
    }
    private void Count2()
    {
        count = 2;
        PremiFContinuare.gameObject.SetActive(true);
    }
    private void UnlockDoubleJump()
    {
        ScrittaSblocco.SetActive(false);
        canDashUnlocked = true;
        videoTutorial.SetActive(true);
        wallJumpIcon.SetActive(false);
        Time.timeScale = 0f;
        Destroy(PremiFContinuare);
        uiDashImage.enabled = true;
    }
    public void SalvaDash()
    {
        if (canDashUnlocked)
        {
            PlayerPrefs.SetInt("canDashUnlocked", 1);//setto il bool true nel playerprefs
            PlayerPrefs.Save();
        }
    }
}
