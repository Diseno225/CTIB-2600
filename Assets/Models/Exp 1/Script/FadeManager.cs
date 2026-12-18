using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FadeManager : MonoBehaviour
{
    public Image fadeInImage;  // Imagen negra para fade-in
    public Image fadeOutImage; // Imagen blanca para fade-out

    public float fadeInDuration = 1f;
    public float fadeOutDuration = 2f;
    public float tiempo_end = 5f;

    private bool isFadingOut = false;
    private float tiempo_start = 0f;
    private bool isFadeInDone = false;

    void Start()
    {
        // Comenzar con fadeInImage totalmente opaca (negro)
        if (fadeInImage != null)
        {
            Color c = fadeInImage.color;
            c.a = 1f;
            fadeInImage.color = c;
        }

        // fadeOutImage empieza invisible (blanco alpha 0)
        if (fadeOutImage != null)
        {
            Color c = fadeOutImage.color;
            c.a = 0f;
            fadeOutImage.color = c;
        }

        StartCoroutine(FadeIn());
    }

    void Update()
    {
        if (!isFadeInDone) return;

        tiempo_start += Time.deltaTime;

        if (tiempo_start >= tiempo_end && !isFadingOut)
        {
            StartCoroutine(FadeOutAndLoadScene("SceneLoader")); // Cambia "INTRO" por tu escena
            isFadingOut = true;
        }
    }

    IEnumerator FadeIn()
    {
        float timer = 0f;
        Color color = fadeInImage.color;

        while (timer < fadeInDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / fadeInDuration);
            // Suavizado (smoothstep) fade-in negro (opaco a transparente)
            color.a = 1f - (t * t * (3f - 2f * t));
            fadeInImage.color = color;
            yield return null;
        }

        color.a = 0f;
        fadeInImage.color = color;
        isFadeInDone = true;
    }

    IEnumerator FadeOutAndLoadScene(string sceneName)
    {
        // Comenzar fade blanco
        float timer = 0f;
        Color color = fadeOutImage.color;

        // Empieza carga asíncrona pero no activa aún
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;

        // Fade blanco suave
        while (timer < fadeOutDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / fadeOutDuration);
            color.a = t * t * (3f - 2f * t);  // Smoothstep
            fadeOutImage.color = color;
            yield return null;
        }

        // Esperar un poco después del fade
        yield return new WaitForSeconds(0.2f);

        // Ahora sí, permitir que la escena se active
        asyncLoad.allowSceneActivation = true;

        // Esperar a que la escena finalice activación (por si tarda más)
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }
}