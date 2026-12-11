using System;
using System.Collections;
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
    [SerializeField] private Material flashMaterial;
    private Material defualtMaterial;

    protected Rigidbody2D rbody;
    protected Vector2 direction;
    
    /// <summary>
    /// sets up statemachine and assigns components
    /// states: idle, move, telegraph, attack
    /// </summary>
    protected virtual void Start()
    {
        damageComp = GetComponent<DamageComponent>();
        damageComp.OnDeathEvent.AddListener(() => Destroy(gameObject));

        rbody = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        defualtMaterial = spriteRenderer.material;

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

    /// <summary>
    /// resets StateTimer and sets sprite for each state
    /// </summary>
    /// <param name="nextState">the name of the state transitioned out of </param>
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

    /// <summary>
    /// switch to flash material when hit
    /// </summary>
    public void onDamageTaken()
    {
        spriteRenderer.material = flashMaterial;
        StopAllCoroutines();
        StartCoroutine(StopFlash());
    }

    /// <summary>
    /// stops hitflash after 0.2 seconds
    /// </summary>
    private IEnumerator StopFlash()
    {
        float flashDuration = 0.2f;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.material = defualtMaterial;
    }

}
