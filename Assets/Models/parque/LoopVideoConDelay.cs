using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class LoopVideoConDelay : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public float delayEntreLoops = 4f; // Tiempo de espera entre loops (en segundos)

    void Start()
    {
        if (videoPlayer == null)
        {
            videoPlayer = GetComponent<VideoPlayer>();
        }

        videoPlayer.isLooping = false; // Desactiva el loop automático
        videoPlayer.loopPointReached += OnVideoFinished; // Evento cuando termina el video
        videoPlayer.Play();
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        StartCoroutine(ReiniciarVideoConDelay());
    }

    IEnumerator ReiniciarVideoConDelay()
    {
        yield return new WaitForSeconds(delayEntreLoops);
        videoPlayer.Play();
    }
}

