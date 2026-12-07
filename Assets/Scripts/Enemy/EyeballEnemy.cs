using System;
using UnityEngine;

public class EyeballEnemy : MonoBehaviour
{ 
    [SerializeField]
    private CrossSceneReference<Transform> player;
    [SerializeField]
    private DamageComponent damageComp;
    [SerializeField]
    private Transform firepoint;
    [SerializeField]
    private Sprite idleSprite;
    [SerializeField]
    private Sprite telegraphSprite;
    [SerializeField]
    private Sprite attackSprite;
    private SpriteRenderer spriteRenderer;
    private StateMachine sm;
    private float stateTimer = 0;

    private float attackCooldown = 0.5f;
    private float telegraphDuration = 0.5f;
    private float attackDuration = 0.2f;
    private float agroDistance = 2f;
    private float attackDistance = 1.5f;

    private Rigidbody2D rbody;
    private Weapon weapon;
    private Vector2 direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        damageComp = GetComponent<DamageComponent>();
        damageComp.onDeathEvent += () => Destroy(gameObject);

        rbody = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        weapon = GetComponent<Weapon>();
        weapon.Initialize(firepoint, null, rbody);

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
