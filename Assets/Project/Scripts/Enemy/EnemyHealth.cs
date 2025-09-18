using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [Header("Required Parameters")]
    [SerializeField] private int MaxHealth = 3;
    [SerializeField] private float InvinsibilityDuration = 1.0f;
    [SerializeField] private Collider EnemyDamageReceiveCollider; //Damage Collider that this enemy will receive damage from.
    [Header("Required References")]
    [SerializeField] private EnemyStateController stateController;

    private int currentHealth;
    private Coroutine InvinsibilityRoutine;

    private void Start()
    {
        currentHealth = MaxHealth; //Set the current Health as Max Health.
    }
    private void HandleDamage(int damage = 1)
    {
        currentHealth -= damage;
        stateController.HandleDamage();

        if (currentHealth <= 0)
        {
            stateController.HandleDeath(false);
            return;
        }
    }
    private void SetInteraction(bool interaction)
    {
        if (interaction == true)
        {
            EnemyDamageReceiveCollider.enabled = true;
            return;
        }

        EnemyDamageReceiveCollider.enabled = false;
    }
    private IEnumerator InvinsibilityFrameRoutine()
    {
        float elapsedTime = 0f;

        while (elapsedTime < InvinsibilityDuration)
        {
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        SetInteraction(true);
    }
    public void DamageRequest(int Damage)
    {
        HandleDamage(Damage);
        SetInteraction(false);

        if (InvinsibilityRoutine != null)
        {
            StopCoroutine(InvinsibilityRoutine);
            InvinsibilityRoutine = StartCoroutine(InvinsibilityFrameRoutine());
            return;
        }

        InvinsibilityRoutine = StartCoroutine(InvinsibilityFrameRoutine());
    }
}
