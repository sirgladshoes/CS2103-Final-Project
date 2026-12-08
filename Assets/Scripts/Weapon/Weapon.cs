using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private WeaponMaker weapon;
    public WeaponMaker Data => weapon;

    private float cooldown;
    private Transform firePoint;
    private Rigidbody2D playerRb;
    private PlayerController player;
    private List<GameObject> bulletPool = new List<GameObject>();
    [SerializeField] private int poolSize = 100;

    private void Start()
    {
        startPool();
    }

    private void startPool()
    {
        if (weapon == null || weapon.projectile == null)
            return;

        for (int i = 0; i < poolSize; i++)
        {
            GameObject projectile = Instantiate(weapon.projectile);
            projectile.SetActive(false);
            bulletPool.Add(projectile);
        }
    }

    public void Initialize(Transform firePointTransform, PlayerController player, Rigidbody2D playerRb)
    {
        firePoint = firePointTransform;
        this.player = player;
        this.playerRb = playerRb;
    }

    public void Initialize(Transform firePointTransform, Rigidbody2D rb)
    {
        firePoint = firePointTransform;
        playerRb = rb;
    }

    public void SetData(WeaponMaker newWeapon)
    {

        weapon = newWeapon;
        cooldown = 0f;

        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        if (renderer != null && newWeapon.sprite != null)
            renderer.sprite = newWeapon.sprite;
        
        for (int i = 0; i < bulletPool.Count; i++)
        {
            if (bulletPool[i] != null)
                Destroy(bulletPool[i]);
        }

        bulletPool.Clear();
        
        for (int i = 0; i < poolSize; i++)
        {
            GameObject projectile = Instantiate(weapon.projectile);
            projectile.SetActive(false);
            bulletPool.Add(projectile);
        }
    }

    public bool TryFire(Vector2 aimDirection)
    {
        if (weapon == null || firePoint == null || weapon.projectile == null || Time.time < cooldown)
            return false;

        cooldown = Time.time + weapon.fireRate;
        FireWeapon(aimDirection);
        ApplyRecoil(aimDirection);
        return true;
    }

    protected void FireWeapon(Vector2 aimDirection)
    {
        for (int i = 0; i < weapon.pellets; i++)
        {
            float spread = Random.Range(-weapon.spread, weapon.spread);
            Quaternion rotation = Quaternion.Euler(0, 0, Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg + spread);
            GameObject projectile = GetBullet();
            projectile.transform.position = firePoint.position;
            projectile.transform.rotation = rotation;
            Projectiles projectileScript = projectile.GetComponent<Projectiles>();
            if (projectileScript != null)
                projectileScript.SetOwner(transform.root.gameObject);
            projectile.SetActive(true);

            if (projectile.TryGetComponent<Rigidbody2D>(out Rigidbody2D projectileRb))
            {
                Vector2 projectileVelocity = rotation * Vector2.right * weapon.projectileSpeed;
                projectileRb.linearVelocity = projectileVelocity + (playerRb != null ? playerRb.linearVelocity : Vector2.zero);
            }
        }
    }

    private GameObject GetBullet()
    {
        using IEnumerator<GameObject> enumerator = bulletPool.GetEnumerator();
        while (enumerator.MoveNext())
        {
            GameObject bullet = enumerator.Current;
            if (bullet != null && !bullet.activeInHierarchy)
                return bullet;
        }

        GameObject newBullet = Instantiate(weapon.projectile);
        newBullet.SetActive(false);
        bulletPool.Add(newBullet);
        return newBullet;
    }

    protected void ApplyRecoil(Vector2 aimDirection)
    {
        if (player != null)
            player.ApplyImpulse(-aimDirection.normalized * weapon.force);
    }
}
