
using UnityEngine;

public class SlimeAI : EnemyAIBase
{
    protected override void OnAttack()
    {
        base.OnAttack();

        Debug.Log("Slime Attacked Player!");
    }
}
