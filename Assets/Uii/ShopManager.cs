using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine;  

public class ShopManager : MonoBehaviour
{
    [Header("Shop Data")]
    [SerializeField] private ShopData shopData;

    [Header("Shop Panel")]
    [SerializeField] private GameObject shopPanel;

    [Header("Open/Close")]
    [SerializeField] private Button openShopBtn;
    [SerializeField] private Button closeShopBtn;
    [SerializeField] private Button backBtn;

    [Header("Top Bar")]
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private TextMeshProUGUI levelText;

    [Header("=== AUTO CLICK ===")]
    [SerializeField] private Button autoClickBtn;
    [SerializeField] private TextMeshProUGUI autoClickInfoText;
    [SerializeField] private TextMeshProUGUI autoClickStatusText;

    [Header("=== TOC DO AUTO ===")]
    [SerializeField] private Button autoClickSpeedBtn;
    [SerializeField] private TextMeshProUGUI autoClickSpeedInfoText;
    [SerializeField] private TextMeshProUGUI autoClickSpeedLevelText;
    [SerializeField] private MicroBarWrapper autoClickSpeedBar;

    [Header("=== NHAN XU ===")]
    [SerializeField] private Button coinMultiplierBtn;
    [SerializeField] private TextMeshProUGUI coinMultiplierInfoText;
    [SerializeField] private TextMeshProUGUI coinMultiplierLevelText;
    [SerializeField] private MicroBarWrapper coinMultiplierBar;

    [Header("=== SUC MANH CLICK ===")]
    [SerializeField] private Button clickPowerBtn;
    [SerializeField] private TextMeshProUGUI clickPowerInfoText;
    [SerializeField] private TextMeshProUGUI clickPowerLevelText;
    [SerializeField] private MicroBarWrapper clickPowerBar;

    [Header("=== SUC MANH CAO ===")]
    [SerializeField] private Button scratchPowerBtn;
    [SerializeField] private TextMeshProUGUI scratchPowerInfoText;
    [SerializeField] private TextMeshProUGUI scratchPowerLevelText;
    [SerializeField] private MicroBarWrapper scratchPowerBar;

    [Header("=== MAY MAN ===")]
    [SerializeField] private Button luckBtn;
    [SerializeField] private TextMeshProUGUI luckInfoText;
    [SerializeField] private TextMeshProUGUI luckLevelText;
    [SerializeField] private MicroBarWrapper luckBar;

    [Header("=== MUA VE ===")]
    [SerializeField] private Button[] ticketBuyButtons;
    [SerializeField] private TextMeshProUGUI[] ticketInfoTexts;
    [SerializeField] private TextMeshProUGUI[] ticketCountTexts;

    [Header("Tabs")]
    [SerializeField] private Button upgradeTabBtn;
    [SerializeField] private Button ticketTabBtn;
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private GameObject ticketPanel;

    [Header("Toast")]
    [SerializeField] private GameObject toastPanel;
    [SerializeField] private TextMeshProUGUI toastText;

    [Header("=== XP MULTIPLIER ===")]
    [SerializeField] private Button xpMultiplierBtn;
    [SerializeField] private TextMeshProUGUI xpMultiplierInfoText;
    [SerializeField] private TextMeshProUGUI xpMultiplierLevelText;
    [SerializeField] private MicroBarWrapper xpMultiplierBar;

    [Header("Sound")]
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField][Range(0f,1f)] private float uiSoundVolume = 0.6f;
    [SerializeField] private bool uiPlayOnAwake = false;

    private PlayerData data;
    private bool barsInitialized = false;
    private AudioSource uiAudioSource;

    private void Start()
    {
        data = GameManager.Instance.Data;

        SetupUiAudioSource();

        if (openShopBtn != null) { openShopBtn.onClick.AddListener(OpenShop); AttachButtonSound(openShopBtn); }
        if (closeShopBtn != null) { closeShopBtn.onClick.AddListener(CloseShop); AttachButtonSound(closeShopBtn); }
        if (backBtn != null) { backBtn.onClick.AddListener(CloseShop); AttachButtonSound(backBtn); }

        if (upgradeTabBtn != null) { upgradeTabBtn.onClick.AddListener(() => SwitchTab(true)); AttachButtonSound(upgradeTabBtn); }
        if (ticketTabBtn != null) { ticketTabBtn.onClick.AddListener(() => SwitchTab(false)); AttachButtonSound(ticketTabBtn); }

        if (autoClickBtn != null) { autoClickBtn.onClick.AddListener(BuyAutoClick); AttachButtonSound(autoClickBtn); }
        if (autoClickSpeedBtn != null) { autoClickSpeedBtn.onClick.AddListener(BuyAutoClickSpeed); AttachButtonSound(autoClickSpeedBtn); }
        if (coinMultiplierBtn != null) { coinMultiplierBtn.onClick.AddListener(BuyCoinMultiplier); AttachButtonSound(coinMultiplierBtn); }
        if (xpMultiplierBtn != null) { xpMultiplierBtn.onClick.AddListener(BuyXPMultiplier); AttachButtonSound(xpMultiplierBtn); }
        if (clickPowerBtn != null) { clickPowerBtn.onClick.AddListener(BuyClickPower); AttachButtonSound(clickPowerBtn); }
        if (scratchPowerBtn != null) { scratchPowerBtn.onClick.AddListener(BuyScratchPower); AttachButtonSound(scratchPowerBtn); }
        if (luckBtn != null) { luckBtn.onClick.AddListener(BuyLuck); AttachButtonSound(luckBtn); }

        if (ticketBuyButtons != null)
        {
            for (int i = 0; i < ticketBuyButtons.Length; i++)
            {
                int tier = i;
                ticketBuyButtons[i].onClick.AddListener(() => BuyTicket(tier));
                AttachButtonSound(ticketBuyButtons[i]);
            }
        }

        if (shopPanel != null) shopPanel.SetActive(false);
    }

    private void SetupUiAudioSource()
    {
        if (uiAudioSource == null)
            uiAudioSource = gameObject.AddComponent<AudioSource>();

        uiAudioSource.enabled = true;
        uiAudioSource.playOnAwake = uiPlayOnAwake;
        uiAudioSource.loop = false;
        uiAudioSource.spatialBlend = 0f;
        uiAudioSource.volume = uiSoundVolume;
        uiAudioSource.ignoreListenerPause = true;
        uiAudioSource.ignoreListenerVolume = false;
    }

    private void AttachButtonSound(Button btn)
    {
        if (btn == null) return;
        btn.onClick.AddListener(PlayButtonClickSound);
    }

    private void PlayButtonClickSound()
    {
        SetupUiAudioSource();
        if (buttonClickSound != null && uiAudioSource != null)
            uiAudioSource.PlayOneShot(buttonClickSound, uiSoundVolume);
    }

    private void Update()
    {
        if (shopPanel == null || !shopPanel.activeSelf) return;
        data = GameManager.Instance.Data;

        SetupUiAudioSource();

        if (coinText != null) coinText.text = data.coins.ToString("N0") + " xu";
        if (levelText != null)
            levelText.text = "Lv." + data.playerLevel + " " + PlayerData.LEVEL_NAMES[data.playerLevel - 1];

        UpdateButtonStates();
    }

    // ============ MO / DONG ============
    public void OpenShop()
    {
        data = GameManager.Instance.Data;
        shopPanel.SetActive(true);
        SwitchTab(true);
        InitBars();
        UpdateAllUI();
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
    }

    public bool IsOpen()
    {
        return shopPanel != null && shopPanel.activeSelf;
    }

    private void SwitchTab(bool showUpgrades)
    {
        if (upgradePanel != null) upgradePanel.SetActive(showUpgrades);
        if (ticketPanel != null) ticketPanel.SetActive(!showUpgrades);

        if (upgradeTabBtn != null)
            upgradeTabBtn.GetComponent<Image>().color = showUpgrades ?
                new Color(0.2f, 0.8f, 0.2f) : new Color(0.3f, 0.3f, 0.3f);
        if (ticketTabBtn != null)
            ticketTabBtn.GetComponent<Image>().color = !showUpgrades ?
                new Color(0.2f, 0.8f, 0.2f) : new Color(0.3f, 0.3f, 0.3f);
    }

    // ============ INIT BARS ============
    private void InitBars()
    {
        if (autoClickSpeedBar != null)
            autoClickSpeedBar.Initialize(data.autoClickSpeedLevel, shopData.autoClickSpeedMaxLevel);
        if (coinMultiplierBar != null)
            coinMultiplierBar.Initialize(data.coinMultiplierLevel, shopData.coinMultiplierMaxLevel);
        if (xpMultiplierBar != null)
            xpMultiplierBar.Initialize(data.xpMultiplierLevel, shopData.xpMultiplierMaxLevel);
        if (clickPowerBar != null)
            clickPowerBar.Initialize(data.clickPowerLevel, shopData.clickPowerMaxLevel);
        if (scratchPowerBar != null)
            scratchPowerBar.Initialize(data.scratchPowerLevel, shopData.scratchPowerMaxLevel);
        if (luckBar != null)
            luckBar.Initialize(data.luckLevel, shopData.luckMaxLevel);

        barsInitialized = true;
    }

    // ============ CAP NHAT NUT (du xu = sang, thieu = mo) ============
    private void UpdateButtonStates()
    {
        // Auto Click
        if (autoClickBtn != null && !data.hasAutoClick)
            autoClickBtn.interactable = data.coins >= shopData.autoClickPrice;

        // Auto Click Speed
        if (autoClickSpeedBtn != null)
        {
            if (!data.hasAutoClick)
                autoClickSpeedBtn.interactable = false;
            else if (data.autoClickSpeedLevel < shopData.autoClickSpeedMaxLevel)
                autoClickSpeedBtn.interactable = data.coins >= shopData.autoClickSpeedCosts[data.autoClickSpeedLevel];
        }

        // Nhan Xu
        if (coinMultiplierBtn != null && data.coinMultiplierLevel < shopData.coinMultiplierMaxLevel)
            coinMultiplierBtn.interactable = data.coins >= shopData.coinMultiplierCosts[data.coinMultiplierLevel];

        // XP Multiplier
        if (xpMultiplierBtn != null && data.xpMultiplierLevel < shopData.xpMultiplierMaxLevel)
            xpMultiplierBtn.interactable = data.coins >= shopData.xpMultiplierCosts[data.xpMultiplierLevel];

        // Click Power
        if (clickPowerBtn != null && data.clickPowerLevel < shopData.clickPowerMaxLevel)
            clickPowerBtn.interactable = data.coins >= shopData.clickPowerCosts[data.clickPowerLevel];

        // Scratch Power
        if (scratchPowerBtn != null && data.scratchPowerLevel < shopData.scratchPowerMaxLevel)
            scratchPowerBtn.interactable = data.coins >= shopData.scratchPowerCosts[data.scratchPowerLevel];

        // Luck
        if (luckBtn != null && data.luckLevel < shopData.luckMaxLevel)
            luckBtn.interactable = data.coins >= shopData.luckCosts[data.luckLevel];

        // Tickets
        if (ticketBuyButtons != null)
        {
            for (int i = 0; i < ticketBuyButtons.Length; i++)
            {
                bool unlocked = data.playerLevel >= PlayerData.TICKET_LEVEL_REQ[i];
                bool hasPower = data.scratchPower >= PlayerData.TICKET_POWER_REQ[i];
                bool hasCoins = data.coins >= PlayerData.TICKET_PRICES[i];
                ticketBuyButtons[i].interactable = unlocked && hasPower && hasCoins;
            }
        }
    }

    // ============ MUA HANG ============
    private void BuyAutoClick()
    {
        if (data.hasAutoClick) { ShowToast("Da co Auto Click roi!"); return; }
        if (!data.SpendCoins(shopData.autoClickPrice)) { ShowToast("Khong du xu!"); return; }
        data.hasAutoClick = true;
        GameManager.Instance.SaveGame();
        UpdateAllUI();
        ShowToast("Da mua Auto Click!");
    }

    private void BuyAutoClickSpeed()
    {
        if (!data.hasAutoClick) { ShowToast("Can mua Auto Click truoc!"); return; }
        if (data.autoClickSpeedLevel >= shopData.autoClickSpeedMaxLevel) { ShowToast("Da max cap!"); return; }
        long cost = shopData.autoClickSpeedCosts[data.autoClickSpeedLevel];
        if (!data.SpendCoins(cost)) { ShowToast("Khong du xu!"); return; }
        data.autoClickSpeedLevel++;
        data.autoClickInterval = shopData.autoClickSpeedValues[data.autoClickSpeedLevel - 1];
        GameManager.Instance.SaveGame();
        UpdateAllUI();
        ShowToast("Toc Do Auto cap " + data.autoClickSpeedLevel +
            " (" + data.autoClickInterval.ToString("F2") + "s)");
    }

    private void BuyCoinMultiplier()
    {
        if (data.coinMultiplierLevel >= shopData.coinMultiplierMaxLevel) { ShowToast("Da max cap!"); return; }
        long cost = shopData.coinMultiplierCosts[data.coinMultiplierLevel];
        if (!data.SpendCoins(cost)) { ShowToast("Khong du xu!"); return; }
        data.coinMultiplierLevel++;
        data.coinMultiplier = shopData.coinMultiplierValues[data.coinMultiplierLevel - 1];
        GameManager.Instance.SaveGame();
        UpdateAllUI();
        ShowToast("Nhan Xu cap " + data.coinMultiplierLevel + " (x" + data.coinMultiplier.ToString("F1") + ")");
    }

    private void BuyXPMultiplier()
    {
        if (data.xpMultiplierLevel >= shopData.xpMultiplierMaxLevel) { ShowToast("Da max cap!"); return; }
        long cost = shopData.xpMultiplierCosts[data.xpMultiplierLevel];
        if (!data.SpendCoins(cost)) { ShowToast("Khong du xu!"); return; }
        data.xpMultiplierLevel++;
        data.xpMultiplier = shopData.xpMultiplierValues[data.xpMultiplierLevel - 1];
        GameManager.Instance.SaveGame();
        UpdateAllUI();
        ShowToast("Nhan XP cap " + data.xpMultiplierLevel + " (x" + data.xpMultiplier.ToString("F1") + ")");
    }

    private void BuyClickPower()
    {
        if (data.clickPowerLevel >= shopData.clickPowerMaxLevel) { ShowToast("Da max cap!"); return; }
        long cost = shopData.clickPowerCosts[data.clickPowerLevel];
        if (!data.SpendCoins(cost)) { ShowToast("Khong du xu!"); return; }
        data.clickPowerLevel++;
        data.clickPower = (int)shopData.clickPowerValues[data.clickPowerLevel - 1];
        GameManager.Instance.SaveGame();
        UpdateAllUI();
        ShowToast("Click Power cap " + data.clickPowerLevel + " (+" + data.clickPower + ")");
    }

    private void BuyScratchPower()
    {
        if (data.scratchPowerLevel >= shopData.scratchPowerMaxLevel) { ShowToast("Da max cap!"); return; }
        long cost = shopData.scratchPowerCosts[data.scratchPowerLevel];
        if (!data.SpendCoins(cost)) { ShowToast("Khong du xu!"); return; }
        data.scratchPowerLevel++;
        data.scratchPower = (int)shopData.scratchPowerValues[data.scratchPowerLevel - 1];
        GameManager.Instance.SaveGame();
        UpdateAllUI();
        ShowToast("Scratch Power cap " + data.scratchPowerLevel);
    }

    private void BuyLuck()
    {
        if (data.luckLevel >= shopData.luckMaxLevel) { ShowToast("Da max cap!"); return; }
        long cost = shopData.luckCosts[data.luckLevel];
        if (!data.SpendCoins(cost)) { ShowToast("Khong du xu!"); return; }
        data.luckLevel++;
        data.luck = shopData.luckValues[data.luckLevel - 1];
        GameManager.Instance.SaveGame();
        UpdateAllUI();
        ShowToast("Luck cap " + data.luckLevel);
    }

    private void BuyTicket(int tier)
    {
        if (data.playerLevel < PlayerData.TICKET_LEVEL_REQ[tier])
        { ShowToast("Can cap " + PlayerData.TICKET_LEVEL_REQ[tier]); return; }
        if (data.scratchPower < PlayerData.TICKET_POWER_REQ[tier])
        { ShowToast("Can Scratch Power " + PlayerData.TICKET_POWER_REQ[tier]); return; }
        if (!data.SpendCoins(PlayerData.TICKET_PRICES[tier]))
        { ShowToast("Khong du xu!"); return; }
        data.ticketInventory[tier]++;
        GameManager.Instance.SaveGame();
        UpdateAllUI();
        ShowToast("Da mua " + PlayerData.TICKET_NAMES[tier]);
    }

    // ============ CAP NHAT TOAN BO UI ============
    private void UpdateAllUI()
    {
        if (coinText != null) coinText.text = data.coins.ToString("N0") + " xu";
        if (levelText != null)
            levelText.text = "Lv." + data.playerLevel + " " + PlayerData.LEVEL_NAMES[data.playerLevel - 1];

        // Auto Click
        if (autoClickInfoText != null && autoClickStatusText != null && autoClickBtn != null)
        {
            if (data.hasAutoClick)
            {
                autoClickInfoText.text = "Auto Click: DA MUA\n+" + shopData.autoClickCoinsPerSecond + " xu/giay";
                autoClickStatusText.text = "DA MUA";
                autoClickBtn.interactable = false;
                autoClickBtn.GetComponent<Image>().color = new Color(0.3f, 0.3f, 0.3f);
            }
            else
            {
                autoClickInfoText.text = "Auto Click\n+" + shopData.autoClickCoinsPerSecond + " xu/giay";
                autoClickStatusText.text = shopData.autoClickPrice.ToString("N0") + " xu";
                autoClickBtn.interactable = data.coins >= shopData.autoClickPrice;
                autoClickBtn.GetComponent<Image>().color = new Color(0.9f, 0.5f, 0.1f);
            }
        }

        // Auto Click Speed
        if (autoClickSpeedInfoText != null)
        {
            UpdateUpgradeUI(data.autoClickSpeedLevel, shopData.autoClickSpeedMaxLevel,
                shopData.autoClickSpeedCosts, shopData.autoClickSpeedValues,
                autoClickSpeedInfoText, autoClickSpeedLevelText, autoClickSpeedBar, autoClickSpeedBtn,
                "Toc Do Auto", "");

            if (!data.hasAutoClick && autoClickSpeedBtn != null)
            {
                autoClickSpeedBtn.interactable = false;
                autoClickSpeedInfoText.text = "Toc Do Auto\n[Can mua Auto Click truoc]";
                autoClickSpeedBtn.GetComponent<Image>().color = new Color(0.2f, 0.2f, 0.2f);
            }
        }

        // Nhan Xu
        UpdateUpgradeUI(data.coinMultiplierLevel, shopData.coinMultiplierMaxLevel,
            shopData.coinMultiplierCosts, shopData.coinMultiplierValues,
            coinMultiplierInfoText, coinMultiplierLevelText, coinMultiplierBar, coinMultiplierBtn,
            "Nhan Xu", "x");

        // Nhan XP
        UpdateUpgradeUI(data.xpMultiplierLevel, shopData.xpMultiplierMaxLevel,
            shopData.xpMultiplierCosts, shopData.xpMultiplierValues,
            xpMultiplierInfoText, xpMultiplierLevelText, xpMultiplierBar, xpMultiplierBtn,
            "Nhan XP", "x");

        // Suc Manh Click
        UpdateUpgradeUI(data.clickPowerLevel, shopData.clickPowerMaxLevel,
            shopData.clickPowerCosts, shopData.clickPowerValues,
            clickPowerInfoText, clickPowerLevelText, clickPowerBar, clickPowerBtn,
            "Suc Manh Click", "+");

        // Suc Manh Cao
        UpdateUpgradeUI(data.scratchPowerLevel, shopData.scratchPowerMaxLevel,
            shopData.scratchPowerCosts, shopData.scratchPowerValues,
            scratchPowerInfoText, scratchPowerLevelText, scratchPowerBar, scratchPowerBtn,
            "Suc Manh Cao", "");

        // May Man
        UpdateUpgradeUI(data.luckLevel, shopData.luckMaxLevel,
            shopData.luckCosts, shopData.luckValues,
            luckInfoText, luckLevelText, luckBar, luckBtn,
            "May Man", "");

        // Tickets
        if (ticketBuyButtons != null)
        {
            for (int i = 0; i < ticketBuyButtons.Length; i++)
            {
                bool unlocked = data.playerLevel >= PlayerData.TICKET_LEVEL_REQ[i];
                bool hasPower = data.scratchPower >= PlayerData.TICKET_POWER_REQ[i];
                bool hasCoins = data.coins >= PlayerData.TICKET_PRICES[i];
                ticketBuyButtons[i].interactable = unlocked && hasPower && hasCoins;

                string status = "";
                if (!unlocked) status = " [Can Lv." + PlayerData.TICKET_LEVEL_REQ[i] + "]";
                else if (!hasPower) status = " [Can Power " + PlayerData.TICKET_POWER_REQ[i] + "]";

                if (ticketInfoTexts != null && i < ticketInfoTexts.Length && ticketInfoTexts[i] != null)
                    ticketInfoTexts[i].text = PlayerData.TICKET_NAMES[i] + "\n" +
                        PlayerData.TICKET_PRICES[i].ToString("N0") + " xu" + status;

                if (ticketCountTexts != null && i < ticketCountTexts.Length && ticketCountTexts[i] != null)
                    ticketCountTexts[i].text = "x" + data.ticketInventory[i];
            }
        }
    }

    // ============ CAP NHAT 1 UPGRADE ============
    private void UpdateUpgradeUI(int currentLvl, int maxLvl, long[] costs, float[] values,
        TextMeshProUGUI infoText, TextMeshProUGUI lvlText, MicroBarWrapper bar, Button btn,
        string upgradeName, string prefix)
    {
        if (infoText == null || btn == null) return;

        bool isMaxed = currentLvl >= maxLvl;

        // Level text
        if (lvlText != null)
            lvlText.text = "Cap " + currentLvl + "/" + maxLvl;

        // MicroBar
        if (bar != null)
            bar.UpdateValue(currentLvl, maxLvl);

        // Info text + button
        if (isMaxed)
        {
            infoText.text = upgradeName + ": MAX\nHien tai: " + prefix + values[maxLvl - 1].ToString("F1");
            btn.interactable = false;
            btn.GetComponent<Image>().color = new Color(0.3f, 0.3f, 0.3f);
        }
        else
        {
            string current = currentLvl > 0 ? prefix + values[currentLvl - 1].ToString("F1") : prefix + "1.0";
            string next = prefix + values[currentLvl].ToString("F1");
            long nextCost = costs[currentLvl];
            infoText.text = upgradeName + "\n" + current + " > " + next +
                "\nGia: " + nextCost.ToString("N0") + " xu";
            btn.interactable = data.coins >= nextCost;
            btn.GetComponent<Image>().color = data.coins >= nextCost ?
                new Color(0.2f, 0.6f, 1f) : new Color(0.4f, 0.4f, 0.4f);
        }
    }

    // ============ TOAST ============
    private void ShowToast(string msg)
    {
        if (toastPanel == null || toastText == null) return;
        toastText.text = msg;
        toastPanel.SetActive(true);
        CancelInvoke(nameof(HideToast));
        Invoke(nameof(HideToast), 2f);
    }

    private void HideToast()
    {
        if (toastPanel != null) toastPanel.SetActive(false);
    }
}