using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ValidarObjetosEnSockets : MonoBehaviour
{
    [Header("Sockets donde van los objetos")]
    public XRSocketInteractor socket1;
    public XRSocketInteractor socket2;
    public XRSocketInteractor socket3;

    [Header("Canvas que aparecerá al completar los 3 sockets")]
    public GameObject canvasReflexion;

    private bool objeto1Colocado = false;
    private bool objeto2Colocado = false;
    private bool objeto3Colocado = false;

    private void Start()
    {
        // Ocultamos el canvas al inicio
        if (canvasReflexion != null)
            canvasReflexion.SetActive(false);

        // Suscribimos los eventos para detectar cuando un objeto entra o sale
        socket1.selectEntered.AddListener(OnSocket1Enter);
        socket2.selectEntered.AddListener(OnSocket2Enter);
        socket3.selectEntered.AddListener(OnSocket3Enter);

        socket1.selectExited.AddListener(OnSocket1Exit);
        socket2.selectExited.AddListener(OnSocket2Exit);
        socket3.selectExited.AddListener(OnSocket3Exit);
    }

    private void OnDestroy()
    {
        // Desuscribimos los eventos para evitar errores si se destruye el objeto
        socket1.selectEntered.RemoveListener(OnSocket1Enter);
        socket2.selectEntered.RemoveListener(OnSocket2Enter);
        socket3.selectEntered.RemoveListener(OnSocket3Enter);

        socket1.selectExited.RemoveListener(OnSocket1Exit);
        socket2.selectExited.RemoveListener(OnSocket2Exit);
        socket3.selectExited.RemoveListener(OnSocket3Exit);
    }

    private void OnSocket1Enter(SelectEnterEventArgs args)
    {
        objeto1Colocado = true;
        VerificarObjetos();
    }

    private void OnSocket2Enter(SelectEnterEventArgs args)
    {
        objeto2Colocado = true;
        VerificarObjetos();
    }

    private void OnSocket3Enter(SelectEnterEventArgs args)
    {
        objeto3Colocado = true;
        VerificarObjetos();
    }

    private void OnSocket1Exit(SelectExitEventArgs args)
    {
        objeto1Colocado = false;
        VerificarObjetos();
    }

    private void OnSocket2Exit(SelectExitEventArgs args)
    {
        objeto2Colocado = false;
        VerificarObjetos();
    }

    private void OnSocket3Exit(SelectExitEventArgs args)
    {
        objeto3Colocado = false;
        VerificarObjetos();
    }

    private void VerificarObjetos()
    {
        // Si los 3 sockets tienen objetos colocados, mostramos el canvas
        if (objeto1Colocado && objeto2Colocado && objeto3Colocado)
        {
            if (canvasReflexion != null && !canvasReflexion.activeSelf)
            {
                canvasReflexion.SetActive(true);
                Debug.Log("¡Los 3 objetos están en su lugar! Mostrando el Canvas.");
            }
        }
        else
        {
            // Si falta alguno, ocultamos el canvas (opcional)
            if (canvasReflexion != null && canvasReflexion.activeSelf)
                canvasReflexion.SetActive(false);
        }
    }
}
