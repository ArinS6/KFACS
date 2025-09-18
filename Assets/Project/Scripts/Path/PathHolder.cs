using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class PathHolder : MonoBehaviour
{
    [Header("Ordered path points (scene Transforms)")]
    [SerializeField] private List<Transform> pathPoints = new List<Transform>();

    [Header("Road width (meters)")]
    [SerializeField] private float pathWidth = 2f;

    // Cached world-space points (positions only)
    private readonly List<Vector3> cachedWorld = new List<Vector3>();
    public int Count => cachedWorld.Count;

    void Start()
    {
        CachePath();
    }

    void CachePath()
    {
        cachedWorld.Clear();
        if (pathPoints == null) return;

        for (int i = 0; i < pathPoints.Count; i++)
        {
            if (pathPoints[i] == null) continue;
            cachedWorld.Add(pathPoints[i].position);
        }
    }

    // =================== PUBLIC API (only these two) ===================

    /// <summary>
    /// Provides spawn position (within path width at start), first target position, first target index, and the lane offset to keep.
    /// </summary>
    public void GetFirstTarget(out Vector3 spawnPos, out Vector3 firstTarget, out int firstIndex, out float lateralOffset)
    {
        // Defaults
        spawnPos = transform.position;
        firstTarget = transform.position;
        firstIndex = 0;
        lateralOffset = 0f;

        if (cachedWorld.Count == 0)
            return;

        // Choose lane offset in [-width/2, +width/2]
        float half = Mathf.Max(0f, pathWidth * 0.5f);
        lateralOffset = Random.Range(-half, half);

        // Spawn at point 0 with lateral offset using waypoint 0's local right
        Vector3 p0 = cachedWorld[0];
        Vector3 lat0 = GetLateralAtPoint(0);
        float used = ClampOffset(lateralOffset);
        spawnPos = p0 + lat0 * used;

        // First target is point 1 (if exists) with SAME offset using segment 0's lateral
        if (cachedWorld.Count >= 2)
        {
            firstIndex = 1;
            firstTarget = cachedWorld[1] + lat0 * used;
        }
        else
        {
            // Single-point path: target = spawn (no movement)
            firstIndex = 0;
            firstTarget = spawnPos;
        }
    }

    /// <summary>
    /// Given the current target index and the persistent lane offset, returns the next target position & index.
    /// Returns false if there is no next (path end).
    /// </summary>
    public bool TryGetNextTarget(int currentIndex, float lateralOffset, out Vector3 nextTarget, out int nextIndex)
    {
        nextTarget = Vector3.zero;
        nextIndex = currentIndex;

        if (cachedWorld.Count == 0) return false;

        int wanted = currentIndex + 1;
        if (wanted >= cachedWorld.Count) return false;

        Vector3 lateral = GetLateralAtPoint(currentIndex); // lateral of segment currentIndex -> wanted
        float used = ClampOffset(lateralOffset);

        nextIndex = wanted;
        nextTarget = cachedWorld[wanted] + lateral * used;
        return true;
    }

    // =================== Convenience ===================

    public Vector3 GetPoint(int index)
    {
        if (cachedWorld.Count == 0) return transform.position;
        int i = Mathf.Clamp(index, 0, cachedWorld.Count - 1);
        return cachedWorld[i];
    }

    public float GetPathWidth() => pathWidth;

    // =================== Internals ===================

    float ClampOffset(float offset)
    {
        float half = Mathf.Max(0f, pathWidth * 0.5f);
        return Mathf.Clamp(offset, -half, half);
    }

    Vector3 GetLateralAtPoint(int idx)
    {
        if (idx < 0 || idx >= pathPoints.Count || pathPoints[idx] == null)
            return Vector3.right;

        Vector3 right = pathPoints[idx].right;
        right.y = 0f;
        if (right.sqrMagnitude < 1e-6f) return Vector3.right;
        return right.normalized;
    }

    // =================== Gizmos (draw only when selected) ===================

    void OnDrawGizmosSelected()
    {
        // Use cached points if available (play mode), otherwise sample live
        List<Vector3> pts = (cachedWorld.Count > 0) ? cachedWorld : SampleLivePoints();
        if (pts.Count == 0) return;

        const float r = 0.12f;
        float half = Mathf.Max(0f, pathWidth * 0.5f);

        // Center line
        Gizmos.color = Color.cyan;
        for (int i = 0; i < pts.Count; i++)
        {
            Gizmos.DrawSphere(pts[i], r * 0.85f);
            if (i < pts.Count - 1)
                Gizmos.DrawLine(pts[i], pts[i + 1]);
        }

        // Width rails per segment using start waypoint's lateral
        Gizmos.color = Color.green;
        for (int i = 0; i < pts.Count - 1; i++)
        {
            Vector3 lateral = GetLateralAtPoint(i);
            Vector3 aL = pts[i] + lateral * (+half);
            Vector3 aR = pts[i] + lateral * (-half);
            Vector3 bL = pts[i + 1] + lateral * (+half);
            Vector3 bR = pts[i + 1] + lateral * (-half);

            Gizmos.DrawLine(aL, bL);
            Gizmos.DrawLine(aR, bR);
            Gizmos.DrawSphere(aL, r * 0.6f);
            Gizmos.DrawSphere(aR, r * 0.6f);
        }
    }

    List<Vector3> SampleLivePoints()
    {
        var list = new List<Vector3>(pathPoints.Count);
        for (int i = 0; i < pathPoints.Count; i++)
        {
            if (pathPoints[i] == null) continue;
            list.Add(pathPoints[i].position);
        }
        return list;
    }
}
