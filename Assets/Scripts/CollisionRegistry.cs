using System.Collections.Generic;
using UnityEngine;

public class CollisionRegistry
{
    #region Private Fields

    private readonly Dictionary<int, AABBBounds> collidersById = new Dictionary<int, AABBBounds>();
    private int nextColliderId;

    #endregion

    #region Public Methods

    

    public int Register(BoxEntityKind kind, Vector3 center, Vector3 size)
    {
        int assignedId = nextColliderId++;
        collidersById[assignedId] = new AABBBounds(assignedId, kind, center, size);
        return assignedId;
    }

    public void UpdateTransform(int id, Vector3 center, Vector3 size)
    {
        if (!collidersById.TryGetValue(id, out AABBBounds bounds))
        {
            return;
        }

        bounds.UpdateBounds(center, size);
    }

    public void SetActive(int id, bool active)
    {
        if (!collidersById.TryGetValue(id, out AABBBounds bounds))
        {
            return;
        }

        bounds.isActive = active;
    }

    public bool TryGetBounds(int id, out AABBBounds bounds)
    {
        return collidersById.TryGetValue(id, out bounds);
    }

    public void QueryOverlaps(int ignoreId, Vector3 queryCenter, Vector3 querySize, List<AABBBounds> resultsBuffer)
    {
        resultsBuffer.Clear();

        foreach (KeyValuePair<int, AABBBounds> entry in collidersById)
        {
            if (entry.Key == ignoreId)
            {
                continue;
            }

            AABBBounds candidate = entry.Value;
            if (!candidate.isActive)
            {
                continue;
            }

            if (candidate.Overlaps(queryCenter, querySize))
            {
                resultsBuffer.Add(candidate);
            }
        }
    }

    public bool TryGetFirstBoundsOfKind(BoxEntityKind kind, out AABBBounds bounds)
    {
        foreach (KeyValuePair<int, AABBBounds> entry in collidersById)
        {
            AABBBounds candidate = entry.Value;
            if (candidate.isActive && candidate.kind == kind)
            {
                bounds = candidate;
                return true;
            }
        }

        bounds = null;
        return false;
    }

    #endregion
}