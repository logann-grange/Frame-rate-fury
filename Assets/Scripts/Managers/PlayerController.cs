using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private DynamicJoystick joystick;
    [SerializeField] private Rigidbody2D playerRigidBody;
    [SerializeField] private SpriteRenderer spriteRenderer;

    public float moveSpeed = 10f;

    private Camera cam;
    private Vector2 halfSize;

    void Start()
    {
        cam = Camera.main;

        if (playerRigidBody == null)
            playerRigidBody = GetComponent<Rigidbody2D>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        playerRigidBody.gravityScale = 0f;

        halfSize = spriteRenderer.bounds.extents;
    }

    void FixedUpdate()
    {
        Vector2 direction = new Vector2(joystick.Horizontal, joystick.Vertical);
        Vector2 target = playerRigidBody.position + direction * moveSpeed * Time.fixedDeltaTime;

        float camHeight = cam.orthographicSize;
        float camWidth = camHeight * cam.aspect;
        Vector2 camPos = cam.transform.position;

        target.x = Mathf.Clamp(target.x, camPos.x - camWidth + halfSize.x, camPos.x + camWidth - halfSize.x);
        target.y = Mathf.Clamp(target.y, camPos.y - camHeight + halfSize.y, camPos.y + camHeight - halfSize.y);

        playerRigidBody.MovePosition(target);
    }
}