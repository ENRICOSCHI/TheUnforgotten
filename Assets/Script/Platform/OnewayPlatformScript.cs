using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnewayPlatformScript : MonoBehaviour
{
    private PlatformEffector2D effector;
    //public float waitTime;
    void Start()
    {
        effector = GetComponent<PlatformEffector2D>();
        //waitTime = 0.5f;
    }
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.S))
        {
            //if(waitTime<=0)
            effector.rotationalOffset = 180f;
           /* else
            {
                waitTime -= 0.1f;
            }*/
        }
        else if (Input.GetKeyUp(KeyCode.S) ==false)
        {
            effector.rotationalOffset = 0f;
        }
    }
}
