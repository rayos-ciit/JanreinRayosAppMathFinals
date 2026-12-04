using System.Collections.Generic;
using UnityEngine;

public class WorldBoxRecord
{
    public int colliderId;
    public BoxEntityKind kind;
    public Vector3 position;
    public Quaternion rotation;
    public Vector3 size;
    public bool isVisible = true;
}

public class WorldEntityStore
{
    #region Private Fields

    private readonly CollisionRegistry collisionRegistry;
    private readonly CameraFrustumCuller frustumCuller;
    private readonly Dictionary<int, WorldBoxRecord> recordsById = new Dictionary<int, WorldBoxRecord>();
    private readonly Dictionary<BoxEntityKind, List<Matrix4x4>> renderBatches = new Dictionary<BoxEntityKind, List<Matrix4x4>>();

    #endregion

    #region Constructors

    public WorldEntityStore(CollisionRegistry collisionRegistry, CameraFrustumCuller frustumCuller)
    {
        this.collisionRegistry = collisionRegistry;
        this.frustumCuller = frustumCuller;

        foreach (BoxEntityKind kind in System.Enum.GetValues(typeof(BoxEntityKind)))
        {
            renderBatches[kind] = new List<Matrix4x4>();
        }
    }

    #endregion

    #region Public Methods

    public int SpawnEntity(BoxEntityKind kind, Vector3 position, Quaternion rotation, Vector3 size)
    {
        int id = collisionRegistry.Register(kind, position, size);
        WorldBoxRecord record = new WorldBoxRecord
        {
            colliderId = id,
            kind = kind,
            position = position,
            rotation = rotation,
            size = size,
            isVisible = true
        };

        recordsById[id] = record;
        return id;
    }

    public void UpdateEntityTransform(int id, Vector3 position, Quaternion rotation, Vector3 size)
    {
        if (!recordsById.TryGetValue(id, out WorldBoxRecord record))
        {
            return;
        }

        record.position = position;
        record.rotation = rotation;
        record.size = size;
        collisionRegistry.UpdateTransform(id, position, size);
    }

    public void SetEntityActive(int id, bool active)
    {
        if (!recordsById.TryGetValue(id, out WorldBoxRecord record))
        {
            return;
        }

        record.isVisible = active;
        collisionRegistry.SetActive(id, active);
    }

    public void RebuildCulledRenderBatches(Vector3 cameraPosition, Vector3 cameraForward)
    {
        ClearAllBatches();

        foreach (WorldBoxRecord record in recordsById.Values)
        {
            if (!record.isVisible)
            {
                continue;
            }

            float boundingRadius = record.size.magnitude * 0.5f;
            Vector3 culledScale = frustumCuller.EvaluateCulledScale(
                record.position,
                record.size,
                boundingRadius,
                cameraPosition,
                cameraForward);

            Matrix4x4 trsMatrix = Matrix4x4.TRS(record.position, record.rotation, culledScale);
            renderBatches[record.kind].Add(trsMatrix);
        }
    }

    public List<Matrix4x4> GetBatchForKind(BoxEntityKind kind)
    {
        return renderBatches[kind];
    }

    #endregion

    #region Private Helpers

    private void ClearAllBatches()
    {
        foreach (List<Matrix4x4> batch in renderBatches.Values)
        {
            batch.Clear();
        }
    }

    #endregion
}