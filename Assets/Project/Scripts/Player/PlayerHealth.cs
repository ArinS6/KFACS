using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Required Parameters")]
    [SerializeField] private int MaxHealth = 3;
    [SerializeField] private float InvinsibilityDuration = 1.0f;
    [SerializeField] private Collider PlayerCollider; //Collider that player receive Damage from.

    [Header("Required References")]
    [SerializeField] private PlayerStateController stateController;

    private int currentHealth;
    private Coroutine InvinsibleRoutine;

    private void Start()
    {
        currentHealth = MaxHealth;
    }
    public void DamageRequest(int Damage)
    {
        HandleDamage(Damage);
        SetInteraction(false);
    }
    private void HandleDamage(int Damage)
    {
        currentHealth -= Damage;

        if (currentHealth <= 0)
        {
            HandleDeath();
            return;
        }

        if (InvinsibleRoutine != null)
        {
            StopCoroutine(InvinsibleRoutine);
            InvinsibleRoutine = StartCoroutine(InvinsibilityFrameRoutine());
            return;
        }

        InvinsibleRoutine = StartCoroutine(InvinsibilityFrameRoutine());
    }
    private void SetInteraction(bool interaction)
    {
        if (interaction == true)
        {
            PlayerCollider.enabled = true;
            return;
        }

        PlayerCollider.enabled = false;
    }
    private IEnumerator InvinsibilityFrameRoutine()
    {
        float elapsedTime = 0f;

        stateController.SetTakeDamage(true);

        while (elapsedTime < InvinsibilityDuration)
        {
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        SetInteraction(true);
        stateController.SetTakeDamage(false);
    }
    private void HandleDeath()
    {
        stateController.SetDeath();
        
    }
}
