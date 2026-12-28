
using UnityEngine;

public class RangedEnemyAI : EnemyAIBase
{
    [Header("Ranged Attack")]
    public GameObject projectilePrefab;
    public Transform firePoint;

    protected override void OnAttack()
    {
        if (target == null || projectilePrefab == null || firePoint == null)
        {
            Debug.LogWarning(
                gameObject.name +
                ": Missing Target, Projectile or FirePoint!"
            );
            return;
        }

        Vector2 direction =
            ((Vector2)target.position -
            (Vector2)firePoint.position).normalized;

        if (direction.sqrMagnitude < 0.0001f)
            return;

        // สร้างกระสุนโดยหันไปทาง Player
        GameObject projectile = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.FromToRotation(Vector3.right, direction)
        );

        Projectile projectileScript =
            projectile.GetComponent<Projectile>();

        if (projectileScript != null)
        {
            projectileScript.Initialize(
                direction,
                transform,
                attackDamage
            );
        }
        else
        {
            Debug.LogWarning(
                "Projectile Prefab is missing Projectile component!"
            );

            Destroy(projectile);
        }
    }
}
