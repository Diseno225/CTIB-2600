using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FadeManager7 : MonoBehaviour
{
    public Image fadeInImage;  // Imagen negra para fade-in

    public float fadeInDuration = 1f;

    void Start()
    {
        // Comenzar con fadeInImage totalmente opaca (negro)
        if (fadeInImage != null)
        {
            Color c = fadeInImage.color;
            c.a = 1f;
            fadeInImage.color = c;
        }

        StartCoroutine(FadeIn());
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
    }
}