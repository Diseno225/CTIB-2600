using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Button3DAudioAndDisappear : MonoBehaviour
{
    public AudioClip audioClip; // Asigna el clip de audio en el Inspector
    private AudioSource audioSource;
    public float delayBeforeDestroy = 0.5f; // Tiempo de espera antes de destruir el objeto

    private XRSimpleInteractable interactable;

    void Start()
    {
        // Obtener el componente AudioSource o crear uno si no existe
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Asegurarse de que el AudioClip esté asignado
        if (audioClip == null)
        {
            Debug.LogError("No se ha asignado un AudioClip al script Button3DAudioAndDisappear en el objeto: " + gameObject.name);
        }
        else
        {
            audioSource.clip = audioClip;
        }

        interactable = GetComponent<XRSimpleInteractable>();
        if (interactable == null)
        {
            Debug.LogError("XRSimpleInteractable no encontrado en el objeto: " + gameObject.name);
        }
        else
        {
            // Suscribirse al evento 'selectEntered'
            interactable.selectEntered.AddListener(OnButtonPress);
        }
    }

    public void OnButtonPress(SelectEnterEventArgs args)
    {
        // Reproducir el audio
        if (audioSource != null && audioClip != null)
        {
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("AudioSource o AudioClip no están configurados correctamente en el objeto: " + gameObject.name);
        }

        // Deshabilitar la interacción para evitar múltiples activaciones
        if (interactable != null)
        {
            interactable.enabled = false;
        }

        // Iniciar la corrutina para destruir el objeto después de un retraso
        StartCoroutine(DestroyAfterDelay());
    }

    private IEnumerator DestroyAfterDelay()
    {
        // Esperar el tiempo especificado
        yield return new WaitForSeconds(delayBeforeDestroy);

        // Destruir el objeto
        Destroy(gameObject);
    }

    // Asegurarse de desuscribirse del evento al destruir el objeto
    private void OnDestroy()
    {
        if (interactable != null)
        {
            interactable.selectEntered.RemoveListener(OnButtonPress);
        }
    }
}
