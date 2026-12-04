using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct BoxPlacementData
{
    public BoxEntityKind kind;
    public Vector3 position;
    public Vector3 size;
}

[Serializable]
public struct EnemyPlacementData
{
    public Vector3 startPosition;
    public Vector3 size;
    public float patrolDistance;
    public float moveSpeed;
}

[CreateAssetMenu(fileName = "GameLevelConfig", menuName = "DrawnUnity/Game Level Config")]
public class GameLevelConfigSO : ScriptableObject
{
    #region Serialized Fields

    [Header("Player Movement & Asymmetric Jump")]
    public Vector3 playerStartPosition = new Vector3(0f, 1.5f, 0f);
    public Vector3 playerSize = new Vector3(1f, 1f, 1f);
    public float groundMoveSpeed = 9f;
    [Range(0.1f, 1f)] public float airSpeedMultiplier = 0.5f;
    public float jumpInitialVelocity = 16f;
    public float ascentGravity = 34f;
    public float descentGravity = 13f;
    public float coyoteTimeSeconds = 0.14f;

    [Header("Health, Timer & Powerups")]
    public int startingHp = 3;
    public float countdownSeconds = 75f;
    public float damageCooldownSeconds = 1.0f;
    public float invincibilityDurationSeconds = 6.0f;
    public float fireballSpeed = 16f;
    public float fireballMaxRange = 22f;

    [Header("Camera Dot-Product Culling")]
    [Range(-1f, 1f)] public float minCameraDotThreshold = 0.55f;
    public float maxCameraViewDistance = 45f;

    [Header("Level Layout (Auto-Populated if Empty)")]
    public List<BoxPlacementData> staticBoxes = new List<BoxPlacementData>();
    public List<EnemyPlacementData> enemies = new List<EnemyPlacementData>();

    #endregion

    #region Public Methods

    public void EnsureDefaultCoursePopulated()
    {
        if (staticBoxes.Count > 0 || enemies.Count > 0)
        {
            return;
        }

        BuildDefaultCourse();
    }

    #endregion

    #region Private Helpers

    private void BuildDefaultCourse()
    {
        for (int tileIndex = -2; tileIndex <= 22; tileIndex++)
        {
            float tileX = tileIndex * 6f;
            staticBoxes.Add(new BoxPlacementData
            {
                kind = BoxEntityKind.Ground,
                position = new Vector3(tileX, 0f, 0f),
                size = new Vector3(6f, 1f, 2f)
            });
        }

        staticBoxes.Add(new BoxPlacementData
        {
            kind = BoxEntityKind.Obstacle,
            position = new Vector3(-11f, 3f, 0f),
            size = new Vector3(1f, 6f, 2f)
        });

        staticBoxes.Add(new BoxPlacementData { kind = BoxEntityKind.Obstacle, position = new Vector3(8f, 1.25f, 0f), size = new Vector3(2f, 1.5f, 2f) });
        staticBoxes.Add(new BoxPlacementData { kind = BoxEntityKind.Obstacle, position = new Vector3(15f, 2.5f, 0f), size = new Vector3(4f, 0.8f, 2f) });
        staticBoxes.Add(new BoxPlacementData { kind = BoxEntityKind.Obstacle, position = new Vector3(23f, 4.0f, 0f), size = new Vector3(4f, 0.8f, 2f) });
        staticBoxes.Add(new BoxPlacementData { kind = BoxEntityKind.PowerupFireball, position = new Vector3(23f, 5.1f, 0f), size = new Vector3(0.8f, 0.8f, 0.8f) });

        staticBoxes.Add(new BoxPlacementData { kind = BoxEntityKind.InstakillHazard, position = new Vector3(31f, 0.85f, 0f), size = new Vector3(2.5f, 0.7f, 1.8f) });
        staticBoxes.Add(new BoxPlacementData { kind = BoxEntityKind.Obstacle, position = new Vector3(37f, 2.0f, 0f), size = new Vector3(3f, 0.8f, 2f) });
        staticBoxes.Add(new BoxPlacementData { kind = BoxEntityKind.InstakillHazard, position = new Vector3(43f, 0.85f, 0f), size = new Vector3(2.5f, 0.7f, 1.8f) });
        staticBoxes.Add(new BoxPlacementData { kind = BoxEntityKind.PowerupExtraLife, position = new Vector3(49f, 1.3f, 0f), size = new Vector3(0.8f, 0.8f, 0.8f) });

        staticBoxes.Add(new BoxPlacementData { kind = BoxEntityKind.Obstacle, position = new Vector3(56f, 2.2f, 0f), size = new Vector3(3.5f, 0.8f, 2f) });
        staticBoxes.Add(new BoxPlacementData { kind = BoxEntityKind.PowerupInvincibility, position = new Vector3(56f, 3.3f, 0f), size = new Vector3(0.8f, 0.8f, 0.8f) });
        staticBoxes.Add(new BoxPlacementData { kind = BoxEntityKind.InstakillHazard, position = new Vector3(64f, 0.85f, 0f), size = new Vector3(3.0f, 0.7f, 1.8f) });

        staticBoxes.Add(new BoxPlacementData { kind = BoxEntityKind.Obstacle, position = new Vector3(88f, 1.5f, 0f), size = new Vector3(3f, 2.0f, 2f) });
        staticBoxes.Add(new BoxPlacementData { kind = BoxEntityKind.Obstacle, position = new Vector3(94f, 2.5f, 0f), size = new Vector3(3f, 4.0f, 2f) });
        staticBoxes.Add(new BoxPlacementData { kind = BoxEntityKind.Goal, position = new Vector3(102f, 2.0f, 0f), size = new Vector3(2f, 3f, 2f) });

        enemies.Add(new EnemyPlacementData { startPosition = new Vector3(18f, 1.0f, 0f), size = new Vector3(1f, 1f, 1f), patrolDistance = 5f, moveSpeed = 3.5f });
        enemies.Add(new EnemyPlacementData { startPosition = new Vector3(72f, 1.0f, 0f), size = new Vector3(1f, 1f, 1f), patrolDistance = 6f, moveSpeed = 4.5f });
        enemies.Add(new EnemyPlacementData { startPosition = new Vector3(81f, 1.0f, 0f), size = new Vector3(1f, 1f, 1f), patrolDistance = 5f, moveSpeed = 5.0f });
    }

    #endregion
}