using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoDestruir : MonoBehaviour
{
    [Tooltip("Tiempo en segundos antes de que el objeto se destruya")]
    public float tiempoDeVida = 5f; // Puedes cambiar este valor desde el Inspector

    void Start()
    {
        // Espera 'tiempoDeVida' segundos y luego destruye el objeto
        Destroy(gameObject, tiempoDeVida);
    }
}

