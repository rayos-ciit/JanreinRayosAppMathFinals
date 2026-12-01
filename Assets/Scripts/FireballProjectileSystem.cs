using System.Collections.Generic;
using UnityEngine;

public class FireballProjectileSystem
{
    #region Private Classes

    private class ActiveFireball
    {
        public int colliderId;
        public Vector3 position;
        public float directionX;
        public float traveledDistance;
        public bool isAlive;
    }

    #endregion

    #region Private Fields

    private readonly WorldEntityStore entityStore;
    private readonly CollisionRegistry collisionRegistry;
    private readonly EnemyPatrolSystem enemySystem;
    private readonly float speed;
    private readonly float maxRange;
    private readonly Vector3 fireballSize = new Vector3(0.55f, 0.55f, 0.55f);
    private readonly List<ActiveFireball> activeFireballs = new List<ActiveFireball>();
    private readonly List<AABBBounds> overlapBuffer = new List<AABBBounds>();

    #endregion

    #region Constructors

    public FireballProjectileSystem(
        WorldEntityStore entityStore,
        CollisionRegistry collisionRegistry,
        EnemyPatrolSystem enemySystem,
        float speed,
        float maxRange)
    {
        this.entityStore = entityStore;
        this.collisionRegistry = collisionRegistry;
        this.enemySystem = enemySystem;
        this.speed = speed;
        this.maxRange = maxRange;
    }

    #endregion

    #region Public Methods

    public void SpawnFireball(Vector3 startPosition, float directionX)
    {
        float normalizedDir = directionX >= 0f ? 1f : -1f;
        int id = entityStore.SpawnEntity(
            BoxEntityKind.FireballProjectile,
            startPosition,
            Quaternion.identity,
            fireballSize);

        activeFireballs.Add(new ActiveFireball
        {
            colliderId = id,
            position = startPosition,
            directionX = normalizedDir,
            traveledDistance = 0f,
            isAlive = true
        });
    }

    public void Tick(float deltaTime)
    {
        for (int i = activeFireballs.Count - 1; i >= 0; i--)
        {
            ActiveFireball fireball = activeFireballs[i];
            if (!fireball.isAlive)
            {
                activeFireballs.RemoveAt(i);
                continue;
            }

            AdvanceSingleFireball(fireball, deltaTime);
        }
    }

    #endregion

    #region Private Helpers

    private void AdvanceSingleFireball(ActiveFireball fireball, float deltaTime)
    {
        float step = speed * deltaTime;
        fireball.position.x += fireball.directionX * step;
        fireball.traveledDistance += step;

        if (fireball.traveledDistance >= maxRange)
        {
            DespawnFireball(fireball);
            return;
        }

        entityStore.UpdateEntityTransform(fireball.colliderId, fireball.position, Quaternion.identity, fireballSize);
        ResolveFireballCollisions(fireball);
    }

    private void ResolveFireballCollisions(ActiveFireball fireball)
    {
        collisionRegistry.QueryOverlaps(fireball.colliderId, fireball.position, fireballSize, overlapBuffer);

        for (int i = 0; i < overlapBuffer.Count; i++)
        {
            AABBBounds hit = overlapBuffer[i];

            if (hit.kind == BoxEntityKind.Enemy)
            {
                enemySystem.DefeatEnemyByColliderId(hit.id);
                DespawnFireball(fireball);
                return;
            }

            if (hit.kind == BoxEntityKind.Ground || hit.kind == BoxEntityKind.Obstacle)
            {
                DespawnFireball(fireball);
                return;
            }
        }
    }

    private void DespawnFireball(ActiveFireball fireball)
    {
        fireball.isAlive = false;
        entityStore.SetEntityActive(fireball.colliderId, false);
    }

    #endregion
}