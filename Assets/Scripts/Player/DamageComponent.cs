using System;
using UnityEngine;
using UnityEngine.Events;

public class DamageComponent : MonoBehaviour
{
    [SerializeField] 
    private float maxHealth = 10f;
    [SerializeField]
    public Action onDeathEvent;
    private float health;

    /// <summary>
    /// sets health to maxHealth on creation
    /// </summary>
    private void Start()
    {
        health = maxHealth;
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
    /// subtracts damage from health and calls onDeathEvent if health <= 0
    /// </summary>
    /// <param name="damage">the amount to subtract from health</param>
    public void takeDamage(float damage)
    {
        health -= damage;
        if (health <= 0f)
        {
            onDeathEvent?.Invoke();
        }
    }


    /// <returns>gives health as a percent of maxHealth</returns>
    public float getHealthAsPercent()
    {
        return health/maxHealth;
    }
}
