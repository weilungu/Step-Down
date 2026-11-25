using System;
using UnityEngine;

public class Platform : MonoBehaviour
{
    // Component
    protected PlayerController player;
    protected PlayerHurt hurt;
    protected PlayerHeal heal;
    protected new AudioManager audio;
    
    // Private Values
    bool playerOnPlatform;
    
    // === Events === //
    void OnCollisionEnter2D(Collision2D other)
    {
        GameObject playerObj = other.gameObject;
        
        if (playerObj.CompareTag("Player"))
        {
            Components(playerObj);
            
            // Logics
            playerOnPlatform =
                other.contacts[0].normal == Vector2.down;
            
            if (!playerOnPlatform) return;
            player.currPlatform = gameObject;
            Features();
        }
    }

    // === Methods === //
    void Components(GameObject playerObj)
    {
        player = playerObj.GetComponentInChildren<PlayerController>();
        hurt = playerObj.GetComponent<PlayerHurt>();
        heal = playerObj.GetComponent<PlayerHeal>();
        audio = GameObject.FindWithTag("AudioManager")
            .GetComponent<AudioManager>();
    }

    // === Inheritance === //
    protected virtual void Features()
    {
        heal.Heal();
    }
}
