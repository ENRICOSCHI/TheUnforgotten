using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPositionData : MonoBehaviour
{
    //script da dare al personaggio
    private string sceneName; // Nome della scena corrente

    private void Awake()
    {
        sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        LoadPlayerPosition();
    }

    public void SavePlayerPosition()//viene richiamata dal menu
    {
        // Salva la posizione del personaggio come coordinate X e Y
        PlayerPrefs.SetFloat(sceneName + "_PlayerX", transform.position.x);
        PlayerPrefs.SetFloat(sceneName + "_PlayerY", transform.position.y);
        PlayerPrefs.Save();
        Debug.Log("Data player salvato");
    }

    private void LoadPlayerPosition()
    {
        // Controlla se esistono le coordinate salvate per la scena attuale
        if (PlayerPrefs.HasKey(sceneName + "_PlayerX") && PlayerPrefs.HasKey(sceneName + "_PlayerY"))
        {
            float playerX = PlayerPrefs.GetFloat(sceneName + "_PlayerX");
            float playerY = PlayerPrefs.GetFloat(sceneName + "_PlayerY");
            transform.position = new Vector2(playerX, playerY);
            Debug.Log("Data player caricato");
        }
    }
}
