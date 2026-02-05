using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject PanelMenu;
    // Start is called before the first frame update
    void Start()
    {
        PanelMenu.SetActive(false);
    }
    int i = 0;
    // Update is called once per frame
    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Escape) && i ==0)
        {
            PanelMenu.SetActive(true);
            Time.timeScale = 0f;
            i = 1;
        } else if (Input.GetKeyDown(KeyCode.Escape) && i == 1)
        {
            PanelMenu.SetActive(false);
            Time.timeScale = 1f;
            i = 0;
        }
    }

    public void Salva()
    {
        //implementa il salva in futuro
    }

    public void TornaAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("HomeMenu");
    }

    public void Esci()
    {
        Application.Quit();
    }
}
