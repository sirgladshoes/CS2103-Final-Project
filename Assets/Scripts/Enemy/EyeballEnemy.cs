using System;
using AutoGroupGenerator;
using UnityEngine;

public class EyeballEnemy : Enemy
{
    [SerializeField] private Transform firepoint;
    private Weapon weapon;
    
    /// <summary>
    /// set up statemahine and compoenents
    /// additionaly initializes the enemies weapon
    /// </summary>
    protected override void Start()
    {   
        base.Start();

        weapon = GetComponent<Weapon>();
        weapon.Initialize(firepoint, rbody);
        
    }

    /// <summary>
    /// sets the sprite for each state and fires a projectile when entering attack state
    /// </summary>
    /// <param name="nextState">the name of the state entered</param>
    protected override void onStateTransition(String nextState)
    {
        stateTimer = 0;
        if (nextState == "attack")
        {
            weapon.TryFire(direction);
            spriteRenderer.sprite = attackSprite;
        }
        else if (nextState == "telegraph")
        {
            spriteRenderer.sprite = telegraphSprite;
        }
        else
        {
            spriteRenderer.sprite = idleSprite;
        }
    } 


    /// <summary>
    /// calls enemy logic using a statemachine
    /// move: move directly towards the player
    /// everything else: do nothing
    /// </summary>
    void FixedUpdate()
    {
        stateTimer+=Time.fixedDeltaTime;
        sm.tick();
        String state = sm.getCurrentState();
        switch (state)
        {
            case "move":
                Vector2 player_dir = Vector2.Normalize(player.Value.position - transform.position);
                direction = player_dir;
                rbody.linearVelocity = direction;
                transform.localScale = new Vector3(Math.Sign(direction.x), 1, 1);
                break;
            default:
                rbody.linearVelocity = Vector2.zero;
                break;

                
        }
    }

}
