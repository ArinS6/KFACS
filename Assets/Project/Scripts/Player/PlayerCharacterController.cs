using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerCharacterController : MonoBehaviour
{
    [Header("Required Parameters")]
    [SerializeField] private float moveSpeed = 5f; // Units per second
    [SerializeField] private SpriteRenderer playerRenderer;
    [SerializeField] private Transform playerModel;     // assign the visual model here
    [SerializeField] private float tiltDegrees = 30f;   // 30° tilt up/down
    [SerializeField] private PlayerWeaponCollider weaponCollider;
    [SerializeField] private float weaponColliderGap = 1.0f; // distance from player

    [Header("Required References")]
    [SerializeField] private PlayerStateController stateController;

    private Rigidbody rb;
    private Vector3 inputDirection;
    private Vector3 lastLookDir = Vector3.right; // fallback when no input
    private bool isListening = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // Prevent physics from tipping the player over
    }

    private void Update()
    {
        if (!isListening)
        {
            return;
        }
        // Collect raw input (-1, 0, 1)
        float h = Input.GetAxisRaw("Horizontal"); // A/D or Left/Right arrows
        float v = Input.GetAxisRaw("Vertical");   // W/S or Up/Down arrows

        // Store movement direction in world space (XZ plane)
        inputDirection = new Vector3(h, 0f, v).normalized;

        // Flip the sprite based on horizontal input
        if (playerRenderer != null)
        {
            if (h > 0) playerRenderer.flipX = false; // facing right
            else if (h < 0) playerRenderer.flipX = true;  // facing left
        }

        // --- Tilt/Dip the model directly based on v ---
        if (playerModel != null)
        {
            float targetY = 0f;
            if (v > 0) targetY = -tiltDegrees;     // W pressed → nose up
            else if (v < 0) targetY = tiltDegrees; // S pressed → nose down

            var e = playerModel.localEulerAngles;
            playerModel.localRotation = Quaternion.Euler(e.x, targetY, e.z);
        }

        // --- Update weapon collider position based on look direction + gap ---
        if (weaponCollider != null)
        {
            Vector3 lookDir = inputDirection.sqrMagnitude > 0.0001f ? inputDirection : lastLookDir;
            if (lookDir.sqrMagnitude < 0.0001f) lookDir = Vector3.right; // hard fallback

            Vector3 targetWorldPos = transform.position + lookDir * weaponColliderGap;
            weaponCollider.transform.position = targetWorldPos;

            lastLookDir = lookDir;
        }

        // --- Idle state hook ---
        bool hasInput = (h != 0 || v != 0);
        UpdateIdleFlag(hasInput);
    }

    private void FixedUpdate()
    {
        // Move using physics step for smoother collisions
        Vector3 move = inputDirection * moveSpeed;
        rb.linearVelocity = new Vector3(move.x, rb.linearVelocity.y, move.z);
    }

    private void UpdateIdleFlag(bool hasInput)
    {
        if (hasInput)
        {
            stateController.SetIdle(false);
            return;
        }
        stateController.SetIdle(true);
    }

    public void DeactivateInputs()
    {
        isListening = false;
    }
}
