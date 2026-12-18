using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;

public class ResetPositionLabOnDrop : MonoBehaviour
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
    public AudioClip grabSound;
    public AudioClip errorSound;
    public AudioSource audioSource;

    [Header("Grupo y UI")]
    public GameObject grupo1;
    public GameObject canvasFinal;

    [Header("Texto de palabra")]
    public TextMeshProUGUI textoPalabra;
    public string palabraAsociada;

    [Header("Material para esferas bloqueadas")]
    public Material grayMaterial;

    [Header("Avatar")]
    public GameObject avatar;
    public Vector3 escalaIncremento = new Vector3(0.1f, 0.1f, 0.1f);

    // Estado de categorías (compartido entre todas las esferas)
    private static HashSet<string> categoriasColocadas = new HashSet<string>();
    private static Dictionary<string, List<GameObject>> esferasPorCategoria = new Dictionary<string, List<GameObject>>();
    private static bool canvasMostrado = false;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        initialPosition = transform.position;
        initialRotation = transform.rotation;

        grabInteractable.selectExited.AddListener(OnReleased);
        grabInteractable.selectEntered.AddListener(OnSnapped);

        string categoria = gameObject.tag;
        if (!esferasPorCategoria.ContainsKey(categoria))
            esferasPorCategoria[categoria] = new List<GameObject>();
        esferasPorCategoria[categoria].Add(gameObject);
    }

    void Start()
    {
        // 🔁 Reiniciar progreso al volver a la escena
        categoriasColocadas.Clear();
        esferasPorCategoria.Clear();
        canvasMostrado = false;

        // Desactivar canvas al inicio
        if (canvasFinal != null)
            canvasFinal.SetActive(false);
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
        if (audioSource != null && grabSound != null)
            audioSource.PlayOneShot(grabSound);

        if (!(args.interactorObject is XRSocketInteractor))
            return;

        string categoria = gameObject.tag;

        // Solo permitir una esfera por categoría
        if (categoriasColocadas.Contains(categoria))
        {
            if (audioSource != null && errorSound != null)
                audioSource.PlayOneShot(errorSound);

            if (returnRoutine != null)
                StopCoroutine(returnRoutine);

            returnRoutine = StartCoroutine(ResetIfNotInSocket());
            return;
        }

        // Registrar categoría colocada
        categoriasColocadas.Add(categoria);

        if (audioSource != null && snapSound != null)
            audioSource.PlayOneShot(snapSound);

        if (textoPalabra != null && !string.IsNullOrEmpty(palabraAsociada))
            textoPalabra.text += palabraAsociada + "\n";

        AumentarTamanioAvatar();

        // Desactivar otras esferas de la misma categoría
        if (esferasPorCategoria.ContainsKey(categoria))
        {
            foreach (GameObject esfera in esferasPorCategoria[categoria])
            {
                if (esfera != gameObject)
                {
                    XRGrabInteractable interactable = esfera.GetComponent<XRGrabInteractable>();
                    if (interactable != null)
                        interactable.enabled = false;

                    Renderer rend = esfera.GetComponentInChildren<Renderer>();
                    if (rend != null && grayMaterial != null)
                        rend.material = grayMaterial;
                }
            }
        }

        // Verificar progreso
        GestionarProgreso();

        Invoke(nameof(DestruirEsfera), 0.2f);
    }

    void AumentarTamanioAvatar()
    {
        if (avatar != null)
        {
            avatar.transform.localScale += escalaIncremento;
        }
    }

    void GestionarProgreso()
    {
        // ✅ Cuando se colocan 2 esferas (una por categoría), mostrar el canvas final
        if (!canvasMostrado && categoriasColocadas.Count >= 2)
        {
            MostrarCanvasFinal();
        }
    }

    void MostrarCanvasFinal()
    {
        if (grupo1 != null)
            grupo1.SetActive(false);

        if (canvasFinal != null)
            canvasFinal.SetActive(true);

        canvasMostrado = true;
        Debug.Log("✅ Canvas final activado.");
    }

    void DestruirEsfera()
    {
        Destroy(gameObject);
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
}
