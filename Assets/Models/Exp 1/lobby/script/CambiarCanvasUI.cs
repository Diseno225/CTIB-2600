using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CambiarCanvasUI : MonoBehaviour
{
    public GameObject canvasA;
    public GameObject canvasB;
    public AudioSource audioSource; // Arrastra aquí tu AudioSource con el audio que quieres reproducir

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hand")) // Asegúrate de que los dedos tengan este tag
        {
            SwitchCanvas();
        }
    }

    void SwitchCanvas()
    {
        if (canvasA != null) canvasA.SetActive(false);
        if (canvasB != null)
        {
            canvasB.SetActive(true);

            if (audioSource != null)
            {
                Invoke("PlayAudio", 2f); // Reproduce el audio después de 2 segundos
            }
            else
            {
                Debug.LogWarning("No se ha asignado un AudioSource en CambiarCanvasUI.");
            }
        }
    }

    void PlayAudio()
    {
        audioSource.Play();
    }
}