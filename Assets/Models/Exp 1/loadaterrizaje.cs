using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class loadaterrizaje: MonoBehaviour
{
    public Image fadeImage; // Imagen blanca
    public string nextSceneName = "ATERRIZAJE"; // Escena final

    public float waitBeforeLoading = 0.5f; // Espera en blanco
    public float fadeDuration = 1f;

    void Start()
    {
        // Asegúrate de que la imagen empieza opaca
        Color c = fadeImage.color;
        c.a = 1f;
        fadeImage.color = c;

        StartCoroutine(LoadSceneAsync());
    }

    IEnumerator LoadSceneAsync()
    {
        yield return new WaitForSeconds(waitBeforeLoading);

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(nextSceneName);
        asyncLoad.allowSceneActivation = false;

        // Espera a que la escena cargue (hasta el 90%)
        while (asyncLoad.progress < 0.9f)
        {
            yield return null;
        }

        // Pequeño delay extra opcional
        yield return new WaitForSeconds(0.2f);

        // Activar la escena
        asyncLoad.allowSceneActivation = true;
    }
}

