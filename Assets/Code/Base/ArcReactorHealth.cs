using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ArcReactorHealth : MonoBehaviour
{
    [Header("Pengaturan Health & Level")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int maxLevel = 3;
    [SerializeField] private int maxHealth = 500;
    [SerializeField] private int healthIncreasePerLevel = 250;

    [Header("Pengaturan Biaya Upgrade")]
    [SerializeField] private int upgradeCost = 50;
    [SerializeField] private int costIncreasePerLevel = 50;

    [Header("Referensi Panel & Teks UI")]
    [SerializeField] private GameObject arcReactorUIPanel;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI upgradeCostText;

    private int currentHealth;
    private bool isPanelOpen = false;

    // Tambahkan properti ini di dalam class ArcReactorHealth
    public bool IsDestroyed => currentHealth <= 0;

    private void Start()
    {
        currentHealth = maxHealth;

        // Sembunyikan panel upgrade saat game pertama kali mulai
        if (arcReactorUIPanel != null)
        {
            arcReactorUIPanel.SetActive(false);
        }

        UpdateUI();
    }

    // Dipanggil otomatis oleh Unity saat objek ArcReactor diklik mouse
    private void OnMouseDown()
    {
        // Cegah klik tembus jika kursor sedang menekan tombol UI di atasnya
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        TogglePanel();
    }

    public void TogglePanel()
    {
        isPanelOpen = !isPanelOpen;
        if (arcReactorUIPanel != null)
        {
            arcReactorUIPanel.SetActive(isPanelOpen);
        }

        if (isPanelOpen)
        {
            UpdateUI();
        }
    }

    // Hubungkan fungsi ini ke tombol "upgrade" (Button)
    public void UpgradeReactor()
    {
        if (currentLevel >= maxLevel) return;

        // Cek dan kurangi Mithril melalui ResourceManager
        if (ResourceManager.Instance != null && ResourceManager.Instance.TrySpendMithril(upgradeCost))
        {
            currentLevel++;
            maxHealth += healthIncreasePerLevel;
            currentHealth = maxHealth; // Sekaligus memulihkan HP penuh saat naik level
            upgradeCost += costIncreasePerLevel;

            UpdateUI();
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth = Mathf.Max(0, currentHealth - damage);
        UpdateUI();

        if (currentHealth <= 0)
        {
            Debug.Log("Arc Reactor Hancur! Game Over.");
            // Nanti panggil GameManager.Instance.TriggerGameOver();
        }
    }

    private void UpdateUI()
    {
        if (levelText != null)
            levelText.text = $"Level {currentLevel}";

        if (healthText != null)
            healthText.text = $"{currentHealth} / {maxHealth}";

        if (upgradeCostText != null)
        {
            upgradeCostText.text = currentLevel >= maxLevel
                ? "MAX LEVEL"
                : $"Cost: {upgradeCost}";
        }
    }
}