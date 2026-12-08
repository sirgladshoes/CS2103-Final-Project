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

    [Header("Bosses")]
    [SerializeField] private float bossSpawnLead = 2.4f;
    [SerializeField] private float bossHeight = 60f;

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
    private RunHud hud;
    private GameObject platformSource;
    private GameObject checkpointPlatform;
    private Camera cam;
    private Collider2D gameBorder;

    private float baseGroundWidth;
    private float baseGroundHeight;
    private Vector2 baseGroundOffset;
    private float playerColliderWidth;
    private float worldHalfWidth;

    private float nextPlatformY;
    private float nextEnemyY;
    private float activeGateY;
    private int platformCounter;
    private int unlockedWeaponCount;
    private int currentBossArea;
    private int activeArea = -1;
    private GameObject activeBoss;
    private GameObject bossGate;
    private float nextWeaponY;
    private float nextCheckpointY;
    private bool weaponPickupSpawned;
    private bool checkpointPickupSpawned;

    private void Start()
    {
        player = GetComponent<PlayerController>();
        weaponController = GetComponentInChildren<WeaponController>();
        cam = Camera.main;
        gameBorder = GameObject.Find("Game Borders").GetComponent<Collider2D>();

        foreach(WeaponMaker weapon in weaponUnlocks)
        {
            weaponUnlockQueue.Add(weapon);
        }

        playerColliderWidth = player.GetComponent<Collider2D>().bounds.size.x;
        worldHalfWidth = gameBorder.bounds.extents.x;
        hud = gameObject.AddComponent<RunHud>();
        hud.Initialize();
        currentBossArea = GetAreaIndex(player.transform.position.y);
        nextWeaponY = Mathf.Max(halfAreaHeight, player.transform.position.y + startPlatformSpacing);
        nextCheckpointY = Mathf.Max(areaHeight, (currentBossArea + 1) * areaHeight);
        InitializePlatformSource();
    }

    private void Update()
    {
        worldHalfWidth = gameBorder.bounds.extents.x;

        RefreshArea();
        RefreshBoss();
        BuildPlatforms();
        float cutoffY = player.transform.position.y - cam.orthographicSize * 3f;
        if (checkpointPlatform != null)
            cutoffY = Mathf.Max(cutoffY, checkpointPlatform.transform.position.y - cam.orthographicSize);
        PruneBelowCutoff(cutoffY);
        hud.UpdateScore(player.transform.position.y);
    }

    public void ResetRun()
    {
        ClearSpawnedObjects();
        ClearBoss();

        currentBossArea = GetAreaIndex(player.transform.position.y);
        platformCounter = 0;
        activeArea = -1;
        recentPlatformXs.Clear();
        weaponPickupSpawned = false;
        checkpointPickupSpawned = false;
        nextWeaponY = Mathf.Max((unlockedWeaponCount + 1) * halfAreaHeight, player.transform.position.y + startPlatformSpacing);
        nextCheckpointY = Mathf.Max((currentBossArea + 1) * areaHeight, areaHeight);
        InitializePlatformSource();
        PlaceWeaponPickup();
        PlaceCheckpointPickup();
    }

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

    private void ClearBoss()
    {
        Destroy(activeBoss);
        Destroy(bossGate);
        activeBoss = null;
        bossGate = null;
    }

    private void InitializePlatformSource()
    {
        platformSource = FindHighestGroundObject(out float highestTop);

        BoxCollider2D sourceBox = platformSource.GetComponent<BoxCollider2D>();
        baseGroundWidth = sourceBox.size.x;
        baseGroundHeight = sourceBox.size.y;
        baseGroundOffset = sourceBox.offset;

        nextPlatformY = Mathf.Max(highestTop + startPlatformSpacing, player.transform.position.y + startPlatformSpacing);
        nextEnemyY = Mathf.Max(player.transform.position.y + 1.5f, nextPlatformY + 1.5f);
    }

    private GameObject FindHighestGroundObject(out float highestTop)
    {
        GameObject[] sceneObjects = FindObjectsByType<GameObject>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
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

    private void RefreshArea()
    {
        int areaIdx = GetAreaIndex(player.transform.position.y);
        if (areaIdx == activeArea) return;

        activeArea = areaIdx;
        cam.backgroundColor = areaColors[areaIdx % areaColors.Length];
        platformSource.GetComponent<SpriteRenderer>().color = platformColors[areaIdx % platformColors.Length];
    }

    private void RefreshBoss()
    {
        if (activeBoss != null)
        {
            player.SetHeightLimit(activeGateY - 0.04f);
            return;
        }

        player.SetHeightLimit(float.PositiveInfinity);

        if (bossGate != null)
        {
            Destroy(bossGate);
            bossGate = null;
        }

        int upcomingArea = Mathf.Max(1, GetAreaIndex(player.transform.position.y) + 1);
        float gateY = upcomingArea * areaHeight - 0.35f;

        if (upcomingArea > currentBossArea && player.transform.position.y >= gateY - bossSpawnLead)
            SpawnBoss(upcomingArea, gateY);
    }

    private void SpawnBoss(int areaIdx, float gateY)
    {
        currentBossArea = areaIdx;
        activeGateY = gateY;

        activeBoss = Instantiate(enemyPrefab, new Vector3(0f, gateY - 0.72f, 0f), Quaternion.identity);
        activeBoss.name = $"Area {areaIdx} Boss";
        activeBoss.transform.localScale *= 2.25f;
        activeBoss.GetComponent<DamageComponent>().SetMaxHealth(bossHeight);

        bossGate = CreatePlatform(0f, gateY, worldHalfWidth * 2.15f, areaIdx, trackObject: false);
        bossGate.name = $"Area {areaIdx} Checkpoint Gate";
        bossGate.GetComponent<Collider2D>().isTrigger = true;

        player.SetHeightLimit(gateY - 0.04f);
    }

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

    private float GetGenerationTargetY()
    {
        float targetY = player.transform.position.y + cam.orthographicSize * 2f * 2.6f;
        if (activeBoss != null)
            targetY = Mathf.Min(targetY, activeGateY - 0.25f);

        return targetY;
    }

    private int GetDifficultyTier(float yPosition)
    {
        return Mathf.Max(0, Mathf.FloorToInt(yPosition / halfAreaHeight));
    }

    private int GetAreaIndex(float yPosition)
    {
        return Mathf.Max(0, Mathf.FloorToInt(yPosition / areaHeight));
    }

    private float GetPlatformGap(int tier)
    {
        return Mathf.Min(
            startPlatformSpacing + tier * platformSpacingIncrease + unlockedWeaponCount * platformSpacingIncrease,
            1.6f
        );
    }

    private float GetMinPlatformWidth()
    {
        return Mathf.Max(playerColliderWidth * playerWidthMultiplier, minSmallPlatformWidth);
    }

    private float GetSmallPlatformWidth(int tier)
    {
        float minWidth = GetMinPlatformWidth();
        float shrinkProgress = Mathf.Clamp01(tier * smallPlatformScaleStep);
        return Mathf.Lerp(baseSmallPlatformWidth, minWidth, shrinkProgress);
    }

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

    private void CreateObstacle(float x, float y)
    {
        GameObject obs = Instantiate(obstaclePrefab, new Vector3(x, y, 0f), Quaternion.identity);
        obs.name = "Generated Obstacle";
        spawnedObjects.Add(obs);
    }

    private void PlaceWeaponPickup()
    {
        if (weaponPickupSpawned || unlockedWeaponCount >= weaponUnlocks.Length)
            return;

        float targetY = Mathf.Max(nextWeaponY, player.transform.position.y + startPlatformSpacing);
        GameObject platform = FindPlatformAtOrAbove(targetY);
        if (platform != null)
            PlaceWeaponPickup(platform);
    }

    private void PlaceWeaponPickup(GameObject platform)
    {
        if (weaponPickupSpawned || unlockedWeaponCount >= weaponUnlocks.Length || platform.transform.position.y < nextWeaponY)
            return;

        spawnedObjects.Add(WeaponPickup.Create(this, unlockedWeaponCount, weaponUnlockQueue[0], platform));
        weaponPickupSpawned = true;
    }

    private void PlaceCheckpointPickup()
    {
        if (checkpointPickupSpawned)
            return;

        float targetY = Mathf.Max(nextCheckpointY, player.transform.position.y + startPlatformSpacing);
        GameObject platform = FindPlatformAtOrAbove(targetY);
        if (platform != null)
            PlaceCheckpointPickup(platform);
    }

    private void PlaceCheckpointPickup(GameObject platform)
    {
        if (checkpointPickupSpawned || platform.transform.position.y < nextCheckpointY)
            return;

        CreateCheckpointPickup(platform);
        checkpointPickupSpawned = true;
    }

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
    }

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