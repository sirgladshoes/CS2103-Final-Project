using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponController : MonoBehaviour
{

    [SerializeField] private Transform firePoint;
    [SerializeField] private PlayerController player;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Weapon weapon;

    private Vector2 aimDirection = Vector2.right;
    
    [SerializeField] private Transform gunTransform;
    [SerializeField] private Transform playerTransform;

    private InputAction fireAction;
    private InputAction aimAbsoluteAction;
    private InputAction aimRelativeAction;
    private Vector2 lastAbsolutePosition;

    private void Awake()
    {
        fireAction = InputSystem.actions.FindAction("Attack");
        aimAbsoluteAction = InputSystem.actions.FindAction("Aim Absolute");
        aimRelativeAction = InputSystem.actions.FindAction("Aim Relative");
    }

    private void OnEnable()
    {
        fireAction.Enable();
    }

    private void OnDisable()
    {
        fireAction.Disable();
    }
    
    void Start()
    {
        if (playerTransform == null) playerTransform = transform.root;
        if (gunTransform == null && weapon != null) gunTransform = weapon.transform;
        
        if (weapon != null)
        {
            weapon.Initialize(firePoint, player, rb);
        }
    }

    void Update()
    {
        HandleAiming();
        HandleInput();
    }

    private void HandleAiming()
    {
        if(aimRelativeAction.activeControl != null)
        {
            Vector2 aim = aimRelativeAction.ReadValue<Vector2>();

            if (aim.sqrMagnitude > 0.01f)
            {
                aimDirection = aim.normalized;
            }
        } else
        {
            Vector2 aimPosition = aimAbsoluteAction.ReadValue<Vector2>();
            if(aimPosition != lastAbsolutePosition)
            {
                lastAbsolutePosition = aimPosition;
                Vector3 worldAimPosition = Camera.main.ScreenToWorldPoint(aimPosition);
                aimDirection = ((Vector2)worldAimPosition - (Vector2)playerTransform.position).normalized;
            }
        }

        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        
        
        gunTransform.rotation = Quaternion.Euler(0f, 0f, angle);
        

        bool flip = aimDirection.x < 0;

        Vector3 scale = playerTransform.localScale;
        scale.x = flip ? -1f : 1f;
        playerTransform.localScale = scale;
        
       
        Vector3 gunScale = gunTransform.localScale;
        gunScale.y = flip ? -1f : 1f;
        gunScale.x = flip ? -1f : 1f;
        gunTransform.localScale = gunScale;
        


    }
    
    private void HandleInput()
    {
        bool shouldFire = weapon.Data.automatic ? fireAction.IsPressed() : fireAction.WasPressedThisFrame();
        
        if (shouldFire)
        {
            weapon.TryFire(aimDirection);
        }
    }

    public void Equip(Weapon newWeapon)
    {
        weapon = newWeapon;
        weapon.Initialize(firePoint, player, rb);
    }
    
    
}
