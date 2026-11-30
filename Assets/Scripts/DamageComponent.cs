using UnityEngine;

public class DamageComponent : MonoBehaviour
{
    [SerializeField]
    private float maxHealth;
    private float health;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = maxHealth;
    }

    public void takeDamage(float damage)
    {
        health-=damage;
        if (health <= 0)
        {
            Destroy(this.gameObject);
        }

    }
}
