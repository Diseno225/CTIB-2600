using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MostrarObjetoConRetraso : MonoBehaviour
{
    public GameObject objetoAMostrar; // Asigna el objeto que quieres mostrar
    public float tiempoDeEspera = 5f; // Tiempo en segundos antes de mostrarlo

    void Start()
    {
        if (objetoAMostrar != null)
        {
            objetoAMostrar.SetActive(false); // Lo ocultamos al inicio
            StartCoroutine(MostrarConRetraso());
        }
    }

    IEnumerator MostrarConRetraso()
    {
        yield return new WaitForSeconds(tiempoDeEspera);
        objetoAMostrar.SetActive(true); // Lo activamos después del tiempo
    }
}