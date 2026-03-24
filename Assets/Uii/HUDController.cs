using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDController : MonoBehaviour
{
    [Header("Top Bar")]
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private Image levelProgressBar;

    [Header("Stats")]
    [SerializeField] private TextMeshProUGUI clickPowerText;
    [SerializeField] private TextMeshProUGUI scratchPowerText;
    [SerializeField] private TextMeshProUGUI luckText;

    private PlayerData data;
    private long displayedCoins;

    private void Start()
    {
        data = GameManager.Instance.Data;
        displayedCoins = data.coins;
        GameManager.Instance.OnDataChanged += UpdateAll;
        UpdateAll();
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnDataChanged -= UpdateAll;
    }

    private void Update()
    {
        // Smooth coin counter animation
        if (displayedCoins != data.coins)
        {
            long diff = data.coins - displayedCoins;
            long step = Mathf.Max(1, (int)(Mathf.Abs(diff) * Time.deltaTime * 5f));
            if (diff > 0)
                displayedCoins = (long)Mathf.Min(data.coins, displayedCoins + step);
            else
                displayedCoins = (long)Mathf.Max(data.coins, displayedCoins - step);

            if (coinText != null) coinText.text = displayedCoins.ToString("N0");
        }
    }

    public void UpdateAll()
    {
        if (data == null) return;

        if (coinText != null) coinText.text = data.coins.ToString("N0");
        if (levelText != null) levelText.text = "Lv." + data.playerLevel + " " + PlayerData.LEVEL_NAMES[data.playerLevel - 1];
        if (levelProgressBar != null) levelProgressBar.fillAmount = data.GetLevelProgress();
        if (clickPowerText != null) clickPowerText.text = "Click: " + data.clickPower;
        if (scratchPowerText != null) scratchPowerText.text = "Cao: " + data.scratchPower;
        if (luckText != null) luckText.text = "May man: " + data.luck.ToString("F1");
    }
}