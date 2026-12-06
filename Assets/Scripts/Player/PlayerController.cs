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
        minNormalAngle = 260f,
        maxNormalAngle = 280f
    };

    [SerializeField] private float moveSpeed = 150f;
    [SerializeField] private float linearDampingInAir = 0.1f;
    [SerializeField] private float linearDampingOnGround = 10.0f;
    [SerializeField] private float linearDampingHorizontalInAir = 5.0f;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rbody;
    private InputAction moveAction;
    private float horizontalInput;
    private Vector2 externalVelocity;
    private float heightLimit = float.PositiveInfinity;
    private Collider2D gameBorder;
    private Collider2D playerCollider;
    private readonly Collider2D[] contactResults = new Collider2D[8];
    private static readonly ContactFilter2D HAZARD_CONTACT_FILTER = new()
    {
        useTriggers = true
    };
    private Vector2 bottomPosition;
    private float lastDeathTime = float.NegativeInfinity;
    private bool isGrounded;
    private bool isHittingCeiling;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rbody = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        moveAction = InputSystem.actions.FindAction("Move");
        bottomPosition = transform.position;
        FindGameBorder();
    }

    private void Update()
    {
        if (moveAction == null)
            return;

        horizontalInput = moveAction.ReadValue<Vector2>().x;

        if (horizontalInput < 0)
            spriteRenderer.flipX = true;
        else if (horizontalInput > 0)
            spriteRenderer.flipX = false;
    }

    private void FixedUpdate()
    {
        if (rbody == null)
            return;

        if (CheckHazardContact())
            return;

        externalVelocity += Physics2D.gravity * Time.fixedDeltaTime;
        isGrounded = rbody.IsTouching(GROUNDED_CONTACT_FILTER);
        isHittingCeiling = rbody.IsTouching(CEILING_CONTACT_FILTER);

        externalVelocity.x -= externalVelocity.x *
            ((isGrounded || isHittingCeiling) ? linearDampingOnGround : linearDampingHorizontalInAir) * Time.fixedDeltaTime;
        externalVelocity.y -= externalVelocity.y * linearDampingInAir * Time.fixedDeltaTime;

        if (isGrounded)
            externalVelocity.y = Mathf.Max(externalVelocity.y, 0.0f);

        if (isHittingCeiling)
            externalVelocity.y = Mathf.Min(externalVelocity.y, 0.0f);

        Vector2 position = rbody.position;

        if (position.y < -0.73f)
        {
            position.y = -0.7f;
            externalVelocity.y = Mathf.Max(externalVelocity.y, 0.0f);
        }

        if (position.y >= heightLimit)
        {
            position.y = heightLimit - 0.03f;
            externalVelocity.y = Mathf.Min(externalVelocity.y, 0.0f);
        }

        Camera mainCamera = Camera.main;
        if (mainCamera != null && mainCamera.orthographic)
        {
            if (gameBorder == null)
                FindGameBorder();

            float cameraDepth = Mathf.Abs(mainCamera.transform.position.z - transform.position.z);
            float leftEdge = mainCamera.ViewportToWorldPoint(new Vector3(0f, 0.5f, cameraDepth)).x;
            float rightEdge = mainCamera.ViewportToWorldPoint(new Vector3(1f, 0.5f, cameraDepth)).x;
            if (position.x > rightEdge)
                position.x = leftEdge;
            else if (position.x < leftEdge)
                position.x = rightEdge;
        }

        rbody.position = position;
        rbody.linearVelocity = new Vector2(
            horizontalInput * moveSpeed * PixelSizeUtils.PixelSize + externalVelocity.x,
            externalVelocity.y
        );
    }

    public void ApplyImpulse(Vector2 force)
    {
        externalVelocity += force;
    }

    public void SetHeightLimit(float limit)
    {
        heightLimit = limit;
    }

    public void ResetToBottom()
    {
        if (Time.time - lastDeathTime < 0.5f)
            return;

        lastDeathTime = Time.time;
        externalVelocity = Vector2.zero;
        horizontalInput = 0f;
        heightLimit = float.PositiveInfinity;
        rbody.position = bottomPosition;
        rbody.linearVelocity = Vector2.zero;
        transform.position = bottomPosition;

        EndlessLevelGenerator generator = GetComponent<EndlessLevelGenerator>();
        if (generator != null)
            generator.ResetRun();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (IsHazard(collision.gameObject))
            ResetToBottom();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (IsHazard(collision.gameObject))
            ResetToBottom();
    }

    private bool IsHazard(GameObject target)
    {
        return target.GetComponentInParent<EyeballEnemy>() != null || target.name == "Generated Obstacle";
    }

    private bool CheckHazardContact()
    {
        if (playerCollider == null || Time.time - lastDeathTime < 0.5f)
            return false;

        int contactCount = playerCollider.Overlap(HAZARD_CONTACT_FILTER, contactResults);
        for (int i = 0; i < contactCount; i++)
        {
            Collider2D contact = contactResults[i];
            if (contact != null && IsHazard(contact.gameObject))
            {
                ResetToBottom();
                return true;
            }
        }

        return false;
    }

    private void FindGameBorder()
    {
        GameObject border = GameObject.Find("Game Borders");
        if (border != null)
        {
            gameBorder = border.GetComponent<Collider2D>();


            if (gameBorder != null && playerCollider != null)
                Physics2D.IgnoreCollision(playerCollider, gameBorder, true);
        }
    }
}
