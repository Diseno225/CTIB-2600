using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Grupo único de esferas")]
    public GameObject grupo1; // Grupo de esferas (todas las categorías)

    [Header("Canvas Final")]
    public GameObject canvasFinal; // Canvas que aparece al completar ambas categorías

    private int esferasAsignadas = 0;
    public int totalEsferas = 2; // ✅ Solo 2 categorías

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        if (grupo1 != null) grupo1.SetActive(true);
        if (canvasFinal != null) canvasFinal.SetActive(false);
    }

    public void RegistrarEsfera()
    {
        esferasAsignadas++;
        Debug.Log("✅ Esferas asignadas: " + esferasAsignadas);

        if (esferasAsignadas >= totalEsferas)
        {
            Debug.Log("🎉 Todas las categorías completadas. Mostrando canvas final...");
            if (grupo1 != null) grupo1.SetActive(false);
            if (canvasFinal != null) canvasFinal.SetActive(true);
        }
    }
}
