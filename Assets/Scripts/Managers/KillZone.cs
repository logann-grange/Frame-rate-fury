using UnityEngine;

public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.attachedRigidbody == null) return;
        if (other.name.StartsWith("Projectile") || other.name.StartsWith("Asteroid"))
            ProjectilePool.Instance.Release(other.attachedRigidbody);
            //Destroy(other.attachedRigidbody.gameObject);
    }
}