using System.Collections.Generic;
using UnityEngine;

public class AsteroidPool : MonoBehaviour
{
    public static AsteroidPool Instance { get; private set; }

    private readonly Dictionary<Asteroid, Queue<Asteroid>> pools = new();
    private readonly Dictionary<Asteroid, Asteroid> prefabOf = new();

    private void Awake()
    {
        Instance = this;
    }

    public Asteroid Get(Asteroid prefab, Vector3 position, float speed)
    {
        if (!pools.TryGetValue(prefab, out Queue<Asteroid> queue))
        {
            queue = new Queue<Asteroid>();
            pools[prefab] = queue;
        }

        Asteroid asteroid = null;
        while (queue.Count > 0 && asteroid == null)
            asteroid = queue.Dequeue();

        if (asteroid == null)
        {
            asteroid = Instantiate(prefab, transform);
            prefabOf[asteroid] = prefab;
        }

        asteroid.Init(position, speed);
        return asteroid;
    }

    public void Release(Asteroid asteroid)
    {
        if (asteroid == null || !asteroid.gameObject.activeSelf) return;

        if (prefabOf.ContainsKey(asteroid))
            asteroid.gameObject.SetActive(false);
        else
            Destroy(asteroid.gameObject);
    }

    public void Return(Asteroid asteroid)
    {
        if (prefabOf.TryGetValue(asteroid, out Asteroid prefab))
            pools[prefab].Enqueue(asteroid);
    }
}