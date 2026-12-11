using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Fish))]
public class FishMovement : MonoBehaviour
{
    private const float CameraEdgePadding = 0.25f;

    [SerializeField, Min(0.1f)] private float directionChangeInterval = 2.5f;
    [SerializeField, Min(0f)] private float fleeDetectionRadius = 3.5f;
    [SerializeField, Min(0f)] private float fleeSpeed = 2.5f;
    [SerializeField, Min(0.05f)] private float threatCheckInterval = 0.25f;
    [SerializeField] private bool enableSeparation;
    [SerializeField, Min(0.1f)] private float separationRadius = 1.2f;
    [SerializeField, Range(0f, 1.5f)] private float separationStrength = 0.6f;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Rigidbody2D rigidbody2D;
    private Collider2D fishCollider;
    private Fish fish;
    private Camera mainCamera;
    private Vector2 moveDirection;
    private Vector2 fleeDirection;
    private Vector2 overrideDirection;
    private float overrideSpeed;
    private float nextDirectionChangeTime;
    private float nextThreatCheckTime;
    private bool isFleeing;
    private bool hasMovementOverride;
    private readonly Collider2D[] nearbyColliders = new Collider2D[32];
    private ContactFilter2D contactFilter;
    private Vector2 separationOffset;

    public bool IsFleeing => isFleeing;
    public bool HasMovementOverride => hasMovementOverride;

    private void Awake()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        fishCollider = GetComponent<Collider2D>();
        fish = GetComponent<Fish>();
        contactFilter = new ContactFilter2D();
        contactFilter.SetLayerMask(Physics2D.DefaultRaycastLayers);
        contactFilter.useTriggers = true;
        mainCamera = Camera.main;

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        ChooseRandomDirection();
    }

    private void OnEnable()
    {
        nextDirectionChangeTime = Time.time + directionChangeInterval;
        nextThreatCheckTime = Time.time;
    }

    private void FixedUpdate()
    {
        if (fish.Category == FishCategory.SmallFish && Time.time >= nextThreatCheckTime)
        {
            RefreshThreatResponse();
            nextThreatCheckTime = Time.time + threatCheckInterval;
        }

        if (!isFleeing && Time.time >= nextDirectionChangeTime)
        {
            ChooseRandomDirection();
            nextDirectionChangeTime = Time.time + directionChangeInterval;
        }

        Vector2 direction = isFleeing
            ? fleeDirection
            : hasMovementOverride ? overrideDirection : moveDirection;
        if (!isFleeing && !hasMovementOverride && enableSeparation && separationOffset.sqrMagnitude > 0.0001f)
        {
            direction = (direction + separationOffset * separationStrength).normalized;
        }
        float speed = isFleeing
            ? fleeSpeed
            : hasMovementOverride ? overrideSpeed : fish.MoveSpeed;

        if (TryGetVisibleBounds(mainCamera, out Bounds visibleBounds))
        {
            ConstrainToVisibleBounds(ref direction, speed, visibleBounds);
        }

        rigidbody2D.linearVelocity = direction * speed;
        UpdateFacingDirection(direction);
    }

    public static bool TryGetVisibleBounds(Camera camera, out Bounds bounds)
    {
        bounds = default;
        if (camera == null || !camera.orthographic)
        {
            return false;
        }

        Vector3 bottomLeft = camera.ViewportToWorldPoint(
            new Vector3(0f, 0f, camera.nearClipPlane));
        Vector3 topRight = camera.ViewportToWorldPoint(
            new Vector3(1f, 1f, camera.nearClipPlane));
        bounds = new Bounds((bottomLeft + topRight) * 0.5f, topRight - bottomLeft);
        return true;
    }

    public void SetMovementOverride(Vector2 direction, float speed)
    {
        if (direction.sqrMagnitude < 0.0001f || speed <= 0f)
        {
            ClearMovementOverride();
            return;
        }

        overrideDirection = direction.normalized;
        overrideSpeed = speed;
        hasMovementOverride = true;
    }

    public void ClearMovementOverride()
    {
        hasMovementOverride = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ReflectFromContacts(collision, true);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        ReflectFromContacts(collision, false);
    }

    private void RefreshThreatResponse()
    {
        float queryRadius = enableSeparation
            ? Mathf.Max(fleeDetectionRadius, separationRadius)
            : fleeDetectionRadius;
        int colliderCount = Physics2D.OverlapCircle(
            transform.position,
            queryRadius,
            contactFilter,
            nearbyColliders);

        float nearestThreatDistanceSquared = float.PositiveInfinity;
        Vector2 nearestThreatPosition = Vector2.zero;
        Vector2 accumulatedSeparation = Vector2.zero;
        float separationRadiusSquared = separationRadius * separationRadius;
        float fleeRadiusSquared = fleeDetectionRadius * fleeDetectionRadius;

        for (int i = 0; i < colliderCount; i++)
        {
            Collider2D nearbyCollider = nearbyColliders[i];
            PlayerController nearbyPlayer = nearbyCollider.GetComponentInParent<PlayerController>();

            if (nearbyPlayer != null
                && nearbyPlayer.IsAlive
                && FishSizeRules.CanEat(nearbyPlayer.SizeLevel, fish.SizeLevel))
            {
                float playerDistSq = ((Vector2)transform.position - (Vector2)nearbyPlayer.transform.position).sqrMagnitude;
                if (playerDistSq <= fleeRadiusSquared)
                {
                    UpdateNearestThreat(
                        nearbyPlayer.transform.position,
                        ref nearestThreatDistanceSquared,
                        ref nearestThreatPosition);
                }
                continue;
            }

            Fish nearbyFish = nearbyCollider.GetComponentInParent<Fish>();
            if (nearbyFish != null && nearbyFish != fish)
            {
                Vector2 toSelf = (Vector2)transform.position - (Vector2)nearbyFish.transform.position;
                float distSq = toSelf.sqrMagnitude;

                if (FishSizeRules.CanEat(nearbyFish.SizeLevel, fish.SizeLevel) && distSq <= fleeRadiusSquared)
                {
                    UpdateNearestThreat(
                        nearbyFish.transform.position,
                        ref nearestThreatDistanceSquared,
                        ref nearestThreatPosition);
                }
                else if (enableSeparation
                    && nearbyFish.Category == fish.Category
                    && distSq > 0.0001f
                    && distSq <= separationRadiusSquared)
                {
                    accumulatedSeparation += toSelf / Mathf.Sqrt(distSq);
                }
            }
        }

        separationOffset = accumulatedSeparation.sqrMagnitude > 0.0001f
            ? accumulatedSeparation.normalized
            : Vector2.zero;

        isFleeing = !float.IsPositiveInfinity(nearestThreatDistanceSquared);
        if (isFleeing)
        {
            fleeDirection = ((Vector2)transform.position - nearestThreatPosition).normalized;
            if (fleeDirection.sqrMagnitude < 0.01f)
            {
                fleeDirection = Random.insideUnitCircle.normalized;
            }
        }
    }

    private void UpdateNearestThreat(
        Vector2 threatPosition,
        ref float nearestDistanceSquared,
        ref Vector2 nearestPosition)
    {
        float distanceSquared = ((Vector2)transform.position - threatPosition).sqrMagnitude;
        if (distanceSquared < nearestDistanceSquared)
        {
            nearestDistanceSquared = distanceSquared;
            nearestPosition = threatPosition;
        }
    }

    private void ConstrainToVisibleBounds(
        ref Vector2 direction,
        float speed,
        Bounds visibleBounds)
    {
        Vector2 padding = fishCollider != null
            ? fishCollider.bounds.extents
            : Vector2.zero;
        if (spriteRenderer != null)
        {
            padding = Vector2.Max(padding, spriteRenderer.bounds.extents);
        }

        padding += Vector2.one * CameraEdgePadding;
        Vector2 minimum = (Vector2)visibleBounds.min + padding;
        Vector2 maximum = (Vector2)visibleBounds.max - padding;
        if (minimum.x >= maximum.x || minimum.y >= maximum.y)
        {
            return;
        }

        Vector2 position = rigidbody2D.position;
        Vector2 clampedPosition = new Vector2(
            Mathf.Clamp(position.x, minimum.x, maximum.x),
            Mathf.Clamp(position.y, minimum.y, maximum.y));
        if ((clampedPosition - position).sqrMagnitude > 0.000001f)
        {
            rigidbody2D.position = clampedPosition;
            position = clampedPosition;
        }

        float turnDistance = speed * Time.fixedDeltaTime + 0.02f;
        if ((position.x <= minimum.x + turnDistance && direction.x < 0f)
            || (position.x >= maximum.x - turnDistance && direction.x > 0f))
        {
            direction.x = 0f;
        }

        if ((position.y <= minimum.y + turnDistance && direction.y < 0f)
            || (position.y >= maximum.y - turnDistance && direction.y > 0f))
        {
            direction.y = 0f;
        }

        if (direction.sqrMagnitude < 0.0001f)
        {
            direction = (Vector2)visibleBounds.center - position;
        }

        if (direction.sqrMagnitude < 0.0001f)
        {
            direction = Vector2.right;
        }

        direction.Normalize();
    }

    private void ReflectFromContacts(Collision2D collision, bool onEnter)
    {
        if (collision.contactCount == 0)
        {
            return;
        }

        Vector2 direction = isFleeing
            ? fleeDirection
            : hasMovementOverride ? overrideDirection : moveDirection;
        bool reflected = false;

        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector2 normal = collision.GetContact(i).normal.normalized;
            bool duplicateNormal = false;
            for (int j = 0; j < i; j++)
            {
                if (Vector2.Dot(normal, collision.GetContact(j).normal.normalized) > 0.99f)
                {
                    duplicateNormal = true;
                    break;
                }
            }

            if (duplicateNormal)
            {
                continue;
            }

            if (onEnter || Vector2.Dot(direction, normal) < -0.001f)
            {
                direction = Vector2.Reflect(direction, normal).normalized;
                reflected = true;
            }
        }

        if (!reflected)
        {
            return;
        }

        if (isFleeing)
        {
            fleeDirection = direction;
        }
        else if (hasMovementOverride)
        {
            overrideDirection = direction;
        }
        else
        {
            moveDirection = direction;
        }

        if (onEnter)
        {
            nextDirectionChangeTime = Time.time + directionChangeInterval;
        }

        UpdateFacingDirection(direction);
    }

    private void ChooseRandomDirection()
    {
        moveDirection = Random.insideUnitCircle.normalized;

        if (moveDirection.sqrMagnitude < 0.01f)
        {
            moveDirection = Vector2.right;
        }
    }

    private void UpdateFacingDirection(Vector2 direction)
    {
        if (spriteRenderer == null)
        {
            return;
        }

        if (direction.x < -0.01f)
        {
            spriteRenderer.flipX = true;
        }
        else if (direction.x > 0.01f)
        {
            spriteRenderer.flipX = false;
        }
    }
}
