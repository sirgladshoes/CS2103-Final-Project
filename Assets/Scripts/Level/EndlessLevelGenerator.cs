using System.Collections.Generic;
using UnityEngine;

public class EndlessLevelGenerator : MonoBehaviour
{
    [Header("Prefabs & Unlocks")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject obstaclePrefab;
    [SerializeField] private WeaponMaker[] weaponUnlocks;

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

    private PlayerController player;
    private WeaponController weaponController;
    private GameObject platformSource;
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

    private void Start()
    {
        player = GetComponent<PlayerController>();
        weaponController = GetComponentInChildren<WeaponController>();
        cam = Camera.main;
        gameBorder = GameObject.Find("Game Borders").GetComponent<Collider2D>();

        playerColliderWidth = player.GetComponent<Collider2D>().bounds.size.x;
        worldHalfWidth = gameBorder.bounds.extents.x;
        InitializePlatformSource();
    }

    private void Update()
    {
        worldHalfWidth = gameBorder.bounds.extents.x;

        RefreshArea();
        RefreshWeaponUnlocks();
        RefreshBoss();
        BuildPlatforms();
        PruneBelowCutoff(player.transform.position.y - cam.orthographicSize * 3f);
    }

    public void ResetRun()
    {
        ClearSpawnedObjects();
        ClearBoss();

        currentBossArea = 0;
        unlockedWeaponCount = 0;
        platformCounter = 0;
        activeArea = -1;

        weaponController.ResetUnlocks();
        InitializePlatformSource();
    }

    private void ClearSpawnedObjects()
    {
        foreach (GameObject obj in spawnedObjects)
            Destroy(obj);

        spawnedObjects.Clear();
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
        nextEnemyY = Mathf.Max(4f, nextPlatformY + 1.5f);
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

    private void RefreshWeaponUnlocks()
    {
        int targetCount = Mathf.Min(
            weaponUnlocks.Length,
            Mathf.Max(0, Mathf.FloorToInt(player.transform.position.y / halfAreaHeight))
        );

        List<WeaponMaker> weaponUnlockQueue = new List<WeaponMaker>();
        for(int i = 0; i< targetCount; i++){
            weaponUnlockQueue.Add(weaponUnlocks[i]);
        }
        
        while (weaponUnlockQueue.Count > 0)
        {
            weaponController.UnlockWeapon(weaponUnlockQueue[0]);
            weaponUnlockQueue.RemoveAt(0);
        }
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

            CreatePlatform(xPos, nextPlatformY, width, areaIdx);
            platformCounter++;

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
        return startPlatformSpacing + tier * platformSpacingIncrease;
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
        return Random.Range(-xLimit, xLimit);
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
        GameObject plat = Instantiate(platformSource, new Vector3(x, y, platformSource.transform.position.z), Quaternion.identity);
        plat.name = "Generated Platform";
        plat.transform.localScale = new Vector3(width / baseGroundWidth, 1f, 1f);

        BoxCollider2D box = plat.GetComponent<BoxCollider2D>();
        box.size = new Vector2(baseGroundWidth, baseGroundHeight);
        box.offset = baseGroundOffset;

        plat.GetComponent<SpriteRenderer>().color = platformColors[areaIdx % platformColors.Length];

        if (trackObject)
            spawnedObjects.Add(plat);

        return plat;
    }

    private void CreateEnemy(float x, float y, int areaIdx)
    {
        GameObject mob = Instantiate(enemyPrefab, new Vector3(x, y, 0f), Quaternion.identity);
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

    private void PruneBelowCutoff(float cutoffY)
    {
        for (int i = spawnedObjects.Count - 1; i >= 0; i--)
        {
            GameObject obj = spawnedObjects[i];
            if (obj == null || obj.transform.position.y < cutoffY)
            {
                if (obj != null)
                    Destroy(obj);

                spawnedObjects.RemoveAt(i);
            }
        }
    }
}