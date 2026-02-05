using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FunzioneRichiamataPerPlayerLife : MonoBehaviour
{
    public PlayerLife ScriptReference;
    public Animator anim;

    //richiamato dallanimazione scena morte
    public void StopTime()
    {
        Time.timeScale = .5f;
    }
    //reference nello script Player Life
    public void PlayerGoSpawn()
    {
        ScriptReference.ReturnToSpawn();
        //ScriptReference.isDeath = false;
    }
    //richiamato dallanimazione scena morte
    public void SetTimePresent()
    {
        Time.timeScale = 1f;
        anim.SetBool("IsDeath", false);
    }
}
