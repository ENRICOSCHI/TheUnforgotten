using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneData : MonoBehaviour
{
    public Button buttonCarica;
    public GameObject menu;
    private string sceneName;
    void Start()
    {
        menu.SetActive(true);
        sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        buttonCarica.interactable = false;
        if (PlayerPrefs.HasKey("Scena"))
            buttonCarica.interactable = true;
    }
    public void SaveScene()//viene richiamata dal menu
    {
        PlayerPrefs.SetString("Scena", sceneName);
        Debug.Log("Scena salvata");
    }

    public void LoadScene()//richiamato nel menuHome
    {
        // Controlla se esistono le coordinate salvate per la scena attuale
        if (PlayerPrefs.HasKey("Scena"))
        {
            menu.SetActive(false);
            SceneManager.LoadSceneAsync(PlayerPrefs.GetString("Scena"));
            Debug.Log("Scena caricata");
        }
        else
        {
            buttonCarica.interactable = false;
        }
    }
}
