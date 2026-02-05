using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeSignDeath2 : MonoBehaviour
{
    public EnemyLife LifeSlimeReference;
     public bool Death = false;
    private int count = 0;

    void Start()
    {
        if (LifeSlimeReference.life <= 0 && count == 0)
        {
            Death = true;
            count = 1;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(LifeSlimeReference.life <= 0 && count == 0)
        {
            Death = true;
            count = 1;
        }     
    }
}
