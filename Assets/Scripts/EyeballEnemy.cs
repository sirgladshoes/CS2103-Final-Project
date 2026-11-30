using System;
using UnityEngine;

public class EyeballEnemy : MonoBehaviour
{ 
    [SerializeField]
    private CrossSceneReference<Transform> player;
    private StateMachine sm;
    private float stateTimer = 0;

    private float attackCooldown = 0.5f;
    private float telegraphDuration = 0.5f;
    private float attackDuration = 0.2f;
    private float agroDistance = 2f;
    private float attackDistance = 1f;

    private Rigidbody2D rbody;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rbody = GetComponent<Rigidbody2D>();

        sm = new StateMachine();
        sm.setTransitionFunction(onStateTransition);
        sm.addState("idle");
        sm.addState("move");
        sm.addState("telegraph");
        sm.addState("attack");
        sm.addTransition("idle", "move", () => Vector2.Distance(player.Value.position, transform.position) < agroDistance);
        sm.addTransition("move", "telegraph", () => Vector2.Distance(player.Value.position, transform.position) < attackDistance && stateTimer >= attackCooldown);
        sm.addTransition("telegraph", "attack", () => stateTimer >= telegraphDuration);
        sm.addTransition("attack", "move", () => stateTimer >= attackDuration);
        sm.setState("idle");
    }

    void onStateTransition(String nextState)
    {
        stateTimer = 0;
        if (nextState == "attack")
        {
            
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
                Vector2 direction = Vector2.Normalize(player.Value.position - transform.position);
                rbody.linearVelocity = direction;
                break;
            default:
                rbody.linearVelocity = Vector2.zero;
                break;

                
        }
    }
}
