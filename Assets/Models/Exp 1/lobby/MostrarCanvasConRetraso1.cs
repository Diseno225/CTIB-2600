using System.Collections;
using UnityEngine;

public class MostrarCanvasConRetraso1 : MonoBehaviour
{
    public Canvas canvas;
    public float tiempoDeEspera = 4f;
    public bool activarAutomaticamente = true; // ✅ Nuevo control

    void Start()
    {
        if (canvas != null && activarAutomaticamente)
        {
            canvas.gameObject.SetActive(false);
            StartCoroutine(MostrarCanvasConDelay());
        }
    }

    IEnumerator MostrarCanvasConDelay()
    {
        yield return new WaitForSeconds(tiempoDeEspera);
        canvas.gameObject.SetActive(true);
    }
}

