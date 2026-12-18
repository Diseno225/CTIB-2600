using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimEstrella : MonoBehaviour
{
    public float tiempo_start;
    public float tiempo_end;

    public Animator animator; // Asigna el Animator desde el inspector
    public Renderer estrellaRenderer;
    private bool animacionLanzada = false;

    void Start()
    {
        if (estrellaRenderer != null)
            estrellaRenderer.enabled = false; // Oculta visualmente la estrella al inicio
    }

    void Update()
    {
        tiempo_start += Time.deltaTime;

        if (tiempo_start >= tiempo_end && !animacionLanzada)
        {
            animacionLanzada = true;
            animator.SetTrigger("IniciarAnimacion");
        }
    }
    // 🔹 Evento al inicio de la animación
    public void MostrarEstrella()
    {
        if (estrellaRenderer != null)
            estrellaRenderer.enabled = true;
    }

    // 🔹 Evento al final de la animación
    public void OcultarEstrella()
    {
        if (estrellaRenderer != null)
            estrellaRenderer.enabled = false;
    }
}

