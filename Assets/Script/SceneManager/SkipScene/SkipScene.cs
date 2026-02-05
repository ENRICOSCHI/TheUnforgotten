using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SkipScene : MonoBehaviour
{
    public string nextSceneName = "NomeDellaProssimaScena";

    public Animator animSkipSceneText;

    private int count = 0;
    void Update()
    {
        if (Input.anyKeyDown && count == 0)
        {
            animSkipSceneText.SetBool("Show", true);
            count = 1;
        }
        else if(Input.GetKeyDown(KeyCode.Space) && count == 1)
            SceneManager.LoadScene(nextSceneName);
    }
 
}
