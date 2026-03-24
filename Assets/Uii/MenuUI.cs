using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuUI : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button eggClickBtn;
    [SerializeField] private Button shopBtn;
    [SerializeField] private Button scratchBtn;

    [Header("Player Info")]
    [SerializeField] private TextMeshProUGUI playerLevelText;
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private Image levelBar;
    [SerializeField] private TextMeshProUGUI totalTicketsText;

    private void Start()
    {
        if (eggClickBtn != null)
            eggClickBtn.onClick.AddListener(() => SceneManager.LoadScene("EggClickScene"));

        if (shopBtn != null)
            shopBtn.onClick.AddListener(() => SceneManager.LoadScene("ShopScene"));

        if (scratchBtn != null)
            scratchBtn.onClick.AddListener(() => SceneManager.LoadScene("ScratchScene"));

        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (GameManager.Instance == null) return;
        PlayerData data = GameManager.Instance.Data;

        if (playerLevelText != null)
            playerLevelText.text = "Lv." + data.playerLevel + " " +
                PlayerData.LEVEL_NAMES[data.playerLevel - 1];

        if (coinText != null)
            coinText.text = data.coins.ToString("N0");

        if (levelBar != null)
            levelBar.fillAmount = data.GetLevelProgress();

        if (totalTicketsText != null)
        {
            int total = 0;
            foreach (int t in data.ticketInventory) total += t;
            totalTicketsText.text = total + " ve cao";
        }
    }
}