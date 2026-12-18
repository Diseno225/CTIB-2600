using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;

public class SceneChanger2 : MonoBehaviour
{
    public string sceneName = "CARGA3";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hand")) // asegúrate que tu dedo tenga este tag
        {
            ChangeScene();
        }
    }

    void ChangeScene()
    {
        SceneManager.LoadScene("CARGA3");
    }
}
