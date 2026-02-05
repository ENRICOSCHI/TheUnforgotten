using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneScritp : MonoBehaviour
{
    public string nextSceneName = "";
    void LoadNextScene()
    {
        SceneManager.LoadSceneAsync(nextSceneName);
    }
}
