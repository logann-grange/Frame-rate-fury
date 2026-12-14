using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerController : MonoBehaviour
{
    public enum ControlMode
    {
        Joystick,
        Drag
    }

    [Header("Références")]
    [SerializeField] private DynamicJoystick joystick;
    [SerializeField] private Rigidbody2D playerRigidBody;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Contrôle")]
    [SerializeField] private ControlMode controlMode = ControlMode.Joystick;

    [Header("Mouvement")]
    public float moveSpeed = 10f;
    [Tooltip("Mode Drag : vitesse max de suivi du doigt (0 = instantané)")]
    public float dragMaxSpeed = 0f;

    private Camera cam;
    private Vector2 halfSize;

    private bool isDragging;
    private Vector2 dragOffset;
    private Vector2 dragTarget;

    void Start()
    {
        cam = Camera.main;

        if (playerRigidBody == null)
            playerRigidBody = GetComponent<Rigidbody2D>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        playerRigidBody.gravityScale = 0f;
        halfSize = spriteRenderer.bounds.extents;

        if (joystick == null)
            Debug.LogWarning("PlayerController : le joystick n'est pas assigné dans l'Inspector.", this);

        ApplyControlMode();
    }

    public void SetControlMode(ControlMode mode)
    {
        controlMode = mode;
        ApplyControlMode();
    }

    public void SetControlMode(int mode)
    {
        SetControlMode((ControlMode)mode);
    }

    private void ApplyControlMode()
    {
        isDragging = false;

        if (joystick != null)
            joystick.gameObject.SetActive(controlMode == ControlMode.Joystick);
    }

    void Update()
    {
        if (controlMode == ControlMode.Drag)
            HandleDragInput();
    }

    void FixedUpdate()
    {
        Vector2 target;

        if (controlMode == ControlMode.Joystick)
        {
            if (joystick == null) return;

            Vector2 direction = new Vector2(joystick.Horizontal, joystick.Vertical);
            target = playerRigidBody.position + direction * moveSpeed * Time.fixedDeltaTime;
        }
        else
        {
            if (!isDragging) return;

            target = dragMaxSpeed > 0f
                ? Vector2.MoveTowards(playerRigidBody.position, dragTarget, dragMaxSpeed * Time.fixedDeltaTime)
                : dragTarget;
        }

        playerRigidBody.MovePosition(ClampToCamera(target));
    }

    // ---------- Drag ----------
    private void HandleDragInput()
    {
        if (!TryGetPointer(out Vector2 screenPos, out bool pressedNow, out bool held, out bool releasedNow))
            return;

        if (pressedNow)
        {
            Vector2 worldPos = cam.ScreenToWorldPoint(screenPos);
            isDragging = true;
            dragOffset = playerRigidBody.position - worldPos; // pas de "saut" au toucher
            dragTarget = playerRigidBody.position;
        }
        else if (held && isDragging)
        {
            Vector2 worldPos = cam.ScreenToWorldPoint(screenPos);
            dragTarget = worldPos + dragOffset;
        }

        if (releasedNow)
            isDragging = false;
    }

    private bool TryGetPointer(out Vector2 pos, out bool pressedNow, out bool held, out bool releasedNow)
    {
        var p = Pointer.current;
        if (p == null)
        {
            pos = default; pressedNow = held = releasedNow = false;
            return false;
        }
        pos = p.position.ReadValue();
        pressedNow = p.press.wasPressedThisFrame;
        held = p.press.isPressed;
        releasedNow = p.press.wasReleasedThisFrame;
        return true;
    }

    // ---------- Screen Limit ----------
    private Vector2 ClampToCamera(Vector2 target)
    {
        float camHeight = cam.orthographicSize;
        float camWidth = camHeight * cam.aspect;
        Vector2 camPos = cam.transform.position;

        target.x = Mathf.Clamp(target.x, camPos.x - camWidth + halfSize.x, camPos.x + camWidth - halfSize.x);
        target.y = Mathf.Clamp(target.y, camPos.y - camHeight + halfSize.y, camPos.y + camHeight - halfSize.y);
        return target;
    }
}