using UnityEngine;
using UnityEngine.UI;

// Интерфейс: полоска здоровья, волна, сколько врагов осталось, ячейки инвентаря.
public class HUD : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private Inventory inventory;
    [SerializeField] private WaveManager waves;
    [SerializeField] private Image healthFill;     // Image с типом Filled
    [SerializeField] private Text healthText;
    [SerializeField] private Text waveText;
    [SerializeField] private Image[] slotIcons;    // 4 ячейки
    [SerializeField] private Sprite[] itemIcons;   // по порядку ItemType: Potion, Glove, Energy

    private void Start()
    {
        // Обновляем только когда что-то поменялось (подписка на события).
        playerHealth.OnChanged += UpdateHealth;
        inventory.OnChanged += UpdateSlots;
        waves.OnWaveStarted += UpdateWave;
        waves.OnEnemiesChanged += UpdateWave;
        UpdateHealth();
        UpdateSlots();
        UpdateWave();
    }

    private void UpdateHealth()
    {
        healthFill.fillAmount = (float)playerHealth.Current / playerHealth.Max;
        healthText.text = playerHealth.Current + " / " + playerHealth.Max;
    }

    private void UpdateWave()
    {
        waveText.text = "WAVE " + waves.CurrentWave + "/" + waves.TotalWaves + "   ENEMIES: " + waves.EnemiesLeft;
    }

    private void UpdateSlots()
    {
        for (int i = 0; i < slotIcons.Length; i++)
        {
            if (i < inventory.Items.Count)
            {
                slotIcons[i].enabled = true;
                slotIcons[i].sprite = itemIcons[(int)inventory.Items[i]];
            }
            else
            {
                slotIcons[i].enabled = false; // пустая ячейка
            }
        }
    }
}
