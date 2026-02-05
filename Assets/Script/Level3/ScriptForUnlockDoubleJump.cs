using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScriptForUnlockDoubleJump : MonoBehaviour
{
    public GameObject doubleJumpIcon;
    public GameObject ScrittaF;
    public GameObject ScrittaSblocco;
    public Transform playerTransform;
    public GameObject videoTutorial;
    public TextMeshProUGUI PremiFContinuare;
    int count = 0;
    public bool canDoubleJump = false;

    void Start()
    {
        if(PlayerPrefs.GetInt("canDoubleJump")==1)
            canDoubleJump= true; 
        if (canDoubleJump)
        {
            doubleJumpIcon.SetActive(false);
        }
            ScrittaSblocco.SetActive(false);
            ScrittaF.SetActive(false);
            videoTutorial.SetActive(false);
            PremiFContinuare.gameObject.SetActive(false);
        
    }

    void Update()
    {
        float distanceToDoor = Vector2.Distance(playerTransform.position, doubleJumpIcon.transform.position);
        float thresholdDistance = .3f;

        if (distanceToDoor <= thresholdDistance)
        {
            if(count==0)
                ScrittaF.SetActive(true);
            if (Input.GetKeyDown(KeyCode.F) && count != 2)
            {
                ScrittaF.SetActive(false);
                ScrittaSblocco.SetActive(true);
                count = 1;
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
        canDoubleJump = true;
        videoTutorial.SetActive(true);
        doubleJumpIcon.SetActive(false);
        Time.timeScale = 0f;
        Destroy(PremiFContinuare);
    }
    public void SalvaDoppioSalto()
    {
        if (canDoubleJump)
        {
            PlayerPrefs.SetInt("canDoubleJump", 1);//setto il bool true nel playerprefs
            PlayerPrefs.Save();
        }
    }
}
