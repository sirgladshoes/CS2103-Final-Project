using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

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

    public static int EnableInput { get; set; }


    [SerializeField] private float moveSpeed = 150f;
    [SerializeField] private float linearDampingInAir = 0.1f;
    [SerializeField] private float linearDampingOnGround = 10.0f;
    [SerializeField] private float linearDampingHorizontalInAir = 5.0f;

    [SerializeField] private CrossSceneReference<GameObject> deathScreenUI;
    [SerializeField] private Material flashMaterial;
    private Material defualtMaterial;
    private DamageComponent damageComp;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rbody;
    private InputAction moveAction;
    private float horizontalInput;
    private Vector2 externalVelocity;
    private Collider2D gameBorder;
    private Collider2D playerCollider;
    private readonly Collider2D[] contactResults = new Collider2D[8];
    private static readonly ContactFilter2D HAZARD_CONTACT_FILTER = new()
    {
        useTriggers = true
    };
    private Vector2 bottomPosition;
    private Vector2 checkpointPosition;
    private float lastDeathTime = float.NegativeInfinity;
    private bool isGrounded;
    private bool isHittingCeiling;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        EnableInput = 0;
    }

    /// <summary>
    /// assigns components and finds game border
    /// </summary>
    private void Awake()
    {
        damageComp = GetComponent<DamageComponent>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rbody = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        defualtMaterial = spriteRenderer.material;
        moveAction = InputSystem.actions.FindAction("Move");
        bottomPosition = transform.position;
        checkpointPosition = bottomPosition;
        FindGameBorder();
    }

    /// <summary>
    /// reads input and flips player sprite
    /// </summary>
    private void Update()
    {
        if (moveAction == null || EnableInput != 0)
            return;

        horizontalInput = moveAction.ReadValue<Vector2>().x;

        if (horizontalInput < 0)
            spriteRenderer.flipX = true;
        else if (horizontalInput > 0)
            spriteRenderer.flipX = false;
    }

    /// <summary>
    /// calls player physics functions and handles screen wraping
    /// </summary>
    private void FixedUpdate()
    {
        if (rbody == null || EnableInput != 0)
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

        if (position.y < checkpointPosition.y - 1.75f)
        {
            ResetToBottom();
            return;
        }

        Camera mainCamera = Camera.main;
        if (mainCamera != null && mainCamera.orthographic)
        {
            if (gameBorder == null)
            {
                FindGameBorder();
            }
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

    /// <summary>
    /// applies a physics impulse to the player
    /// </summary>
    /// <param name="force">the force to add to the player</param>
    public void ApplyImpulse(Vector2 force)
    {
        externalVelocity += force;
    }

    /// <summary>
    /// sets checkpoint position
    /// </summary>
    /// <param name="position">the new checkpoint position</param>
    public void SetCheckpoint(Vector2 position)
    {
        checkpointPosition = position;
    }

    /// <summary>
    /// player death
    /// resets the level generator and resets player to last checkpoint
    /// </summary>
    public void ResetToBottom()
    {
        if (Time.time - lastDeathTime < 0.25f)
        {
            return;
        }

        GlobalAudio.State = GlobalAudio.AudioState.DeathScreen;
        deathScreenUI.Value.SetActive(true);

        damageComp.resetHealth();
        lastDeathTime = Time.time;
        externalVelocity = Vector2.zero;
        horizontalInput = 0f;
        rbody.position = checkpointPosition;
        rbody.linearVelocity = Vector2.zero;
        transform.position = checkpointPosition;

        EndlessLevelGenerator generator = GetComponent<EndlessLevelGenerator>();
        if (generator != null)
        {
            generator.ResetRun();
        }
    }

    /// <summary>
    /// switch to flash material when hit
    /// </summary>
    public void onDamageTaken()
    {
        spriteRenderer.material = flashMaterial;
        StopAllCoroutines();
        StartCoroutine(StopFlash());
    }

    /// <summary>
    /// stops hitflash after 0.2 seconds
    /// </summary>
    private IEnumerator StopFlash()
    {
        float flashDuration = 0.2f;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.material = defualtMaterial;
    }



    /// <summary>
    /// searches scene for the game border and sets ignore collision
    /// </summary>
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
