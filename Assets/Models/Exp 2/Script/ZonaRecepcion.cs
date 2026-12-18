using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZonaRecepcion : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Esfera"))
        {
            Debug.Log("Esfera entregada al avatar: " + other.name);

            Destroy(other.gameObject); // Destruye la esfera
            FindObjectOfType<GameManager>().RegistrarEsfera(); // Avisa al GameManager
        }
    }
}
