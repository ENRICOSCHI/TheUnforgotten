using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeCounter : MonoBehaviour
{
    public int SlimeKilled;
    //reference ai vari script SlimeSignDeath presenti nella cartella Level7Script
    public SlimeSignDeath DeathSlimeReference;
    public SlimeSignDeath2 DeathSlimeReference2;
    public SlimeSignDeath3 DeathSlimeReference3;
    public SlimeSignDeath4 DeathSlimeReference4;
    //Reference TesxMeshPro ChangeText2 salvato nella cartella TextMeshPro riferito allo sblocco porta
    public ChangeText2 ChangeTextTime;
    //Riferito al counter dello slime
    public ChangeText2 ChangeTextCounterSlimeDeath;

    //animator in reference a TextMeshPro
    public Animator AnimateText;
    public Animator SlimeKilledCountAnimator;

    // Start is called before the first frame update
    void Start()
    {
        SlimeKilled= 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (DeathSlimeReference.Death == true)
        {
            SlimeKilled++;
            ShowSlimeKilled(SlimeKilled);
            DeathSlimeReference.Death = false;
        }
        if (DeathSlimeReference2.Death == true)
        {
            SlimeKilled++;
            ShowSlimeKilled(SlimeKilled);
            DeathSlimeReference2.Death = false;
        }
        if (DeathSlimeReference3.Death == true)
        {
            SlimeKilled++;
            ShowSlimeKilled(SlimeKilled);
            DeathSlimeReference3.Death = false;
        }
        if (DeathSlimeReference4.Death == true)
        {
            SlimeKilled++;
            ShowSlimeKilled(SlimeKilled);
            DeathSlimeReference4.Death = false;
        }
        if (SlimeKilled == 4)
        {
            ChangeTextTime.CambiaIlTesto("Trova la porta GRIGIA");
            AnimateText.SetBool("KeyTaken", true);
        }
        
    }
    private void StopAnimationSlimekilled()
    {
        SlimeKilledCountAnimator.SetBool("IsSlimmeKilled", false);
    }
    private void ShowSlimeKilled(int slimeUccisi)
    {
        slimeUccisi = (slimeUccisi - 4)*-1;
        if(slimeUccisi != 0)
        {
            if(SlimeKilled == 3)
                ChangeTextCounterSlimeDeath.CambiaIlTesto("Manca ancora " + slimeUccisi + " slime da uccidere");//cambio testo nel TextMeshPro per uno slime rimanente
            else
                ChangeTextCounterSlimeDeath.CambiaIlTesto("Mancano ancora " + slimeUccisi + " slime da uccidere");//cambio testo nel TextMeshPro per più di uno slime rimanente
            SlimeKilledCountAnimator.SetBool("IsSlimmeKilled", true);
            Invoke("StopAnimationSlimekilled", 3f);
        } 
    }
}
