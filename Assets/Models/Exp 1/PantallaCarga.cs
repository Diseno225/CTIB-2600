using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class PantallaCarga : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string nextSceneName = "MainExperienceScene"; // Cambia por el nombre de tu escena final
    public float delay = 5f;

    void Start()
    {
        videoPlayer.Play();                   // Reproduce el video
        Invoke("CargarEscena", delay);        // Espera X segundos y cambia de escena
    }

    void CargarEscena()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}