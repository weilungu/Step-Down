using System;
using UnityEngine;

[Serializable]
public class Sound
{
    public string name;
    public AudioClip clip;
    public bool loop;

    [HideInInspector]
    public AudioSource source;
}
