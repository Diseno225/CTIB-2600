using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class PlayVideoOnCanvas : MonoBehaviour
{
    [Header("Asigna el VideoPlayer que controla este Canvas")]
    public VideoPlayer videoPlayer;

    private void OnEnable()
    {
        if (videoPlayer != null)
        {
            videoPlayer.frame = 0; // Reinicia desde el inicio
            videoPlayer.Play();
            Debug.Log("Video iniciado automáticamente al activar el Canvas.");
        }
        else
        {
            Debug.LogWarning("No se ha asignado VideoPlayer en PlayVideoOnCanvasEnable de " + gameObject.name);
        }
    }

    private void OnDisable()
    {
        if (videoPlayer != null)
        {
            videoPlayer.Stop();
            Debug.Log("Video detenido al desactivar el Canvas.");
        }
    }
}