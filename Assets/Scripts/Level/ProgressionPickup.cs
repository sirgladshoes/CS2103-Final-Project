using UnityEngine;

public class ProgressionPickup : MonoBehaviour
{
    private EndlessLevelGenerator generator;
    private GameObject platform;

    public void Initialize(EndlessLevelGenerator levelGenerator, GameObject checkpointPlatform)
    {
        generator = levelGenerator;
        platform = checkpointPlatform;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponentInParent<PlayerController>();
        if (player == null)
            return;

        generator.ReachCheckpoint(platform);
        Destroy(gameObject);
    }
}
