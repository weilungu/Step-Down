using System;
using UnityEngine;

public class PlatformController : MonoBehaviour
{
    // Components
    PlatformRise rise;
    Destroyer destroyer;
    
    // === Life Cycle === //
    void Awake()
    {
        rise = GetComponent<PlatformRise>();
        destroyer = GetComponent<Destroyer>();
    }

    void Update()
    {
        rise.Rising();
        destroyer.DestroyAtHeight(isPositive: true);
    }
}
