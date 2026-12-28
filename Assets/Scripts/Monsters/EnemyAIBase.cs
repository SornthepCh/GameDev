
using UnityEngine;

public abstract class EnemyAIBase : MonoBehaviour, IEnemyAI
{
    [Header("Target")]
    public Transform target;

    [Header("Movement")]
    public float moveSpeed = 2f;
    public float detectionRange = 5f;
    public float attackRange = 1.2f;

    [Header("Attack")]
    public float attackCooldown = 2f;
    public int attackDamage = 10;

    [Header("Return")]
    public bool returnToSpawn = true;

    protected Rigidbody2D rb;
    protected Animator animator;
    protected SpriteRenderer spriteRenderer;
    protected MonsterAnimation monsterAnimation;
    protected Vector2 spawnPosition;

    private float nextAttackTime;
    private bool stopped;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>(true);
        spriteRenderer = GetComponentInChildren<SpriteRenderer>(true);
        monsterAnimation = GetComponent<MonsterAnimation>();

        spawnPosition = transform.position;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    protected virtual void FaceTarget()
    {
        if (target == null || spriteRenderer == null)
            return;

        float directionX = target.position.x - transform.position.x;

        if (Mathf.Abs(directionX) < 0.01f)
            return;

        // Sprite ต้นฉบับหันหน้าไปทางขวา
        spriteRenderer.flipX = directionX < 0;
    }

    protected virtual void FixedUpdate()
    {
        if (stopped || rb == null)
            return;

        if (target == null)
        {
            ReturnToSpawn();
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            target.position
        );

        // Player อยู่นอกระยะตรวจจับ
        if (distance > detectionRange)
        {
            ReturnToSpawn();
            return;
        }

        // อยู่ในระยะโจมตี
        if (distance <= attackRange)
        {
            StopMoving();
            FaceTarget();

            if (Time.time >= nextAttackTime)
                TryAttack();

            return;
        }

        // ไล่ตาม Player
        Vector2 direction =
            ((Vector2)target.position -
            (Vector2)transform.position).normalized;

        FaceTarget();
        Move(direction);
    }

    protected virtual void Move(Vector2 direction)
    {
        if (rb == null)
            return;

        rb.linearVelocity = direction * moveSpeed;

        if (monsterAnimation != null)
            monsterAnimation.SetMoving(true);
        else if (animator != null)
            animator.SetBool("IsMoving", true);
    }

    protected virtual void StopMoving()
    {
        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        if (monsterAnimation != null)
            monsterAnimation.SetMoving(false);
        else if (animator != null)
            animator.SetBool("IsMoving", false);
    }

    protected virtual void ReturnToSpawn()
    {
        if (!returnToSpawn)
        {
            StopMoving();
            return;
        }

        Vector2 direction =
            spawnPosition - (Vector2)transform.position;

        if (direction.magnitude < 0.1f)
        {
            StopMoving();
            return;
        }

        Move(direction.normalized);
    }

    void TryAttack()
    {
        nextAttackTime = Time.time + attackCooldown;

        StopMoving();

        PlayAttackAnimation();
        OnAttack();
    }

    protected virtual void PlayAttackAnimation()
    {
        if (monsterAnimation != null)
            monsterAnimation.PlayAttack();
        else if (animator != null)
            animator.SetTrigger("Attack");
    }

    // ให้คลาสลูกกำหนดรูปแบบการโจมตีเอง
    protected virtual void OnAttack()
    {
    }

    public virtual void StopAI()
    {
        stopped = true;
        StopMoving();
    }
}
