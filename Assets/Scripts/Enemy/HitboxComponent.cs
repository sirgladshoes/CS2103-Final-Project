using UnityEngine;

public class HitboxComponent : MonoBehaviour
{
    [SerializeField] private float damage = 10f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        DamageComponent damageComp = collision.GetComponentInParent<DamageComponent>();
        if (damageComp != null)
        {
            damageComp.takeDamage(damage);
        }
    }
}
