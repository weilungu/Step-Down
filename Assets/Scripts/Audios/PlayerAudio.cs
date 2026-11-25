using System;
using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    // Components
    new AudioSource audio;
    
    // Inspector Values
    [Header("Audio Clip")]
    [SerializeField] AudioClip landClip;
    [SerializeField] AudioClip jumpClip;
    [SerializeField] AudioClip hurtOnCeilingSpikeClip;
    [SerializeField] AudioClip hurtOnPlatformSpikeClip;
    [SerializeField] AudioClip yellClip;

    // === Life Cycle === //
    void Awake()
    {
        audio = GetComponent<AudioSource>();
    }
    
    // === Methods === //
    void PlayLandClip()
    => audio.PlayOneShot(landClip);
    
    void PlayJumpClip()
    => audio.PlayOneShot(jumpClip);
    
    void PlayHurtOnCeilingSpikeClip()
    => audio.PlayOneShot(hurtOnCeilingSpikeClip);
    
    void PlayHurtOnPlatformSpikeClip()
    => audio.PlayOneShot(hurtOnPlatformSpikeClip);
    
    void PlayYellClip()
    => audio.PlayOneShot(yellClip);
}