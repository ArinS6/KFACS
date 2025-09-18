using System.Collections;
using UnityEngine;

public class EnemyDamageCollider : MonoBehaviour
{
    [Header("Required Parameters")]
    [SerializeField] private int DamageToPlayer = 1; //Damage value that this enemy will deal to the player.
    [SerializeField] private int DamageToStructure = 1; //Damage value that will be dealth to the structures if enemy hit.
    [SerializeField] private Collider DamageDealCollider;

    [Header("Required References")]
    [SerializeField] private EnemyStateController stateController;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other);
        if (other.CompareTag("Player"))
        {
            PlayerHealth health = other.gameObject.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.DamageRequest(DamageToPlayer);
            }
            else
            {
                Debug.Log("Health component cannot be located");
            }
            return;
        }

        if (other.CompareTag("Base"))
        {
            BaseHealth health = other.GetComponent<BaseHealth>();
            health?.DamageRequest(DamageToStructure);
            return;
        }
    }
    private void SetInteraction(bool interaction)
    {
        if (interaction == true)
        {
            DamageDealCollider.enabled = true;
            return;
        }

        DamageDealCollider.enabled = false;
    }
    public void HandlePoolReturn()
    {
        SetInteraction(false);
    }
    public void HandleBoardReturn()
    {
        SetInteraction(true);
    }

}
