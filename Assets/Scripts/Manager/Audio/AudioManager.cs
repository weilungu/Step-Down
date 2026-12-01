using System;
using Unity.VisualScripting;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] Sound[] sounds;

    void Awake()
    {
        foreach (Sound snd in sounds)
        {
            snd.source = gameObject.AddComponent<AudioSource>();
            snd.source.clip = snd.clip;
            
            snd.source.volume = snd.volume;
            snd.source.pitch = snd.pitch;
            
            snd.source.loop = snd.loop;
        }
    }

    void Start()
    {
        PlaySound("BGM");
    }

    public void PlaySound(string name)
    {
        Sound snd = Array.Find(sounds, sound => sound.name.Equals(name));

        if (snd is null)
            Debug.LogWarning($"Sound: {name} not found");
        
        snd?.source.Play();
    }
}