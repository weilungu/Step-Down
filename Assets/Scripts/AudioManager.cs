using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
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
    
    // === API === //
    public void PlayLandClip()
    => audio.PlayOneShot(landClip);
    
    public void PlayJumpClip()
    => audio.PlayOneShot(jumpClip);
    
    public void PlayHurtOnCeilingSpikeClip()
    => audio.PlayOneShot(hurtOnCeilingSpikeClip);
    
    public void PlayHurtOnPlatformSpikeClip()
    => audio.PlayOneShot(hurtOnPlatformSpikeClip);
    
    public void PlayYellClip()
    => audio.PlayOneShot(yellClip);
}