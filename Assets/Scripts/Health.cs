
using UnityEngine;
using System.Collections;

public class Health : MonoBehaviour
{
    [Header("Health")]
    public int maxHP = 100;
    private int currentHP;
    private bool isDead;

    [Header("Hit Effect")]
    public float shakeDuration = 0.15f;
    public float shakeAmount = 0.06f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private MonsterAnimation monsterAnimation;

    private Color originalColor;
    private Coroutine hitCoroutine;

    [Header("Damage Popup")]
    public GameObject damagePopupPrefab;

    void Start()
    {
        currentHP = maxHP;

        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        monsterAnimation = GetComponent<MonsterAnimation>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        if (monsterAnimation == null)
        {
            Debug.LogWarning(
                gameObject.name + ": MonsterAnimation component not found!"
            );
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
            return;

        currentHP -= damage;
        currentHP = Mathf.Max(currentHP, 0);

        Debug.Log(gameObject.name + " HP: " + currentHP);
        // เล่น Hurt Animation เมื่อได้รับ Damage
        // ไม่เล่น Hurt หาก Damage ครั้งนี้ทำให้ตาย
        if (currentHP > 0 && monsterAnimation != null)
        {
            monsterAnimation.PlayHurt();
        }
        // เล่นเอฟเฟกต์เมื่อโดนโจมตี
        if (hitCoroutine != null)
            StopCoroutine(hitCoroutine);

        hitCoroutine = StartCoroutine(HitEffect());

        // แสดง Damage Popup
        if (damagePopupPrefab != null)
        {
            GameObject popup = Instantiate(
                damagePopupPrefab,
                transform.position + Vector3.up * 0.8f,
                Quaternion.identity
            );

            DamagePopup damagePopup =
                popup.GetComponent<DamagePopup>();

            if (damagePopup != null)
                damagePopup.Setup(damage);
        }

        // ตรวจสอบ HP
        if (currentHP <= 0)
            Die();
    }

    IEnumerator HitEffect()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            if (spriteRenderer != null)
                spriteRenderer.color = Color.red;

            yield return new WaitForSeconds(0.04f);

            if (spriteRenderer != null)
                spriteRenderer.color = originalColor;

            yield return new WaitForSeconds(0.02f);

            elapsed += 0.06f;
        }

        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;

        hitCoroutine = null;
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (hitCoroutine != null)
        {
            StopCoroutine(hitCoroutine);
            hitCoroutine = null;
        }

        Debug.Log(gameObject.name + " Died!");

        // แจ้ง MonsterManager ว่ามอนสเตอร์ตายแล้ว
        if (MonsterManager.Instance != null)
        {
            MonsterManager.Instance.UnregisterMonster(this);
        }

        StartCoroutine(DeathAnimation());
    }

    IEnumerator DeathAnimation()
    {
        // หยุด AI ของมอนสเตอร์ทุกชนิด
        MonoBehaviour[] behaviours =
            GetComponentsInChildren<MonoBehaviour>(true);

        foreach (MonoBehaviour behaviour in behaviours)
        {
            if (behaviour is IEnemyAI enemyAI)
            {
                enemyAI.StopAI();
            }
        }

        // หยุดการเคลื่อนที่
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // ปิด Collider ทั้งหมด
        Collider2D[] colliders =
            GetComponentsInChildren<Collider2D>();

        foreach (Collider2D col in colliders)
        {
            col.enabled = false;
        }

        // ปิดการจำลองฟิสิกส์
        if (rb != null)
        {
            rb.simulated = false;
        }

        // คืนค่าสี Sprite
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }

        // เล่น Death Animation ผ่านระบบกลาง
        if (monsterAnimation != null)
        {
            yield return monsterAnimation.PlayDeathAnimation();
        }

        // ทำลายมอนสเตอร์หลัง Animation จบ
        Destroy(gameObject);
    }
    public float HealthPercent
    {
        get
        {
            if (maxHP <= 0)
                return 0f;

            return (float)currentHP / maxHP;
        }
    }

    public bool IsDead => isDead;
}
