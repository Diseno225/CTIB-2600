using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class MostrarCanvasConRetraso : MonoBehaviour
{
    public Canvas canvas;            // Arrastra aquí tu Canvas desde el Inspector
    public float tiempoDeEspera = 4f; // Tiempo en segundos antes de que aparezca

    void Start()
    {
        // Asegúrate de que el canvas esté desactivado al inicio
        if (canvas != null)
        {
            canvas.gameObject.SetActive(false);
            StartCoroutine(MostrarCanvasConDelay());
        }
        else
        {
            Debug.LogError("No se asignó el Canvas.");
        }
    }

    IEnumerator MostrarCanvasConDelay()
    {
        yield return new WaitForSeconds(tiempoDeEspera);
        canvas.gameObject.SetActive(true);
    }
}
