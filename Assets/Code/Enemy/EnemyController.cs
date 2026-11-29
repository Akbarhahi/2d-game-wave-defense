using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public event System.Action<EnemyController> OnEnemyDied;

    public enum EnemyType
    {
        Orc,
        Tulkun
    }

    [Header("Tipe & Base Stats")]
    [SerializeField] private EnemyType enemyType = EnemyType.Orc;
    [SerializeField] private int maxHealth = 30;
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackInterval = 1.0f;
    [SerializeField] private int mithrilReward = 5;

    [Header("Target Pergerakan")]
    [SerializeField] private Transform targetCore;
    [SerializeField] private float stopDistance = 0.8f;

    private ArcReactorHealth coreHealth;
    private int currentHealth;
    private float attackTimer;
    private bool isDead = false;

    // Otomatis mengisi nilai default saat memilih Orc atau Tulkun di Inspector
    private void OnValidate()
    {
        if (enemyType == EnemyType.Orc)
        {
            maxHealth = 30;
            moveSpeed = 3.5f;
            attackDamage = 10;
            attackInterval = 1.0f;
            mithrilReward = 5;
        }
        else if (enemyType == EnemyType.Tulkun)
        {
            maxHealth = 150;
            moveSpeed = 1.2f;
            attackDamage = 35;
            attackInterval = 1.8f;
            mithrilReward = 15;
        }
    }

    private void Start()
    {
        currentHealth = maxHealth;

        // Jika targetCore belum diisi manual, cari objek bertag "Core" secara otomatis
        if (targetCore == null)
        {
            GameObject coreObj = GameObject.FindGameObjectWithTag("Core");
            if (coreObj != null)
            {
                SetTarget(coreObj.transform);
            }
        }
        else
        {
            coreHealth = targetCore.GetComponent<ArcReactorHealth>();
        }
    }

    private void Update()
    {
        if (isDead || targetCore == null) return;

        float distance = Vector2.Distance(transform.position, targetCore.position);

        if (distance > stopDistance)
        {
            // Bergerak mendekati Core
            transform.position = Vector2.MoveTowards(
                transform.position,
                targetCore.position,
                moveSpeed * Time.deltaTime
            );
        }
        else
        {
            // Menyerang secara berkala saat sudah sampai di depan Core
            attackTimer += Time.deltaTime;
            if (attackTimer >= attackInterval)
            {
                attackTimer = 0f;
                AttackTarget();
            }
        }
    }

    private void AttackTarget()
    {
        if (coreHealth == null && targetCore != null)
        {
            coreHealth = targetCore.GetComponent<ArcReactorHealth>();
        }

        if (coreHealth != null)
        {
            if (coreHealth.IsDestroyed) return;
            coreHealth.TakeDamage(attackDamage);
        }
        else
        {
            Debug.LogWarning($"[EnemyController] {enemyType} menyerang, tetapi komponen ArcReactorHealth tidak ditemukan pada {targetCore.name}!");
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0) return;

        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        if (ResourceManager.Instance != null)
        {
            ResourceManager.Instance.AddMithril(mithrilReward);
        }

        OnEnemyDied?.Invoke(this);
        Destroy(gameObject);
    }

    // Dipanggil oleh WaveSpawner saat memunculkan musuh
    public void SetTarget(Transform newTarget)
    {
        targetCore = newTarget;
        if (targetCore != null)
        {
            coreHealth = targetCore.GetComponent<ArcReactorHealth>();
        }
    }
}