using UnityEngine;

public class PlayerWeaponCollider : MonoBehaviour
{
    [SerializeField] private Collider WeaponCollider;
    [SerializeField] private int Damage;
    public void SetInteraction(bool interaction)
    {
        if (interaction == true)
        {
            WeaponCollider.enabled = true;
            return;
        }

        WeaponCollider.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        EnemyHealth health = other.GetComponent<EnemyHealth>();
        health?.DamageRequest(Damage);
        Debug.Log(other);
    }
}
