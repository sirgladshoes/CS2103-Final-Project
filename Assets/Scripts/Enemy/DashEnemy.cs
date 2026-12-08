using System;
using UnityEngine;

public class DashEnemy : Enemy
{ 
    [SerializeField]
    private float dashSpeed = 2f;


    /// <summary>
    /// enemy logic using a statemachine
    /// move: looks at player, moves directly toward them
    /// attack: dashes in the current direction
    /// everything else: stand still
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
                rbody.linearVelocity = direction*moveSpeed;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0f, 0f, angle);
                break;
            case "attack":
                rbody.linearVelocity = direction*dashSpeed;
                break;
            default:
                rbody.linearVelocity = Vector2.zero;
                break;

                
        }
    }

}
