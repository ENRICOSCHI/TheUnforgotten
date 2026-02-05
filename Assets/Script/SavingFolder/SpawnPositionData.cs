using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPositionData : MonoBehaviour
{
    //script da dare allo spawn
    private string sceneName; // Nome della scena corrente

    private void Awake()
    {
        sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        LoadSpawnPosition();
    }

    public void SaveSpawnPosition()//viene richiamata dal menu
    {
        PlayerPrefs.SetFloat(sceneName + "_SpawnX", transform.position.x);
        PlayerPrefs.SetFloat(sceneName + "_SpawnY", transform.position.y);
        PlayerPrefs.Save();
        Debug.Log("Data spawn salvato");
    }

    private void LoadSpawnPosition()
    {
        if (PlayerPrefs.HasKey(sceneName + "_SpawnX") && PlayerPrefs.HasKey(sceneName + "_SpawnY"))
        {
            float spawnX = PlayerPrefs.GetFloat(sceneName + "_SpawnX");
            float spawnY = PlayerPrefs.GetFloat(sceneName + "_SpawnY");
            transform.position = new Vector2(spawnX, spawnY);
            Debug.Log("Data spawn caricato");
        }
    }
}
