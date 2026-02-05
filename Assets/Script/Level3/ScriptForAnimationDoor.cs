using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptForAnimationDoor : MonoBehaviour
{
    public GameObject door;
    public GameObject ScrittaF;
    public GameObject ScrittaErrore;
    public KeyCollection KeyCollectionReference;
    public Transform playerTransform;

    private int count = 0;

    void Start()
    {
        ScrittaErrore.SetActive(false);
        ScrittaF.SetActive(false);
    }
    void Update()
    {
        float distanceToDoor = Vector2.Distance(playerTransform.position, door.transform.position);
        float thresholdDistance = .3f;
       
        if (distanceToDoor <= thresholdDistance)
        {
            if(count==0)
                ScrittaF.SetActive(true);
            if (Input.GetKeyDown(KeyCode.F) && !KeyCollectionReference.IsKeyTaken)
            {
                count = 1;
                if (count == 1)
                {
                    ScrittaF.SetActive(false);
                    ScrittaErrore.SetActive(true);
                }
            }
        }
        else
        {
            ScrittaErrore.SetActive(false);
            ScrittaF.SetActive(false);
            count = 0;
        }
    }
    void HideDoor()
    {
        door.SetActive(false);
    }
}
