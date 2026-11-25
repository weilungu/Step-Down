using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Components
    new AudioSource audio;
    
    // Inspector Values
    [Header("Audio Clip")]
    public AudioClip landClip;
    public AudioClip jumpClip;
    public AudioClip hurtOnCeilingSpikeClip;
    public AudioClip hurtOnPlatformSpikeClip;
    public AudioClip yellClip;

    // === Life Cycle === //
    void Awake()
    {
        audio = GetComponent<AudioSource>();
    }
    
    // === API === //
    public void PlayEffect(AudioClip clip)
    => audio.PlayOneShot(clip);
}