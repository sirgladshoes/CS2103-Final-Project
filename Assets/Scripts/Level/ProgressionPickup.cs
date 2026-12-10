using UnityEngine;

public class ProgressionPickup : MonoBehaviour
{
    private EndlessLevelGenerator generator;
    private GameObject platform;

    /// <summary>
    /// initialize components
    /// </summary>
    /// <param name="levelGenerator">the active level generator</param>
    /// <param name="checkpointPlatform">the platform for the pickup</param>
    public void Initialize(EndlessLevelGenerator levelGenerator, GameObject checkpointPlatform)
    {
        generator = levelGenerator;
        platform = checkpointPlatform;
    }

    /// <summary>
    /// call reach checkpoint when the player touches this object
    /// </summary>
    /// <param name="collision">the collision to check</param>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponentInParent<PlayerController>();
        if (player == null)
        {
            return;
        }
        generator.ReachCheckpoint(platform);
        Destroy(gameObject);
    }
}
