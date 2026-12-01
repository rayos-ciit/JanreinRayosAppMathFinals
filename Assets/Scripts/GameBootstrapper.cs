using UnityEngine;

public class GameBootstrapper : MonoBehaviour
{
    #region Serialized Fields

    [Header("Configuration")]
    [SerializeField] private GameLevelConfigSO levelConfig;

    [Header("Scene Dependencies")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private PlayerCameraFollow cameraFollow;
    [SerializeField] private GameHudController hudController;

    [Header("Instanced Materials")]
    [SerializeField] private Material playerMaterial;
    [SerializeField] private Material invinciblePlayerMaterial;
    [SerializeField] private Material groundMaterial;
    [SerializeField] private Material obstacleMaterial;
    [SerializeField] private Material instakillHazardMaterial;
    [SerializeField] private Material enemyMaterial;
    [SerializeField] private Material fireballPowerupMaterial;
    [SerializeField] private Material extraLifePowerupMaterial;
    [SerializeField] private Material invincibilityPowerupMaterial;
    [SerializeField] private Material fireballProjectileMaterial;
    [SerializeField] private Material goalMaterial;

    #endregion

    #region Private Fields

    private Mesh proceduralCubeMesh;
    private InstancedBatchRenderer batchRenderer;
    private WorldEntityStore entityStore;
    private EnemyPatrolSystem enemySystem;
    private FireballProjectileSystem fireballSystem;
    private PlayerMotor playerMotor;

    private float remainingTimeSeconds;
    private bool isGameFinished;

    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        EnsureConfigExists();
        InitializeCoreSystems();
        PopulateLevelEntities();
        InitializeCameraAndHud();
    }

    private void Update()
    {
        if (isGameFinished)
        {
            RenderScene();
            return;
        }

        float deltaTime = Time.deltaTime;
        TickSimulation(deltaTime);
        EvaluateWinAndLossConditions();
        RenderScene();
    }

    private void OnDestroy()
    {
        if (proceduralCubeMesh != null)
        {
            Destroy(proceduralCubeMesh);
            proceduralCubeMesh = null;
        }
    }

    #endregion

    #region Private Helpers

    private void EnsureConfigExists()
    {
        if (levelConfig == null)
        {
            levelConfig = ScriptableObject.CreateInstance<GameLevelConfigSO>();
        }

        levelConfig.EnsureDefaultCoursePopulated();
    }

    private void InitializeCoreSystems()
    {
        proceduralCubeMesh = CenteredCubeMeshBuilder.BuildUnitCube();
        batchRenderer = new InstancedBatchRenderer(proceduralCubeMesh);

        CollisionRegistry collisionRegistry = new CollisionRegistry();
        CameraFrustumCuller frustumCuller = new CameraFrustumCuller(
            levelConfig.minCameraDotThreshold,
            levelConfig.maxCameraViewDistance);

        entityStore = new WorldEntityStore(collisionRegistry, frustumCuller);
        enemySystem = new EnemyPatrolSystem(entityStore, collisionRegistry);
        fireballSystem = new FireballProjectileSystem(
            entityStore,
            collisionRegistry,
            enemySystem,
            levelConfig.fireballSpeed,
            levelConfig.fireballMaxRange);

        playerMotor = new PlayerMotor(
            levelConfig,
            entityStore,
            collisionRegistry,
            enemySystem,
            fireballSystem);

        remainingTimeSeconds = levelConfig.countdownSeconds;
    }

    private void PopulateLevelEntities()
    {
        for (int i = 0; i < levelConfig.staticBoxes.Count; i++)
        {
            BoxPlacementData box = levelConfig.staticBoxes[i];
            entityStore.SpawnEntity(box.kind, box.position, Quaternion.identity, box.size);
        }

        for (int i = 0; i < levelConfig.enemies.Count; i++)
        {
            enemySystem.RegisterEnemy(levelConfig.enemies[i]);
        }
    }

    private void InitializeCameraAndHud()
    {
        if (cameraFollow != null)
        {
            cameraFollow.SnapToTarget(playerMotor.position);
        }

        if (hudController != null)
        {
            hudController.InitializeHud();
            hudController.RefreshHud(playerMotor, remainingTimeSeconds);
        }
    }

    private void TickSimulation(float deltaTime)
    {
        remainingTimeSeconds -= deltaTime;
        playerMotor.Tick(deltaTime);
        enemySystem.Tick(deltaTime);
        fireballSystem.Tick(deltaTime);

        if (cameraFollow != null)
        {
            cameraFollow.SetTargetPosition(playerMotor.position);
        }

        if (hudController != null)
        {
            hudController.RefreshHud(playerMotor, remainingTimeSeconds);
        }
    }

    private void EvaluateWinAndLossConditions()
    {
        if (playerMotor.hasWon)
        {
            FinishGame(didWin: true);
            return;
        }

        if (remainingTimeSeconds <= 0f)
        {
            remainingTimeSeconds = 0f;
            playerMotor.ForceKillByTimeout();
        }

        if (playerMotor.isDead)
        {
            FinishGame(didWin: false);
        }
    }

    private void FinishGame(bool didWin)
    {
        isGameFinished = true;
        if (hudController != null)
        {
            hudController.RefreshHud(playerMotor, remainingTimeSeconds);
            hudController.ShowEndState(didWin);
        }
    }

    private void RenderScene()
    {
        if (mainCamera == null)
        {
            return;
        }

        Transform camTransform = mainCamera.transform;
        entityStore.RebuildCulledRenderBatches(camTransform.position, camTransform.forward);

        Material activePlayerMat = playerMotor.isInvincible && invinciblePlayerMaterial != null
            ? invinciblePlayerMaterial
            : playerMaterial;

        batchRenderer.RenderBatchList(entityStore.GetBatchForKind(BoxEntityKind.Player), activePlayerMat);
        batchRenderer.RenderBatchList(entityStore.GetBatchForKind(BoxEntityKind.Ground), groundMaterial);
        batchRenderer.RenderBatchList(entityStore.GetBatchForKind(BoxEntityKind.Obstacle), obstacleMaterial);
        batchRenderer.RenderBatchList(entityStore.GetBatchForKind(BoxEntityKind.InstakillHazard), instakillHazardMaterial);
        batchRenderer.RenderBatchList(entityStore.GetBatchForKind(BoxEntityKind.Enemy), enemyMaterial);
        batchRenderer.RenderBatchList(entityStore.GetBatchForKind(BoxEntityKind.PowerupFireball), fireballPowerupMaterial);
        batchRenderer.RenderBatchList(entityStore.GetBatchForKind(BoxEntityKind.PowerupExtraLife), extraLifePowerupMaterial);
        batchRenderer.RenderBatchList(entityStore.GetBatchForKind(BoxEntityKind.PowerupInvincibility), invincibilityPowerupMaterial);
        batchRenderer.RenderBatchList(entityStore.GetBatchForKind(BoxEntityKind.FireballProjectile), fireballProjectileMaterial);
        batchRenderer.RenderBatchList(entityStore.GetBatchForKind(BoxEntityKind.Goal), goalMaterial);
    }

    #endregion
}