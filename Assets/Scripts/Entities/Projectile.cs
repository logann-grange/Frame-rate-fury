using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] public bool isPlayerProjectile = true;
    [SerializeField] private float speed = 4f;
    [SerializeField] public int damage;
    private bool hasHit;

    public void Init(bool fromPlayer, int d)
    {
        isPlayerProjectile = fromPlayer;
        damage = d;
    }

    // private void Update()
    // {
    //     Vector3 direction = isPlayerProjectile ? Vector3.up : Vector3.down;
    //     transform.position += direction * speed * Time.deltaTime;
    // }

    // private void OnTriggerEnter2D(Collider2D other)
    // {
    //     if (hasHit) return;

    //     Entity target = other.GetComponentInParent<Entity>();
    //     if (target == null) return;

    //     bool targetIsPlayer = target is Player;
    //     if (targetIsPlayer == isPlayerProjectile) return;

    //     HurtTarget(target);
    // }

    // private void HurtTarget(Entity target)
    // {
    //     hasHit = true;
    //     target.takeDamage(damage);
    //     Destroy(gameObject);
    // }

    // private void OnBecameInvisible()
    // {
    //     Destroy(gameObject);
    // }
}