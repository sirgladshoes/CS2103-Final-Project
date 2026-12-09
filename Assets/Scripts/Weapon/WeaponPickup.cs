using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    private EndlessLevelGenerator generator;
    private WeaponMaker weapon;
    private int weaponIndex;

    public int WeaponIndex => weaponIndex;

    /// <summary>
    /// creates a weapon pickup
    /// </summary>
    /// <param name="levelGenerator">the active level generator</param>
    /// <param name="index">the index of the weapon this pickup represents</param>
    /// <param name="weaponData">the weapondata for the wepon this pickup represents</param>
    /// <param name="platform">the platform this pickup spawns on</param>
    /// <returns></returns>
    public static GameObject Create(EndlessLevelGenerator levelGenerator, int index, WeaponMaker weaponData, GameObject platform)
    {
        GameObject pickup = new GameObject($"{weaponData.weaponName} Marker");
        pickup.transform.position = platform.transform.position + Vector3.left * 0.16f + Vector3.up * 0.24f;

        SpriteRenderer renderer = pickup.AddComponent<SpriteRenderer>();
        renderer.sprite = weaponData.sprite;
        renderer.color = Color.white;
        renderer.sortingOrder = 3;
        pickup.transform.localScale = Vector3.one * 0.85f;

        CircleCollider2D collider = pickup.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.12f;

        WeaponPickup weaponPickup = pickup.AddComponent<WeaponPickup>();
        weaponPickup.Initialize(levelGenerator, index, weaponData);
        pickup.transform.SetParent(platform.transform, true);
        return pickup;
    }

    /// <summary>
    /// assigns variables
    /// </summary>
    /// <param name="levelGenerator">the active level generator</param>
    /// <param name="index">the index of the weapon</param>
    /// <param name="weaponData">the data of the weapon</param>
    private void Initialize(EndlessLevelGenerator levelGenerator, int index, WeaponMaker weaponData)
    {
        generator = levelGenerator;
        weaponIndex = index;
        weapon = weaponData;
    }

    /// <summary>
    /// collect this weapon when the player collides with it
    /// </summary>
    /// <param name="collision">the collision to check</param>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponentInParent<PlayerController>();
        if (player == null){
            return;
        }

        generator.CollectWeapon(weaponIndex, weapon);
        Destroy(gameObject);
    }
}
