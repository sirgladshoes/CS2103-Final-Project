using System.Collections.Generic;
using UnityEngine;

public class EndlessLevelGenerator : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject obstaclePrefab;
    [SerializeField] private WeaponMaker[] weaponUnlocks;
    [SerializeField] private float areaHeight = 12f;
    [SerializeField] private float halfAreaHeight = 6f;
    [SerializeField] private float startPlatformSpacing = 0.68f;
    [SerializeField] private float platformSpacingIncrease = 0.12f;
    [SerializeField] private float bossSpawnLead = 2.4f;
    [SerializeField] private float bossHeight = 60f;
    [SerializeField] private int platformsBetweenEnemies = 4;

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

    private readonly List<GameObject> spawnedObjects = new List<GameObject>();
    private GameObject activeBoss;
    private GameObject bossGate;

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

    private void Start()
    {
        player = GetComponent<PlayerController>();
        weaponController = GetComponentInChildren<WeaponController>();
        cam = Camera.main;
        gameBorder = GameObject.Find("Game Borders").GetComponent<Collider2D>();

        playerColliderWidth = player.GetComponent<Collider2D>().bounds.size.x;
        worldHalfWidth = gameBorder.bounds.extents.x;
        GrabPlatformSource();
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
        foreach (GameObject obj in spawnedObjects)
            Destroy(obj);
        spawnedObjects.Clear();

        Destroy(activeBoss);
        Destroy(bossGate);
        activeBoss = null;
        bossGate = null;

        currentBossArea = 0;
        unlockedWeaponCount = 0;
        platformCounter = 0;
        activeArea = -1;

        weaponController.ResetUnlocks();
        GrabPlatformSource();
    }

    private void GrabPlatformSource()
    {
        GameObject[] sceneObjects = FindObjectsByType<GameObject>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        float highestTop = float.NegativeInfinity;

        foreach (GameObject go in sceneObjects)
        {
            if (!go.name.StartsWith("Ground")) continue;
            if (!go.TryGetComponent(out BoxCollider2D box)) continue;

            float topY = box.bounds.max.y;
            if (topY > highestTop)
            {
                highestTop = topY;
                platformSource = go;
            }
        }

        BoxCollider2D sourceBox = platformSource.GetComponent<BoxCollider2D>();
        baseGroundWidth = sourceBox.size.x;
        baseGroundHeight = sourceBox.size.y;
        baseGroundOffset = sourceBox.offset;

        nextPlatformY = Mathf.Max(highestTop + startPlatformSpacing, player.transform.position.y + startPlatformSpacing);
        nextEnemyY = Mathf.Max(4f, nextPlatformY + 1.5f);
    }

    private void RefreshArea()
    {
        int areaIdx = Mathf.Max(0, Mathf.FloorToInt(player.transform.position.y / areaHeight));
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

        while (unlockedWeaponCount < targetCount)
        {
            weaponController.UnlockWeapon(weaponUnlocks[unlockedWeaponCount]);
            unlockedWeaponCount++;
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

        int upcomingArea = Mathf.Max(1, Mathf.FloorToInt(player.transform.position.y / areaHeight) + 1);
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

        bossGate = MakePlatform(0f, gateY, worldHalfWidth * 2.15f, areaIdx);
        bossGate.name = $"Area {areaIdx} Checkpoint Gate";
        bossGate.GetComponent<Collider2D>().isTrigger = true;
        spawnedObjects.Remove(bossGate);

        player.SetHeightLimit(gateY - 0.04f);
    }

    private void BuildPlatforms()
    {
        float targetY = player.transform.position.y + cam.orthographicSize * 2f * 2.6f;
        if (activeBoss != null)
            targetY = Mathf.Min(targetY, activeGateY - 0.25f);

        float minPlatformWidth = Mathf.Max(playerColliderWidth * 2.2f, 0.46f);
        float maxX = Mathf.Max(0f, worldHalfWidth - minPlatformWidth * 0.5f);

        while (nextPlatformY < targetY)
        {
            int tier = Mathf.Max(0, Mathf.FloorToInt(nextPlatformY / halfAreaHeight));
            float gap = startPlatformSpacing + tier * platformSpacingIncrease;
            float width = Mathf.Lerp(0.70f, minPlatformWidth, Mathf.Clamp01(tier * 0.3f));
            float xLimit = Mathf.Min(maxX, worldHalfWidth * 0.38f);
            float xPos = Random.Range(-xLimit, xLimit);
            int areaIdx = Mathf.Max(0, Mathf.FloorToInt(nextPlatformY / areaHeight));

            MakePlatform(xPos, nextPlatformY, width, areaIdx);
            platformCounter++;

            if (platformCounter % 3 == 0 && Random.value > 0.45f)
                MakeObstacle(Random.Range(-worldHalfWidth * 0.34f, worldHalfWidth * 0.34f), nextPlatformY + gap * 0.5f);

            if (platformCounter % platformsBetweenEnemies == 0 && nextPlatformY >= nextEnemyY)
            {
                MakeEnemy(xPos + Random.Range(-0.25f, 0.25f), nextPlatformY + gap * 0.5f, areaIdx);
                nextEnemyY = nextPlatformY + gap * 2.2f;
            }

            nextPlatformY += gap;
        }
    }

    private GameObject MakePlatform(float x, float y, float width, int areaIdx)
    {
        GameObject plat = Instantiate(platformSource, new Vector3(x, y, platformSource.transform.position.z), Quaternion.identity);
        plat.name = "Generated Platform";
        plat.transform.localScale = new Vector3(width / baseGroundWidth, 1f, 1f);

        BoxCollider2D box = plat.GetComponent<BoxCollider2D>();
        box.size = new Vector2(baseGroundWidth, baseGroundHeight);
        box.offset = baseGroundOffset;

        plat.GetComponent<SpriteRenderer>().color = platformColors[areaIdx % platformColors.Length];
        spawnedObjects.Add(plat);
        return plat;
    }

    private void MakeEnemy(float x, float y, int areaIdx)
    {
        GameObject mob = Instantiate(enemyPrefab, new Vector3(x, y, 0f), Quaternion.identity);
        mob.name = $"Area {areaIdx} Enemy";
        mob.transform.localScale *= 1f + Mathf.Min(areaIdx, 3) * 0.12f;
        spawnedObjects.Add(mob);
    }

    private void MakeObstacle(float x, float y)
    {
        GameObject obs = Instantiate(obstaclePrefab, new Vector3(x, y, 0f), Quaternion.identity);
        obs.name = "Generated Obstacle";
        obs.transform.localScale = Vector3.one * Random.Range(0.16f, 0.24f);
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