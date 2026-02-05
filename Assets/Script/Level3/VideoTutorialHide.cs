using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VideoTutorialHide : MonoBehaviour
{
    public GameObject videoPlayer;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.F))
        {
            Time.timeScale = 1f;
            videoPlayer.SetActive(false);
        }
    }
}
