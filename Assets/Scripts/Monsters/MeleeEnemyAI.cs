
using UnityEngine;

public class MeleeEnemyAI : EnemyAIBase
{
    protected override void OnAttack()
    {
        if (target == null)
            return;

        // ค้นหาระบบรับ Damage ของเป้าหมาย
        IDamageable damageable =
            target.GetComponent<IDamageable>();

        if (damageable == null)
            damageable = target.GetComponentInParent<IDamageable>();

        // ทำ Damage โดยตรง
        if (damageable != null)
            damageable.TakeDamage(attackDamage);
    }
}
