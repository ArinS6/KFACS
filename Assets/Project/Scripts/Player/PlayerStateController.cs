using System.Collections;
using Unity.PlasticSCM.Editor.WebApi;
using UnityEngine;
using UnityEngine.UIElements;

public enum PlayerState
{
    Idle,
    Navigation,
    Combat,
    TakeDamage,
    Death
}

public class PlayerStateController : MonoBehaviour
{
    [Header("Required Parameters")]
    [SerializeField] private float StateDecisionTick = 0.1f;
    [Header("Required References")]
    [SerializeField] private PlayerSpriteAnimationController spriteAnimationController;
    [SerializeField] private PlayerCharacterController characterController;

    private PlayerState currentState;
    private bool isIdle = false;
    private bool isAttacking = false;
    private bool isTakingDamage = false;
    private bool isDead = false;

    private void Start()
    {
        StartCoroutine(StateDecisionRoutine());
    }
    private void ChangeState(PlayerState state)
    {
        currentState = state;

        switch (state)
        {
            case PlayerState.Idle:
                spriteAnimationController.PlayAnimation(0); //index for idle
                break;
            case PlayerState.Navigation:
                spriteAnimationController.PlayAnimation(1); //index for Navigation
                break;
            case PlayerState.Combat:
                spriteAnimationController.PlayAnimation(2); //index for Combat
                break;
            case PlayerState.TakeDamage:
                spriteAnimationController.PlayAnimation(3); //index for TakeDamage
                break;
            case PlayerState.Death:
                spriteAnimationController.PlayAnimation(4); //index for Death
                break;
        }
    }

    private IEnumerator StateDecisionRoutine()
    {
        float elapsedTime = 0f;

        while (true)
        {
            elapsedTime = Time.deltaTime;
            UpdateState();
            yield return new WaitForSeconds(StateDecisionTick);
        }
    }
    private void UpdateState()
    {
        if (isDead) //if dead play dead and exit
        {
            ChangeState(PlayerState.Death);
            return;
        }

        if (isTakingDamage) //if taking damage play take damage then exit.
        {
            ChangeState(PlayerState.TakeDamage);
            return;
        }

        if (isAttacking)
        {
            ChangeState(PlayerState.Combat);
            return;
        }

        if (!isIdle)
        {
            ChangeState(PlayerState.Navigation);
            return;
        }

        ChangeState(PlayerState.Idle);
    }
    public void SetIdle(bool boolean)
    {
        if (boolean == true)
        {
            isIdle = true;
            return;
        }

        isIdle = false;
    }
    public void SetTakeDamage(bool boolean)
    {
        if (boolean == true)
        {
            isTakingDamage = true;
            return;
        }

        isTakingDamage = false;
    }
    public void SetCombat(bool boolean)
    {
        if (boolean == true)
        {
            isAttacking = true;
            return;
        }

        isAttacking = false;
    }
    public void SetDeath()
    {
        isDead = true;
        characterController.DeactivateInputs();
    }
}
