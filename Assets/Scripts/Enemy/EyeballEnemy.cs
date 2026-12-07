using System;
using AutoGroupGenerator;
using UnityEngine;

public class EyeballEnemy : Enemy
{
    [SerializeField] private Transform firepoint;
    private Weapon weapon;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {   
        base.Start();

        weapon = GetComponent<Weapon>();
        weapon.Initialize(firepoint, rbody);
        
    }

    protected override void onStateTransition(String nextState)
    {
        stateTimer = 0;
        if (nextState == "attack")
        {
            spawnProjectile();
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


    // Update is called once per frame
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

    void spawnProjectile()
    {
        weapon.TryFire(direction);
    }

}
