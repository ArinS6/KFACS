using System.Collections;
using UnityEngine;

public class EnemyVisualController : MonoBehaviour
{
    [Header("Required Parameters")]
    [SerializeField] private MeshRenderer enemyRenderer;
    [SerializeField] private float FlickerFrequency = 0.1f;

    private Coroutine FlickerRoutine;

    public void HandleInvinsibleEffect(float duration)
    {
        if (FlickerRoutine != null)
        {
            StopCoroutine(FlickerRoutine);
            FlickerRoutine = StartCoroutine(FlickerVisualsRoutine(duration));
        }
    }
    private IEnumerator FlickerVisualsRoutine(float duration)
    {
        if (enemyRenderer == null || duration <= 0f)
            yield break;

        // Safety: avoid zero/negative wait times
        float tick = Mathf.Max(0.01f, FlickerFrequency);
        float elapsed = 0f;

        // Start from current state; toggle each tick
        while (elapsed < duration)
        {
            enemyRenderer.enabled = !enemyRenderer.enabled;
            yield return new WaitForSeconds(tick);
            elapsed += tick;
        }

        // Ensure visible at the end of i-frames
        enemyRenderer.enabled = true;
    }

    public void HandlePoolReturn()
    {
        StopAllCoroutines();
        CancelInvoke();
        enemyRenderer.enabled = false;
    }
    public void HandleBoardReturn()
    {
        enemyRenderer.enabled = true;

    }
}
