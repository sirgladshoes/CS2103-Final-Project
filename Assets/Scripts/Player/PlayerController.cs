using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public class PlayerController : MonoBehaviour
{

    private static readonly ContactFilter2D GROUNDED_CONTACT_FILTER = new()
    {
        useTriggers = false,
        useLayerMask = false,
        layerMask = -1,
        useDepth = false,
        useOutsideDepth = false,
        minDepth = float.NegativeInfinity,
        maxDepth = float.PositiveInfinity,
        useNormalAngle = true,
        useOutsideNormalAngle = false,
        minNormalAngle = 80f,
        maxNormalAngle = 100f
    };

    private static readonly ContactFilter2D CEILING_CONTACT_FILTER = new()
    {
        useTriggers = false,
        useLayerMask = false,
        layerMask = -1,
        useDepth = false,
        useOutsideDepth = false,
        minDepth = float.NegativeInfinity,
        maxDepth = float.PositiveInfinity,
        useNormalAngle = true,
        useOutsideNormalAngle = false,
        minNormalAngle = -80f,
        maxNormalAngle = -100f
    };

    [InfoBox("Horizontal movement speed in pixels per second", InfoMessageType.None)]
    [SerializeField] private float moveSpeed = 150f;

    [SerializeField] private float linearDampingInAir = 3.0f;
    [SerializeField] private float linearDampingOnGround = 5.0f;

    [SerializeField] private float minDampingVelocity = 5.0f;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rbody;
    private InputAction moveAction;
    private float horizontalInput;

    private Vector2 externalVelocity;

    private bool isGrounded = false;
    private bool isHittingCeiling = false;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rbody = GetComponent<Rigidbody2D>();

        moveAction = InputSystem.actions.FindAction("Move");
    }

    bool wasJumping = false;


    private void Update()
    {
        if (moveAction == null)
            return;

        Vector2 move = moveAction.ReadValue<Vector2>();
        horizontalInput = move.x;

        if(horizontalInput < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (horizontalInput > 0)
        {
            spriteRenderer.flipX = false;
        }

        if (move.y > 0.4f)
        {
            if (!wasJumping)
            {
                wasJumping = true;
                ApplyImpulse(new Vector2(3.0f, 2.0f));
            }
        } else
        {
            wasJumping = false;
        }
    }

    void FixedUpdate()
    {
        if(rbody == null)
            return;

        rbody.linearVelocity = new Vector2(
            horizontalInput * moveSpeed * PixelSizeUtils.PixelSize + externalVelocity.x,
            rbody.linearVelocity.y + externalVelocity.y
        );

        externalVelocity += Physics2D.gravity * Time.fixedDeltaTime;

        isGrounded = rbody.IsTouching(GROUNDED_CONTACT_FILTER);
        isHittingCeiling = rbody.IsTouching(CEILING_CONTACT_FILTER);

        externalVelocity = Vector2.Lerp(
            externalVelocity,
            Vector2.zero,
            Mathf.Max(
                externalVelocity.magnitude,
                minDampingVelocity) *
                ((isGrounded || isHittingCeiling) ? 
                    linearDampingOnGround : linearDampingInAir)
                    * Time.fixedDeltaTime
        );

        if(isGrounded)
        {
            externalVelocity.y = Mathf.Max(externalVelocity.y, 0.0f);
        }

        if(isHittingCeiling)
        {
            externalVelocity.y = Mathf.Min(externalVelocity.y, 0.0f);
        }

        // Prevent player from falling out of bounds
        if(rbody.position.y < -0.73f)
        {
            rbody.position = new Vector2(rbody.position.x, -0.7f);
            externalVelocity.y = Mathf.Max(externalVelocity.y, 0.0f);
        }
    }

    public void ApplyImpulse(Vector2 force)
    {
        externalVelocity += force;
    }
}
