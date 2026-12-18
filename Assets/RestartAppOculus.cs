using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeSceneOnTouch : MonoBehaviour
{
    public string interactionTag = "Hand";   // Tag de la mano
    public string sceneToLoad = "INTRO 1";    // Nombre de la escena que quieres cargar

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(interactionTag))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}


