using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Collider2D))]
public sealed class BossController : MonoBehaviour
{
    [Min(1)] public int maxHealth = 12;
    [Min(.2f)] public float attackInterval = 2f;
    [Min(1f)] public float projectileSpeed = 5f;
    [Min(0.1f)] public float jumpHeight = 2.5f;
    [Min(.5f)] public float jumpInterval = 4.5f;
    [Min(.1f)] public float shotWindUp = .28f;
    [Header("Phase two")]
    [Range(.35f, .9f)] public float phaseTwoAttackMultiplier = .55f;
    [Min(.25f)] public float phaseChangeTime = .9f;
    public Color phaseTwoColor = new Color(1f, .52f, .22f);
    public float arenaLeft = -8f, arenaRight = 8f;
    public Slider healthBar;
    public Transform target;
    int currentHealth;
    float nextAttack;
    float nextJump;
    float baseY;
    float jumpVelocity;
    bool jumping;
    bool warnedForShot;
    bool dead;
    bool phaseTwo;
    float phaseReadyAt;
    SpriteRenderer bossSprite;
    TMP_Text attackLabel;
    string attackLabelKey;
    AudioClip phaseChangeSound;
    AudioClip defeatSound;
    AudioClip windUpSound;
    AudioClip shotSound;
    AudioClip landingSound;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    void Awake()
    {
        currentHealth = Mathf.Max(1, maxHealth);
        bossSprite = GetComponent<SpriteRenderer>();
        phaseChangeSound = Resources.Load<AudioClip>("Audio/SFX_BossPhaseTwo");
        defeatSound = Resources.Load<AudioClip>("Audio/SFX_BossDefeat");
        windUpSound = Resources.Load<AudioClip>("Audio/SFX_WindUp");
        shotSound = Resources.Load<AudioClip>("Audio/SFX_Shot");
        landingSound = Resources.Load<AudioClip>("Audio/SFX_Explosion");
        var collider = GetComponent<Collider2D>();
        collider.isTrigger = true;
    }

    void Start()
    {
        baseY = transform.position.y;
        if (target == null)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }
        UpdateBar();
        attackLabel = EnemyStatusLabel.Prepare(transform, bossSprite);
        ShowAttackState("Waiting");
        nextAttack = Time.time + 1f;
        nextJump = Time.time + 2.5f;
    }

    void Update()
    {
        if (dead) return;
        if (Time.time < phaseReadyAt) return;
        var p = transform.position;
        p.x = Mathf.Clamp(p.x + Mathf.Sin(Time.time * .8f) * Time.deltaTime * .55f, arenaLeft + 1f, arenaRight - 1f);
        if (!jumping && Time.time >= nextJump)
        {
            AudioManager.Instance?.PlaySfx(windUpSound, .72f, .8f);
            jumping = true;
            jumpVelocity = Mathf.Sqrt(2f * Mathf.Abs(Physics2D.gravity.y) * jumpHeight);
        }
        if (jumping)
        {
            jumpVelocity += Physics2D.gravity.y * Time.deltaTime;
            p.y += jumpVelocity * Time.deltaTime;
            if (p.y <= baseY && jumpVelocity < 0f)
            {
                p.y = baseY;
                jumping = false;
                jumpVelocity = 0f;
                nextJump = Time.time + jumpInterval;
                transform.position = p;
                ReleaseShockwaves(p.x);
            }
        }
        transform.position = p;
        if (target != null && !warnedForShot && Time.time >= nextAttack - shotWindUp)
        {
            warnedForShot = true;
            nextAttack = Mathf.Max(nextAttack, Time.time + shotWindUp);
            AudioManager.Instance?.PlaySfx(windUpSound);
        }
        if (target != null && warnedForShot && Time.time >= nextAttack)
        {
            warnedForShot = false;
            nextAttack = Time.time + attackInterval * (phaseTwo ? phaseTwoAttackMultiplier : 1f);
            FireAtPlayer();
        }
        ShowAttackState(jumping ? "Shockwave incoming" : warnedForShot ? "Aiming" : "Waiting");
    }

    void ShowAttackState(string key)
    {
        if (attackLabel == null || attackLabelKey == key) return;
        attackLabelKey = key;
        ReleaseLanguage.Bind(attackLabel, key);
    }

    public void SetMaxHealth(int value)
    {
        maxHealth = Mathf.Max(1, value);
        currentHealth = maxHealth;
        UpdateBar();
    }

    public void SetHealthBar(Slider slider) { healthBar = slider; UpdateBar(); }

    public void TakeDamage(int amount)
    {
        if (dead || amount <= 0 || Time.time < phaseReadyAt) return;
        currentHealth = Mathf.Max(0, currentHealth - amount);
        JuicePass.Current?.Hit(transform.position, bossSprite, true);
        if (currentHealth == 0 && !phaseTwo)
        {
            BeginSecondPhase();
            return;
        }
        UpdateBar();
        if (currentHealth == 0) Die();
    }

    void BeginSecondPhase()
    {
        phaseTwo = true;
        currentHealth = maxHealth;
        phaseReadyAt = Time.time + phaseChangeTime;
        warnedForShot = false;
        nextAttack = phaseReadyAt + shotWindUp;
        nextJump = phaseReadyAt + 1.5f;
        jumping = false;
        jumpVelocity = 0f;
        var position = transform.position;
        position.y = baseY;
        transform.position = position;
        ClearAttacks();
        if (bossSprite != null) bossSprite.color = phaseTwoColor;
        UpdateBar();
        ShowAttackState("Second phase");
        AudioManager.Instance?.PlaySfx(phaseChangeSound, 1f, 1f);
    }

    void UpdateBar()
    {
        if (healthBar == null) return;
        healthBar.maxValue = Mathf.Max(1, maxHealth);
        healthBar.SetValueWithoutNotify(currentHealth);
        if (healthBar.fillRect != null)
        {
            var fill = healthBar.fillRect.GetComponent<Image>();
            if (fill != null)
            {
                fill.fillAmount = currentHealth / (float)Mathf.Max(1, maxHealth);
                if (phaseTwo) fill.color = phaseTwoColor;
            }
        }
    }

    void ReleaseShockwaves(float x)
    {
        AudioManager.Instance?.PlaySfx(landingSound, .82f, .9f);
        SpawnShockwave(x, -1f);
        SpawnShockwave(x, 1f);
    }

    void SpawnShockwave(float x, float direction)
    {
        float boundary = direction < 0f ? arenaLeft : arenaRight;
        float distance = Mathf.Max(0.5f, direction < 0f ? x - boundary : boundary - x);
        var wave = new GameObject("Warden landing shockwave");
        wave.transform.position = new Vector3(x, baseY - .65f, 0f);
        wave.transform.localScale = new Vector3(1.4f, .28f, 1f);
        var source = GetComponent<SpriteRenderer>();
        var sr = wave.AddComponent<SpriteRenderer>();
        if (source != null) sr.sprite = source.sprite;
        sr.color = new Color(1f, .3f, .48f, .95f);
        sr.sortingOrder = source != null ? source.sortingOrder + 1 : 5;
        var collider = wave.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(1f, 1.3f);
        var body = wave.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        wave.AddComponent<BossShockwave>().Initialize(new Vector2(direction, 0f), projectileSpeed * 1.3f, distance);
    }

    void FireAtPlayer()
    {
        AudioManager.Instance?.PlaySfx(shotSound, .73f, .82f);
        var go = new GameObject("Warden orb");
        go.transform.position = transform.position + Vector3.left * .6f;
        go.transform.localScale = Vector3.one * .38f;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GetComponent<SpriteRenderer>() != null ? GetComponent<SpriteRenderer>().sprite : null;
        sr.color = new Color(.96f, .35f, .45f);
        sr.sortingOrder = 4;
        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;
        var projectile = go.AddComponent<BossProjectile>();
        projectile.Initialize((target.position - go.transform.position).normalized, projectileSpeed);
    }

    void Die()
    {
        if (dead) return;
        dead = true;
        JuicePass.Current?.Death(transform.position);
        foreach (var c in GetComponents<Collider2D>()) c.enabled = false;
        ClearAttacks();
        AudioManager.Instance?.PlaySfx(defeatSound, 1f, 1f);
        if (bossSprite != null) bossSprite.enabled = false;
        if (GameManager.Instance != null) GameManager.Instance.WinLevel("LevelSelect", playDefaultSound: false);
        Destroy(gameObject);
    }

    static void ClearAttacks()
    {
        foreach (var projectile in FindObjectsByType<BossProjectile>(FindObjectsSortMode.None))
        {
            projectile.gameObject.SetActive(false);
            Destroy(projectile.gameObject);
        }
        foreach (var wave in FindObjectsByType<BossShockwave>(FindObjectsSortMode.None))
        {
            wave.gameObject.SetActive(false);
            Destroy(wave.gameObject);
        }
    }
}
