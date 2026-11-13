using System.Collections.Generic;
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
        for (int i = 0; i < poolSize; i++)
        {
            GameObject projectile = Instantiate(weapon.projectile);
            projectile.SetActive(false);
            bulletPool.Add(projectile);
        }
    }
    public void Initialize(Transform firePointTransform, PlayerController player, Rigidbody2D playerRb) {
        firePoint = firePointTransform;
        this.player = player;
        this.playerRb = playerRb;
    }
    
    public bool TryFire(Vector2 aimDirection) {
        if (Time.time < cooldown) return false;

        cooldown = Time.time + weapon.fireRate;
        FireWeapon(aimDirection);
        ApplyRecoil(aimDirection);

        return true;
    }

    protected void FireWeapon(Vector2 aimDirection) {
        for (int i = 0; i < weapon.pellets; i++)
        {
            float spread = Random.Range(-weapon.spread, weapon.spread);
            Quaternion rotation = Quaternion.Euler(0,0,Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg + spread);

            GameObject projectile = GetBullet();
            projectile.transform.position = firePoint.position;
            projectile.transform.rotation = rotation;
            projectile.SetActive(true);
            
            if (projectile.TryGetComponent<Rigidbody2D>(out Rigidbody2D projectileRb))
            {
                Vector2 projectileVelocity = rotation * Vector2.right * weapon.projectileSpeed;
                projectileRb.linearVelocity = projectileVelocity + playerRb.linearVelocity;
            }
        }
        
    }

    private GameObject GetBullet() {
        foreach (GameObject bullet in bulletPool)
        {
            if (bullet != null && !bullet.activeInHierarchy)
            {
                return bullet;
            }
            
        }
        GameObject newBullet = Instantiate(weapon.projectile);
        newBullet.SetActive(false);
        bulletPool.Add(newBullet);
        return newBullet;
    }
    
    protected void ApplyRecoil(Vector2 aimDirection) {
        if (player != null)
        {
            Vector2 recoil = -aimDirection.normalized * weapon.force;
            player.ApplyImpulse(recoil);
        }
    }
    
    
}
