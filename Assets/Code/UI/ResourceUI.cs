using TMPro;
using UnityEngine;

public class ResourceUI : MonoBehaviour
{
    [Header("Referensi Teks UI")]
    [SerializeField] private TextMeshProUGUI mithrilText;
    [SerializeField] private TextMeshProUGUI energyText;

    private void OnEnable()
    {
        if (ResourceManager.Instance != null)
        {
            ResourceManager.Instance.OnMithrilChanged += UpdateMithrilUI;
            ResourceManager.Instance.OnEnergyChanged += UpdateEnergyUI;
        }
    }

    private void Start()
    {
        // Sinkronisasi ulang jika OnEnable berjalan sebelum ResourceManager.Awake
        if (ResourceManager.Instance != null)
        {
            ResourceManager.Instance.OnMithrilChanged -= UpdateMithrilUI;
            ResourceManager.Instance.OnEnergyChanged -= UpdateEnergyUI;

            ResourceManager.Instance.OnMithrilChanged += UpdateMithrilUI;
            ResourceManager.Instance.OnEnergyChanged += UpdateEnergyUI;

            UpdateMithrilUI(ResourceManager.Instance.CurrentMithril);
            UpdateEnergyUI(ResourceManager.Instance.UsedEnergy, ResourceManager.Instance.MaxEnergy);
        }
    }

    private void OnDisable()
    {
        if (ResourceManager.Instance != null)
        {
            ResourceManager.Instance.OnMithrilChanged -= UpdateMithrilUI;
            ResourceManager.Instance.OnEnergyChanged -= UpdateEnergyUI;
        }
    }

    private void UpdateMithrilUI(int currentMithril)
    {
        if (mithrilText != null)
        {
            mithrilText.text = currentMithril.ToString();
        }
    }

    private void UpdateEnergyUI(int usedEnergy, int maxEnergy)
    {
        if (energyText != null)
        {
            energyText.text = $"{usedEnergy} / {maxEnergy}";
        }
    }
}