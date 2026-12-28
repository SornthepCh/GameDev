
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float speed = 6f;
    public float lifeTime = 5f;

    private int damage;
    private Vector2 direction;
    private Transform owner;
    private bool initialized;

    public void Initialize(Vector2 shootDirection, Transform shooter, int projectileDamage)
    {
        direction = shootDirection.normalized;
        owner = shooter;
        damage = projectileDamage;
        initialized = true;

        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        if (!initialized) return;

        transform.Translate(
            direction * speed * Time.deltaTime,
            Space.World
        );
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!initialized) return;

        if (owner != null &&
            (other.transform == owner ||
             other.transform.IsChildOf(owner)))
            return;

        IDamageable target = other.GetComponent<IDamageable>();

        if (target == null)
            target = other.GetComponentInParent<IDamageable>();

        if (target != null)
            target.TakeDamage(damage);

        Destroy(gameObject);
    }
}
