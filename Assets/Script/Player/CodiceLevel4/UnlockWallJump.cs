using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UnlockWallJump : MonoBehaviour
{
    public GameObject wallJumpIcon;
    public GameObject ScrittaF;
    public GameObject ScrittaSblocco;
    public Transform playerTransform;
    public GameObject videoTutorial;
    public GameObject PiattaformeNascoste;
    public GameObject spawnPlayer;
    public TextMeshProUGUI PremiFContinuare;
    int count = 0;
    public bool canWallJump = false;
    [SerializeField] private float x = 5.8f;
    [SerializeField] private float y = -1.7f;

    void Start()
    {
        if (PlayerPrefs.GetInt("canWallJump") == 1)
            canWallJump = true;
        if (canWallJump)
        {
            wallJumpIcon.SetActive(false);
            PiattaformeNascoste.SetActive(true);
        }else
            PiattaformeNascoste.SetActive(false);
        ScrittaSblocco.SetActive(false);
        ScrittaF.SetActive(false);
        videoTutorial.SetActive(false);
        PremiFContinuare.gameObject.SetActive(false);
    }

    void Update()
    {
        float distanceToDoor = Vector2.Distance(playerTransform.position, wallJumpIcon.transform.position);
        float thresholdDistance = .3f;

        if (distanceToDoor <= thresholdDistance)
        {
            if (count == 0)
                ScrittaF.SetActive(true);
            if (Input.GetKeyDown(KeyCode.F) && count != 2)
            {
                ScrittaF.SetActive(false);
                ScrittaSblocco.SetActive(true);
                count = 1;
                PiattaformeNascoste.SetActive(true);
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
        if (Input.GetKeyDown(KeyCode.F) && count == 2)
        {
            UnlockDoubleJump();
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
        canWallJump = true;
       
        videoTutorial.SetActive(true);
        wallJumpIcon.SetActive(false);
        Time.timeScale = 0f;
        Destroy(PremiFContinuare);
    }
    public void SalvaSaltoDalMuro()
    {
        if (canWallJump)
        {
            PlayerPrefs.SetInt("canWallJump", 1);//setto il bool true nel playerprefs
            PlayerPrefs.Save();
        }
    }
}
