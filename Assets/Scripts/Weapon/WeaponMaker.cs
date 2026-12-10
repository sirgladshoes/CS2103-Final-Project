using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "Weapon", menuName = "Scriptable Objects/Weapon")]
public class WeaponMaker : ScriptableObject
{
    public string weaponName;
    public Sprite sprite;

    public float fireRate = 0.5f;
    public float force = 10f;
    public bool automatic = false;

    public GameObject projectile;
    public float projectileSpeed = 20f;
    public int pellets = 1;
    public float spread = 0f;

    public AudioResource shootAudio;

}
