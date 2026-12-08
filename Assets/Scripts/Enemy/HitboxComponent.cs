using UnityEngine;

public class HitboxComponent : MonoBehaviour
{
    [SerializeField] private float damage = 10f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponentInParent<PlayerController>();
        if (player != null)
        {
            player.ResetToBottom();
            return;
        }

        DamageComponent damageComp = collision.GetComponentInParent<DamageComponent>();
        if (damageComp != null)
            damageComp.takeDamage(damage);
    }
}
