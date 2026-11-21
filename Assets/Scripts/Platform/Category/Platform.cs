using System;
using UnityEngine;

public class Platform : MonoBehaviour
{
    // Component
    protected PlayerController player;
    protected PlayerHurt hurt;
    protected PlayerHeal heal;
    
    // Private Values
    bool playerOnPlatform;
    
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
            playerOnPlatform = other.contacts[0].normal == Vector2.down;
            if (!playerOnPlatform) return;
            
            player.currPlatform = gameObject;
            Features();
        }
    }
    
    
    // === Inheritance === //
    protected virtual void Features()
    {
        heal.Heal();
    }
}
