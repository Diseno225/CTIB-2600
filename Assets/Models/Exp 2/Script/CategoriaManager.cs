using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CategoriaManager : MonoBehaviour
{
    [Header("Grupo de esferas")]
    public GameObject grupo1; // Grupo único

    [Header("Canvas Final")]
    public GameObject canvasFinal;

    // ✅ Solo hay 2 categorías (una esfera por cada una)
    private HashSet<string> categoriasGrupo = new HashSet<string> { "A", "B" };

    private HashSet<string> categoriasUsadas = new HashSet<string>();
    private bool canvasMostrado = false;

    public void RegistrarCategoria(string categoria)
    {
        if (categoriasGrupo.Contains(categoria))
        {
            if (!categoriasUsadas.Contains(categoria))
            {
                categoriasUsadas.Add(categoria);
                Debug.Log("✅ Registrada categoría: " + categoria);
            }

            // 👉 Cuando se colocan ambas categorías (2), mostrar el canvas final
            if (categoriasUsadas.Count >= categoriasGrupo.Count && !canvasMostrado)
            {
                if (grupo1 != null) grupo1.SetActive(false);
                if (canvasFinal != null) canvasFinal.SetActive(true);
                canvasMostrado = true;
                Debug.Log("🎉 Canvas final activado.");
            }
        }
        else
        {
            Debug.LogWarning("⚠ La categoría '" + categoria + "' no pertenece al grupo configurado.");
        }
    }
}

