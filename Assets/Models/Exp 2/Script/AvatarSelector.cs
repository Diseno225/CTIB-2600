using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AvatarSelector : MonoBehaviour
{
    public GameObject canvasSeleccion;
    public GameObject avatarFemenino;
    public GameObject avatarMasculino;

   
    

    public void SeleccionarFemenino()
    {
        avatarFemenino.SetActive(true);
       

        avatarMasculino.SetActive(false);
        

        canvasSeleccion.SetActive(false);
    }

    public void SeleccionarMasculino()
    {
        avatarMasculino.SetActive(true);
        

        avatarFemenino.SetActive(false);
        

        canvasSeleccion.SetActive(false);
    }
}