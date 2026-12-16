using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishSpawner : MonoBehaviour
{
    [SerializeField] private GameObject smallFishPrefab;
    [SerializeField] private GameObject damselFishPrefab;
    [SerializeField] private GameObject mediumFishPrefab;
    [SerializeField] private GameObject pufferFishPrefab;
    [SerializeField] private GameObject predatorPrefab;
    [SerializeField] private GameObject killerWhalePrefab;
    [SerializeField, Range(0, 100)] private int tier1SpawnWeight = 27;
    [SerializeField, Range(0, 100)] private int tier2SpawnWeight = 23;
    [SerializeField, Range(0, 100)] private int tier3SpawnWeight = 19;
    [SerializeField, Range(0, 100)] private int tier4SpawnWeight = 15;
    [SerializeField, Range(0, 100)] private int tier5SpawnWeight = 10;
    [SerializeField, Range(0, 100)] private int tier6SpawnWeight = 6;
    [SerializeField, Min(0)] private int initialFishCount = 8;
    [SerializeField, Min(0)] private int maximumFishCount = 16;
    [SerializeField, Min(0.1f)] private float spawnInterval = 2.5f;
    [SerializeField, Min(0.1f)] private float spawnDistanceOutsideCamera = 1.25f;
    [SerializeField, Min(0f)] private float minimumDistanceFromPlayer = 2f;
    [SerializeField, Min(0f)] private float minimumSeparationRadius = 0.8f;
    [SerializeField, Min(1)] private int placementAttempts = 20;

    private readonly List<Fish> spawnedFish = new List<Fish>();
    private readonly Collider2D[] nearbyColliders = new Collider2D[32];
    private ContactFilter2D contactFilter;
    private Camera mainCamera;
    private PlayerController player;

    public int ActiveFishCount
    {
        get
        {
            RemoveInactiveFish();
            return spawnedFish.Count;
        }
    }

    private void Start()
    {
        mainCamera = Camera.main;
        if (!ValidateConfiguration())
        {
            enabled = false;
            return;
        }

        contactFilter = new ContactFilter2D();
        contactFilter.SetLayerMask(Physics2D.DefaultRaycastLayers);
        contactFilter.useTriggers = true;

        player = FindAnyObjectByType<PlayerController>();
        TrackExistingFish();

        int initialCount = Mathf.Min(initialFishCount, maximumFishCount - ActiveFishCount);
        for (int i = 0; i < initialCount; i++)
        {
            if (!TrySpawnFish())
            {
                break;
            }
        }

        StartCoroutine(SpawnRoutine());
    }

    private bool ValidateConfiguration()
    {
        if (smallFishPrefab == null
            || damselFishPrefab == null
            || mediumFishPrefab == null
            || pufferFishPrefab == null
            || predatorPrefab == null
            || killerWhalePrefab == null)
        {
            Debug.LogError("FishSpawner requires prefabs for all six fish tiers.", this);
            return false;
        }

        GameObject[] prefabs =
        {
            smallFishPrefab,
            damselFishPrefab,
            mediumFishPrefab,
            pufferFishPrefab,
            predatorPrefab,
            killerWhalePrefab
        };
        foreach (GameObject prefab in prefabs)
        {
            SpriteRenderer spriteRenderer = prefab.GetComponent<SpriteRenderer>();
            if (prefab.GetComponent<Fish>() == null
                || prefab.GetComponent<FishMovement>() == null
                || prefab.GetComponent<Collider2D>() == null
                || spriteRenderer == null
                || spriteRenderer.sprite == null)
            {
                Debug.LogError($"FishSpawner prefab '{prefab.name}' requires Fish, FishMovement, Collider2D, and a SpriteRenderer with a sprite on its root.", this);
                return false;
            }
        }

        if (mainCamera == null || !mainCamera.orthographic)
        {
            Debug.LogError("FishSpawner requires an orthographic Main Camera.", this);
            return false;
        }

        if (FindAnyObjectByType<ArenaBoundary>() == null)
        {
            Debug.LogError("FishSpawner requires an ArenaBoundary component on the arena wall parent.", this);
            return false;
        }

        if (spawnDistanceOutsideCamera <= 0f || placementAttempts < 1)
        {
            Debug.LogError("FishSpawner needs a positive off-screen spawn distance and at least one placement attempt.", this);
            return false;
        }

        if (GetTotalSpawnWeight() <= 0)
        {
            Debug.LogError("FishSpawner needs at least one positive fish spawn weight.", this);
            return false;
        }

        if (maximumFishCount == 0)
        {
            Debug.LogError("FishSpawner maximum fish count must be greater than zero.", this);
            return false;
        }

        return true;
    }

    private IEnumerator SpawnRoutine()
    {
        var wait = new WaitForSeconds(spawnInterval);
        while (true)
        {
            yield return wait;
            TrySpawnFish();
        }
    }

    private bool TrySpawnFish()
    {
        RemoveInactiveFish();
        if (spawnedFish.Count >= maximumFishCount)
        {
            return false;
        }

        GameObject prefab = ChooseFishPrefab();
        if (!TryFindSpawnPosition(prefab, out Vector2 position, out Vector2 target))
        {
            Debug.LogWarning("FishSpawner could not find a clear off-screen spawn position.", this);
            return false;
        }

        GameObject spawnedObject = Instantiate(prefab, position, Quaternion.identity);
        Fish spawnedFishComponent = spawnedObject.GetComponent<Fish>();
        FishMovement movement = spawnedObject.GetComponent<FishMovement>();
        if (spawnedFishComponent == null || movement == null)
        {
            Destroy(spawnedObject);
            Debug.LogError("Spawned fish prefab is missing Fish or FishMovement.", this);
            return false;
        }

        movement.SetInitialDirectionToward(target);
        spawnedFish.Add(spawnedFishComponent);
        Physics2D.SyncTransforms();
        return true;
    }

    private GameObject ChooseFishPrefab()
    {
        int selection = Random.Range(0, GetTotalSpawnWeight());
        if (selection < tier1SpawnWeight)
        {
            return smallFishPrefab;
        }

        selection -= tier1SpawnWeight;
        if (selection < tier2SpawnWeight)
        {
            return damselFishPrefab;
        }

        selection -= tier2SpawnWeight;
        if (selection < tier3SpawnWeight)
        {
            return mediumFishPrefab;
        }

        selection -= tier3SpawnWeight;
        if (selection < tier4SpawnWeight)
        {
            return pufferFishPrefab;
        }

        selection -= tier4SpawnWeight;
        if (selection < tier5SpawnWeight)
        {
            return predatorPrefab;
        }

        return killerWhalePrefab;
    }

    private bool TryFindSpawnPosition(GameObject prefab, out Vector2 position, out Vector2 target)
    {
        position = Vector2.zero;
        target = Vector2.zero;
        if (!FishMovement.TryGetVisibleBounds(mainCamera, out Bounds visibleBounds))
        {
            return false;
        }

        Vector2 fishExtents = GetPrefabHalfExtents(prefab);
        float targetRangeX = visibleBounds.extents.x * 0.5f;
        float targetRangeY = visibleBounds.extents.y * 0.5f;
        if (targetRangeX <= fishExtents.x || targetRangeY <= fishExtents.y)
        {
            return false;
        }

        float overlapRadius = minimumSeparationRadius + fishExtents.magnitude;
        float playerDistance = minimumDistanceFromPlayer + fishExtents.magnitude;
        Physics2D.SyncTransforms();

        for (int attempt = 0; attempt < placementAttempts; attempt++)
        {
            int edge = Random.Range(0, 4);
            float targetX = Random.Range(
                visibleBounds.center.x - targetRangeX,
                visibleBounds.center.x + targetRangeX);
            float targetY = Random.Range(
                visibleBounds.center.y - targetRangeY,
                visibleBounds.center.y + targetRangeY);
            target = new Vector2(targetX, targetY);

            switch (edge)
            {
                case 0:
                    position = new Vector2(
                        visibleBounds.min.x - fishExtents.x - spawnDistanceOutsideCamera,
                        Random.Range(visibleBounds.min.y + fishExtents.y, visibleBounds.max.y - fishExtents.y));
                    break;
                case 1:
                    position = new Vector2(
                        visibleBounds.max.x + fishExtents.x + spawnDistanceOutsideCamera,
                        Random.Range(visibleBounds.min.y + fishExtents.y, visibleBounds.max.y - fishExtents.y));
                    break;
                case 2:
                    position = new Vector2(
                        Random.Range(visibleBounds.min.x + fishExtents.x, visibleBounds.max.x - fishExtents.x),
                        visibleBounds.min.y - fishExtents.y - spawnDistanceOutsideCamera);
                    break;
                default:
                    position = new Vector2(
                        Random.Range(visibleBounds.min.x + fishExtents.x, visibleBounds.max.x - fishExtents.x),
                        visibleBounds.max.y + fishExtents.y + spawnDistanceOutsideCamera);
                    break;
            }

            if (player != null
                && player.IsAlive
                && ((Vector2)player.transform.position - position).sqrMagnitude
                    < playerDistance * playerDistance)
            {
                continue;
            }

            int overlapCount = Physics2D.OverlapCircle(
                position,
                overlapRadius,
                contactFilter,
                nearbyColliders);
            bool blocked = false;
            for (int i = 0; i < overlapCount; i++)
            {
                Collider2D nearbyCollider = nearbyColliders[i];
                if (nearbyCollider != null && !ArenaBoundary.IsBoundaryCollider(nearbyCollider))
                {
                    blocked = true;
                    break;
                }
            }

            if (!blocked)
            {
                return true;
            }
        }

        position = Vector2.zero;
        target = Vector2.zero;
        return false;
    }

    private static Vector2 GetPrefabHalfExtents(GameObject prefab)
    {
        SpriteRenderer spriteRenderer = prefab.GetComponent<SpriteRenderer>();
        Vector3 lossyScale = prefab.transform.lossyScale;
        Vector2 scale = new Vector2(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.y));
        Vector2 extents = Vector2.Scale(spriteRenderer.sprite.bounds.extents, scale);
        Collider2D fishCollider = prefab.GetComponent<Collider2D>();
        Vector2 colliderExtents = Vector2.zero;

        if (fishCollider is CircleCollider2D circleCollider)
        {
            colliderExtents = new Vector2(
                circleCollider.radius * scale.x,
                circleCollider.radius * scale.y);
        }
        else if (fishCollider is BoxCollider2D boxCollider)
        {
            colliderExtents = Vector2.Scale(boxCollider.size * 0.5f, scale);
        }
        else if (fishCollider is CapsuleCollider2D capsuleCollider)
        {
            colliderExtents = Vector2.Scale(capsuleCollider.size * 0.5f, scale);
        }

        Vector2 colliderOffset = Vector2.Scale(fishCollider.offset, scale);
        colliderExtents += new Vector2(Mathf.Abs(colliderOffset.x), Mathf.Abs(colliderOffset.y));
        return Vector2.Max(extents, colliderExtents);
    }

    private int GetTotalSpawnWeight()
    {
        return tier1SpawnWeight
            + tier2SpawnWeight
            + tier3SpawnWeight
            + tier4SpawnWeight
            + tier5SpawnWeight
            + tier6SpawnWeight;
    }

    private void TrackExistingFish()
    {
        Fish[] existingFish = FindObjectsByType<Fish>();
        foreach (Fish fish in existingFish)
        {
            if (fish.gameObject.scene == gameObject.scene)
            {
                spawnedFish.Add(fish);
            }
        }
    }

    private void RemoveInactiveFish()
    {
        spawnedFish.RemoveAll(fish => fish == null || !fish.gameObject.activeInHierarchy);
    }
}
