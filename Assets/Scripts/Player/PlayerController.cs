using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Components
    PlayerMovement move;
    Destroyer destroyer;
    PlayerHurt hurt;
    new AudioManager audio;
    
    // Inspector Values
    public GameObject[] hpBar;
    
    // Hide In Inspector
    [HideInInspector] public int currHp, maxHp;
    [HideInInspector] public GameObject currPlatform;
    
    // === Life Cycle === //
    void Awake()
    {
        move = GetComponent<PlayerMovement>();
        hurt = GetComponent<PlayerHurt>();
        destroyer = GetComponent<Destroyer>();
        audio = GameObject.FindGameObjectWithTag("AudioManager")
            .GetComponent<AudioManager>();
    }

    void Start()
    {
        currHp = hpBar.Length;
        maxHp = hpBar.Length;
    }

    void Update()
    {
        destroyer.DestroyAtHeight(isPositive: false);
    }
    
    void FixedUpdate()
    {
        move.Movement();
    }
    
    
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ceiling"))
        {
            BoxCollider2D platformCollider 
                = currPlatform.GetComponent<BoxCollider2D>();

            // Logics
            platformCollider.enabled = false;
            
            hurt.Hurt();
            // audio.PlayEffect(audio.hurtOnCeilingSpikeClip);
            
            print("Collision Ceiling");
        }
    }

}
