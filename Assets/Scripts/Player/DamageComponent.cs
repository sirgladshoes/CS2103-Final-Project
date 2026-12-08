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
    private void Start()
    {
        if (health <= 0f)
            health = maxHealth;
    }

    public void SetMaxHealth(float value)
    {
        maxHealth = value;
        health = value;
    }

    public void resetHealth()
    {
        health = maxHealth;
    }

    public float getCurrentHealth()
    {
        return health;
    }

    public void takeDamage(float damage)
    {
        health -= damage;
        if (health <= 0f)
            onDeathEvent?.Invoke();
    }
}
