
using UnityEngine;

public class TrashFloat : MonoBehaviour
{
    [Header("Floating Motion")]
    public float driftSpeed = 0.35f;
    public float bobHeight = 0.08f;
    public float bobSpeed = 1.5f;

    [Header("Water Boundaries")]
    public SpriteRenderer water;
    public float edgePadding = 0.2f;

    private float baseY;
    private float randomPhase;
    private int direction;

    private void Start()
    {
        baseY = transform.position.y;
        randomPhase = Random.Range(0f, Mathf.PI * 2f);
        direction = Random.value < 0.5f ? -1 : 1;

        if (water == null)
        {
            GameObject waterObject = GameObject.Find("Water");

            if (waterObject != null)
                water = waterObject.GetComponent<SpriteRenderer>();
        }
    }

    private void Update()
    {
        if (water == null)
            return;

        Bounds bounds = water.bounds;
        Vector3 position = transform.position;

        // Slowly drift horizontally.
        position.x += direction * driftSpeed * Time.deltaTime;

        float minX = bounds.min.x + edgePadding;
        float maxX = bounds.max.x - edgePadding;

        // Reverse direction at the water edges.
        if (position.x <= minX)
        {
            position.x = minX;
            direction = 1;
        }
        else if (position.x >= maxX)
        {
            position.x = maxX;
            direction = -1;
        }

        // Gentle up-and-down floating motion.
        position.y = baseY +
            Mathf.Sin(Time.time * bobSpeed + randomPhase) *
            bobHeight;

        position.y = Mathf.Clamp(
            position.y,
            bounds.min.y + edgePadding,
            bounds.max.y - edgePadding
        );

        transform.position = position;
    }
}
