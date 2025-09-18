using System.Collections;
using UnityEngine;

public class PlayerWeaponController : MonoBehaviour
{
    [Header("Required Parameters")]
    [SerializeField] private float AttackCooldown;
    [SerializeField] private float ColliderActivationDuration;

    [Header("Required References")]
    [SerializeField] private PlayerStateController stateController;
    [SerializeField] private PlayerSpriteAnimationController animationController;
    [SerializeField] private PlayerWeaponCollider weaponCollider;

    private Coroutine AutoAttackCoroutine;
    private float CombatAnimationDuration;
    private void Start()
    {
        CombatAnimationDuration = animationController.GetCombatLength();

        // Start the routine when this script is enabled
        if (AutoAttackCoroutine == null)
            AutoAttackCoroutine = StartCoroutine(AutoAttackRoutine());
    }
    private IEnumerator AutoAttackRoutine()
    {
        // Try to Attack every (AttackCooldown) seconds.
        while (true)
        {
            // Attacking
            stateController.SetCombat(true);

            yield return new WaitForSeconds(ColliderActivationDuration); //Wait Until the right moment to open the weapon collider
            weaponCollider.SetInteraction(true);

            yield return new WaitForSeconds(CombatAnimationDuration - ColliderActivationDuration); //Reset the Attack Parameters and Collider After the remaining animation passes.
            ResetAttack();

            // Wait until next attack cycle
            yield return new WaitForSeconds(AttackCooldown);
        }
    }

    private void ResetAttack()
    {
        stateController.SetCombat(false);
        weaponCollider.SetInteraction(false);
        // Make sure there is only one attack routine
        if (AutoAttackCoroutine == null)
            AutoAttackCoroutine = StartCoroutine(AutoAttackRoutine());
    }
    private void OnDisable()
    {
        // Stop when disabled
        if (AutoAttackCoroutine != null)
        {
            StopCoroutine(AutoAttackCoroutine);
            AutoAttackCoroutine = null;
        }
    }
}
