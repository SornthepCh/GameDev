
using UnityEngine;

public class SkeletonAI : EnemyAIBase
{
    [Header("Ranged Attack")]
    public GameObject projectilePrefab;
    public Transform firePoint;

    protected override void PlayAttackAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Shoot");
    }

    protected override void OnAttack()
    {
        if (target == null || projectilePrefab == null || firePoint == null)
        {
            Debug.LogWarning("Skeleton: Missing Target, Projectile or FirePoint!");
            return;
        }

        Vector2 direction =
            ((Vector2)target.position - (Vector2)firePoint.position).normalized;

        GameObject arrow = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.FromToRotation(Vector3.right, direction)
        );

        Projectile projectile = arrow.GetComponent<Projectile>();

        if (projectile != null)
        {
            projectile.Initialize(direction, transform, attackDamage);
        }
        else
        {
            Debug.LogWarning("Arrow Prefab is missing Projectile component!");
            Destroy(arrow);
        }
    }
}
