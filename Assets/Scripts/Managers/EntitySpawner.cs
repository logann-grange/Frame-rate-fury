using UnityEngine;

public class EntitySpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] Enemies;

    public void SpawnEntity() //spawn 10 enemy
    {
        int[] counts = { 4, 4, 2 }; // enemy number by type
        for (int type = 0; type < counts.Length; type++)
        {
            for (int i = 0; i < counts[type]; i++)
            {
                Instantiate(Enemies[type], new Vector3(Random.Range(-0.4f, 0.5f), Random.Range(0.7f, 1f), 0), Quaternion.identity);
            }
        }      
    }
}
