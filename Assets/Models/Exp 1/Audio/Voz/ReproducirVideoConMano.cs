using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections;

public class ReproducirVideoConMano : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public float delaySegundos = 2f;

    private XRGrabInteractable grabInteractable;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();

        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnSelectEntered);
            grabInteractable.selectExited.AddListener(OnSelectExited);
        }
        else
        {
            Debug.LogError("⚠️ XRGrabInteractable no encontrado.");
        }
    }

    private void OnDestroy()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnSelectEntered);
            grabInteractable.selectExited.RemoveListener(OnSelectExited);
        }
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        Debug.Log("✅ Objeto agarrado.");
        StartCoroutine(IniciarVideoConRetraso());
    }

    private void OnSelectExited(SelectExitEventArgs args)
    {
        if (videoPlayer != null)
        {
            videoPlayer.Stop();
            videoPlayer.frame = 0;
            Debug.Log("⏹️ Video reiniciado al soltar.");
        }
    }

    private IEnumerator IniciarVideoConRetraso()
    {
        yield return new WaitForSeconds(delaySegundos);

        if (videoPlayer != null)
        {
            videoPlayer.Play();
            Debug.Log("🎬 Video reproducido.");
        }
    }
}