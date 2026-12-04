using UnityEngine;

public class PlayerCameraFollow : MonoBehaviour
{
    #region Serialized Fields

    [Header("Follow Settings")]
    [SerializeField] private Vector3 followOffset = new Vector3(0f, 1.5f, -10.5f);
    [SerializeField] [Range(1f, 20f)] private float followSharpness = 8f;

    #endregion

    #region Private Fields

    private Vector3 targetPosition;
    private bool hasTarget;

    #endregion

    #region Unity Lifecycle

    private void LateUpdate()
    {
        if (!hasTarget)
        {
            return;
        }

        Vector3 desiredPosition = targetPosition + followOffset;
        float interpolationFactor = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, interpolationFactor);
    }

    #endregion

    #region Public Methods

    public void SetTargetPosition(Vector3 newTargetPosition)
    {
        targetPosition = newTargetPosition;
        hasTarget = true;
    }

    public void SnapToTarget(Vector3 newTargetPosition)
    {
        targetPosition = newTargetPosition;
        hasTarget = true;
        transform.position = targetPosition + followOffset;
    }

    #endregion
}