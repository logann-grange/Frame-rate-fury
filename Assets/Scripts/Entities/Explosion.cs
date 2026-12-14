using UnityEngine;

public class Explosion : MonoBehaviour
{
    public GameObject explosion;
    float timer = 0f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 1)
        {
            timer = 0;
            Destroy(explosion);
        }
    }
}
