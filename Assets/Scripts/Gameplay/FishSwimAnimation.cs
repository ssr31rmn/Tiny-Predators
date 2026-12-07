using UnityEngine;

/// <summary>
/// Applies a lightweight procedural swimming wobble to fish and player sprites
/// without interfering with collider scale or SpriteRenderer.flipX.
/// </summary>
public class FishSwimAnimation : MonoBehaviour
{
    [SerializeField, Min(0f)] private float idleAmplitudeDegrees = 2f;
    [SerializeField, Min(0f)] private float idleFrequency = 2.5f;
    [SerializeField, Min(0f)] private float swimAmplitudeDegrees = 5.5f;
    [SerializeField, Min(0f)] private float swimFrequency = 7f;
    [SerializeField, Min(0.01f)] private float movingSpeedThreshold = 0.15f;

    private Rigidbody2D cachedRigidbody;
    private PlayerController playerController;
    private Vector3 previousPosition;
    private float phaseOffset;
    private float currentAmplitude;

    private void Awake()
    {
        cachedRigidbody = GetComponent<Rigidbody2D>();
        playerController = GetComponent<PlayerController>();
        previousPosition = transform.position;
        phaseOffset = Random.Range(0f, Mathf.PI * 2f);
        currentAmplitude = idleAmplitudeDegrees;
    }

    private void LateUpdate()
    {
        if (Time.timeScale <= 0f)
        {
            return;
        }

        if (playerController != null && !playerController.IsAlive)
        {
            transform.localRotation = Quaternion.identity;
            return;
        }

        bool isMoving = IsEntityMoving();
        float targetAmplitude = isMoving ? swimAmplitudeDegrees : idleAmplitudeDegrees;
        float frequency = isMoving ? swimFrequency : idleFrequency;

        currentAmplitude = Mathf.Lerp(currentAmplitude, targetAmplitude, Time.deltaTime * 8f);
        float angle = Mathf.Sin(Time.time * frequency + phaseOffset) * currentAmplitude;
        transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        previousPosition = transform.position;
    }

    private bool IsEntityMoving()
    {
        if (cachedRigidbody != null && cachedRigidbody.linearVelocity.sqrMagnitude > movingSpeedThreshold * movingSpeedThreshold)
        {
            return true;
        }

        float deltaTime = Time.deltaTime;
        if (deltaTime <= 0.0001f)
        {
            return false;
        }

        float speed = ((Vector2)(transform.position - previousPosition)).magnitude / deltaTime;
        return speed > movingSpeedThreshold;
    }
}
