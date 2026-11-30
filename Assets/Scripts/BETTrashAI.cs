
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BETTrashAI : MonoBehaviour
{
    [Header("References")]
    public Level1CastingDemo casting;
    public FishSpawner fishSpawner;
    public SpriteRenderer water;
    public Sprite trashSprite;
    public Sprite canSprite;

    [Header("Trash AI")]
    [Min(0)] public int initialTrash = 3;
    [Min(0)] public int maxTrash = 3;
    [Min(0.1f)] public float detectionRange = 2f;
    [Min(0f)] public float edgePadding = 0.6f;
    [Min(0.1f)] public float replaceAfterSeconds = 5f;
    [Min(0f)] public float displayResultSeconds = 1.2f;
    public bool ignoreTrashDuringCatch = true;

    [Header("Scoring Integration")]
    // Connect this event to the scoring system.
    // It must subtract $100 and reset the combo.
    public UnityEvent onTrashCollected = new UnityEvent();

    public event Action<string> TrashCollected;

    private readonly List<GameObject> trash =
        new List<GameObject>();

    private bool encounterActive;
    private float replaceTimer;

    private void Start()
    {
        if (casting == null)
            casting =
                FindAnyObjectByType<Level1CastingDemo>();

        if (fishSpawner == null)
            fishSpawner =
                FindAnyObjectByType<FishSpawner>();

        if (water == null && casting != null)
            water = casting.water;

        if (casting == null ||
            fishSpawner == null ||
            water == null)
        {
            Debug.LogError(
                "BETTrashAI: Assign Casting, FishSpawner and Water.",
                this
            );

            enabled = false;
            return;
        }

        // Listen for bait landing in the river.
        casting.BaitLanded += OnBaitLanded;

        for (int i = 0;
             i < Mathf.Min(initialTrash, maxTrash);
             i++)
        {
            SpawnTrash();
        }
    }

    private void Update()
    {
        trash.RemoveAll(item => item == null);

        if (encounterActive || trash.Count >= maxTrash)
            return;

        replaceTimer += Time.deltaTime;

        if (replaceTimer >= replaceAfterSeconds)
        {
            replaceTimer = 0f;
            SpawnTrash();
        }
    }

    private void SpawnTrash()
    {
        if (water == null ||
            water.sprite == null ||
            trashSprite == null ||
            trash.Count >= maxTrash)
        {
            return;
        }

        Bounds bounds = water.bounds;

        float minX = bounds.min.x + edgePadding;
        float maxX = bounds.max.x - edgePadding;
        float minY = bounds.min.y + edgePadding;
        float maxY = bounds.max.y - edgePadding;

        if (minX >= maxX || minY >= maxY)
            return;

        GameObject item = new GameObject("Trash (AI)");

        item.transform.SetParent(transform, false);

        item.transform.position = new Vector3(
            UnityEngine.Random.Range(minX, maxX),
            UnityEngine.Random.Range(minY, maxY),
            0f
        );

        SpriteRenderer renderer =
            item.AddComponent<SpriteRenderer>();

        // Randomly choose a bottle or can.
        if (trashSprite != null && canSprite != null)
        {
            renderer.sprite = UnityEngine.Random.value < 0.5f
                ? trashSprite
                : canSprite;;
        }
        else
        {
            renderer.sprite = trashSprite != null
                ? trashSprite
                : canSprite;
        }
        renderer.sortingOrder = 20;

        item.transform.localScale =
            Vector3.one * 0.15f;
        TrashFloat floating = item.AddComponent<TrashFloat>();
        floating.water = water;
        floating.driftSpeed = 0.35f;
        floating.bobHeight = 0.08f;
        floating.bobSpeed = 1.5f;
        trash.Add(item);
    }

    private void OnBaitLanded(Transform bait)
    {
        if (encounterActive || bait == null)
            return;

        GameObject nearestTrash = null;
        float closestDistance = detectionRange;

        foreach (GameObject item in trash)
        {
            if (item == null)
                continue;

            float distance = Vector2.Distance(
                bait.position,
                item.transform.position
            );

            if (distance <= closestDistance)
            {
                closestDistance = distance;
                nearestTrash = item;
            }
        }

        // No nearby trash: continue normal fish AI.
        if (nearestTrash == null)
            return;

        encounterActive = true;

        // Cancel fish attraction for this cast.
        fishSpawner.SetBaitForAll(null);

        // Remove the collected trash immediately.
        trash.Remove(nearestTrash);
        Destroy(nearestTrash);

        // Unique ID allows scoring integrations
        // to identify this encounter if needed.
        string encounterId =
            Guid.NewGuid().ToString("N");

        // Fire exactly one collection event.
        // The scoring system should subtract $100
        // and reset the combo through this event.
        TrashCollected?.Invoke(encounterId);
        onTrashCollected.Invoke();

        if (casting.statusText != null)
        {
            casting.statusText.text =
                "Caught trash! -$100";
        }

        Debug.Log(
            "BETTrashAI: Trash collected. " +
            "Apply $100 penalty and reset combo."
        );

        StartCoroutine(FinishTrashEncounter());
    }

    private IEnumerator FinishTrashEncounter()
    {
        yield return new WaitForSeconds(
            displayResultSeconds
        );

        // Reset the casting system so the player
        // can start a new attempt.
        casting.FinishCatch();

        if (casting.statusText != null)
        {
            casting.statusText.text =
                "Trash collected! Cast again.";
        }

        encounterActive = false;
        replaceTimer = 0f;
    }

    private void OnDestroy()
    {
        if (casting != null)
        {
            casting.BaitLanded -= OnBaitLanded;
        }
    }
}
