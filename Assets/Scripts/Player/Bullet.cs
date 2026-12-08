using UnityEngine;
using UnityEngine.Pool;

public sealed class Bullet : MonoBehaviour
{
    Vector2 direction;
    float speed;
    int damage;
    float expires;
    bool spent = true;
    Rigidbody2D body;
    IObjectPool<Bullet> pool;

    void Awake() => body = GetComponent<Rigidbody2D>();

    public void Initialize(Vector2 origin, Vector2 travelDirection, float projectileSpeed, int hitDamage, IObjectPool<Bullet> owner)
    {
        pool = owner;
        body.position = origin;
        transform.position = origin;
        direction = travelDirection.normalized;
        speed = projectileSpeed;
        damage = Mathf.Max(1, hitDamage);
        expires = Time.time + 3f;
        spent = false;
    }

    void FixedUpdate()
    {
        if (spent) return;
        if (Time.time >= expires) { Release(); return; }
        if (body != null) body.MovePosition(body.position + direction * (speed * Time.fixedDeltaTime));
        else transform.position += (Vector3)(direction * (speed * Time.fixedDeltaTime));
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (spent || other.CompareTag("Player")) return;
        var boss = other.GetComponentInParent<BossController>();
        if (boss != null) { boss.TakeDamage(damage); Release(); return; }
        var enemy = other.GetComponentInParent<Enemy>();
        if (enemy != null) { enemy.TakeDamage(damage); Release(); return; }
        if (!other.isTrigger) Release();
    }

    void Release()
    {
        spent = true;
        if (pool == null) Destroy(gameObject);
        else pool.Release(this);
    }
}
