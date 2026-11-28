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

    private int currentHealth;
    private float attackTimer;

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
                targetCore = coreObj.transform;
            }
        }
    }

    private void Update()
    {
        if (targetCore == null) return;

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
            // Menyerang secara berkala saat sudah sampai di depan target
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
        // Nanti dihubungkan ke skrip kesehatan bangunan / Core
        Debug.Log($"{enemyType} menyerang sebesar {attackDamage} damage!");
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (ResourceManager.Instance != null)
        {
            ResourceManager.Instance.AddMithril(mithrilReward);
        }
        Destroy(gameObject);
    }

    // Bisa dipanggil oleh WaveSpawner saat memunculkan musuh
    public void SetTarget(Transform newTarget)
    {
        targetCore = newTarget;
    }
}