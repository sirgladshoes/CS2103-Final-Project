using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponController : MonoBehaviour
{
    [SerializeField] private Transform firePoint;
    [SerializeField] private PlayerController player;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Weapon weapon;
    [SerializeField] private Transform gunTransform;
    [SerializeField] private Transform playerTransform;

    private Vector2 aimDirection = Vector2.right;
    private InputAction fireAction;
    private InputAction aimAbsoluteAction;
    private InputAction aimRelativeAction;
    private Vector2 lastAbsolutePosition;
    private HashSet<WeaponMaker> unlockedWeapons = new HashSet<WeaponMaker>();
    private WeaponMaker startingWeapon;

    /// <summary>
    /// setup inputs and assign starting weapon
    /// </summary>

    private void Awake()
    {
        fireAction = InputSystem.actions.FindAction("Attack");
        aimAbsoluteAction = InputSystem.actions.FindAction("Aim Absolute");
        aimRelativeAction = InputSystem.actions.FindAction("Aim Relative");

        if (weapon != null && weapon.Data != null)
        {
            startingWeapon = weapon.Data;
            unlockedWeapons.Add(weapon.Data);
        }
    }

    /// <summary>
    /// enables the fireaction
    /// </summary>
    private void OnEnable()
    {
        if (fireAction != null)
            fireAction.Enable();
    }

    /// <summary>
    /// disables the fireaction
    /// </summary>
    private void OnDisable()
    {
        if (fireAction != null)
            fireAction.Disable();
    }

    /// <summary>
    /// 
    /// </summary>
    private void Start()
    {
        if (playerTransform == null)
            playerTransform = transform.root;
        if (gunTransform == null && weapon != null)
            gunTransform = weapon.transform;
        if (weapon != null)
            weapon.Initialize(firePoint, player, rb);
    }

    /// <summary>
    /// aims weapon and processes input each frame
    /// </summary>
    private void Update()
    {
        HandleAiming();
        HandleInput();
    }

    /// <summary>
    /// rotate the weapon towards the mouse
    /// </summary>
    private void HandleAiming()
    {
        if (aimRelativeAction != null && aimRelativeAction.activeControl != null)
        {
            Vector2 aim = aimRelativeAction.ReadValue<Vector2>();
            if (aim.sqrMagnitude > 0.01f)
                aimDirection = aim.normalized;
        }
        else if (aimAbsoluteAction != null && playerTransform != null && Camera.main != null)
        {
            Vector2 aimPosition = aimAbsoluteAction.ReadValue<Vector2>();
            if (aimPosition != lastAbsolutePosition)
            {
                lastAbsolutePosition = aimPosition;
                Vector3 worldAimPosition = Camera.main.ScreenToWorldPoint(aimPosition);
                aimDirection = ((Vector2)worldAimPosition - (Vector2)playerTransform.position).normalized;
            }
        }

        if (aimDirection.sqrMagnitude <= 0.01f)
            aimDirection = Vector2.right;

        if (gunTransform != null)
        {
            float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
            gunTransform.rotation = Quaternion.Euler(0f, 0f, angle);

            bool flip = aimDirection.x < 0;
            Vector3 gunScale = gunTransform.localScale;
            gunScale.x = flip ? -1f : 1f;
            gunScale.y = flip ? -1f : 1f;
            gunTransform.localScale = gunScale;
        }

        if (playerTransform != null)
        {
            Vector3 scale = playerTransform.localScale;
            scale.x = aimDirection.x < 0 ? -1f : 1f;
            playerTransform.localScale = scale;
        }
    }

    /// <summary>
    /// shoots weapon if the button for it is pressed
    /// </summary>
    private void HandleInput()
    {
        if (weapon == null || weapon.Data == null || fireAction == null)
            return;

        if (PlayerController.EnableInput != 0)
            return;

        bool shouldFire = weapon.Data.automatic ? fireAction.IsPressed() : fireAction.WasPressedThisFrame();
        if (shouldFire)
            weapon.TryFire(aimDirection);
    }

    /// <summary>
    /// sets weapon data to the given weapon data
    /// </summary>
    /// <param name="newWeapon">the weapon data to switch to</param>

    public void UnlockWeapon(WeaponMaker newWeapon)
    {
        if (weapon == null || newWeapon == null || !unlockedWeapons.Add(newWeapon))
            return;

        weapon.SetData(newWeapon);
        GlobalAudio.PlayUpgradeSFX();
    }

    /// <summary>
    /// clears unlocked weapons and switches to starting weapon
    /// </summary>
    public void ResetUnlocks()
    {
        unlockedWeapons.Clear();
        if (startingWeapon == null || weapon == null)
            return;

        unlockedWeapons.Add(startingWeapon);
        weapon.SetData(startingWeapon);
    }

    /// <summary>
    /// switches to a new weapon and initializes it
    /// </summary>
    /// <param name="newWeapon"></param>
    public void Equip(Weapon newWeapon)
    {
        weapon = newWeapon;
        if (weapon != null)
            weapon.Initialize(firePoint, player, rb);
    }
}
