using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine.Rendering.RenderGraphModule;

public class Player : Entity
{
    [SerializeField] public Rigidbody2D projectile;
    [SerializeField] private float projectileSpeed = 4f;
    private Vector3 margin =  new (0, 0.13f, 0);
    [SerializeField] private float fireRate = 0.2f;
    private float nextFireTime = 0f;
    [SerializeField] public bool isInvincible;

    private void Update()
    {
        if (Time.time >= nextFireTime)
        {
            Shoot();
        }
    }

    protected override void Despawn()
    {
        gameObject.SetActive(false);
    }

    private void Shoot()
    {
        // Rigidbody2D rg = Instantiate(projectile, transform.position + margin, Quaternion.identity);
        // rg.linearVelocity = Vector2.up * projectileSpeed;
        ProjectilePool.Instance.Get(projectile, transform.position + margin, Vector2.up * projectileSpeed);
        nextFireTime = Time.time + fireRate;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isInvincible || !other.CompareTag("EnemyProjectile")) return;

        ProjectilePool.Instance.Release(other.attachedRigidbody);
        takeDamage(10);
    }

    public override void takeDamage(int damage)
    {
        if (isInvincible || !isAlive) return;
        base.takeDamage(damage);
        StartCoroutine(BecomeTemporarilyInvincible());
    }

    private IEnumerator BecomeTemporarilyInvincible()
    {
        isInvincible = true;
        yield return new WaitForSeconds(2);
        isInvincible = false;
    }
}
