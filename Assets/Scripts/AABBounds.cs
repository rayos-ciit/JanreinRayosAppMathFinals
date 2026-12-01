using UnityEngine;

public enum BoxEntityKind
{
    Player,
    Ground,
    Obstacle,
    InstakillHazard,
    Enemy,
    PowerupFireball,
    PowerupExtraLife,
    PowerupInvincibility,
    FireballProjectile,
    Goal
}

public class AABBBounds
{
    #region Properties

    public int id { get; private set; }
    public BoxEntityKind kind { get; private set; }
    public Vector3 center { get; private set; }
    public Vector3 size { get; private set; }
    public Vector3 halfExtents { get; private set; }
    public Vector3 min { get; private set; }
    public Vector3 max { get; private set; }
    public bool isActive { get; set; } = true;

    #endregion

    #region Constructors

    public AABBBounds(int id, BoxEntityKind kind, Vector3 center, Vector3 size)
    {
        this.id = id;
        this.kind = kind;
        UpdateBounds(center, size);
    }

    #endregion

    #region Public Methods

    public void UpdateBounds(Vector3 newCenter, Vector3 newSize)
    {
        center = newCenter;
        size = newSize;
        halfExtents = newSize * 0.5f;
        min = newCenter - halfExtents;
        max = newCenter + halfExtents;
    }

    public bool Overlaps(Vector3 queryCenter, Vector3 querySize)
    {
        if (!isActive)
        {
            return false;
        }

        Vector3 queryHalf = querySize * 0.5f;
        Vector3 queryMin = queryCenter - queryHalf;
        Vector3 queryMax = queryCenter + queryHalf;

        bool separatedOnX = queryMax.x <= min.x || queryMin.x >= max.x;
        bool separatedOnY = queryMax.y <= min.y || queryMin.y >= max.y;
        bool separatedOnZ = queryMax.z <= min.z || queryMin.z >= max.z;

        return !(separatedOnX || separatedOnY || separatedOnZ);
    }

    #endregion
}