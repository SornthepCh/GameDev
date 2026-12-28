
using UnityEngine;
using System.Collections;

public class BossAI : EnemyAIBase
{
    [Header("Boss Attack")]
    [SerializeField] private float slamImpactDelay = 0.55f;
    [SerializeField] private float slamRadius = 2.2f;

    [Header("Phase 2 Settings")]
    [Range(0.1f, 0.9f)]
    [SerializeField] private float phaseTwoThreshold = 0.5f;

    [SerializeField] private float phaseTwoMoveSpeed = 2.2f;
    [SerializeField] private float phaseTwoAttackCooldown = 1.8f;
    [SerializeField] private int phaseTwoAttackDamage = 30;
    [SerializeField] private float phaseTwoSlamRadius = 2.8f;
    [SerializeField] private float phaseTwoImpactDelay = 0.45f;

    private Health health;
    private bool phaseTwoActive;
    private Coroutine slamCoroutine;
    private BossPhase2Effect phaseTwoEffect;

    protected override void Awake()
    {
        base.Awake();
        health = GetComponent<Health>();
        phaseTwoEffect = GetComponent<BossPhase2Effect>();
    }

    void Update()
    {
        // ตรวจสอบ HP เพื่อเปลี่ยน Phase
        if (health == null || health.IsDead || phaseTwoActive)
            return;

        if (health.HealthPercent <= phaseTwoThreshold)
        {
            EnterPhaseTwo();
        }
    }

    void EnterPhaseTwo()
    {
        if (phaseTwoEffect != null)
            phaseTwoEffect.PlayPhaseTwoEffect();
        phaseTwoActive = true;

        // เพิ่มความสามารถของบอส
        moveSpeed = phaseTwoMoveSpeed;
        attackCooldown = phaseTwoAttackCooldown;
        attackDamage = phaseTwoAttackDamage;
        slamRadius = phaseTwoSlamRadius;
        slamImpactDelay = phaseTwoImpactDelay;


        Debug.Log("Slime King entered Phase 2! Enraged!");
    }

    protected override void OnAttack()
    {
        if (slamCoroutine != null)
            return;

        slamCoroutine = StartCoroutine(SlamAttack());
    }

    IEnumerator SlamAttack()
    {
        yield return new WaitForSeconds(slamImpactDelay);

        if (target != null)
        {
            float distance = Vector2.Distance(
                transform.position,
                target.position
            );

            if (distance <= slamRadius)
            {
                IDamageable damageable =
                    target.GetComponent<IDamageable>();

                if (damageable == null)
                {
                    damageable =
                        target.GetComponentInParent<IDamageable>();
                }

                if (damageable != null)
                {
                    damageable.TakeDamage(attackDamage);
                    Debug.Log("Slime King Slam Hit Player!");
                }
            }
        }

        slamCoroutine = null;
    }

    public override void StopAI()
    {
        if (slamCoroutine != null)
        {
            StopCoroutine(slamCoroutine);
            slamCoroutine = null;
        }

        base.StopAI();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = phaseTwoActive ? Color.magenta : Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            slamRadius
        );
    }
}
