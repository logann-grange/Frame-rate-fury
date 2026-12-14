using System.Collections.Generic;
using UnityEngine;

public class ProjectilePool : MonoBehaviour
{
    public static ProjectilePool Instance { get; private set; }

    private readonly Dictionary<Rigidbody2D, Queue<Rigidbody2D>> pools = new();
    private readonly Dictionary<Rigidbody2D, Rigidbody2D> prefabOf = new();

    private void Awake()
    {
        Instance = this;
    }

    public Rigidbody2D Get(Rigidbody2D prefab, Vector3 position, Vector2 velocity)
    {
        if (!pools.TryGetValue(prefab, out Queue<Rigidbody2D> queue))
        {
            queue = new Queue<Rigidbody2D>();
            pools[prefab] = queue;
        }

        Rigidbody2D rb = null;
        while (queue.Count > 0 && rb == null)
            rb = queue.Dequeue();

        if (rb == null)
        {
            rb = Instantiate(prefab, transform);
            prefabOf[rb] = prefab;
        }

        rb.transform.position = position;
        rb.gameObject.SetActive(true);
        rb.linearVelocity = velocity;
        return rb;
    }

    public void Release(Rigidbody2D rb)
    {
        if (rb == null || !rb.gameObject.activeSelf) return; // prevents double release

        rb.linearVelocity = Vector2.zero;
        rb.gameObject.SetActive(false);

        if (prefabOf.TryGetValue(rb, out Rigidbody2D prefab))
            pools[prefab].Enqueue(rb);
    }
}