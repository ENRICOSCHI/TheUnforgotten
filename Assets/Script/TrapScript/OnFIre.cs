using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnFIre : MonoBehaviour
{
    [SerializeField]
    GameObject oggettoFuoco;
    public void ON_Fire()
    {
        oggettoFuoco.SetActive(true);
    }

    public void OFF_Fire()
    {
        oggettoFuoco.SetActive(false);
    }
}
