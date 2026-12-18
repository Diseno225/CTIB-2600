using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // Importar nuevo sistema de entrada

public class PlayAudioSegment : MonoBehaviour
{
    public AudioSource audioSource;
    public float delay = 2f;

    private bool hasPlayed = false;

    void Start()
    {
        if (delay > 0)
        {
            Invoke(nameof(PlayAudio), delay);
        }
    }

    public void PlayAudio()
    {
        if (audioSource == null)
        {
            Debug.LogWarning("AudioSource no asignado.");
            return;
        }

        if (!audioSource.isPlaying)
        {
            audioSource.Play();
            hasPlayed = true;
            Debug.Log("Audio iniciado.");
        }
    }

    void Update()
    {
        // Usa el nuevo sistema para detectar si la tecla P fue presionada
        if (!hasPlayed && Keyboard.current.pKey.wasPressedThisFrame)
        {
            PlayAudio();
        }
    }
}