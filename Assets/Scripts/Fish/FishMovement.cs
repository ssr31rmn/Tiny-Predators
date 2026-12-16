using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Fish))]
public class FishMovement : MonoBehaviour
{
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
    private bool hasEnteredCameraView;
    private bool despawnQueued;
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

        ArenaBoundary arenaBoundary = FindAnyObjectByType<ArenaBoundary>();
        if (arenaBoundary != null)
        {
            arenaBoundary.IgnoreFishCollider(fishCollider);
        }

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
        if (UpdateCameraVisibility())
        {
            return;
        }

        if (hasEnteredCameraView
            && fish.Category == FishCategory.SmallFish
            && Time.time >= nextThreatCheckTime)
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

    public void SetInitialDirectionToward(Vector2 target)
    {
        Vector2 direction = target - rigidbody2D.position;
        if (direction.sqrMagnitude < 0.0001f)
        {
            direction = Vector2.right;
        }

        float angle = Random.Range(-15f, 15f);
        moveDirection = (Quaternion.Euler(0f, 0f, angle) * direction.normalized).normalized;
        nextDirectionChangeTime = Time.time + directionChangeInterval;
    }

    public void SetMovementOverride(Vector2 direction, float speed)
    {
        if (!hasEnteredCameraView)
        {
            return;
        }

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

    private bool UpdateCameraVisibility()
    {
        if (despawnQueued || !TryGetVisibleBounds(mainCamera, out Bounds visibleBounds))
        {
            return despawnQueued;
        }

        Bounds fishBounds = spriteRenderer != null
            ? spriteRenderer.bounds
            : fishCollider.bounds;
        bool intersectsCamera = fishBounds.max.x >= visibleBounds.min.x
            && fishBounds.min.x <= visibleBounds.max.x
            && fishBounds.max.y >= visibleBounds.min.y
            && fishBounds.min.y <= visibleBounds.max.y;

        if (intersectsCamera)
        {
            hasEnteredCameraView = true;
            return false;
        }

        if (!hasEnteredCameraView)
        {
            return false;
        }

        despawnQueued = true;
        rigidbody2D.linearVelocity = Vector2.zero;
        Destroy(gameObject);
        return true;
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
