using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Esfera : MonoBehaviour
{
    private XRGrabInteractable grabInteractable;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.selectExited.AddListener(OnSoltar);
    }

    private void OnSoltar(SelectExitEventArgs args)
    {
        // Revisar si está cerca del avatar (usa un tag o zona especial)
        Collider[] hits = Physics.OverlapSphere(transform.position, 0.2f);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Avatar"))
            {
                // Se soltó cerca del avatar → se considera "asignada"
                GameManager.instance.RegistrarEsfera();
                Destroy(gameObject);
                break;
            }
        }
    }
}