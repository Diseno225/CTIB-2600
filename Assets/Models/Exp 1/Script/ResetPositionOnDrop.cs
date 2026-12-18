using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(XRGrabInteractable))]
[RequireComponent(typeof(Rigidbody))]
public class ResetPositionOnDrop : MonoBehaviour
{
    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private XRGrabInteractable grabInteractable;
    private Coroutine returnRoutine;

    [Header("Animación de retorno")]
    public float returnDuration = 0.5f;
    public AnimationCurve returnCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Audio")]
    public AudioClip snapSound;
    public AudioSource audioSource;

    [Header("Auto-return por distancia")]
    public float maxDistance = 0.5f; // Distancia máxima permitida antes de regresar
    public float checkInterval = 0.2f; // Frecuencia de chequeo

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        initialPosition = transform.position;
        initialRotation = transform.rotation;

        grabInteractable.selectExited.AddListener(OnReleased);
        grabInteractable.selectEntered.AddListener(OnSnapped);

        StartCoroutine(CheckDistanceRoutine());
    }

    void OnReleased(SelectExitEventArgs args)
    {
        if (!gameObject.activeInHierarchy)
            return;

        if (returnRoutine != null)
            StopCoroutine(returnRoutine);

        returnRoutine = StartCoroutine(ResetIfNotInSocket());
    }

    void OnSnapped(SelectEnterEventArgs args)
    {
        if (args.interactorObject is XRSocketInteractor)
        {
            if (audioSource != null && snapSound != null)
            {
                audioSource.PlayOneShot(snapSound);
            }
        }
    }

    IEnumerator ResetIfNotInSocket()
    {
        yield return null;

        if (transform.parent == null || !transform.parent.TryGetComponent<XRSocketInteractor>(out _))
        {
            Rigidbody rb = GetComponent<Rigidbody>();
            rb.isKinematic = true;

            Vector3 startPos = transform.position;
            Quaternion startRot = transform.rotation;

            float elapsed = 0f;

            while (elapsed < returnDuration)
            {
                float t = returnCurve.Evaluate(elapsed / returnDuration);
                transform.position = Vector3.Lerp(startPos, initialPosition, t);
                transform.rotation = Quaternion.Slerp(startRot, initialRotation, t);
                elapsed += Time.deltaTime;
                yield return null;
            }

            transform.position = initialPosition;
            transform.rotation = initialRotation;

            rb.isKinematic = false;
        }

        returnRoutine = null;
    }

    IEnumerator CheckDistanceRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(checkInterval);

            if (!grabInteractable.isSelected && (transform.parent == null || !transform.parent.TryGetComponent<XRSocketInteractor>(out _)))
            {
                float distance = Vector3.Distance(transform.position, initialPosition);
                if (distance > maxDistance)
                {
                    if (returnRoutine != null)
                        StopCoroutine(returnRoutine);

                    returnRoutine = StartCoroutine(ResetIfNotInSocket());
                }
            }
        }
    }
}