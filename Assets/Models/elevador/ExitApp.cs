using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitApp : MonoBehaviour
{
    // Llama esta función cuando quieras cerrar la aplicación
    public void CloseApplication()
    {
        Application.Quit();

        // Para asegurarte de que funcione en el editor de Unity (solo para pruebas)
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
    void Start()
    {
        // Cierra la app después de 10 segundos
        Invoke("CloseApplication", 30f);
    }

}
