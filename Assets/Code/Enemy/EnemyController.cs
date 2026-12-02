using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public event System.Action<EnemyController> OnEnemyDied;

    public enum EnemyType
    {
        Orc,
        Tulkun
    }

    [Header("Tipe & Base Stats (Wave 1)")]
    [SerializeField] private EnemyType enemyType = EnemyType.Orc;
    [SerializeField] private int maxHealth = 200;
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private int attackDamage = 250;
    [SerializeField] private float attackInterval = 1.0f;
    [SerializeField] private int mithrilReward = 5;

    [Header("Scaling Per Wave")]
    [SerializeField] private int healthPerWave = 50;
    [SerializeField] private int attackPerWave = 100;

    [Header("Target Pergerakan & Deteksi Bangunan")]
    [SerializeField] private Transform targetCore;
    [SerializeField] private float stopDistance = 0.8f;
    [SerializeField] private float buildingDetectRadius = 8.0f;
    [SerializeField] private bool onlyAttackUnlockedTurrets = false;

    private ArcReactorHealth coreHealth;
    private PulseTurret currentTurretTarget;
    private Transform currentMoveTarget;
    private int currentHealth;
    private float attackTimer;
    private bool isDead = false;

    private void OnValidate()
    {
        if (enemyType == EnemyType.Orc)
        {
            maxHealth = 200;
            moveSpeed = 3.5f;
            attackDamage = 250;
            attackInterval = 1.0f;
            mithrilReward = 5;
            healthPerWave = 50;
            attackPerWave = 100;
        }
        else if (enemyType == EnemyType.Tulkun)
        {
            maxHealth = 400;
            moveSpeed = 1.2f;
            attackDamage = 300;
            attackInterval = 1.8f;
            mithrilReward = 15;
            healthPerWave = 100;
            attackPerWave = 150;
        }
    }

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    private void Start()
    {
        if (currentHealth <= 0)
        {
            currentHealth = maxHealth;
        }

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

    // Panggil dari WaveSpawner saat spawn musuh (waveNumber dimulai dari 1)
    public void ApplyWaveScaling(int waveNumber)
    {
        int bonusWaves = Mathf.Max(0, waveNumber - 1);
        maxHealth += bonusWaves * healthPerWave;
        attackDamage += bonusWaves * attackPerWave;
        currentHealth = maxHealth;
    }

    private void Update()
    {
        if (isDead) return;

        UpdateCurrentTarget();

        if (currentMoveTarget == null) return;

        float distance = Vector2.Distance(transform.position, currentMoveTarget.position);

        if (distance > stopDistance)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                currentMoveTarget.position,
                moveSpeed * Time.deltaTime
            );
        }
        else
        {
            attackTimer += Time.deltaTime;
            if (attackTimer >= attackInterval)
            {
                attackTimer = 0f;
                AttackTarget();
            }
        }
    }

    private void UpdateCurrentTarget()
    {
        PulseTurret nearestTurret = FindNearestTurret();

        if (nearestTurret != null)
        {
            currentTurretTarget = nearestTurret;
            currentMoveTarget = nearestTurret.transform;
        }
        else
        {
            currentTurretTarget = null;
            currentMoveTarget = targetCore;
        }
    }

    private PulseTurret FindNearestTurret()
    {
        PulseTurret[] turrets = FindObjectsByType<PulseTurret>(FindObjectsSortMode.None);

        float shortestDistance = buildingDetectRadius;
        PulseTurret nearest = null;

        foreach (PulseTurret turret in turrets)
        {
            if (turret == null || turret.CurrentHealth <= 0) continue;
            if (onlyAttackUnlockedTurrets && !turret.IsUnlocked) continue;

            float distance = Vector2.Distance(transform.position, turret.transform.position);
            if (distance <= shortestDistance)
            {
                shortestDistance = distance;
                nearest = turret;
            }
        }

        return nearest;
    }

    private void AttackTarget()
    {
        if (currentTurretTarget != null)
        {
            if (currentTurretTarget.CurrentHealth > 0)
            {
                currentTurretTarget.TakeDamage(attackDamage);
            }
            return;
        }

        if (coreHealth == null && targetCore != null)
        {
            coreHealth = targetCore.GetComponent<ArcReactorHealth>();
        }

        if (coreHealth != null)
        {
            if (coreHealth.IsDestroyed) return;
            coreHealth.TakeDamage(attackDamage);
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

    public void SetTarget(Transform newTarget)
    {
        targetCore = newTarget;
        if (targetCore != null)
        {
            coreHealth = targetCore.GetComponent<ArcReactorHealth>();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, buildingDetectRadius);
    }
}