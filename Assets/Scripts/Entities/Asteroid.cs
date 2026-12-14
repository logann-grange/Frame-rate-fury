using UnityEngine;
using UnityEngine.Pool;

public class Asteroid : Entity
{
   [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private float destroyBelowY = -8f;

    private IObjectPool<Asteroid> pool;
    private Vector3 baseScale;

   protected override void Awake()
   {
      base.Awake();
      baseScale = transform.localScale;
   }

   public void SetPool(IObjectPool<Asteroid> owner) => pool = owner;

   public void Init(Vector3 position, float newSpeed)
   {
      ResetHealth();
      speed = newSpeed;
      transform.SetPositionAndRotation(position, Quaternion.identity);
      transform.localScale = baseScale * Random.Range(1f, 3f); // pas de cumul
      gameObject.SetActive(true);
   }

   private void Update()
   {
      transform.position += Vector3.down * speed * Time.deltaTime;
      transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);

      if (transform.position.y < destroyBelowY)
         Despawn();
   }

   private void OnTriggerEnter2D(Collider2D other)
   {
      if (!isAlive || !gameObject.activeSelf) return;

      if (other.CompareTag("Player"))
      {
         Player player = other.GetComponentInParent<Player>();
         if (player == null) return;

         player.takeDamage(damage);
         takeDamage(Hp);
      }
      else if (other.CompareTag("PlayerProjectile"))
      {
         ProjectilePool.Instance.Release(other.attachedRigidbody);
         takeDamage(20);
      }
   }

   protected override void Despawn()
   {
      if (AsteroidPool.Instance != null)
        AsteroidPool.Instance.Release(this);
      else
         Destroy(gameObject);
   }

   private void OnDisable()
   {
      if (AsteroidPool.Instance != null)
         AsteroidPool.Instance.Return(this);
   }
}