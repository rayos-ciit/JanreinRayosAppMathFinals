using System.Collections.Generic;
using UnityEngine;

public class PlayerMotor
{
    #region Properties

    public Vector3 position { get; private set; }
    public int currentHp { get; private set; }
    public int fireballCharges { get; private set; }
    public bool isInvincible => remainingInvincibilitySeconds > 0f;
    public float remainingInvincibilitySeconds { get; private set; }
    public bool hasWon { get; private set; }
    public bool isDead => currentHp <= 0;

    #endregion

    #region Private Fields

    private const float AirSteerAcceleration = 36f;
    private const float AirBrakeDeceleration = 52f;
    private const float AirReleaseDrag = 26f;

    private readonly GameLevelConfigSO config;
    private readonly WorldEntityStore entityStore;
    private readonly CollisionRegistry collisionRegistry;
    private readonly EnemyPatrolSystem enemySystem;
    private readonly FireballProjectileSystem fireballSystem;
    private readonly int playerColliderId;
    private readonly List<AABBBounds> overlapBuffer = new List<AABBBounds>();

    private Vector3 velocity;
    private bool isGrounded;
    private float coyoteTimeCounter;
    private float facingDirectionX = 1f;
    private float damageCooldownTimer;

    #endregion

    #region Constructors

    public PlayerMotor(
        GameLevelConfigSO config,
        WorldEntityStore entityStore,
        CollisionRegistry collisionRegistry,
        EnemyPatrolSystem enemySystem,
        FireballProjectileSystem fireballSystem)
    {
        this.config = config;
        this.entityStore = entityStore;
        this.collisionRegistry = collisionRegistry;
        this.enemySystem = enemySystem;
        this.fireballSystem = fireballSystem;

        position = config.playerStartPosition;
        currentHp = config.startingHp;
        playerColliderId = entityStore.SpawnEntity(
            BoxEntityKind.Player,
            position,
            Quaternion.identity,
            config.playerSize);
    }

    #endregion

    #region Public Methods

    public void Tick(float deltaTime)
    {
        if (isDead || hasWon)
        {
            return;
        }

        UpdateTimers(deltaTime);
        ApplyAsymmetricGravity(deltaTime);
        UpdateHorizontalVelocity(deltaTime);
        MoveHorizontally(deltaTime);
        MoveVertically(deltaTime);
        UpdateCoyoteTimer(deltaTime);
        HandleJumpInput();
        HandleFireballInput();
        SyncTransformAndResolveTriggers();
    }

    public void ForceKillByTimeout()
    {
        currentHp = 0;
    }

    #endregion

    #region Private Helpers

    private void UpdateTimers(float deltaTime)
    {
        if (damageCooldownTimer > 0f)
        {
            damageCooldownTimer = Mathf.Max(0f, damageCooldownTimer - deltaTime);
        }

        if (remainingInvincibilitySeconds > 0f)
        {
            remainingInvincibilitySeconds = Mathf.Max(0f, remainingInvincibilitySeconds - deltaTime);
        }
    }

    private void ApplyAsymmetricGravity(float deltaTime)
    {
        float activeGravity = velocity.y > 0f ? config.ascentGravity : config.descentGravity;
        velocity.y -= activeGravity * deltaTime;
    }

    private void UpdateHorizontalVelocity(float deltaTime)
    {
        float horizontalInput = ReadHorizontalInput();
        if (!Mathf.Approximately(horizontalInput, 0f))
        {
            facingDirectionX = horizontalInput > 0f ? 1f : -1f;
        }

        if (isGrounded)
        {
            velocity.x = horizontalInput * config.groundMoveSpeed;
            return;
        }

        ApplyAirborneHorizontalControl(horizontalInput, deltaTime);
    }

    private void ApplyAirborneHorizontalControl(float horizontalInput, float deltaTime)
    {
        if (Mathf.Approximately(horizontalInput, 0f))
        {
            velocity.x = Mathf.MoveTowards(velocity.x, 0f, AirReleaseDrag * deltaTime);
            return;
        }

        float maxAirSpeed = config.groundMoveSpeed * config.airSpeedMultiplier;
        bool hasHorizontalMomentum = !Mathf.Approximately(velocity.x, 0f);
        bool isReversingDirection = hasHorizontalMomentum && Mathf.Sign(horizontalInput) != Mathf.Sign(velocity.x);

        if (isReversingDirection)
        {
            velocity.x = Mathf.MoveTowards(velocity.x, 0f, AirBrakeDeceleration * deltaTime);
            return;
        }

        bool isCarryingRunningMomentum = hasHorizontalMomentum && Mathf.Abs(velocity.x) > maxAirSpeed;
        if (isCarryingRunningMomentum)
        {
            return;
        }

        float targetAirSpeed = horizontalInput * maxAirSpeed;
        float steerRate = AirSteerAcceleration * config.airSpeedMultiplier;
        velocity.x = Mathf.MoveTowards(velocity.x, targetAirSpeed, steerRate * deltaTime);
    }

    private void MoveHorizontally(float deltaTime)
    {
        if (Mathf.Approximately(velocity.x, 0f))
        {
            return;
        }

        float targetX = position.x + velocity.x * deltaTime;
        Vector3 proposedPosition = new Vector3(targetX, position.y, position.z);

        if (TryFindSolidCollision(proposedPosition, out AABBBounds wall))
        {
            float halfWidth = config.playerSize.x * 0.5f;
            float snappedX = velocity.x > 0f ? wall.min.x - halfWidth : wall.max.x + halfWidth;
            position = new Vector3(snappedX, position.y, position.z);
            velocity.x = 0f;
            return;
        }

        position = proposedPosition;
    }

    private void MoveVertically(float deltaTime)
    {
        float targetY = position.y + velocity.y * deltaTime;
        Vector3 proposedPosition = new Vector3(position.x, targetY, position.z);

        if (!TryFindSolidCollision(proposedPosition, out AABBBounds surface))
        {
            position = proposedPosition;
            isGrounded = false;
            return;
        }

        float halfHeight = config.playerSize.y * 0.5f;
        if (velocity.y <= 0f)
        {
            position = new Vector3(position.x, surface.max.y + halfHeight, position.z);
            isGrounded = true;
        }
        else
        {
            position = new Vector3(position.x, surface.min.y - halfHeight, position.z);
        }

        velocity.y = 0f;
    }

    private void UpdateCoyoteTimer(float deltaTime)
    {
        if (isGrounded)
        {
            coyoteTimeCounter = config.coyoteTimeSeconds;
            return;
        }

        coyoteTimeCounter = Mathf.Max(0f, coyoteTimeCounter - deltaTime);
    }

    private void HandleJumpInput()
    {
        bool jumpPressed = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);
        if (coyoteTimeCounter <= 0f || !jumpPressed)
        {
            return;
        }

        velocity.y = config.jumpInitialVelocity;
        isGrounded = false;
        coyoteTimeCounter = 0f;
    }

    private void HandleFireballInput()
    {
        bool firePressed = Input.GetKeyDown(KeyCode.F) || Input.GetMouseButtonDown(0);
        if (!firePressed || fireballCharges <= 0)
        {
            return;
        }

        fireballCharges--;
        Vector3 spawnOffset = new Vector3(facingDirectionX * (config.playerSize.x * 0.8f), 0f, 0f);
        fireballSystem.SpawnFireball(position + spawnOffset, facingDirectionX);
    }

    private void SyncTransformAndResolveTriggers()
    {
        entityStore.UpdateEntityTransform(playerColliderId, position, Quaternion.identity, config.playerSize);
        collisionRegistry.QueryOverlaps(playerColliderId, position, config.playerSize, overlapBuffer);

        for (int i = 0; i < overlapBuffer.Count; i++)
        {
            ProcessOverlapEntity(overlapBuffer[i]);
        }

        CheckGoalLineCrossed();
    }

    private void CheckGoalLineCrossed()
    {
        if (hasWon || !collisionRegistry.TryGetFirstBoundsOfKind(BoxEntityKind.Goal, out AABBBounds goalBounds))
        {
            return;
        }

        float playerRightEdge = position.x + (config.playerSize.x * 0.5f);
        if (playerRightEdge >= goalBounds.min.x)
        {
            hasWon = true;
        }
    }

    private void ProcessOverlapEntity(AABBBounds other)
    {
        switch (other.kind)
        {
            case BoxEntityKind.Goal:
                hasWon = true;
                break;

            case BoxEntityKind.InstakillHazard:
                if (!isInvincible)
                {
                    currentHp = 0;
                }
                break;

            case BoxEntityKind.Enemy:
                HandleEnemyContact(other.id);
                break;

            case BoxEntityKind.PowerupFireball:
                fireballCharges++;
                entityStore.SetEntityActive(other.id, false);
                break;

            case BoxEntityKind.PowerupExtraLife:
                currentHp++;
                entityStore.SetEntityActive(other.id, false);
                break;

            case BoxEntityKind.PowerupInvincibility:
                remainingInvincibilitySeconds = config.invincibilityDurationSeconds;
                entityStore.SetEntityActive(other.id, false);
                break;
        }
    }

    private void HandleEnemyContact(int enemyColliderId)
    {
        if (isInvincible)
        {
            enemySystem.DefeatEnemyByColliderId(enemyColliderId);
            return;
        }

        if (damageCooldownTimer > 0f)
        {
            return;
        }

        currentHp = Mathf.Max(0, currentHp - 1);
        damageCooldownTimer = config.damageCooldownSeconds;
    }

    private bool TryFindSolidCollision(Vector3 proposedCenter, out AABBBounds solidBounds)
    {
        collisionRegistry.QueryOverlaps(playerColliderId, proposedCenter, config.playerSize, overlapBuffer);

        for (int i = 0; i < overlapBuffer.Count; i++)
        {
            BoxEntityKind kind = overlapBuffer[i].kind;
            if (kind == BoxEntityKind.Ground || kind == BoxEntityKind.Obstacle)
            {
                solidBounds = overlapBuffer[i];
                return true;
            }
        }

        solidBounds = null;
        return false;
    }

    private float ReadHorizontalInput()
    {
        float input = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            input -= 1f;
        }

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            input += 1f;
        }

        return input;
    }

    #endregion
}