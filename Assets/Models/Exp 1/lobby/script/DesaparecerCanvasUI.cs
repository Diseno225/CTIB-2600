using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DesaparecerCanvasUI : MonoBehaviour
{
    public GameObject canvasA;
   

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hand")) // Asegúrate de que los dedos tengan este tag
        {
            SwitchCanvas();
        }
    }

    void SwitchCanvas()
    {
        if (canvasA != null) canvasA.SetActive(false);
        
    }
}