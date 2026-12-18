using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;

public class ExitAppButton : MonoBehaviour
{
    [Tooltip("Etiqueta del objeto que puede activar la salida (ej. HandCollider, InteractionFinger)")]
    public string interactionTag = "Hand"; // <-- ASEGÚRATE DE QUE ESTA ETIQUETA COINCIDA CON LA DE TU MANO/DEDO

    // Se llama cuando otro collider entra en el trigger de este objeto
    void OnTriggerEnter(Collider other)
    {
        // Comprueba si el objeto que entró en el trigger tiene la etiqueta correcta
        if (other.CompareTag(interactionTag))
        {
            Debug.Log($"Objeto con etiqueta '{other.tag}' tocó el objeto de salida. Saliendo de la aplicación...");
            QuitGame();
        }
    }

    // Método para salir de la aplicación
    private void QuitGame()
    {
#if UNITY_EDITOR
            // En el editor de Unity, esto detendrá el modo de juego.
            UnityEditor.EditorApplication.isPlaying = false;
#else
        // En una compilación (Windows, Android VR, etc.), esto cierra la aplicación.
        Application.Quit();
#endif
    }
}