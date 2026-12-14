using TMPro;
using UnityEngine;

public class EntityCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text entityCounter;
    private string[] tags = { "Player", "Enemy", "PlayerProjectile", "EnemyProjectile", "Asteroid" };
    [SerializeField] private float refreshInterval = 0.5f;
    [SerializeField] private int count = 0;

    private float nextRefresh;

    void Start()
    {
        if (entityCounter == null)
        {
            entityCounter = GetComponent<TMP_Text>();
        }
    }

    void Update()
    {
        if (Time.unscaledTime < nextRefresh) return;
        nextRefresh = Time.unscaledTime + refreshInterval;

        count = 0;
        foreach (string tag in tags)
            count += GameObject.FindGameObjectsWithTag(tag).Length;

        entityCounter.text = $"{count} Entity";
    }
}