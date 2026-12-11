using System.Collections.Generic;
using UnityEngine;

public class EndlessLevelGenerator : MonoBehaviour
{
    [Header("Prefabs & Unlocks")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject dashEnemyPrefab;
    [SerializeField] private GameObject smallPlatform;
    [SerializeField] private GameObject obstaclePrefab;
    [SerializeField] private WeaponMaker[] weaponUnlocks;
    [SerializeField] private List<WeaponMaker> weaponUnlockQueue;

    [Header("World & Pacing")]
    [SerializeField] private float areaHeight = 12f;
    [SerializeField] private float halfAreaHeight = 6f;
    [SerializeField] private float startPlatformSpacing = 0.68f;
    [SerializeField] private float platformSpacingIncrease = 0.12f;
    [SerializeField] private int platformsBetweenEnemies = 4;

    [Header("Platform Sizing")]
    [SerializeField] private float baseSmallPlatformWidth = 0.70f;
    [SerializeField] private float minSmallPlatformWidth = 0.46f;
    [SerializeField] private float playerWidthMultiplier = 2.2f;
    [SerializeField] private float smallPlatformScaleStep = 0.3f;
    [SerializeField] private float smallPlatformHorizontalFactor = 0.38f;

    private readonly Color[] areaColors =
    {
        new Color(0.18f, 0.42f, 0.82f),
        new Color(0.10f, 0.56f, 0.58f),
        new Color(0.60f, 0.28f, 0.16f),
        new Color(0.35f, 0.20f, 0.62f)
    };

    private readonly Color[] platformColors =
    {
        new Color(1f, 0.82f, 0.24f),
        new Color(0.28f, 0.91f, 0.76f),
        new Color(1f, 0.48f, 0.22f),
        new Color(0.76f, 0.52f, 1f)
    };

    private readonly List<GameObject> spawnedObjects = new List<GameObject>();
    private readonly List<float> recentPlatformXs = new List<float>();

    private PlayerController player;
    private WeaponController weaponController;
    [SerializeField] private Hud hud;
    private GameObject platformSource;
    private GameObject checkpointPlatform;
    [SerializeField]
    private CrossSceneReference<Camera> cam;
    [SerializeField]
    private Collider2D gameBorder;

    private float baseGroundWidth;
    private float baseGroundHeight;
    private Vector2 baseGroundOffset;
    private float playerColliderWidth;
    private float worldHalfWidth;

    private float nextPlatformY;
    private float nextEnemyY;
    private int platformCounter;
    private int unlockedWeaponCount;
    private int activeArea = -1;
    private float nextWeaponY;
    private float nextCheckpointY;
    private bool weaponPickupSpawned;
    private bool checkpointPickupSpawned;

    private bool isInitialized = false;

    private void Start()
    {
        player = GetComponent<PlayerController>();
        weaponController = GetComponentInChildren<WeaponController>();

        foreach(WeaponMaker weapon in weaponUnlocks)
        {
            weaponUnlockQueue.Add(weapon);
        }

        playerColliderWidth = player.GetComponent<Collider2D>().bounds.size.x;
        worldHalfWidth = gameBorder.bounds.extents.x;

        nextWeaponY = Mathf.Max(halfAreaHeight, player.transform.position.y + startPlatformSpacing);
        nextCheckpointY = Mathf.Max(areaHeight, (GetAreaIndex(player.transform.position.y) + 1) * areaHeight);
    }

    private void Update()
    {
        if (cam.Value == null)
            return;

        if(!isInitialized)
        {
            InitializePlatformSource();
            isInitialized = true;
        }

        worldHalfWidth = gameBorder.bounds.extents.x;

        RefreshArea();
        BuildPlatforms();

        hud.UpdateHud(player.transform.position.y);
    }

    /// <summary>
    /// Resets everything thta was generated and restores back to the intial state for when the playr dies.
    /// </summary>
    public void ResetRun()
    {
        ClearSpawnedObjects();

        platformCounter = 0;
        activeArea = -1;
        recentPlatformXs.Clear();
        weaponPickupSpawned = false;
        checkpointPickupSpawned = false;
        nextWeaponY = Mathf.Max((unlockedWeaponCount + 1) * halfAreaHeight, player.transform.position.y + startPlatformSpacing);
        nextCheckpointY = Mathf.Max((GetAreaIndex(player.transform.position.y) + 1) * areaHeight, areaHeight);
        InitializePlatformSource();
        PlaceWeaponPickup();
        PlaceCheckpointPickup();
    }

    /// <summary>
    /// Destroys all spawned objects except the checkpoint platform
    /// </summary>
    private void ClearSpawnedObjects()
    {
        foreach (GameObject obj in spawnedObjects)
        {
            if (obj != null && obj != checkpointPlatform)
                Destroy(obj);
        }

        spawnedObjects.Clear();
        if (checkpointPlatform != null)
            spawnedObjects.Add(checkpointPlatform);
    }

    /// <summary>
    /// Finds the highest platform and then sets the values for the other platforms based on that
    /// </summary>
    private void InitializePlatformSource()
    {
        platformSource = FindHighestGroundObject(out float highestTop);

        if(platformSource == null)
        {
            return;
        }

        BoxCollider2D sourceBox = platformSource.GetComponent<BoxCollider2D>();
        baseGroundWidth = sourceBox.size.x;
        baseGroundHeight = sourceBox.size.y;
        baseGroundOffset = sourceBox.offset;

        nextPlatformY = Mathf.Max(highestTop + startPlatformSpacing, player.transform.position.y + startPlatformSpacing);
        nextEnemyY = Mathf.Max(player.transform.position.y + 1.5f, nextPlatformY + 1.5f);
    }

    /// <summary>
    /// Finds the highest platform and returns the highest object position
    /// </summary>
    /// <param name="highestTop">The highest object position</param>
    /// <returns>GameObject of the highest platform and the highest object position</returns>
    private GameObject FindHighestGroundObject(out float highestTop)
    {
        GameObject[] sceneObjects = FindObjectsByType<GameObject>(FindObjectsInactive.Exclude);
        highestTop = float.NegativeInfinity;
        GameObject highestGround = null;

        foreach (GameObject go in sceneObjects)
        {
            if (!go.name.StartsWith("Ground")) continue;
            if (!go.TryGetComponent(out BoxCollider2D box)) continue;

            float topY = box.bounds.max.y;
            if (topY > highestTop)
            {
                highestTop = topY;
                highestGround = go;
            }
        }

        return highestGround;
    }

    /// <summary>
    /// Changes colours for new areas
    /// </summary>
    private void RefreshArea()
    {
        int areaIdx = GetAreaIndex(player.transform.position.y);
        if (areaIdx == activeArea) return;

        activeArea = areaIdx;
        cam.Value.backgroundColor = areaColors[areaIdx % areaColors.Length];
        platformSource.GetComponent<SpriteRenderer>().color = platformColors[areaIdx % platformColors.Length];
    }

    /// <summary>
    /// Builds platforms in the level based on the player's position and the difficulty.
    /// </summary>
    private void BuildPlatforms()
    {
        float targetY = GetGenerationTargetY();

        while (nextPlatformY < targetY)
        {
            int tier = GetDifficultyTier(nextPlatformY);
            int areaIdx = GetAreaIndex(nextPlatformY);
            float gap = GetPlatformGap(tier);
            float width = GetSmallPlatformWidth(tier);
            float xPos = GetSmallPlatformX(width);

            GameObject platform = CreatePlatform(xPos, nextPlatformY, width, areaIdx);
            platformCounter++;

            PlaceWeaponPickup(platform);
            PlaceCheckpointPickup(platform);
            TrySpawnHazard(xPos, nextPlatformY, gap, areaIdx);

            nextPlatformY += gap;
        }
    }

    /// <summary>
    /// Finds how far above the player the platforms being built should be
    /// </summary>
    /// <returns>The height at which to generate</returns>
    private float GetGenerationTargetY()
    {
        return player.transform.position.y + cam.Value.orthographicSize * 2f * 2.6f;
    }
    
    /// <summary>
    /// Gets the curent difficulty based on height
    /// </summary>
    /// <param name="yPosition">The height</param>
    /// <returns>The difficulty tier</returns>
    private int GetDifficultyTier(float yPosition)
    {
        return Mathf.Max(0, Mathf.FloorToInt(yPosition / halfAreaHeight));
    }

    /// <summary>
    /// Gets the current area index based on height
    /// </summary>
    /// <param name="yPosition">The height</param>
    /// <returns>The area index</returns>
    private int GetAreaIndex(float yPosition)
    {
        return Mathf.Max(0, Mathf.FloorToInt(yPosition / areaHeight));
    }

    /// <summary>
    /// Finds how large the distance between platforms should be based on difficulty/weapons
    /// </summary>
    /// <param name="tier">The difficulty tier</param>
    /// <returns>The value of the distance gap that should be between platforms</returns>
    private float GetPlatformGap(int tier)
    {
        return Mathf.Min(
            startPlatformSpacing + tier * platformSpacingIncrease + unlockedWeaponCount * platformSpacingIncrease,
            1.6f
        );
    }

    /// <summary>
    /// Gets the minimum width of a platform should be
    /// </summary>
    /// <returns>The minimum platform width</returns>
    private float GetMinPlatformWidth()
    {
        return Mathf.Max(playerColliderWidth * playerWidthMultiplier, minSmallPlatformWidth);
    }
    
    /// <summary>
    /// Gets the width based on the difficulty tier
    /// </summary>
    /// <param name="tier">The difficulty tier</param>
    /// <returns>The calculated platform width</returns>
    private float GetSmallPlatformWidth(int tier)
    {
        float minWidth = GetMinPlatformWidth();
        float shrinkProgress = Mathf.Clamp01(tier * smallPlatformScaleStep);
        return Mathf.Lerp(baseSmallPlatformWidth, minWidth, shrinkProgress);
    }

    /// <summary>
    /// Finds a platform x position based on recent platforms
    /// </summary>
    /// <param name="platformWidth">The width of the platform</param>
    /// <returns>The determined best x to place the platform at</returns>
    private float GetSmallPlatformX(float platformWidth)
    {
        float maxX = Mathf.Max(0f, worldHalfWidth - platformWidth * 0.5f);
        float xLimit = Mathf.Min(maxX, worldHalfWidth * smallPlatformHorizontalFactor);
        float bestX = Random.Range(-xLimit, xLimit);
        float bestDistance = -1f;

        for (int i = 0; i < 10; i++)
        {
            float candidate = Random.Range(-xLimit, xLimit);
            float nearestDistance = float.PositiveInfinity;
            foreach (float previousX in recentPlatformXs)
                nearestDistance = Mathf.Min(nearestDistance, Mathf.Abs(candidate - previousX));

            if (nearestDistance > bestDistance)
            {
                bestDistance = nearestDistance;
                bestX = candidate;
            }
        }

        recentPlatformXs.Add(bestX);
        if (recentPlatformXs.Count > 4)
            recentPlatformXs.RemoveAt(0);

        return bestX;
    }

    /// <summary>
    /// Chooses whether to create an obstacle or enemy above a platform
    /// </summary>
    /// <param name="platformX">The x position of the platform</param>
    /// <param name="platformY">The y position of the platform</param>
    /// <param name="gap">The gap between platforms</param>
    /// <param name="areaIdx">The area index</param>
    private void TrySpawnHazard(float platformX, float platformY, float gap, int areaIdx)
    {
        float hazardY = platformY + gap * 0.5f;

        if (platformCounter % 3 == 0 && Random.value > 0.45f)
            CreateObstacle(Random.Range(-worldHalfWidth * 0.34f, worldHalfWidth * 0.34f), hazardY);

        if (platformCounter % platformsBetweenEnemies == 0 && platformY >= nextEnemyY)
        {
            CreateEnemy(platformX + Random.Range(-0.25f, 0.25f), hazardY, areaIdx);
            nextEnemyY = platformY + gap * 2.2f;
        }
    }

    /// <summary>
    /// Creates a platform at a given position with a given width and color
    /// </summary>
    /// <param name="x">x position for the platform</param>
    /// <param name="y">y position for the platform</param>
    /// <param name="width">The width of the platform</param>
    /// <param name="areaIdx">The area index</param>
    /// <param name="trackObject">Whether to track the platform object</param>
    /// <returns>The created platform object</returns>
    private GameObject CreatePlatform(float x, float y, float width, int areaIdx, bool trackObject = true)
    {
        GameObject platformObject;
        if (Random.Range(0f, 1f) < 0.5f)
        {
            platformObject = platformSource;
        }
        else
        {
            platformObject = smallPlatform;
        }
        GameObject plat = Instantiate(platformObject, new Vector3(x, y, platformObject.transform.position.z), Quaternion.identity);
        plat.name = "Generated Platform";
        plat.transform.localScale = new Vector3(width / baseGroundWidth, 1f, 1f);


        plat.GetComponent<SpriteRenderer>().color = platformColors[areaIdx % platformColors.Length];

        if (trackObject)
            spawnedObjects.Add(plat);

        return plat;
    }

    /// <summary>
    /// Creates an enemy at the given position
    /// </summary>
    /// <param name="x">The x position of the enemy</param>
    /// <param name="y">The y position of the enemy</param>
    /// <param name="areaIdx">The area index</param>
    private void CreateEnemy(float x, float y, int areaIdx)
    {
        GameObject prefab;
        if(Random.Range(0f, 1f) < 0.5)
        {
            prefab = enemyPrefab;
        }
        else
        {
            prefab = dashEnemyPrefab;
        }
        GameObject mob = Instantiate(prefab, new Vector3(x, y, 0f), Quaternion.identity);
        mob.name = $"Area {areaIdx} Enemy";
        mob.transform.localScale *= 1f + Mathf.Min(areaIdx, 3) * 0.12f;
        spawnedObjects.Add(mob);
    }

    /// <summary>
    /// Creates an obstacle at the given position
    /// </summary>
    /// <param name="x">The x position of the obstacle</param>
    /// <param name="y">The y position of the obstacle</param>
    private void CreateObstacle(float x, float y)
    {
        GameObject obs = Instantiate(obstaclePrefab, new Vector3(x, y, 0f), Quaternion.identity);
        obs.name = "Generated Obstacle";
        spawnedObjects.Add(obs);
    }

    /// <summary>
    /// Places a weapon pickup if the player has reached the height for it
    /// </summary>
    private void PlaceWeaponPickup()
    {
        if (weaponPickupSpawned || unlockedWeaponCount >= weaponUnlocks.Length)
            return;

        float targetY = Mathf.Max(nextWeaponY, player.transform.position.y + startPlatformSpacing);
        GameObject platform = FindPlatformAtOrAbove(targetY);
        if (platform != null)
            PlaceWeaponPickup(platform);
    }

    /// <summary>
    /// Places a weapon pickup on the given platform if the player has reached the height for it
    /// </summary>
    /// <param name="platform"></param>
    private void PlaceWeaponPickup(GameObject platform)
    {
        if (weaponPickupSpawned || unlockedWeaponCount >= weaponUnlocks.Length || platform.transform.position.y < nextWeaponY)
            return;

        spawnedObjects.Add(WeaponPickup.Create(this, unlockedWeaponCount, weaponUnlockQueue[0], platform));
        weaponPickupSpawned = true;
    }

    /// <summary>
    /// Places a checkpoint pickup if the player has reached the height for it
    /// </summary>
    private void PlaceCheckpointPickup()
    {
        if (checkpointPickupSpawned)
            return;

        float targetY = Mathf.Max(nextCheckpointY, player.transform.position.y + startPlatformSpacing);
        GameObject platform = FindPlatformAtOrAbove(targetY);
        if (platform != null)
            PlaceCheckpointPickup(platform);
    }

    /// <summary>
    /// Places a checkpoint pickup on the given platform if the player has reached the height for it
    /// </summary>
    /// <param name="platform"></param>
    private void PlaceCheckpointPickup(GameObject platform)
    {
        if (checkpointPickupSpawned || platform.transform.position.y < nextCheckpointY)
            return;

        CreateCheckpointPickup(platform);
        checkpointPickupSpawned = true;
    }

    /// <summary>
    /// Finds the lowest platform at or above a height
    /// </summary>
    /// <param name="targetY">The given height</param>
    /// <returns>The lowest platform at or above that height</returns>
    private GameObject FindPlatformAtOrAbove(float targetY)
    {
        GameObject closestPlatform = null;
        float closestY = float.PositiveInfinity;

        foreach (GameObject obj in spawnedObjects)
        {
            if (obj == null || obj.name != "Generated Platform")
                continue;

            float y = obj.transform.position.y;
            if (y >= targetY && y < closestY)
            {
                closestPlatform = obj;
                closestY = y;
            }
        }

        return closestPlatform;
    }

    /// <summary>
    /// Creates a full checkpoint
    /// </summary>
    /// <param name="platform">The platform to place the checkpoint on</param>
    private void CreateCheckpointPickup(GameObject platform)
    {
        GameObject pickup = new GameObject("Checkpoint Marker");
        pickup.transform.position = platform.transform.position + Vector3.up * 0.4f;
        SpriteRenderer renderer = pickup.AddComponent<SpriteRenderer>();
        renderer.sprite = platformSource.GetComponent<SpriteRenderer>().sprite;
        renderer.color = new Color(0.35f, 1f, 0.8f);
        renderer.sortingOrder = 3;
        pickup.transform.localScale = Vector3.one * 0.55f;
        CircleCollider2D collider = pickup.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.12f;
        ProgressionPickup progressionPickup = pickup.AddComponent<ProgressionPickup>();
        progressionPickup.Initialize(this, platform);
        pickup.transform.SetParent(platform.transform, true);
        spawnedObjects.Add(pickup);
    }

    /// <summary>
    /// Unlocks a weapon when it is picked up, readies the next one, and rebuilds platforms
    /// </summary>
    /// <param name="weaponIndex">The index of the weapon to unlock</param>
    /// <param name="weapon">The weapon to unlock</param>
    public void CollectWeapon(int weaponIndex, WeaponMaker weapon)
    {
        if (weaponIndex != unlockedWeaponCount)
            return;

        weaponController.UnlockWeapon(weapon);
        weaponUnlockQueue.RemoveAt(0);
        unlockedWeaponCount++;
        weaponPickupSpawned = false;
        nextWeaponY = (unlockedWeaponCount + 1) * halfAreaHeight;
        RebuildFuturePlatforms();
        hud.ShowPopup($"{weapon.weaponName} UNLOCKED");
        PlaceWeaponPickup();
        PlaceCheckpointPickup();
    }
    
    /// <summary>
    /// Updates the checkpoint platform, moves the player spawn there, and removes platforms before it
    /// </summary>
    /// <param name="platform">The platform of the checkpoint</param>
    public void ReachCheckpoint(GameObject platform)
    {
        if (checkpointPlatform != null && checkpointPlatform != platform)
        {
            spawnedObjects.Remove(checkpointPlatform);
            Destroy(checkpointPlatform);
        }

        checkpointPlatform = platform;
        Vector3 scale = platform.transform.localScale;
        scale.x = Mathf.Max(scale.x, 1.2f / baseGroundWidth);
        platform.transform.localScale = scale;

        player.SetCheckpoint(platform.transform.position + Vector3.up * 0.18f);
        checkpointPickupSpawned = false;
        nextCheckpointY = platform.transform.position.y + areaHeight;
        hud.ShowPopup("CHECKPOINT");
        PlaceCheckpointPickup();
        PruneBelowCutoff(checkpointPlatform.transform.position.y);
    }

    /// <summary>
    /// Rebuilds the platforms above the player after the weapon unlock
    /// </summary>
    private void RebuildFuturePlatforms()
    {
        float playerY = player.transform.position.y;
        float previousY = playerY;
        float closestBelow = float.NegativeInfinity;
        List<GameObject> futurePlatforms = new List<GameObject>();

        foreach (GameObject obj in spawnedObjects)
        {
            if (obj == null || obj.name != "Generated Platform")
                continue;

            float y = obj.transform.position.y;
            if (y <= playerY && y > closestBelow)
                closestBelow = y;
            else if (y > playerY)
                futurePlatforms.Add(obj);
        }

        if (closestBelow > float.NegativeInfinity)
            previousY = closestBelow;

        futurePlatforms.Sort((left, right) => left.transform.position.y.CompareTo(right.transform.position.y));
        foreach (GameObject platform in futurePlatforms)
        {
            previousY += GetPlatformGap(GetDifficultyTier(previousY));
            Vector3 position = platform.transform.position;
            position.y = previousY;
            platform.transform.position = position;
        }

        nextPlatformY = Mathf.Max(nextPlatformY, previousY + GetPlatformGap(GetDifficultyTier(previousY)));
    }

    /// <summary>
    /// Removes spawned objects below the checkpoint
    /// </summary>
    /// <param name="cutoffY">The y of where the pruning is cut off</param>
    private void PruneBelowCutoff(float cutoffY)
    {
        for (int i = spawnedObjects.Count - 1; i >= 0; i--)
        {
            GameObject obj = spawnedObjects[i];
            if (obj == checkpointPlatform)
                continue;

            if (obj == null || obj.transform.position.y < cutoffY)
            {
                if (obj != null && obj.TryGetComponent(out ProgressionPickup checkpointPickup))
                {
                    checkpointPickupSpawned = false;
                }
                else if (obj != null && obj.TryGetComponent(out WeaponPickup weaponPickup) &&
                    weaponPickup.WeaponIndex == unlockedWeaponCount)
                    weaponPickupSpawned = false;

                if (obj != null)
                    Destroy(obj);

                spawnedObjects.RemoveAt(i);
            }
        }

        PlaceWeaponPickup();
        PlaceCheckpointPickup();
    }
}