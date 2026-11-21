using System;
using UnityEngine;

public class Platform : MonoBehaviour
{
    // Component
    protected PlayerController player;
    protected PlayerHurt hurt;
    protected PlayerHeal heal;
    
    // Private Values
    bool onPlatform;
    
    // === Events === //
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            // Components
            player = other.gameObject.GetComponent<PlayerController>();
            hurt = other.gameObject.GetComponent<PlayerHurt>();
            heal = other.gameObject.GetComponent<PlayerHeal>();
            
            // Logics
            onPlatform = other.contacts[0].normal == Vector2.down;
            player.currPlatform = gameObject;
            
            if (onPlatform)
                Features();
        }
    }
    
    
    // === Inheritance === //
    protected virtual void Features()
    {
        heal.Heal();
    }
}
