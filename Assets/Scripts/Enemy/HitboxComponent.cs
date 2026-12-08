using UnityEngine;

public class HitboxComponent : MonoBehaviour
{
    [SerializeField] private float damage = 10f;

    /// <summary>
    /// calls takeDamage on the colliding DamageComponent
    /// </summary>
    /// <param name="collision">the collider to check</param>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        DamageComponent damageComp = collision.GetComponentInParent<DamageComponent>();
        if (damageComp != null)
        {
            damageComp.takeDamage(damage);
        }
    }
}
