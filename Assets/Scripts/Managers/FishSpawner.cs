using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishSpawner : MonoBehaviour
{
    [SerializeField] private GameObject smallFishPrefab;
    [SerializeField] private GameObject mediumFishPrefab;
    [SerializeField] private GameObject predatorPrefab;
    [SerializeField, Min(0)] private int smallFishWeight = 60;
    [SerializeField, Min(0)] private int mediumFishWeight = 30;
    [SerializeField, Min(0)] private int predatorWeight = 10;
    [SerializeField, Min(0)] private int initialFishCount = 8;
    [SerializeField, Min(0)] private int maximumFishCount = 16;
    [SerializeField, Min(0.1f)] private float spawnInterval = 2.5f;
    [SerializeField] private Vector2 spawnAreaMinimum = new Vector2(-8f, -4.5f);
    [SerializeField] private Vector2 spawnAreaMaximum = new Vector2(8f, 4.5f);
    [SerializeField, Min(0f)] private float minimumDistanceFromPlayer = 2f;
    [SerializeField, Min(0f)] private float minimumSeparationRadius = 0.8f;
    [SerializeField, Min(1)] private int placementAttempts = 20;

    private readonly List<Fish> spawnedFish = new List<Fish>();
    private readonly Collider2D[] nearbyColliders = new Collider2D[32];
    private ContactFilter2D contactFilter;
    private Camera mainCamera;
    private PlayerController player;
    private PlayerGrowth playerGrowth;
    private bool initialPopulationSpawned;

    public int ActiveFishCount
    {
        get
        {
            RemoveInactiveFish();
            return spawnedFish.Count;
        }
    }

    public bool SetSpawnWeights(int smallWeight, int mediumWeight, int largeWeight)
    {
        if (smallWeight < 0 || mediumWeight < 0 || largeWeight < 0
            || smallWeight + mediumWeight + largeWeight <= 0)
        {
            Debug.LogError("FishSpawner requires non-negative weights with at least one positive value.", this);
            return false;
        }

        smallFishWeight = smallWeight;
        mediumFishWeight = mediumWeight;
        predatorWeight = largeWeight;
        return true;
    }

    public bool ResetFishPopulation()
    {
        if (!isActiveAndEnabled || mainCamera == null)
        {
            Debug.LogError("FishSpawner must be active and initialized before resetting its fish population.", this);
            return false;
        }

        foreach (Fish fish in spawnedFish)
        {
            if (fish != null)
            {
                fish.gameObject.SetActive(false);
                Destroy(fish.gameObject);
            }
        }

        spawnedFish.Clear();
        Physics2D.SyncTransforms();

        int fishToSpawn = Mathf.Min(initialFishCount, maximumFishCount);
        initialPopulationSpawned = true;
        for (int i = 0; i < fishToSpawn; i++)
        {
            if (!TrySpawnFish())
            {
                break;
            }
        }

        return fishToSpawn == 0 || ActiveFishCount > 0;
    }

    private void Awake()
    {
        mainCamera = Camera.main;
        player = FindAnyObjectByType<PlayerController>();
        playerGrowth = player != null ? player.GetComponent<PlayerGrowth>() : null;
        if (!ValidateConfiguration())
        {
            enabled = false;
            return;
        }

        contactFilter = new ContactFilter2D();
        contactFilter.SetLayerMask(Physics2D.DefaultRaycastLayers);
        contactFilter.useTriggers = true;

        TrackExistingFish();
    }

    private void Start()
    {
        if (!initialPopulationSpawned)
        {
            int initialCount = Mathf.Min(initialFishCount, maximumFishCount - ActiveFishCount);
            for (int i = 0; i < initialCount; i++)
            {
                if (!TrySpawnFish())
                {
                    break;
                }
            }

            initialPopulationSpawned = true;
        }

        StartCoroutine(SpawnRoutine());
    }

    private bool ValidateConfiguration()
    {
        if (smallFishPrefab == null || mediumFishPrefab == null || predatorPrefab == null)
        {
            Debug.LogError("FishSpawner requires Small Fish, Medium Fish, and Predator prefabs.", this);
            return false;
        }

        if (smallFishPrefab.GetComponent<Fish>() == null
            || mediumFishPrefab.GetComponent<Fish>() == null
            || predatorPrefab.GetComponent<Fish>() == null)
        {
            Debug.LogError("Every FishSpawner prefab must have a Fish component on its root.", this);
            return false;
        }

        if (player == null || playerGrowth == null)
        {
            Debug.LogError("FishSpawner requires a PlayerController with PlayerGrowth in the scene.", this);
            return false;
        }

        if (mainCamera == null || !mainCamera.orthographic)
        {
            Debug.LogError("FishSpawner requires an orthographic Main Camera.", this);
            return false;
        }

        if (spawnAreaMinimum.x >= spawnAreaMaximum.x
            || spawnAreaMinimum.y >= spawnAreaMaximum.y)
        {
            Debug.LogError("FishSpawner spawn area minimum must be below its maximum.", this);
            return false;
        }

        if (!TryGetVisibleSpawnArea(out _, out _))
        {
            Debug.LogError("FishSpawner's configured area does not overlap the visible camera area.", this);
            return false;
        }

        if (smallFishWeight + mediumFishWeight + predatorWeight <= 0)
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

        int tier = ChooseFishTier();
        if (tier == 0)
        {
            Debug.LogError("FishSpawner could not choose a tier for the player's current growth level.", this);
            return false;
        }

        GameObject prefab = GetPrefabForTier(tier);
        if (!TryFindSpawnPosition(out Vector2 position))
        {
            Debug.LogWarning("FishSpawner could not find a clear spawn position in the configured area.", this);
            return false;
        }

        GameObject spawnedObject = Instantiate(prefab, position, Quaternion.identity);
        Fish spawnedFishComponent = spawnedObject.GetComponent<Fish>();
        if (spawnedFishComponent == null)
        {
            Destroy(spawnedObject);
            Debug.LogError("Spawned fish prefab lost its Fish component.", this);
            return false;
        }

        spawnedFishComponent.ConfigureTier(tier);
        spawnedFish.Add(spawnedFishComponent);
        Physics2D.SyncTransforms();
        return true;
    }

    private int ChooseFishTier()
    {
        int maximumUnlockedTier = Mathf.Clamp(player.SizeLevel + 1, 1, Fish.MaximumTier);
        int totalWeight = 0;
        for (int tier = 1; tier <= maximumUnlockedTier; tier++)
        {
            totalWeight += GetWeightForTier(tier);
        }

        if (totalWeight <= 0)
        {
            return 0;
        }

        int selection = Random.Range(0, totalWeight);
        for (int tier = 1; tier <= maximumUnlockedTier; tier++)
        {
            int tierWeight = GetWeightForTier(tier);
            if (selection < tierWeight)
            {
                return tier;
            }

            selection -= tierWeight;
        }

        return 0;
    }

    private int GetWeightForTier(int tier)
    {
        int groupWeight;
        if (tier <= 2)
        {
            groupWeight = smallFishWeight;
        }
        else if (tier <= 4)
        {
            groupWeight = mediumFishWeight;
        }
        else
        {
            groupWeight = predatorWeight;
        }

        return groupWeight / 2 + groupWeight % 2;
    }

    private GameObject GetPrefabForTier(int tier)
    {
        if (tier <= 2)
        {
            return smallFishPrefab;
        }

        if (tier <= 4)
        {
            return mediumFishPrefab;
        }

        return predatorPrefab;
    }

    private bool TryFindSpawnPosition(out Vector2 position)
    {
        if (!TryGetVisibleSpawnArea(out Vector2 spawnMinimum, out Vector2 spawnMaximum))
        {
            position = Vector2.zero;
            return false;
        }

        Physics2D.SyncTransforms();

        for (int attempt = 0; attempt < placementAttempts; attempt++)
        {
            position = new Vector2(
                Random.Range(spawnMinimum.x, spawnMaximum.x),
                Random.Range(spawnMinimum.y, spawnMaximum.y));

            if (player != null
                && player.IsAlive
                && ((Vector2)player.transform.position - position).sqrMagnitude
                    < minimumDistanceFromPlayer * minimumDistanceFromPlayer)
            {
                continue;
            }

            int overlapCount = Physics2D.OverlapCircle(
                position,
                minimumSeparationRadius,
                contactFilter,
                nearbyColliders);
            if (overlapCount == 0)
            {
                return true;
            }
        }

        position = Vector2.zero;
        return false;
    }

    private bool TryGetVisibleSpawnArea(out Vector2 minimum, out Vector2 maximum)
    {
        minimum = spawnAreaMinimum;
        maximum = spawnAreaMaximum;

        if (!FishMovement.TryGetVisibleBounds(mainCamera, out Bounds visibleBounds))
        {
            return false;
        }

        Vector2 padding = Vector2.one * (minimumSeparationRadius + 0.1f);
        minimum = Vector2.Max(minimum, (Vector2)visibleBounds.min + padding);
        maximum = Vector2.Min(maximum, (Vector2)visibleBounds.max - padding);
        return minimum.x < maximum.x && minimum.y < maximum.y;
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
