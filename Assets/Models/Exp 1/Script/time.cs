using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class time : MonoBehaviour
{
    public float tiempo_start = 0f;
    public float tiempo_end = 5f; // Tiempo antes del fade-out
    public Image fadeImage;
    public float fadeDuration = 2f;

    private bool isFadingOut = false;
    private bool isFadeInDone = false;

    void Start()
    {
        if (fadeImage != null)
        {
            // Comienza con pantalla completamente negra
            Color c = fadeImage.color;
            c.a = 1f;
            fadeImage.color = c;

            // Inicia el fade-in
            StartCoroutine(FadeIn());
        }
    }

    void Update()
    {
        if (!isFadeInDone) return;

        tiempo_start += Time.deltaTime;

        if (tiempo_start >= tiempo_end && !isFadingOut)
        {
            StartCoroutine(FadeOutAndLoadScene("INTRO"));
            isFadingOut = true;
        }
    }

    IEnumerator FadeIn()
    {
        float timer = 0f;
        Color color = fadeImage.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / fadeDuration);
            color.a = 1f - (t * t * (3f - 2f * t)); // Suavizado invertido
            fadeImage.color = color;
            yield return null;
        }

        color.a = 0f;
        fadeImage.color = color;

        isFadeInDone = true; // Permite iniciar el conteo de tiempo
    }

    IEnumerator FadeOutAndLoadScene(string sceneName)
    {
        float timer = 0f;
        Color color = fadeImage.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / fadeDuration);
            color.a = t * t * (3f - 2f * t); // Suavizado
            fadeImage.color = color;
            yield return null;
        }

        SceneManager.LoadScene(sceneName);
    }
}