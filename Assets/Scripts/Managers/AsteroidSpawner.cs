using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private Asteroid asteroidPrefab;

    [Header("Fréquence")]
    [SerializeField] private float startDelay = 2f;
    [SerializeField] private float minInterval = 1.5f;
    [SerializeField] private float maxInterval = 3.5f;

    [Header("Vitesse")]
    [SerializeField] private float minSpeed = 0.2f;
    [SerializeField] private float maxSpeed = 1f;

    [Header("Position")]
    [SerializeField] private float marginPercent = 0.05f;
    [SerializeField] private float aboveScreen = 0.2f;

    private Camera cam;
    private float nextSpawnTime;

    private void Awake()
    {
        cam = Camera.main;
    }

    private void Start()
    {
        nextSpawnTime = Time.time + startDelay;
    }

    private void Update()
    {
        if (Time.time < nextSpawnTime) return;

        Spawn();
        nextSpawnTime = Time.time + Random.Range(minInterval, maxInterval);
    }

    private void Spawn()
    {
        Vector3 bottomLeft = cam.ViewportToWorldPoint(Vector3.zero);
        Vector3 topRight = cam.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));
        float margin = (topRight.x - bottomLeft.x) * marginPercent;

        Vector3 position = new Vector3(
            Random.Range(bottomLeft.x + margin, topRight.x - margin),
            topRight.y + aboveScreen,
            0f);

        float speed = Random.Range(minSpeed, maxSpeed);

        AsteroidPool.Instance.Get(asteroidPrefab, position, speed);
    }
}