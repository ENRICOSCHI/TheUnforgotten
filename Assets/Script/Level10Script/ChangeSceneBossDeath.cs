using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeSceneBossDeath : MonoBehaviour
{
    public EnemyLife LifeScriptReference;
    public string nextSceneName = "";
    // Update is called once per frame
    void Update()
    {
        if(LifeScriptReference.life == 0)
        {
            LoadNextScene();
        }
    }
    void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}
