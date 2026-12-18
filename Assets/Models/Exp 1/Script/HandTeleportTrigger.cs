using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HandTeleportTrigger : MonoBehaviour
{
    public string targetSceneName = "NombreDeLaEscena";

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("LeftHand") || other.CompareTag("RightHand"))
        {
            triggered = true;
            Debug.Log("Mano detectada. Iniciando fade...");
            SceneFadeController fadeController = FindObjectOfType<SceneFadeController>();
            if (fadeController != null)
            {
                fadeController.FadeToScene(targetSceneName);
            }
            else
            {
                Debug.LogWarning("No se encontró SceneFadeController en la escena.");
            }
        }
    }
}