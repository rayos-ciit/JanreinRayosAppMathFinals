using System.Collections.Generic;
using UnityEngine;

public class InstancedBatchRenderer
{
    #region Private Fields

    private const int MaxInstancesPerBatch = 1023;
    private readonly Mesh mesh;
    private readonly Matrix4x4[] batchBuffer = new Matrix4x4[MaxInstancesPerBatch];

    #endregion

    #region Constructors

    public InstancedBatchRenderer(Mesh mesh)
    {
        this.mesh = mesh;
    }

    #endregion

    #region Public Methods

    public void RenderBatchList(List<Matrix4x4> matrices, Material material)
    {
        if (mesh == null || material == null || matrices == null || matrices.Count == 0)
        {
            return;
        }

        if (!material.enableInstancing)
        {
            material.enableInstancing = true;
        }

        int totalCount = matrices.Count;
        for (int startIndex = 0; startIndex < totalCount; startIndex += MaxInstancesPerBatch)
        {
            int sliceCount = Mathf.Min(MaxInstancesPerBatch, totalCount - startIndex);
            CopySliceToBuffer(matrices, startIndex, sliceCount);
            Graphics.DrawMeshInstanced(mesh, 0, material, batchBuffer, sliceCount);
        }
    }

    #endregion

    #region Private Helpers

    private void CopySliceToBuffer(List<Matrix4x4> source, int startIndex, int count)
    {
        for (int i = 0; i < count; i++)
        {
            batchBuffer[i] = source[startIndex + i];
        }
    }

    #endregion
}