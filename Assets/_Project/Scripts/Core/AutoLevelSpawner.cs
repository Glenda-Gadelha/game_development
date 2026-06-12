using UnityEngine;

public class AutoLevelSpawner : MonoBehaviour
{
    [SerializeField] private bool generateOnlyIfNoPlayer = true;
    [SerializeField] private bool destroySpawnerAfterBuild = true;

    private const string RootName = "_AUTO_LEVEL_ROOT";
    private Transform root;
    private Sprite cachedSprite;

    private void Start()
    {
        if (generateOnlyIfNoPlayer && GameObject.FindGameObjectWithTag("Player") != null)
        {
            if (destroySpawnerAfterBuild)
            {
                Destroy(gameObject);
            }

            return;
        }

        BuildGeneratedLevel();

        if (destroySpawnerAfterBuild)
        {
            Destroy(gameObject);
        }
    }

    private void BuildGeneratedLevel()
    {
        CleanupOldGeneratedLevel();

        GameObject rootObject = new GameObject(RootName);
        root = rootObject.transform;

        Camera mainCamera = EnsureCamera();
        Transform player = CreatePlayer();

        CameraFollow2D follow = mainCamera.GetComponent<CameraFollow2D>();
        if (follow == null)
        {
            follow = mainCamera.gameObject.AddComponent<CameraFollow2D>();
        }
        follow.SetTarget(player);

        int levelIndex = SceneController.Instance != null ? SceneController.Instance.GetCurrentLevelIndex() : 0;

        BuildLevelGeometry(levelIndex);
        BuildLevelEntities(levelIndex);
        CreateKillZone(new Vector2(0f, -8.5f), new Vector2(160f, 1f));
    }

    private Camera EnsureCamera()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            mainCamera = cameraObject.AddComponent<Camera>();
            cameraObject.tag = "MainCamera";
        }

        mainCamera.orthographic = true;
        mainCamera.orthographicSize = 6f;
        mainCamera.transform.position = new Vector3(0f, 1.5f, -10f);

        return mainCamera;
    }

    private Transform CreatePlayer()
    {
        GameObject player = new GameObject("Player");
        player.transform.SetParent(root, true);
        player.tag = "Player";

        player.transform.position = new Vector3(-8f, -1.8f, 0f);

        SpriteRenderer renderer = player.AddComponent<SpriteRenderer>();
        renderer.sprite = GetSprite();
        renderer.color = new Color(0.25f, 0.85f, 0.95f);
        renderer.sortingOrder = 2;

        Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 2.2f;
        rb.freezeRotation = true;

        CapsuleCollider2D playerCollider = player.AddComponent<CapsuleCollider2D>();
        playerCollider.size = new Vector2(0.8f, 1.7f);

        Animator animator = player.AddComponent<Animator>();
        player.AddComponent<PlayerInput>();
        PlayerController controller = player.AddComponent<PlayerController>();
        PlayerHealth health = player.AddComponent<PlayerHealth>();

        GameObject groundCheckObject = new GameObject("GroundCheck");
        groundCheckObject.transform.SetParent(player.transform, false);
        groundCheckObject.transform.localPosition = new Vector3(0f, -0.9f, 0f);

        controller.Configure(groundCheckObject.transform, ~0, animator);
        health.SetInitialSpawn(player.transform);

        return player.transform;
    }

    private void BuildLevelGeometry(int levelIndex)
    {
        float baseGroundWidth = 24f;
        CreatePlatform("Ground", new Vector2(0f, -2.8f), new Vector2(baseGroundWidth, 1f), new Color(0.2f, 0.2f, 0.2f));

        switch (levelIndex)
        {
            case 0:
                CreatePlatform("L1_P1", new Vector2(-2f, -0.8f), new Vector2(3f, 0.6f), new Color(0.32f, 0.32f, 0.32f));
                CreatePlatform("L1_P2", new Vector2(3f, 0.4f), new Vector2(3.2f, 0.6f), new Color(0.34f, 0.34f, 0.34f));
                CreatePlatform("L1_P3", new Vector2(8f, 1.6f), new Vector2(3f, 0.6f), new Color(0.36f, 0.36f, 0.36f));
                CreateLadder(new Vector2(3f, -1.65f), new Vector2(0.9f, 2.2f));
                break;
            case 1:
                CreatePlatform("L2_P1", new Vector2(-3f, -0.6f), new Vector2(2.6f, 0.6f), new Color(0.33f, 0.33f, 0.33f));
                CreatePlatform("L2_P2", new Vector2(1.2f, 0.8f), new Vector2(2.4f, 0.6f), new Color(0.35f, 0.35f, 0.35f));
                CreatePlatform("L2_P3", new Vector2(5.5f, -0.1f), new Vector2(2.5f, 0.6f), new Color(0.36f, 0.36f, 0.36f));
                CreatePlatform("L2_P4", new Vector2(9f, 1.6f), new Vector2(2.2f, 0.6f), new Color(0.37f, 0.37f, 0.37f));
                CreateLadder(new Vector2(1.2f, -1.65f), new Vector2(0.8f, 2.5f));
                CreateLadder(new Vector2(5.5f, -1.3f), new Vector2(0.8f, 1.8f));
                break;
            case 2:
                CreatePlatform("L3_P1", new Vector2(-4f, -0.9f), new Vector2(2.2f, 0.55f), new Color(0.34f, 0.34f, 0.34f));
                CreatePlatform("L3_P2", new Vector2(-0.3f, 0.5f), new Vector2(1.9f, 0.5f), new Color(0.36f, 0.36f, 0.36f));
                CreatePlatform("L3_P3", new Vector2(3.3f, -0.15f), new Vector2(1.9f, 0.5f), new Color(0.38f, 0.38f, 0.38f));
                CreatePlatform("L3_P4", new Vector2(6.7f, 1.1f), new Vector2(1.8f, 0.5f), new Color(0.4f, 0.4f, 0.4f));
                CreatePlatform("L3_P5", new Vector2(10.1f, 2.2f), new Vector2(1.8f, 0.5f), new Color(0.42f, 0.42f, 0.42f));
                CreateLadder(new Vector2(-0.3f, -1.65f), new Vector2(0.8f, 2.2f));
                CreateLadder(new Vector2(6.7f, -1.2f), new Vector2(0.75f, 2.1f));
                break;
            case 3:
                CreatePlatform("L4_P1", new Vector2(-4.2f, -0.9f), new Vector2(2f, 0.5f), new Color(0.35f, 0.35f, 0.35f));
                CreatePlatform("L4_P2", new Vector2(-1f, 0.6f), new Vector2(1.8f, 0.5f), new Color(0.37f, 0.37f, 0.37f));
                CreatePlatform("L4_P3", new Vector2(2f, -0.2f), new Vector2(1.8f, 0.5f), new Color(0.39f, 0.39f, 0.39f));
                CreatePlatform("L4_P4", new Vector2(4.8f, 1.2f), new Vector2(1.6f, 0.5f), new Color(0.41f, 0.41f, 0.41f));
                CreatePlatform("L4_P5", new Vector2(7.6f, -0.1f), new Vector2(1.6f, 0.5f), new Color(0.43f, 0.43f, 0.43f));
                CreatePlatform("L4_P6", new Vector2(10.2f, 1.9f), new Vector2(1.4f, 0.5f), new Color(0.45f, 0.45f, 0.45f));
                CreateLadder(new Vector2(-1f, -1.65f), new Vector2(0.75f, 2.3f));
                CreateLadder(new Vector2(4.8f, -1.35f), new Vector2(0.7f, 2.3f));
                CreateLadder(new Vector2(10.2f, -0.8f), new Vector2(0.7f, 2.4f));
                break;
            default:
                CreatePlatform("L5_P1", new Vector2(-4.6f, -0.95f), new Vector2(1.8f, 0.5f), new Color(0.36f, 0.36f, 0.36f));
                CreatePlatform("L5_P2", new Vector2(-1.7f, 0.75f), new Vector2(1.6f, 0.5f), new Color(0.38f, 0.38f, 0.38f));
                CreatePlatform("L5_P3", new Vector2(1.1f, -0.35f), new Vector2(1.5f, 0.5f), new Color(0.4f, 0.4f, 0.4f));
                CreatePlatform("L5_P4", new Vector2(3.8f, 1.25f), new Vector2(1.4f, 0.5f), new Color(0.42f, 0.42f, 0.42f));
                CreatePlatform("L5_P5", new Vector2(6.2f, -0.35f), new Vector2(1.3f, 0.5f), new Color(0.44f, 0.44f, 0.44f));
                CreatePlatform("L5_P6", new Vector2(8.5f, 1.45f), new Vector2(1.2f, 0.5f), new Color(0.46f, 0.46f, 0.46f));
                CreatePlatform("L5_P7", new Vector2(10.8f, 2.5f), new Vector2(1.1f, 0.5f), new Color(0.48f, 0.48f, 0.48f));
                CreateLadder(new Vector2(-1.7f, -1.55f), new Vector2(0.68f, 2.45f));
                CreateLadder(new Vector2(3.8f, -1.15f), new Vector2(0.65f, 2.4f));
                CreateLadder(new Vector2(8.5f, -1f), new Vector2(0.65f, 2.5f));
                break;
        }
    }

    private void BuildLevelEntities(int levelIndex)
    {
        int enemyCount = Mathf.Clamp(levelIndex + 1, 1, 5);
        int collectibleCount = Mathf.Clamp(3 + (levelIndex * 2), 3, 12);
        int trapCount = Mathf.Clamp(1 + levelIndex, 1, 5);

        for (int i = 0; i < collectibleCount; i++)
        {
            float x = -6f + (i * 1.4f);
            float y = (i % 2 == 0) ? -1.3f : 0.9f + (0.12f * levelIndex);
            CreateCollectible(new Vector2(x, y));
        }

        for (int i = 0; i < trapCount; i++)
        {
            float x = 2.2f + (i * 2.1f);
            float width = Mathf.Lerp(0.8f, 1.6f, levelIndex / 4f);
            CreateDamageZone(new Vector2(x, -2f), new Vector2(width, 0.45f));
        }

        for (int i = 0; i < enemyCount; i++)
        {
            float centerX = -1.5f + (i * 2.8f);
            float patrolHalfWidth = 0.9f + (levelIndex * 0.25f);
            CreateEnemy(new Vector2(centerX, -1.8f), centerX - patrolHalfWidth, centerX + patrolHalfWidth);
        }

        CreateCheckpoint(new Vector2(5.7f, -1.8f));
        CreateLevelGoal(new Vector2(13.2f, 2.8f), new Vector2(1f, 2.2f));
    }

    private void CreatePlatform(string name, Vector2 position, Vector2 size, Color color)
    {
        GameObject platform = new GameObject(name);
        platform.transform.SetParent(root, true);
        platform.transform.position = position;

        SpriteRenderer renderer = platform.AddComponent<SpriteRenderer>();
        renderer.sprite = GetSprite();
        renderer.color = color;

        platform.transform.localScale = new Vector3(size.x, size.y, 1f);

        BoxCollider2D collider = platform.AddComponent<BoxCollider2D>();
        collider.size = Vector2.one;
    }

    private void CreateLadder(Vector2 position, Vector2 size)
    {
        GameObject ladder = new GameObject("Ladder");
        ladder.transform.SetParent(root, true);
        ladder.transform.position = position;

        SpriteRenderer renderer = ladder.AddComponent<SpriteRenderer>();
        renderer.sprite = GetSprite();
        renderer.color = new Color(0.72f, 0.55f, 0.3f, 0.9f);

        ladder.transform.localScale = new Vector3(size.x, size.y, 1f);

        BoxCollider2D ladderCollider = ladder.AddComponent<BoxCollider2D>();
        ladderCollider.isTrigger = true;
        ladder.AddComponent<LadderZone>();
    }

    private void CreateCollectible(Vector2 position)
    {
        GameObject collectible = new GameObject("Collectible");
        collectible.transform.SetParent(root, true);
        collectible.transform.position = position;

        SpriteRenderer renderer = collectible.AddComponent<SpriteRenderer>();
        renderer.sprite = GetSprite();
        renderer.color = new Color(1f, 0.85f, 0.2f);
        renderer.sortingOrder = 3;

        collectible.transform.localScale = new Vector3(0.35f, 0.35f, 1f);

        CircleCollider2D collectibleCollider = collectible.AddComponent<CircleCollider2D>();
        collectibleCollider.isTrigger = true;

        collectible.AddComponent<CollectibleItem>();
    }

    private void CreateCheckpoint(Vector2 position)
    {
        GameObject checkpoint = new GameObject("Checkpoint");
        checkpoint.transform.SetParent(root, true);
        checkpoint.transform.position = position;

        SpriteRenderer renderer = checkpoint.AddComponent<SpriteRenderer>();
        renderer.sprite = GetSprite();
        renderer.color = new Color(0.3f, 1f, 0.6f);

        checkpoint.transform.localScale = new Vector3(0.65f, 1.3f, 1f);

        BoxCollider2D checkpointCollider = checkpoint.AddComponent<BoxCollider2D>();
        checkpointCollider.isTrigger = true;

        checkpoint.AddComponent<Checkpoint>();
    }

    private void CreateEnemy(Vector2 position, float leftX, float rightX)
    {
        GameObject enemy = new GameObject("Enemy");
        enemy.transform.SetParent(root, true);
        enemy.transform.position = position;

        SpriteRenderer renderer = enemy.AddComponent<SpriteRenderer>();
        renderer.sprite = GetSprite();
        renderer.color = new Color(0.95f, 0.35f, 0.35f);
        renderer.sortingOrder = 2;

        enemy.transform.localScale = new Vector3(0.9f, 0.9f, 1f);

        Rigidbody2D rb = enemy.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.gravityScale = 1.8f;

        enemy.AddComponent<BoxCollider2D>();

        EnemyPatrol patrol = enemy.AddComponent<EnemyPatrol>();

        Transform pointA = new GameObject("PatrolPoint_A").transform;
        pointA.SetParent(root, true);
        pointA.position = new Vector3(leftX, position.y, 0f);

        Transform pointB = new GameObject("PatrolPoint_B").transform;
        pointB.SetParent(root, true);
        pointB.position = new Vector3(rightX, position.y, 0f);

        patrol.ConfigurePatrolPoints(pointA, pointB);
    }

    private void CreateDamageZone(Vector2 position, Vector2 size)
    {
        GameObject spikes = new GameObject("DamageZone");
        spikes.transform.SetParent(root, true);
        spikes.transform.position = position;
        spikes.transform.localScale = new Vector3(size.x, size.y, 1f);

        SpriteRenderer renderer = spikes.AddComponent<SpriteRenderer>();
        renderer.sprite = GetSprite();
        renderer.color = new Color(0.85f, 0.1f, 0.1f);

        BoxCollider2D damageCollider = spikes.AddComponent<BoxCollider2D>();
        damageCollider.isTrigger = true;

        spikes.AddComponent<DamageZone>();
    }

    private void CreateKillZone(Vector2 position, Vector2 size)
    {
        GameObject killZone = new GameObject("KillZone");
        killZone.transform.SetParent(root, true);
        killZone.transform.position = position;
        killZone.transform.localScale = new Vector3(size.x, size.y, 1f);

        BoxCollider2D killCollider = killZone.AddComponent<BoxCollider2D>();
        killCollider.isTrigger = true;

        killZone.AddComponent<KillZone>();
    }

    private void CreateLevelGoal(Vector2 position, Vector2 size)
    {
        GameObject goal = new GameObject("LevelGoal");
        goal.transform.SetParent(root, true);
        goal.transform.position = position;
        goal.transform.localScale = new Vector3(size.x, size.y, 1f);

        SpriteRenderer renderer = goal.AddComponent<SpriteRenderer>();
        renderer.sprite = GetSprite();
        renderer.color = new Color(0.4f, 0.65f, 1f, 0.85f);

        BoxCollider2D goalCollider = goal.AddComponent<BoxCollider2D>();
        goalCollider.isTrigger = true;

        goal.AddComponent<LevelGoal>();
    }

    private void CleanupOldGeneratedLevel()
    {
        GameObject existingRoot = GameObject.Find(RootName);
        if (existingRoot != null)
        {
            Destroy(existingRoot);
        }

        GameObject existingPlayer = GameObject.FindGameObjectWithTag("Player");
        if (existingPlayer != null)
        {
            Destroy(existingPlayer);
        }
    }

    private Sprite GetSprite()
    {
        if (cachedSprite != null)
        {
            return cachedSprite;
        }

        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();

        cachedSprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        return cachedSprite;
    }
}
