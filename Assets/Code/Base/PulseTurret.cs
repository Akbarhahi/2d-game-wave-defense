using TMPro;
using UnityEngine;

public class PulseTurret : MonoBehaviour
{
    [Header("Status Unlock & Level")]
    [SerializeField] private bool isUnlocked = false;
    [SerializeField] private int unlockCost = 200;
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int maxLevel = 3;

    [Header("Statistik Pulse Turret")]
    [SerializeField] private float attackRange = 6.0f;
    [SerializeField] private float fireRate = 2.2f; // 2.2 tembakan per detik
    [SerializeField] private int baseDamage = 45;
    [SerializeField] private int damagePerLevel = 35;
    [SerializeField] private int baseMaxHealth = 750;
    [SerializeField] private int healthPerLevel = 350;
    [SerializeField] private int upgradeCost = 100;
    [SerializeField] private int upgradeCostIncrease = 50;

    [Header("Status HP Saat Ini")]
    [SerializeField] private int currentHealth;

    [Header("Referensi Tembakan")]
    [SerializeField] private Transform firePoint; // Titik keluarnya peluru
    [SerializeField] private Projectile projectilePrefab;

    [Header("Referensi Panel, Level UI & Tombol")]
    [SerializeField] private GameObject turretUIPanel; // Panel/Canvas/wadah yang menampung Level, Unlock, dan Upgrade
    [SerializeField] private TextMeshProUGUI levelText; // Teks UI Level di atas tombol
    [SerializeField] private GameObject unlockButton;
    [SerializeField] private GameObject upgradeButton;

    public bool IsUnlocked => isUnlocked;
    public int CurrentLevel => currentLevel;
    public int MaxLevel => maxLevel;
    public int CurrentDamage => baseDamage + ((currentLevel - 1) * damagePerLevel);
    public int MaxHealth => baseMaxHealth + ((currentLevel - 1) * healthPerLevel);
    public int CurrentHealth => currentHealth;

    private EnemyController currentTarget;
    private float fireCooldown = 0f;
    private bool isPanelOpen = false;

    private void OnValidate()
    {
        maxLevel = 3;
        currentLevel = Mathf.Clamp(currentLevel, 1, maxLevel);
        attackRange = 6.0f;
        fireRate = 2.2f;
        baseDamage = 45;
        damagePerLevel = 35;
        baseMaxHealth = 750;
        healthPerLevel = 350;
        currentHealth = MaxHealth;
    }

    private void Awake()
    {
        currentLevel = Mathf.Clamp(currentLevel, 1, maxLevel);
        currentHealth = MaxHealth;
        isPanelOpen = false;

        if (turretUIPanel != null)
        {
            turretUIPanel.SetActive(false);
        }

        RefreshUI();
    }

    private void Start()
    {
        if (turretUIPanel != null)
        {
            turretUIPanel.SetActive(isPanelOpen);
        }

        RefreshUI();
    }

    private void Update()
    {
        // Turret tidak menembak sebelum di-unlock atau jika darah habis
        if (!isUnlocked || currentHealth <= 0) return;

        fireCooldown -= Time.deltaTime;

        FindNearestEnemy();

        if (currentTarget != null && fireCooldown <= 0f)
        {
            Shoot();
            fireCooldown = 1f / fireRate;
        }
    }

    // Dipanggil otomatis saat objek Pulse Turret di-Scene diklik
    private void OnMouseDown()
    {
        TogglePanel();
    }

    public void TogglePanel()
    {
        isPanelOpen = !isPanelOpen;

        if (turretUIPanel != null)
        {
            turretUIPanel.SetActive(isPanelOpen);
        }

        if (isPanelOpen)
        {
            RefreshUI();
        }
    }

    // Hubungkan ke tombol UI "Unlock"
    public bool TryUnlockTurret()
    {
        if (isUnlocked)
        {
            RefreshUI();
            return true;
        }

        if (ResourceManager.Instance != null && ResourceManager.Instance.TrySpendMithril(unlockCost))
        {
            isUnlocked = true;
            currentLevel = 1;
            currentHealth = MaxHealth; // 750 HP
            RefreshUI();
            return true;
        }

        return false;
    }

    // Hubungkan ke tombol UI "Upgrade" (maksimal level 3)
    public bool TryUpgradeTurret()
    {
        if (!isUnlocked || currentLevel >= maxLevel) return false;

        if (ResourceManager.Instance != null && ResourceManager.Instance.TrySpendMithril(upgradeCost))
        {
            currentLevel++;
            currentHealth = MaxHealth; // Lv 2 = 1100 HP, Lv 3 = 1450 HP
            upgradeCost += upgradeCostIncrease;
            RefreshUI();
            return true;
        }

        return false;
    }

    // Wrapper void khusus untuk dipanggil dari Unity UI Button OnClick
    public void UnlockTurret()
    {
        TryUnlockTurret();
    }

    public void UpgradeTurret()
    {
        TryUpgradeTurret();
    }

    // Perbarui teks Level dan visibilitas tombol Unlock / Upgrade
    public void RefreshUI()
    {
        if (levelText != null)
        {
            levelText.text = isUnlocked ? $"Level {currentLevel} (HP: {currentHealth}/{MaxHealth})" : "Locked";
        }

        if (unlockButton != null)
        {
            unlockButton.SetActive(!isUnlocked);
        }

        if (upgradeButton != null)
        {
            upgradeButton.SetActive(isUnlocked && currentLevel < maxLevel);
        }
    }

    public void TakeDamage(int amount)
    {
        if (currentHealth <= 0 || amount <= 0) return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        RefreshUI();

        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void FindNearestEnemy()
    {
        EnemyController[] enemies = FindObjectsByType<EnemyController>(FindObjectsSortMode.None);

        float shortestDistance = Mathf.Infinity;
        EnemyController nearestEnemy = null;

        foreach (EnemyController enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance <= attackRange && distance < shortestDistance)
            {
                shortestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        currentTarget = nearestEnemy;
    }

    private void Shoot()
    {
        if (projectilePrefab == null || currentTarget == null) return;

        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        spawnPos.z = 0f;

        Projectile proj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        proj.Initialize(currentTarget, CurrentDamage);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}