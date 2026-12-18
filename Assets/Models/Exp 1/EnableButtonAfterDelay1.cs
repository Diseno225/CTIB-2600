using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnableButtonAfterDelay1 : MonoBehaviour
{
    public Button boton;             // Arrastra aquí tu Button desde el Inspector
    public float tiempoDeEspera = 19f; // Tiempo en segundos antes de que aparezca

    void Start()
    {
        // Asegúrate de que el botón esté desactivado al inicio
        if (boton != null)
        {
            boton.gameObject.SetActive(false);
            StartCoroutine(MostrarBotonConDelay());
        }
        else
        {
            Debug.LogError("No se asignó el Botón.");
        }
    }

    IEnumerator MostrarBotonConDelay()
    {
        yield return new WaitForSeconds(tiempoDeEspera);
        boton.gameObject.SetActive(true);
    }
}