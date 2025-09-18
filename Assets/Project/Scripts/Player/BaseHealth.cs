using UnityEngine;

public class BaseHealth : MonoBehaviour
{
    [Header("Required Paremeters")]
    [Tooltip("Health value of the Player Base")]
    [SerializeField] private int MaxHealth; //Health of Base

    private int Health;
    private void Start()
    {
        Health = MaxHealth; //Set private health value to Maximum Health.
    }
    private void HandleDamage(int Damage)
    {
        Health -= Damage;

        if (Health <= 0)
        {
            //Loose Condition
            return;
        }
    }

    public void DamageRequest(int Damage)
    {
        HandleDamage(Damage);
    }
}
