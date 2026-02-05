using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyLife : MonoBehaviour
{
    //indica la vita del bot (il numero varia a seconda del nemico)
    public int life;

    //Variabile che indica i danni 
    public bool damage;

    //script reference
    public FightZoneBack FightZoneBackRefence;
    public FightZoneFront FightZoneFrontReference;
    void Update()
    {
        //se il tasto d'attacco (E) è premuto
        if (Input.GetKeyDown(KeyCode.E))
        {
            //se è presente il personaggio nella tua zona allora ricevi danno
            if (FightZoneFrontReference.IsFront)
            {
                life--;
                damage = true;
            }
            else if (FightZoneBackRefence.IsBack)
            {
                life--;
                damage = true;
            }
        }
    }

    void RitornaDamageFalse()
    {
        damage = false;
    }
}
