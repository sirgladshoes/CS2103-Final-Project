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

    private void Awake()
    {
        fireAction = InputSystem.actions.FindAction("Attack");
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
        Vector3 mouseScreenPosition = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);
        mouseWorldPosition.z = 0f;

        Vector3 gunPos = gunTransform.position;
        aimDirection = (mouseWorldPosition - gunPos).normalized;
        
        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        
        
        gunTransform.rotation = Quaternion.Euler(0f, 0f, angle);
        

        bool flip = mouseWorldPosition.x < playerTransform.position.x;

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
