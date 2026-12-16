using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Fish))]
public class FishMovement : MonoBehaviour
{
    [Header("Basic Movement")]
    [SerializeField, Min(0.1f)] private float directionChangeInterval = 2.5f;
    [SerializeField, Min(0.1f)] private float offScreenDistance = 1.5f;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Small Fish Flee & Separation")]
    [SerializeField, Min(0f)] private float fleeDetectionRadius = 3.5f;
    [SerializeField, Min(0f)] private float fleeSpeed = 2.5f;
    [SerializeField, Min(0.05f)] private float threatCheckInterval = 0.25f;
    [SerializeField] private bool enableSeparation;
    [SerializeField, Min(0.1f)] private float separationRadius = 1.2f;
    [SerializeField, Range(0f, 1.5f)] private float separationStrength = 0.6f;

    private Rigidbody2D rigidbody2D;
    private Collider2D fishCollider;
    private Fish fish;
    private Camera mainCamera;

    private Vector2 moveDirection;
    private Vector2 fleeDirection;
    private Vector2 overrideDirection;
    private Vector2 separationOffset;
    private float overrideSpeed;
    private float nextDirectionChangeTime;
    private float nextThreatCheckTime;
    private bool isFleeing;
    private bool hasMovementOverride;

    private readonly Collider2D[] nearbyColliders = new Collider2D[32];
    private ContactFilter2D contactFilter;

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

        // Cari SpriteRenderer di objek ini atau di child object
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        ChooseRandomDirection();
    }

    private void OnEnable()
    {
        SetFishVisible(true);
        nextDirectionChangeTime = Time.time + directionChangeInterval;
        nextThreatCheckTime = Time.time;
        IgnoreArenaBoundaryCollisions();
    }

    private void FixedUpdate()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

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

        Vector2 direction = GetCurrentDirection();
        float speed = GetCurrentSpeed();

        if (TryGetVisibleBounds(mainCamera, out Bounds visibleBounds))
        {
            HandleScreenBounds(ref direction, visibleBounds);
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

        Vector3 bottomLeft = camera.ViewportToWorldPoint(new Vector3(0f, 0f, camera.nearClipPlane));
        Vector3 topRight = camera.ViewportToWorldPoint(new Vector3(1f, 1f, camera.nearClipPlane));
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

    private Vector2 GetCurrentDirection()
    {
        if (isFleeing)
        {
            return fleeDirection;
        }

        if (hasMovementOverride)
        {
            return overrideDirection;
        }

        if (enableSeparation && separationOffset.sqrMagnitude > 0.0001f)
        {
            return (moveDirection + separationOffset * separationStrength).normalized;
        }

        return moveDirection;
    }

    private float GetCurrentSpeed()
    {
        if (isFleeing)
        {
            return fleeSpeed;
        }

        if (hasMovementOverride)
        {
            return overrideSpeed;
        }

        return fish.MoveSpeed;
    }

    private void HandleScreenBounds(ref Vector2 direction, Bounds visibleBounds)
    {
        Vector2 pos = rigidbody2D.position;

        // 1. Cek apakah ikan sudah melewati garis tepi layar kamera
        bool isOutsideScreen = IsOutsideCamera(pos, visibleBounds);

        // 2. Hilangkan gambar ikan saat di luar batas, tampilkan lagi saat masuk
        SetFishVisible(!isOutsideScreen);

        // 3. Batas putar balik lebih jauh di luar layar agar ikan sempat hilang dulu
        float turnLeft = visibleBounds.min.x - offScreenDistance;
        float turnRight = visibleBounds.max.x + offScreenDistance;
        float turnBottom = visibleBounds.min.y - offScreenDistance;
        float turnTop = visibleBounds.max.y + offScreenDistance;

        bool turnedAround = false;

        if (pos.x <= turnLeft)
        {
            pos.x = turnLeft;
            if (direction.x <= 0f)
            {
                direction.x = Mathf.Max(0.5f, Mathf.Abs(direction.x));
                turnedAround = true;
            }
        }
        else if (pos.x >= turnRight)
        {
            pos.x = turnRight;
            if (direction.x >= 0f)
            {
                direction.x = -Mathf.Max(0.5f, Mathf.Abs(direction.x));
                turnedAround = true;
            }
        }

        if (pos.y <= turnBottom)
        {
            pos.y = turnBottom;
            if (direction.y <= 0f)
            {
                direction.y = Mathf.Max(0.5f, Mathf.Abs(direction.y));
                turnedAround = true;
            }
        }
        else if (pos.y >= turnTop)
        {
            pos.y = turnTop;
            if (direction.y >= 0f)
            {
                direction.y = -Mathf.Max(0.5f, Mathf.Abs(direction.y));
                turnedAround = true;
            }
        }

        if (turnedAround)
        {
            rigidbody2D.position = pos;
            direction.Normalize();
            ApplyTurnedDirection(direction);
            nextDirectionChangeTime = Time.time + directionChangeInterval;
        }
    }

    // Fungsi dasar untuk mengecek apakah posisi ikan berada di luar kotak layar kamera
    private bool IsOutsideCamera(Vector2 position, Bounds visibleBounds)
    {
        return position.x < visibleBounds.min.x ||
               position.x > visibleBounds.max.x ||
               position.y < visibleBounds.min.y ||
               position.y > visibleBounds.max.y;
    }

    // Fungsi dasar untuk menyembunyikan atau memunculkan visual ikan
    private void SetFishVisible(bool isVisible)
    {
        if (spriteRenderer != null && spriteRenderer.enabled != isVisible)
        {
            spriteRenderer.enabled = isVisible;
        }
    }

    private void ApplyTurnedDirection(Vector2 direction)
    {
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
    }

    private void IgnoreArenaBoundaryCollisions()
    {
        if (fishCollider == null)
        {
            return;
        }

        GameObject arenaBounds = GameObject.Find("ArenaBounds");
        if (arenaBounds == null)
        {
            return;
        }

        Collider2D[] boundaryColliders = arenaBounds.GetComponentsInChildren<Collider2D>();
        for (int i = 0; i < boundaryColliders.Length; i++)
        {
            Physics2D.IgnoreCollision(fishCollider, boundaryColliders[i], true);
        }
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

        Vector2 direction = GetCurrentDirection();
        bool reflected = false;

        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector2 normal = collision.GetContact(i).normal.normalized;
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

        ApplyTurnedDirection(direction);
        if (onEnter)
        {
            nextDirectionChangeTime = Time.time + directionChangeInterval;
        }

        UpdateFacingDirection(direction);
    }

    private void ChooseRandomDirection()
    {
        if (TryGetVisibleBounds(mainCamera, out Bounds visibleBounds))
        {
            Vector2 pos = rigidbody2D.position;

            if (IsOutsideCamera(pos, visibleBounds))
            {
                Vector2 toCenter = ((Vector2)visibleBounds.center - pos).normalized;
                if (toCenter.sqrMagnitude >= 0.01f)
                {
                    moveDirection = toCenter;
                    return;
                }
            }
        }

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