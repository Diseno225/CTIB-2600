using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;



public class MostrarVideoConRetraso : MonoBehaviour
{
    public float tiempoAntesDeMostrar = 2f;

    [Header("Referencia al VideoPlayer externo")]
    public VideoPlayer videoPlayer; // ← Asignar desde el Inspector

    private Renderer quadRenderer;

    void Start()
    {
        quadRenderer = GetComponent<Renderer>();

        if (videoPlayer == null || quadRenderer == null)
        {
            Debug.LogError("❌ Falta referencia al VideoPlayer o Renderer.");
            return;
        }

        // Asegurarse que el VideoPlayer esté bien configurado
        videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;

        // Ocultar el quad visualmente
        quadRenderer.enabled = false;

        // Esperar el tiempo definido antes de mostrar
        Invoke(nameof(MostrarYReproducir), tiempoAntesDeMostrar);
    }

    void MostrarYReproducir()
    {
        quadRenderer.enabled = true;
        videoPlayer.Play();

        videoPlayer.loopPointReached += OnVideoFinished;
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        quadRenderer.enabled = false;
    }
}


