using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AccelleraCrediti : MonoBehaviour
{
    int i = 0;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)&& i==0 || Input.GetKeyDown(KeyCode.Escape) && i == 0)
        {
            Time.timeScale = 5f;
            i = 1;
        }else if (Input.GetKeyDown(KeyCode.Space) && i == 1 || Input.GetKeyDown(KeyCode.Escape) && i == 1)
        {
            Time.timeScale = 1f;
            i = 0;
        }
      
    }
}
