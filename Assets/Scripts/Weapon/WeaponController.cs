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

    private void OnEnable()
    {
        if (fireAction != null)
            fireAction.Enable();
    }

    private void OnDisable()
    {
        if (fireAction != null)
            fireAction.Disable();
    }

    private void Start()
    {
        if (playerTransform == null)
            playerTransform = transform.root;
        if (gunTransform == null && weapon != null)
            gunTransform = weapon.transform;
        if (weapon != null)
            weapon.Initialize(firePoint, player, rb);
    }

    private void Update()
    {
        HandleAiming();
        HandleInput();
    }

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

    private void HandleInput()
    {
        if (weapon == null || weapon.Data == null || fireAction == null)
            return;

        bool shouldFire = weapon.Data.automatic ? fireAction.IsPressed() : fireAction.WasPressedThisFrame();
        if (shouldFire)
            weapon.TryFire(aimDirection);
    }

    public void UnlockWeapon(WeaponMaker newWeapon)
    {
        if (weapon == null || newWeapon == null || !unlockedWeapons.Add(newWeapon))
            return;

        weapon.SetData(newWeapon);
    }

    public void ResetUnlocks()
    {
        unlockedWeapons.Clear();
        if (startingWeapon == null || weapon == null)
            return;

        unlockedWeapons.Add(startingWeapon);
        weapon.SetData(startingWeapon);
    }

    public void Equip(Weapon newWeapon)
    {
        weapon = newWeapon;
        if (weapon != null)
            weapon.Initialize(firePoint, player, rb);
    }
}
