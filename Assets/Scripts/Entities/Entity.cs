using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class Entity : MonoBehaviour
{
    [SerializeField] public int HpMax, Hp;
    [SerializeField] protected float speed;
    [SerializeField] protected int attackSpeed;
    [SerializeField] protected bool isAlive;
    protected Vector2 Coord;
    [SerializeField] public int damage;
    [SerializeField] public GameObject entity;
    [SerializeField] public GameObject explosion;
    [SerializeField] public int scoreValue;
    public event Action OnDied;
    private Score Score;


    protected virtual void Awake()
    {
        isAlive = true;
        Hp = HpMax;
        Score = FindFirstObjectByType<Score>();;
    }

    public virtual void takeDamage(int damage)
    {
        if (!isAlive) return;

        Hp -= damage;
        if (Hp <= 0)
        {
            Hp = 0;
            isAlive = false;
            OnDied?.Invoke();
            OnDeath();
        }
    }

    protected virtual void OnDeath()
    {
        Instantiate(explosion, transform.position, Quaternion.identity);
        Score.GainScore(scoreValue);
        Despawn();
    }

    protected virtual void Despawn()
    {
        Destroy(gameObject);
    }

    protected void ResetHealth()
    {
        Hp = HpMax;
        isAlive = true;
    }
}
