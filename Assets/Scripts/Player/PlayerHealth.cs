
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Health")]
    public int maxHP = 100;

    private int currentHP;
    private bool isDead;

    void Awake()
    {
        currentHP = maxHP;
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0) return;

        currentHP = Mathf.Max(currentHP - damage, 0);

        Debug.Log("Player HP: " + currentHP + "/" + maxHP);

        if (currentHP <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Player Died!");
    }
}
