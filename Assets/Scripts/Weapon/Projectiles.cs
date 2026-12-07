using System.Collections;
using UnityEngine;

public class Projectiles : MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private float lifetime = 3f;

    private Coroutine lifeRoutine;
    private Rigidbody2D projectileBody;
    private GameObject owner;

    private void Awake()
    {
        projectileBody = GetComponent<Rigidbody2D>();
        Collider2D projectileCollider = GetComponent<Collider2D>();
        GameObject border = GameObject.Find("Game Borders");
        Collider2D borderCollider = border != null ? border.GetComponent<Collider2D>() : null;
        if (projectileCollider != null && borderCollider != null)
            Physics2D.IgnoreCollision(projectileCollider, borderCollider, true);
    }

    private void OnEnable()
    {
        lifeRoutine = StartCoroutine(lifetimeRoutine());
    }

    private IEnumerator lifetimeRoutine()
    {
        yield return new WaitForSeconds(lifetime);
        Deactivate();
    }

    private void Update()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null || !mainCamera.orthographic)
            return;

        float cameraDepth = Mathf.Abs(mainCamera.transform.position.z - transform.position.z);
        float leftEdge = mainCamera.ViewportToWorldPoint(new Vector3(0f, 0.5f, cameraDepth)).x;
        float rightEdge = mainCamera.ViewportToWorldPoint(new Vector3(1f, 0.5f, cameraDepth)).x;
        Vector2 position = projectileBody != null ? projectileBody.position : (Vector2)transform.position;

        if (position.x > rightEdge)
            position.x = leftEdge;
        else if (position.x < leftEdge)
            position.x = rightEdge;
        else
            return;

        if (projectileBody != null)
            projectileBody.position = position;
        else
            transform.position = position;
    }

    private void Deactivate()
    {
        if (lifeRoutine != null)
        {
            StopCoroutine(lifeRoutine);
            lifeRoutine = null;
        }

        gameObject.SetActive(false);
    }

    public void SetOwner(GameObject projectileOwner)
    {
        owner = projectileOwner;
    }

    private void HandleHit(GameObject hit)
    {
        if (owner != null && (hit.transform == owner.transform || hit.transform.IsChildOf(owner.transform)))
            return;

        if (hit.name == "Game Borders")
            return;

        PlayerController playerController = hit.GetComponentInParent<PlayerController>();
        if (playerController != null)
        {
            if (owner == null || owner.GetComponentInParent<PlayerController>() == null)
                playerController.ResetToBottom();
            Deactivate();
            return;
        }

        DamageComponent damageComp = hit.GetComponentInParent<DamageComponent>();
        if (damageComp != null)
            damageComp.takeDamage(damage);

        Deactivate();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        HandleHit(collision.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleHit(collision.gameObject);
    }
}