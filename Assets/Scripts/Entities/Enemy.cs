using UnityEngine;
using UnityEngine.Scripting.APIUpdating;
using System.Collections;

public class Enemy : Entity
{
    [SerializeField] public Rigidbody2D projectile;
    private Vector3 margin =  new (0, -0.12f, 0);

    [SerializeField] private float fireRate = 1f;
    [SerializeField] private float loadSize = 1f;
    [SerializeField] private float reloadTime = 1f;
    [SerializeField] private float shootPercentage = 100f;
    private float nextFireTime = 0f;
    [SerializeField] private float projectileSpeed = 1f;
    [SerializeField] private bool isShooting = false;
    private float movementX;
    private float nextMoveTime = 5f;
    private int moveDirection = 1;
    private float targetX;
    private float targetY;
    [SerializeField] int type;
    private float minX, maxX, minY, maxY;


    private void Start()
    {
        targetX = transform.position.x;
        targetY = transform.position.y;

        Camera cam = Camera.main;
        Vector2 bottomLeft = cam.ViewportToWorldPoint(new Vector3(0, 0, 0));
        Vector2 topRight   = cam.ViewportToWorldPoint(new Vector3(1, 1, 0));
        Vector2 half = GetComponent<SpriteRenderer>().bounds.extents;

        minX = bottomLeft.x + half.x;
        maxX = topRight.x   - half.x;
        minY = bottomLeft.y + half.y;
        maxY = topRight.y   - half.y;
    }
    
    private void OnEnable()
    {
        Debug.Log("Enemy Actived : " + gameObject.name);
        StartCoroutine(ShootLoop());
    }

    private void Update()
    {
        // if (Time.time >= nextFireTime && isShooting)
        // {
        //     shoot();
        // }

        if (Time.time >= nextMoveTime)
        {
            chooseTarget();
            nextMoveTime = Time.time + 3f;
        }

        move();
        
    }

    private void chooseTarget()
    {
        moveDirection *= -1;
        if (type != 2)
        {
            float randomPos = Random.Range(0.1f, 0.8f);
            targetX = transform.localPosition.x + randomPos * moveDirection;
        }
        else
        {
            float randomPos = Random.Range(0.2f, 0.6f);
            targetY = transform.localPosition.y + randomPos * moveDirection;
        }
    }

    private void move()
    {
        Vector3 p = transform.localPosition;

        if (type != 2)
            p.x = Mathf.MoveTowards(p.x, targetX, speed * Time.deltaTime);
        else
            p.y = Mathf.MoveTowards(p.y, targetY, speed * Time.deltaTime);

        transform.localPosition = p;

        // limit on border
        Vector3 w = transform.position;
        if (type != 2)
            w.x = Mathf.Clamp(w.x, minX, maxX);
        else
            w.y = Mathf.Clamp(w.y, minY, maxY);
        transform.position = w;
    }

    private void shoot()
    {
        // Rigidbody2D rg = Instantiate(projectile, transform.position + margin, Quaternion.identity);
        // rg.linearVelocity = Vector2.down * projectileSpeed;
        if (Random.Range(1,101) <= shootPercentage)
        {
            Debug.Log("Is Shooting");
            ProjectilePool.Instance.Get(projectile, transform.position + margin, Vector2.down * projectileSpeed);
            nextFireTime = Time.time + fireRate;
        } else {Debug.Log("Failed Shooting");}
    }

    private IEnumerator ShootLoop()
    {
        while (isAlive)
        {
            yield return new WaitForSeconds(reloadTime);

            for (int currentLoad = 0; currentLoad < loadSize; currentLoad++)
            {
                yield return new WaitForSeconds(fireRate);
                if (!isAlive) yield break;
                shoot();
            }
        }
    }

    private void OnBecameVisible()
    {
        isShooting = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isAlive) return;

        // Collision with Player
        if (other.tag == "Player")
        {
            Player player = other.GetComponentInParent<Player>();
            if (player == null || player.isInvincible) return;
            takeDamage(Hp);

            player.takeDamage(30);
            Destroy(gameObject);
        }
        
        // Collision with Projectile
        else if (other.tag == "PlayerProjectile")
        {
            // Destroy(other.gameObject);
            ProjectilePool.Instance.Release(other.attachedRigidbody);
            takeDamage(20);
        }
   }
}