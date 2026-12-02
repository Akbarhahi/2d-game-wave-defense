using System;
using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance { get; private set; }

    [Header("Pengaturan Awal Mithril")]
    [SerializeField] private int startingMithril = 20000;

    [Header("Pengaturan Awal Energy")]
    [SerializeField] private int baseMaxEnergy = 3;

    public int CurrentMithril { get; private set; }
    public int UsedEnergy { get; private set; }
    public int MaxEnergy { get; private set; }

    // Event untuk memberi tahu UI atau sistem lain saat nilai berubah
    public event Action<int> OnMithrilChanged;
    public event Action<int, int> OnEnergyChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Inisialisasi nilai awal
        CurrentMithril = startingMithril;
        MaxEnergy = baseMaxEnergy;
        UsedEnergy = 0;
    }

    private void Start()
    {
        // Perbarui tampilan UI saat permainan dimulai
        OnMithrilChanged?.Invoke(CurrentMithril);
        OnEnergyChanged?.Invoke(UsedEnergy, MaxEnergy);
    }

    // --- LOGIKA MITHRIL ---

    public void AddMithril(int amount)
    {
        if (amount <= 0) return;

        CurrentMithril += amount;
        OnMithrilChanged?.Invoke(CurrentMithril);
    }

    public bool TrySpendMithril(int amount)
    {
        if (CurrentMithril < amount) return false;

        CurrentMithril -= amount;
        OnMithrilChanged?.Invoke(CurrentMithril);
        return true;
    }

    // --- LOGIKA ENERGY (KAPASITAS DAYA) ---

    public bool HasEnoughEnergy(int energyCost)
    {
        return (UsedEnergy + energyCost) <= MaxEnergy;
    }

    public bool TryUseEnergy(int energyCost)
    {
        if (!HasEnoughEnergy(energyCost)) return false;

        UsedEnergy += energyCost;
        OnEnergyChanged?.Invoke(UsedEnergy, MaxEnergy);
        return true;
    }

    public void FreeEnergy(int energyCost)
    {
        UsedEnergy = Mathf.Max(0, UsedEnergy - energyCost);
        OnEnergyChanged?.Invoke(UsedEnergy, MaxEnergy);
    }

    public void IncreaseMaxEnergy(int amount)
    {
        MaxEnergy += amount;
        OnEnergyChanged?.Invoke(UsedEnergy, MaxEnergy);
    }

    public void DecreaseMaxEnergy(int amount)
    {
        MaxEnergy = Mathf.Max(0, MaxEnergy - amount);
        OnEnergyChanged?.Invoke(UsedEnergy, MaxEnergy);
    }
}