using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class SceneChanger4 : MonoBehaviour
{
    public string sceneName = "CARGA2";

    private bool isChangingScene = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hand") && !isChangingScene)
        {
            StartCoroutine(LoadScene());
        }
    }

    private IEnumerator LoadScene()
    {
        isChangingScene = true;

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }
}
