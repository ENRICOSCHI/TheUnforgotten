using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeleteData : MonoBehaviour
{
    public void DeleteDataFunction()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("Data Eliminata");
    }
}
