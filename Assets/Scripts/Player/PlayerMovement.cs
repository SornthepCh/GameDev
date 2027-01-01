
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Attack Hitbox")]
    public int attackDamage = 25;
    public float attackRange = 0.65f;
    public Vector2 attackHitboxSize = new Vector2(0.8f, 0.8f);

    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Combat")]
    public float attackCooldown = 0.4f;
    public float attackAnimationDuration = 0.4f;

    [Header("Inventory")]
    [SerializeField] private InventoryUI inventoryUI;

    private Rigidbody2D rb;
    private Animator animator;
    private Camera mainCamera;

    private Vector2 movement;
    private float nextAttackTime;
    private float attackEndTime;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        // รับค่าปุ่มเดิน
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        movement = movement.normalized;

        // ตรวจสอบว่ากำลังโจมตีอยู่หรือไม่
        bool isAttackLocked = Time.time < attackEndTime;

        // อัปเดต Animator เฉพาะตอนที่ไม่ได้ล็อกทิศทางจากการโจมตี
        if (!isAttackLocked)
        {
            bool isMoving = movement.sqrMagnitude > 0.01f;

            animator.SetBool("IsMoving", isMoving);

            if (isMoving)
            {
                animator.SetFloat("MoveX", movement.x);
                animator.SetFloat("MoveY", movement.y);
            }
        }

        // คลิกเมาส์ซ้ายเพื่อโจมตี
        if (Input.GetMouseButtonDown(0))
        {
            Attack();
        }
    }

    void FixedUpdate()
    {
        // หยุดเดินระหว่างโจมตี
        if (Time.time < attackEndTime)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // เคลื่อนที่ตามปกติ
        rb.linearVelocity = movement * moveSpeed;
    }

    void Attack()
    {
        // ห้ามโจมตีขณะเปิดกระเป๋า
        if (inventoryUI != null && inventoryUI.IsInventoryOpen)
            return;

        // ตรวจสอบ Cooldown
        if (Time.time < nextAttackTime)
            return;

        // ตรวจสอบกล้อง
        if (mainCamera == null)
            return;

        // แปลงตำแหน่งเมาส์จากหน้าจอเป็นตำแหน่งในโลก
        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = -mainCamera.transform.position.z;

        Vector3 mouseWorldPosition =
            mainCamera.ScreenToWorldPoint(mousePosition);

        // คำนวณทิศทางจาก Player ไปยังเมาส์
        Vector2 direction =
            (Vector2)(mouseWorldPosition - transform.position);

        // ป้องกันกรณีเมาส์อยู่ตรงตำแหน่ง Player
        if (direction.sqrMagnitude < 0.001f)
            return;

        // เลือกทิศทาง 4 ทิศ
        Vector2 attackDirection;

        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            attackDirection = direction.x > 0
                ? Vector2.right
                : Vector2.left;
        }
        else
        {
            attackDirection = direction.y > 0
                ? Vector2.up
                : Vector2.down;
        }

        // ส่งทิศทางไปยัง Animator
        animator.SetFloat("MoveX", attackDirection.x);
        animator.SetFloat("MoveY", attackDirection.y);

        // สั่งเล่น Attack Animation
        animator.SetTrigger("Attack");
        DealDamage(attackDirection);

        // ตั้งเวลาโจมตีและ Cooldown
        attackEndTime = Time.time + attackAnimationDuration;
        nextAttackTime = Time.time + attackCooldown;
    }

    void DealDamage(Vector2 attackDirection)
    {
        Vector2 hitboxCenter =
            (Vector2)transform.position + attackDirection * attackRange;

        Collider2D[] hits = Physics2D.OverlapBoxAll(
            hitboxCenter,
            attackHitboxSize,
            0f
        );

        foreach (Collider2D hit in hits)
        {
            Health health = hit.GetComponentInParent<Health>();

            if (health != null)
            {
                health.TakeDamage(attackDamage);
            }
        }
    }
}
