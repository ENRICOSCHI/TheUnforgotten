using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PassToScene2 : MonoBehaviour
{
    public string nextSceneName = "NomeDellaProssimaScena";

        public void LoadNextScene()
        {
            SceneManager.LoadScene(nextSceneName);
        }

        public void LoadHomeMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(nextSceneName);
        }

        public void Esci()
        {
            Application.Quit();//lo uso sono nella home
        }
}
