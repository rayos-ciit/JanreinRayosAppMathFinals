using System.Collections.Generic;
using UnityEngine;

public class EnemyPatrolSystem
{
    #region Private Classes

    private class PatrolEnemy
    {
        public int colliderId;
        public Vector3 position;
        public Vector3 size;
        public float minX;
        public float maxX;
        public float moveSpeed;
        public float directionX;
        public bool isAlive;
    }

    #endregion

    #region Private Fields

    private readonly WorldEntityStore entityStore;
    private readonly CollisionRegistry collisionRegistry;
    private readonly List<PatrolEnemy> enemies = new List<PatrolEnemy>();
    private readonly List<AABBBounds> overlapBuffer = new List<AABBBounds>();

    #endregion

    #region Constructors

    public EnemyPatrolSystem(WorldEntityStore entityStore, CollisionRegistry collisionRegistry)
    {
        this.entityStore = entityStore;
        this.collisionRegistry = collisionRegistry;
    }

    #endregion

    #region Public Methods

    public void RegisterEnemy(EnemyPlacementData data)
    {
        int id = entityStore.SpawnEntity(BoxEntityKind.Enemy, data.startPosition, Quaternion.identity, data.size);
        enemies.Add(new PatrolEnemy
        {
            colliderId = id,
            position = data.startPosition,
            size = data.size,
            minX = data.startPosition.x - Mathf.Abs(data.patrolDistance),
            maxX = data.startPosition.x + Mathf.Abs(data.patrolDistance),
            moveSpeed = data.moveSpeed,
            directionX = 1f,
            isAlive = true
        });
    }

    public void Tick(float deltaTime)
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            PatrolEnemy enemy = enemies[i];
            if (!enemy.isAlive)
            {
                continue;
            }

            UpdateEnemyPatrol(enemy, deltaTime);
        }
    }

    public void DefeatEnemyByColliderId(int colliderId)
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            PatrolEnemy enemy = enemies[i];
            if (enemy.colliderId != colliderId || !enemy.isAlive)
            {
                continue;
            }

            enemy.isAlive = false;
            entityStore.SetEntityActive(colliderId, false);
            return;
        }
    }

    #endregion

    #region Private Helpers

    private void UpdateEnemyPatrol(PatrolEnemy enemy, float deltaTime)
    {
        float nextX = enemy.position.x + enemy.directionX * enemy.moveSpeed * deltaTime;

        if (nextX <= enemy.minX)
        {
            nextX = enemy.minX;
            enemy.directionX = 1f;
        }
        else if (nextX >= enemy.maxX)
        {
            nextX = enemy.maxX;
            enemy.directionX = -1f;
        }

        Vector3 proposedPosition = new Vector3(nextX, enemy.position.y, enemy.position.z);
        if (IsBlockedByWall(enemy.colliderId, proposedPosition, enemy.size))
        {
            enemy.directionX *= -1f;
            return;
        }

        enemy.position = proposedPosition;
        entityStore.UpdateEntityTransform(enemy.colliderId, enemy.position, Quaternion.identity, enemy.size);
    }

    private bool IsBlockedByWall(int enemyId, Vector3 proposedCenter, Vector3 size)
    {
        collisionRegistry.QueryOverlaps(enemyId, proposedCenter, size, overlapBuffer);

        for (int i = 0; i < overlapBuffer.Count; i++)
        {
            BoxEntityKind hitKind = overlapBuffer[i].kind;
            if (hitKind == BoxEntityKind.Obstacle || hitKind == BoxEntityKind.Ground)
            {
                return true;
            }
        }

        return false;
    }

    #endregion
}