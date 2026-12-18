using UnityEngine;
using UnityEngine.XR;
using UnityEngine.Rendering;
#if UNITY_XR_MANAGEMENT
using UnityEngine.XR.Management;
#endif
#if USING_XR_SDK_OPENXR
using UnityEngine.XR.OpenXR;
#endif

public class VRRenderSettings : MonoBehaviour
{
    [Range(1.0f, 2.0f)]
    public float eyeTextureResolutionScale = 1.5f;

    void Start()
    {
        ApplyRenderSettings();
    }

    void ApplyRenderSettings()
    {
        // Aumentar resolución de renderizado
        XRSettings.eyeTextureResolutionScale = eyeTextureResolutionScale;
        Debug.Log($"[VR] eyeTextureResolutionScale set to {eyeTextureResolutionScale}");

        // Activar MSAA si no está habilitado
        if (QualitySettings.antiAliasing < 4)
        {
            QualitySettings.antiAliasing = 4;
            Debug.Log("[VR] MSAA set to 4x for better visual quality");
        }

        // Confirmar que estamos en XR
        if (XRSettings.isDeviceActive)
        {
            Debug.Log($"[VR] Running on XR device: {XRSettings.loadedDeviceName}");
        }
        else
        {
            Debug.LogWarning("[VR] XR device not active");
        }

#if USING_XR_SDK_OPENXR
        // Opcional: ajustar renderScale si tienes acceso a OpenXRSettings
        var openXRSettings = OpenXRSettings.Instance;
        if (openXRSettings != null)
        {
            Debug.Log("[VR] OpenXR is active.");
            // Puedes configurar cosas adicionales aquí si usas paquetes personalizados
        }
#endif
    }
}

