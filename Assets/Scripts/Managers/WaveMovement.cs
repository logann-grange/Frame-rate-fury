using UnityEngine;

public class WaveMovement : MonoBehaviour
{
    [SerializeField] private float speed = 0.5f;
    [SerializeField] private float distance = 0.5f;

    private float targetY;

    private void OnEnable()
    {
        targetY = transform.position.y - distance;
    }

    private void Update()
    {
        float newY = Mathf.MoveTowards(transform.position.y, targetY, speed * Time.deltaTime);
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}