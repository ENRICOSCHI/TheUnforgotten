using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorAnimationScript : MonoBehaviour
{
    public Animator DoorAnimation;
    public GameObject door;
    public GameObject ScrittaF;
    public Animator ScrittaErrore;
    public SlimeCounter SlimeCounterReference;
    public Transform playerTransform;

    private int count = 0;

    void Start()
    {
        //ScrittaErrore.SetBool("KeyTaken", false);
        ScrittaF.SetActive(false);
    }
    void Update()
    {
        float distanceToDoor = Vector2.Distance(playerTransform.position, door.transform.position);
        float thresholdDistance = .60f;
        if (distanceToDoor <= thresholdDistance)
        {
            if (count == 0 && count!=2)
                ScrittaF.SetActive(true);
            if (Input.GetKeyDown(KeyCode.F) && SlimeCounterReference.SlimeKilled < 4) //se non soddisfa i requisiti
            {
                count = 1;
                if (count == 1)
                {
                    ScrittaF.SetActive(false);
                    ScrittaErrore.SetBool("KeyTaken",true);
                }
            }
            else if(Input.GetKeyDown(KeyCode.F) && SlimeCounterReference.SlimeKilled == 4)
            {
                ScrittaF.SetActive(false);
                DoorAnimation.SetBool("AllSlimeKilled", true);
                count = 2;
            }
        }
        else//se soddisfa i requisiti
        {
            if(count == 1)
                ScrittaErrore.SetBool("KeyTaken", false);
            ScrittaF.SetActive(false);
            if (count != 2)
            count = 0;
           
        }
    }
    void HideDoor()
    {
        door.SetActive(false);
    }
}
