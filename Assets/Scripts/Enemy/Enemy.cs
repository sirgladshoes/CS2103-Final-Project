using System;
using UnityEngine;

public abstract class Enemy : MonoBehaviour
{ 
    [SerializeField] protected CrossSceneReference<Transform> player;
    protected DamageComponent damageComp;
    [SerializeField] protected Sprite idleSprite;
    [SerializeField] protected Sprite telegraphSprite;
    [SerializeField] protected Sprite attackSprite;
    protected SpriteRenderer spriteRenderer;
    protected StateMachine sm;
    [SerializeField] protected float moveSpeed = 1f;
    [SerializeField] protected float stateTimer = 0;

    [SerializeField] protected float attackCooldown = 1f;
    [SerializeField] protected float telegraphDuration = 0.5f;
    [SerializeField] protected float attackDuration = 0.2f;
    [SerializeField] protected float agroDistance = 2f;
    [SerializeField] protected float attackDistance = 1.5f;

    protected Rigidbody2D rbody;
    protected Vector2 direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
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

    protected virtual void onStateTransition(String nextState)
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

    protected void OnCollisionEnter2D(Collision2D collision)
    {
        ResetPlayerOnContact(collision.collider);
    }

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        ResetPlayerOnContact(collision);
    }

    private void ResetPlayerOnContact(Collider2D collider)
    {
        PlayerController playerController = collider.GetComponentInParent<PlayerController>();
        if (playerController != null)
            playerController.ResetToBottom();
    }
}
