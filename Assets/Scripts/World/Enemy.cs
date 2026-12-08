using UnityEngine;

// Replaces Scripts/World/Enemy.cs. Same as before, plus one switch:
// contactDamage = true  -> old behaviour (old Enemy_01 keeps working, default)
// contactDamage = false -> NEW enemies: only their own attack script deals damage (fair wind-up)
public class Enemy : MonoBehaviour
{
    [Min(1)] public int maxHealth = 2;
    [SerializeField] bool contactDamage = true;
    int health;
    bool defeated;

    void Awake() => health = Mathf.Max(1, maxHealth);

    void Start()
    {
        if (!contactDamage || GetComponent<PatrollerEnemy>() != null ||
            GetComponent<ShooterEnemy>() != null || GetComponent<ChargerEnemy>() != null) return;
        var label = EnemyStatusLabel.Prepare(transform, GetComponentInChildren<SpriteRenderer>());
        ReleaseLanguage.Bind(label, "Contact damage");
    }

    public void TakeDamage(int amount)
    {
        if (defeated || amount <= 0) return;
        health = Mathf.Max(0, health - amount);
        JuicePass.Current?.Hit(transform.position, GetComponentInChildren<SpriteRenderer>(), health == 0);
        if (health == 0)
        {
            defeated = true;
            JuicePass.Current?.Death(transform.position);
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!contactDamage || !collision.collider.CompareTag("Player")) return;
        var health = collision.collider.GetComponent<Assignment6.Health>();
        if (health == null) health = collision.collider.GetComponentInParent<Assignment6.Health>();
        if (health != null) health.TakeDamage();
        else if (GameManager.Instance != null) GameManager.Instance.LoseLife();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!contactDamage || !other.CompareTag("Player")) return;
        var health = other.GetComponent<Assignment6.Health>();
        if (health == null) health = other.GetComponentInParent<Assignment6.Health>();
        if (health != null) health.TakeDamage();
        else if (GameManager.Instance != null) GameManager.Instance.LoseLife();
    }
}
