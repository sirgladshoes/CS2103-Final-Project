using System;
using UnityEngine;

public class DashEnemy : MonoBehaviour
{ 
    [SerializeField]
    private CrossSceneReference<Transform> player;
    private DamageComponent damageComp;
    [SerializeField]
    private Sprite idleSprite;
    [SerializeField]
    private Sprite telegraphSprite;
    [SerializeField]
    private Sprite attackSprite;
    private SpriteRenderer spriteRenderer;
    private StateMachine sm;
    [SerializeField]
    private float moveSpeed = 1f;
    [SerializeField]
    private float dashSpeed = 2f;
    private float stateTimer = 0;

    private float attackCooldown = 1f;
    private float telegraphDuration = 0.5f;
    private float attackDuration = 0.2f;
    private float agroDistance = 2f;
    private float attackDistance = 1.5f;

    private Rigidbody2D rbody;
    private Vector2 direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        damageComp = GetComponent<DamageComponent>();
        damageComp.onDeathEvent += () => Destroy(gameObject);

        rbody = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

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
