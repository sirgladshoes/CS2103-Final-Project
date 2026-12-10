using System;
using UnityEngine;
using UnityEngine.Events;

public class DamageComponent : MonoBehaviour
{
    [SerializeField]
    private float maxHealth = 10f;
    public UnityEvent OnDeathEvent;
    public UnityEvent onDamageEvent;
    private float health;

    [SerializeField]
    private bool playAudio = false;


    /// <summary>
    /// sets health to maxHealth on creation
    /// </summary>
    private void Start()
    {
        health = maxHealth;

        if (OnDeathEvent == null)
        {
            OnDeathEvent = new UnityEvent();
        }
    }

    /// <summary>
    /// sets maxHealth and assigns health to it
    /// </summary>
    /// <param name="value">the value to assign maxHealth</param>
    public void SetMaxHealth(float value)
    {
        maxHealth = value;
        health = value;
    }

    /// <summary>
    /// resets health to maxHealth
    /// </summary>
    public void resetHealth()
    {
        health = maxHealth;
    }

    /// <summary>
    /// gets the current value of health
    /// </summary>
    /// <returns>health</returns>
    public float getCurrentHealth()
    {
        return health;
    }

    /// <summary>
    /// subtracts damage from health, calls onDamageEvent and calls onDeathEvent if health <= 0
    /// </summary>
    /// <param name="damage">the amount to subtract from health</param>
    public void takeDamage(float damage)
    {
        health -= damage;
        onDamageEvent?.Invoke();
        if (health <= 0f)
        {
            OnDeathEvent?.Invoke();
        }

        if (playAudio)
        {
            GlobalAudio.PlayDamageSFX();
        }
    }


    /// <returns>gives health as a percent of maxHealth</returns>
    public float getHealthAsPercent()
    {
        return health / maxHealth;
    }
}
