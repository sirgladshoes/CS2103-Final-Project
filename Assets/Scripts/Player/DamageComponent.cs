using UnityEngine;

public class DamageComponent : MonoBehaviour
{
    [SerializeField] private float maxHealth = 10f;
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

    public void takeDamage(float damage)
    {
        health -= damage;
        if (health <= 0f)
            Destroy(gameObject);
    }
}
