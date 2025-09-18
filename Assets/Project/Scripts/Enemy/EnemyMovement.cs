using UnityEngine;

[DisallowMultipleComponent]
public class EnemyMovement : MonoBehaviour
{
    [Header("Required Parameters")]
    [SerializeField] private float moveSpeed = 2.5f;   // units/sec
    [SerializeField] private float BreakDistance = 0.1f;
    [SerializeField] private float lateralOffset = 0f; // lane offset (kept for whole path)

    [Header("Required References")]
    [SerializeField] private EnemyStateController stateController;

    private int currentPathIndex;          // waypoint index this enemy is heading TO
    private PathHolder pathHolder;
    private Vector3 currentTarget;         // cached target position (with lane offset)
    private bool hasTarget;                // true once we got the first target
    private bool initialized;              // true after we've pulled first target from PathHolder

    private Coroutine movementRoutine;     // guard: ensure only one coroutine runs

    private void Start()
    {
        pathHolder = FindAnyObjectByType<PathHolder>();
    }

    /// <summary>
    /// Starts the internal movement coroutine (no-op if already running).
    /// </summary>
    public void StartNavigation()
    {
        // Block multiple starts
        if (movementRoutine != null) return;
        if (pathHolder == null) return;

        // First-time init: get spawn & first target
        if (!initialized)
        {
            pathHolder.GetFirstTarget(out var spawnPos, out var firstTarget, out var firstIndex, out var lane);

            if (Mathf.Approximately(lateralOffset, 0f))
                lateralOffset = lane;

            currentPathIndex = firstIndex;
            currentTarget = firstTarget;
            hasTarget = true;

            // Snap to spawn (XZ), keep Y
            transform.position = new Vector3(spawnPos.x, transform.position.y, spawnPos.z);

            initialized = true;
        }
        else
        {
            // We arrived at a node previously and stopped; pick up the NEXT node now.
            if (!hasTarget)
            {
                if (!TryAdvanceToNextPoint())
                {
                    if (stateController != null) stateController.HandleDeath(true);
                    return;
                }
                hasTarget = true;
            }
        }

        movementRoutine = StartCoroutine(MoveLoop());
    }

    private System.Collections.IEnumerator MoveLoop()
    {
        // Move toward the current target until we REACH THIS NODE,
        // then STOP and let the state controller idle before resuming.
        while (hasTarget)
        {
            Vector3 to = currentTarget - transform.position;
            to.y = 0f;
            float dist = to.magnitude;

            if (dist <= BreakDistance)
            {
                // Snap to the node to avoid jitter
                transform.position = new Vector3(currentTarget.x, transform.position.y, currentTarget.z);

                // We STOP here (do NOT auto-advance). Let the StateController idle for DecisionTickDuration.
                hasTarget = false;
                break;
            }

            // Step with Translate (world space)
            Vector3 stepDir = to / Mathf.Max(dist, 1e-6f);
            float stepLen = moveSpeed * Time.deltaTime;
            if (stepLen > dist) stepLen = dist;
            transform.Translate(stepDir * stepLen, Space.World);

            yield return null; // next frame
        }

        // End this movement tick (either node reached or no target)
        movementRoutine = null;

        // Tell StateController we’re ready to idle/decide. It will call StartNavigation() again later.
        if (stateController != null) stateController.ReturnToDecision();
    }

    public void StopNavigation()
    {
        if (movementRoutine != null)
        {
            StopCoroutine(movementRoutine);
            movementRoutine = null;
        }
    }
    private bool TryAdvanceToNextPoint()
    {
        if (pathHolder == null) return false;

        if (pathHolder.TryGetNextTarget(currentPathIndex, lateralOffset, out var nextPos, out var nextIdx))
        {
            currentPathIndex = nextIdx;
            currentTarget = nextPos;
            hasTarget = true;
            return true;
        }

        // no further points
        return false;
    }

    private void NotifyStateController()
    {
        // Inform state controller that navigation finished (end of path)
        // If you prefer per-node notifications, you can call ReturnToDecision() inside TryAdvanceToNextPoint() when advancing.
        if (stateController != null)
            stateController.ReturnToDecision();
    }

    // ================= Pooling hooks =================

    public void HandlePoolReturn() // Called when enemy is returned to Pool
    {
        if (movementRoutine != null)
        {
            StopCoroutine(movementRoutine);
            movementRoutine = null;
        }

        StopAllCoroutines();
        CancelInvoke();

        hasTarget = false;
        initialized = false;
        currentPathIndex = 0;
        currentTarget = transform.position;
        lateralOffset = 0f; // clear lane unless you prefer sticky
    }

    public void HandleBoardReturn() // Called when enemy is returned to Game Board
    {
        if (pathHolder == null)
            pathHolder = FindAnyObjectByType<PathHolder>();

        hasTarget = false;
        initialized = false;
        currentPathIndex = 0;
        currentTarget = transform.position;
        // lateralOffset can be preset by spawner before StartNavigation()
    }
}
