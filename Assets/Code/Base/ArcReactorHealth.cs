using System;
using UnityEngine;
using TMPro;

public class ArcReactorHealth : MonoBehaviour
{
    [Serializable]
    public struct UpgradeCost
    {
        public int mithrilRequired;
        public int energyRequired;
    }

    [Header("Pengaturan Darah & Level")]
    [SerializeField] private int baseHealth = 100;
    [SerializeField] private int bonusHealthPerLevel = 100;
    [SerializeField] private int maxLevel = 3;

    [Header("Biaya Upgrade (Index 0 = Lv 1->2, Index 1 = Lv 2->3)")]
    [SerializeField] private UpgradeCost[] upgradeCosts = new UpgradeCost[]
    {
        new UpgradeCost { mithrilRequired = 200, energyRequired = 0 }, // Level 1 ke 2
        new UpgradeCost { mithrilRequired = 300, energyRequired = 2 }  // Level 2 ke 3
    };

    [Header("Referensi UI")]
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text upgradeCostText;

    public int CurrentLevel { get; private set; } = 1;
    public int MaxLevel => maxLevel;
    public int MaxHealth => baseHealth + (CurrentLevel - 1) * bonusHealthPerLevel;
    public int CurrentHealth { get; private set; }
    public bool IsDestroyed { get; private set; }

    public event Action<int, int> OnHealthChanged; // (currentHealth, maxHealth)
    public event Action<int> OnUpgraded;           // (newLevel)
    public event Action OnCoreDestroyed;

    private void Awake()
    {
        CurrentLevel = 1;
        CurrentHealth = MaxHealth;
    }

    private void Start()
    {
        UpdateUI();
    }

    // Panggil fungsi ini dari EnemyController saat musuh menyerang Core
    public void TakeDamage(int damage)
    {
        if (IsDestroyed || damage <= 0) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        Debug.Log($"[ArcReactor] Terkena {damage} damage! Sisa darah: {CurrentHealth}/{MaxHealth}");

        UpdateUI();
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        if (CurrentHealth <= 0)
        {
            HandleCoreDestroyed();
        }
    }

    public void TakeDamage(float damage)
    {
        TakeDamage(Mathf.RoundToInt(damage));
    }

    // Hubungkan fungsi ini ke tombol UI "Upgrade"
    public void UpgradeReactor()
    {
        if (IsDestroyed) return;

        if (CurrentLevel >= maxLevel)
        {
            Debug.LogWarning($"[ArcReactor] Sudah mencapai level maksimal (Level {maxLevel})!");
            return;
        }

        int costIndex = CurrentLevel - 1;
        if (upgradeCosts == null || costIndex >= upgradeCosts.Length)
        {
            Debug.LogError($"[ArcReactor] Biaya upgrade untuk Level {CurrentLevel} belum diatur di Inspector!");
            return;
        }

        if (ResourceManager.Instance == null)
        {
            Debug.LogError("[ArcReactor] ResourceManager.Instance tidak ditemukan di Scene!");
            return;
        }

        UpgradeCost cost = upgradeCosts[costIndex];

        if (!TrySpendResources(cost.mithrilRequired, cost.energyRequired))
        {
            Debug.LogWarning($"[ArcReactor] Bahan tidak cukup! Butuh {cost.mithrilRequired} Mithril & {cost.energyRequired} Energy.");
            return;
        }

        CurrentLevel++;
        CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + bonusHealthPerLevel);

        Debug.Log($"[ArcReactor] Berhasil upgrade ke Level {CurrentLevel}! Darah: {CurrentHealth}/{MaxHealth}.");

        UpdateUI();
        OnUpgraded?.Invoke(CurrentLevel);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    private bool TrySpendResources(int mithrilCost, int energyCost)
    {
        ResourceManager rm = ResourceManager.Instance;

        // Pastikan Mithril cukup dan kapasitas Energy tersedia sebelum memotong keduanya
        if (rm.CurrentMithril < mithrilCost || !rm.HasEnoughEnergy(energyCost))
        {
            return false;
        }

        if (mithrilCost > 0) rm.TrySpendMithril(mithrilCost);
        if (energyCost > 0) rm.TryUseEnergy(energyCost);

        return true;
    }

    public void Heal(int amount)
    {
        if (IsDestroyed || amount <= 0) return;

        CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
        UpdateUI();
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    private void HandleCoreDestroyed()
    {
        IsDestroyed = true;
        Debug.Log("[ArcReactor] HANCUR! Game Over.");
        OnCoreDestroyed?.Invoke();
    }

    private void UpdateUI()
    {
        if (healthText != null)
            healthText.text = $"{CurrentHealth} / {MaxHealth}";

        if (levelText != null)
            levelText.text = $"Lv. {CurrentLevel}/{maxLevel}";

        if (upgradeCostText != null)
        {
            if (CurrentLevel >= maxLevel)
            {
                upgradeCostText.text = "MAX LEVEL";
            }
            else if (upgradeCosts != null && (CurrentLevel - 1) < upgradeCosts.Length)
            {
                UpgradeCost nextCost = upgradeCosts[CurrentLevel - 1];
                upgradeCostText.text = nextCost.energyRequired > 0
                    ? $"{nextCost.mithrilRequired} Mithril + {nextCost.energyRequired} Energy"
                    : $"{nextCost.mithrilRequired} Mithril";
            }
        }
    }
}