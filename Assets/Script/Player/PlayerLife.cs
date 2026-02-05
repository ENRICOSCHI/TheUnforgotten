using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerLife : MonoBehaviour
{
    [SerializeField]
    private Animator animSiparioMorte; //per attivare l'animazione del sipario

    [Header("Vita giocatore e Vita nel reset dopo la morte")]
    public int HP;
    [SerializeField]
    private int HPreset;

    //sprite cuori
    [Header("Sprite Reference")]
    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;

    //bool che viene usato nel PlayerMovement
    [Header("Bool Reference for PlayerMovement")]
    public bool isDeath;

    [Header("SpawnPoint")]
    public Transform spawnPoint; // Trascina qui il punto di spawn del personaggio

    // Update is called once per frame
    void Update()
    {
        if (HP <= 0)
        {
            isDeath = true;
            transform.rotation = Quaternion.Euler(0f, 0f, 0f); // Imposta la rotazione Z a 0
            animSiparioMorte.SetBool("IsDeath", true);
            HP = 999999999;//solo per farlo rispawnare con cuori full altrimenti le animazioni sono troppo veloci e il personaggio muore ancor prima di comparire
        }

        if (HP> HPreset)
        {
            HP= HPreset;
        }
        for(int i = 0; i < hearts.Length; i++)
        {
            if (i < HP)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
            if (i < HPreset)
            {
                hearts[i].enabled = true;
            }
            else
            {
                hearts[i].enabled = false;
            }
        }
    }
    public void ReturnToSpawn()
    {
        transform.position = spawnPoint.position;//ritorna allo spawn
        transform.rotation = Quaternion.Euler(0f, 0f, 0f); // Imposta la rotazione Z a 0
        HP = HPreset; //reset hp
        isDeath = false;
    }
}
