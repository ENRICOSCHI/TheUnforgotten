using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;


public class EnemySaveDataSlime : MonoBehaviour
{
    public List<GameObject> enemiesToTrack; // Lista dei GameObject da tracciare

    public void Salva()
    {
        // Controllo se gli enemy hanno isDead = true
        foreach (GameObject enemy in enemiesToTrack)
        {
            EnemyMoveSlime enemyScript = enemy.GetComponent<EnemyMoveSlime>();
            if (enemyScript != null && enemyScript.isDead)
            {
                // Salvo l'informazione nel PlayerPrefs usando il nome univoco dell'enemy come chiave
                PlayerPrefs.SetInt(enemy.name, 1); // 1 indica che l'enemy è morto
                PlayerPrefs.Save();
                Debug.Log("Nemico Salvato");
                // Distruggo l'enemy dalla scena
                //Destroy(enemy);
            }
        }
    }

    public void LoadEnemiesSlime()
    {
        Debug.Log("nemico slime caricato");
        // Carico i nemici salvati nel PlayerPrefs
        foreach (GameObject enemy in enemiesToTrack)
        {
            int isEnemyDead = PlayerPrefs.GetInt(enemy.name, 0); // 0 se l'enemy non è stato segnato come morto
            EnemyMoveSlime enemyScript = enemy.GetComponent<EnemyMoveSlime>();
            if (isEnemyDead == 1)
            {
                // Se l'enemy è stato segnato come morto, lo distruggo dalla scena
                enemyScript.isDead = true;
            }
            else
            {
                enemyScript.isDead = false;
            }
        }
    }
}
