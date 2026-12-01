using UnityEngine;

public class CameraFrustumCuller
{
    #region Private Fields

    private readonly float minDotThreshold;
    private readonly float maxViewDistance;

    #endregion

    #region Constructors

    public CameraFrustumCuller(float minDotThreshold, float maxViewDistance)
    {
        this.minDotThreshold = minDotThreshold;
        this.maxViewDistance = maxViewDistance;
    }

    #endregion

    #region Public Methods

    public Vector3 EvaluateCulledScale(
        Vector3 boxPosition,
        Vector3 baseScale,
        Vector3 cameraPosition,
        Vector3 cameraForward)
    {
        Vector3 offsetFromCamera = boxPosition - cameraPosition;
        float distance = offsetFromCamera.magnitude;

        if (distance <= 0.0001f)
        {
            return baseScale;
        }

        if (distance > maxViewDistance)
        {
            return Vector3.zero;
        }

        Vector3 directionToBox = offsetFromCamera / distance;
        float alignmentDot = Vector3.Dot(cameraForward.normalized, directionToBox);

        if (alignmentDot < minDotThreshold)
        {
            return Vector3.zero;
        }

        return baseScale;
    }

    #endregion
}