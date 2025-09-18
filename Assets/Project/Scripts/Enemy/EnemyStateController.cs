using System.Collections;
using UnityEngine;

public enum EnemyState
{
    InActive,
    Idle,
    Navigation,
    TakeDamage,
    Death
}

public class EnemyStateController : MonoBehaviour
{
    [Header("Required Parameters")]
    [Tooltip("Duration of thought before deciding on new state")]
    [SerializeField] private float DecisionTickDuration = 1.0f;
    [SerializeField] private float DeathTimer = 2.0f;
    [SerializeField] private SpriteRenderer enemyRenderer;
    [Header("Required References")]
    [SerializeField] private EnemyMovement movement;
    [SerializeField] private EnemyDamageCollider damageCollider;
    [SerializeField] private EnemySpriteAnimationController animationController;

    private Coroutine DecisionRoutine;
    private bool isPathCompleted = false;

    private void Start()
    {
        ChangeState(EnemyState.InActive);
    }
    private void ChangeState(EnemyState state)
    {
        switch (state)
        {
            case EnemyState.InActive:
                NotifyPoolReturn();
                Debug.Log("EnteringState InActive");
                break;
            case EnemyState.Idle:
                animationController.PlayAnimation(0);
                Debug.Log("EnteringState Idle");
                movement.StopNavigation();
                break;
            case EnemyState.Navigation:
                animationController.PlayAnimation(1);
                Debug.Log("EnteringState Navigation");
                movement.StartNavigation();
                break;
            case EnemyState.TakeDamage:
                animationController.PlayAnimation(3);
                break;
            case EnemyState.Death:

                movement.StopNavigation(); //StopMovement

                if (isPathCompleted)
                {
                    ReturnToPool(); //if at the end of path directly destroy. Optionally play another animation
                    return;
                }

                animationController.PlayAnimation(4);

                Debug.Log("EnteringState Death");

                Invoke("ReturnWithDelay", DeathTimer);
                break;
        }
    }
    private void ReturnWithDelay()
    {
        RewardPlayer();
        ReturnToPool();
    }
    public void HandleDeath(bool boolean)
    {
        if (boolean == true)
        {
            isPathCompleted = true;
            ChangeState(EnemyState.Death);
            return;
        }

        ChangeState(EnemyState.Death);
    }
    public void HandleDamage()
    {
        ChangeState(EnemyState.TakeDamage);
    }
    public void ReturnToDecision()
    {
        if (DecisionRoutine != null)
        {
            StopCoroutine(DecisionRoutine);
            DecisionRoutine = StartCoroutine(DecisionTick());
            return;
        }

        DecisionRoutine = StartCoroutine(DecisionTick());

    }
    private IEnumerator DecisionTick()
    {
        Debug.Log("DecisionTick Has Started.");
        ChangeState(EnemyState.Idle);
        yield return new WaitForSeconds(DecisionTickDuration);
        ChangeState(EnemyState.Navigation);
    }
    public void ReturnToPool()
    {
        ChangeState(EnemyState.InActive);
    }

    private void NotifyPoolReturn()
    {
        movement.HandlePoolReturn();
        damageCollider.HandlePoolReturn();
        animationController.HandlePoolReturn();
        enemyRenderer.enabled = false;
        
    }
    private void NotifyBoardReturn()
    {
        enemyRenderer.enabled = true;
        movement.HandleBoardReturn();
        damageCollider.HandleBoardReturn();
        enemyRenderer.enabled = true;
    }
    public void Deploy()
    {
        NotifyBoardReturn();
        ReturnToDecision();
    }
    private void RewardPlayer()
    {

    }
}
