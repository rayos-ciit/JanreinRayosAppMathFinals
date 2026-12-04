using UnityEngine;

public static class CenteredCubeMeshBuilder
{
    #region Public Methods

    public static Mesh BuildUnitCube()
    {
        Mesh cubeMesh = new Mesh();
        cubeMesh.name = "ProceduralCenteredCube";

        Vector3[] vertices = CreateCenteredVertices();
        int[] triangles = CreateCubeTriangles();
        Vector2[] uvs = CreateCubeUvs();

        cubeMesh.vertices = vertices;
        cubeMesh.triangles = triangles;
        cubeMesh.uv = uvs;
        cubeMesh.RecalculateNormals();
        cubeMesh.RecalculateBounds();

        return cubeMesh;
    }

    #endregion

    #region Private Helpers

    private static Vector3[] CreateCenteredVertices()
    {
        return new Vector3[8]
        {
            new Vector3(-0.5f, -0.5f, -0.5f),
            new Vector3( 0.5f, -0.5f, -0.5f),
            new Vector3( 0.5f, -0.5f,  0.5f),
            new Vector3(-0.5f, -0.5f,  0.5f),
            new Vector3(-0.5f,  0.5f, -0.5f),
            new Vector3( 0.5f,  0.5f, -0.5f),
            new Vector3( 0.5f,  0.5f,  0.5f),
            new Vector3(-0.5f,  0.5f,  0.5f)
        };
    }

    private static int[] CreateCubeTriangles()
    {
        return new int[36]
        {
            0, 4, 1,  1, 4, 5,
            2, 6, 3,  3, 6, 7,
            0, 3, 4,  4, 3, 7, 
            1, 5, 2,  2, 5, 6, 
            0, 1, 3,  3, 1, 2,
            4, 7, 5,  5, 7, 6 
        };
    }

    private static Vector2[] CreateCubeUvs()
    {
        return new Vector2[8]
        {
            new Vector2(0f, 0f),
            new Vector2(1f, 0f),
            new Vector2(1f, 1f),
            new Vector2(0f, 1f),
            new Vector2(0f, 0f),
            new Vector2(1f, 0f),
            new Vector2(1f, 1f),
            new Vector2(0f, 1f)
        };
    }

    #endregion
}