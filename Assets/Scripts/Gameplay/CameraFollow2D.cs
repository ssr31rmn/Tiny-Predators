using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow2D : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private SpriteRenderer worldBounds;
    [SerializeField, Min(0f)] private float smoothTime = 0.18f;

    private Camera followCamera;
    private Vector3 smoothVelocity;

    private void Awake()
    {
        followCamera = GetComponent<Camera>();
        if (!followCamera.orthographic)
        {
            Debug.LogError("CameraFollow2D requires an orthographic camera.", this);
            enabled = false;
            return;
        }

        if (target == null || worldBounds == null)
        {
            Debug.LogError("CameraFollow2D requires a target and world bounds SpriteRenderer.", this);
            enabled = false;
        }
    }

    private void LateUpdate()
    {
        if (target == null || worldBounds == null)
        {
            return;
        }

        Bounds bounds = worldBounds.bounds;
        float halfHeight = followCamera.orthographicSize;
        float halfWidth = halfHeight * followCamera.aspect;
        if (bounds.size.x < halfWidth * 2f || bounds.size.y < halfHeight * 2f)
        {
            Debug.LogError("CameraFollow2D world bounds must be larger than the camera view.", this);
            enabled = false;
            return;
        }

        float targetX = Mathf.Clamp(
            target.position.x,
            bounds.min.x + halfWidth,
            bounds.max.x - halfWidth);
        float targetY = Mathf.Clamp(
            target.position.y,
            bounds.min.y + halfHeight,
            bounds.max.y - halfHeight);
        Vector3 targetPosition = new Vector3(targetX, targetY, transform.position.z);
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref smoothVelocity,
            smoothTime,
            Mathf.Infinity,
            Time.deltaTime);
    }
}
