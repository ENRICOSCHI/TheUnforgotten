using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveEvent : MonoBehaviour
{

    [SerializeField] private GameObject Evento;
    // Start is called before the first frame update
    void Awake()
    {
        if(PlayerPrefs.HasKey(Evento.name) && PlayerPrefs.GetInt(Evento.name, 0)==1)
        {
            Destroy(Evento);
        }
    }

    public void Salva()
    {
        if(Evento != null)
        {
            PlayerPrefs.SetInt(Evento.name, 1);
            PlayerPrefs.Save();
        }  
    }
}
