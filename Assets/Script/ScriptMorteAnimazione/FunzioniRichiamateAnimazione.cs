using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FunzioniRichiamateAnimazione : MonoBehaviour
{
    public TrapTrigger ScriptReference;
    public Animator anim;

    //richiamato dallanimazione scena morte
    public void StopTime()
    {
        Time.timeScale = .5f;
        
    }
    //reference nello script Trap trigger
    public void PlayerGoSpawn()
    {
        ScriptReference.ReturnToSpawn();
    }
    //richiamato dallanimazione scena morte
    public void SetTimePresent()
    {
        Time.timeScale = 1f;     
        anim.SetBool("IsDeath", false);
        ScriptReference.IsBackToCheckPoint = true;
    }
}
