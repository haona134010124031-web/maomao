using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DebugPanel : MonoBehaviour
{
    [Header("Toggle")]
    [SerializeField] private Button toggleBtn;
    [SerializeField] private GameObject panel;

    [Header("Display")]
    [SerializeField] private TextMeshProUGUI infoText;

    [Header("Click Power")]
    [SerializeField] private TMP_InputField clickPowerInput;
    [SerializeField] private Button setClickPowerBtn;

    [Header("Add Coins")]
    [SerializeField] private TMP_InputField addCoinsInput;
    [SerializeField] private Button addCoinsBtn;

    [Header("Scratch Power")]
    [SerializeField] private TMP_InputField scratchPowerInput;
    [SerializeField] private Button setScratchPowerBtn;

    [Header("Luck")]
    [SerializeField] private TMP_InputField luckInput;
    [SerializeField] private Button setLuckBtn;

    [Header("Egg Break")]
    [SerializeField] private TMP_InputField eggBreakBonusInput;
    [SerializeField] private TMP_InputField clicksToBreakInput;
    [SerializeField] private Button setEggBreakBtn;

    [Header("Actions")]
    [SerializeField] private Button resetDataBtn;
    [SerializeField] private Button addTicketsBtn;
    [SerializeField] private Button maxStatsBtn;

    [Header("XP")]
    [SerializeField] private TMP_InputField xpRequirementsInput; // nhap: 10,20,30
    [SerializeField] private Button setXPReqBtn;
    [SerializeField] private TMP_InputField xpPerClickInput;
    [SerializeField] private Button setXPPerClickBtn;

    // Luu gia tri egg break de EggClickController doc
    public static int DebugEggBreakBonus = 50;
    public static int DebugClicksToBreak = 100;

    private bool isOpen = false;

    private void Start()
    {
        panel.SetActive(false);

        toggleBtn.onClick.AddListener(TogglePanel);
        setClickPowerBtn.onClick.AddListener(SetClickPower);
        addCoinsBtn.onClick.AddListener(AddCoins);
        setScratchPowerBtn.onClick.AddListener(SetScratchPower);
        setLuckBtn.onClick.AddListener(SetLuck);
        setEggBreakBtn.onClick.AddListener(SetEggBreak);
        resetDataBtn.onClick.AddListener(ResetData);
        addTicketsBtn.onClick.AddListener(AddAllTickets);
        maxStatsBtn.onClick.AddListener(MaxAllStats);
        if (setXPReqBtn != null) setXPReqBtn.onClick.AddListener(SetXPRequirements);
        if (setXPPerClickBtn != null) setXPPerClickBtn.onClick.AddListener(SetXPPerClick);

        UpdateInfo();
    }

    private void Update()
    {
        if (isOpen) UpdateInfo();
    }

    private void TogglePanel()
    {
        isOpen = !isOpen;
        panel.SetActive(isOpen);
    }

    private void UpdateInfo()
    {
        if (GameManager.Instance == null || infoText == null) return;
        PlayerData d = GameManager.Instance.Data;

        infoText.text =
            "=== THONG TIN HIEN TAI ===\n" +
            "Xu: " + d.coins.ToString("N0") + "\n" +
            "Tong xu: " + d.totalCoinsEarned.ToString("N0") + "\n" +
            "Cap: " + d.playerLevel + " (XP: " + d.currentXP + "/" + d.GetXPToNextLevel() + ")\n" +
            "XP per click: " + d.xpPerClick + "\n" +
            "XP multiplier: x" + d.xpMultiplier.ToString("F1") + "\n" +
            "Click Power: " + d.clickPower + "\n" +
            "Scratch Power: " + d.scratchPower + "\n" +
            "Luck: " + d.luck.ToString("F1") + "\n" +
            "Ve: " + d.ticketInventory[0] + "/" + d.ticketInventory[1] + "/" +
            d.ticketInventory[2] + "/" + d.ticketInventory[3] + "/" + d.ticketInventory[4] + "\n" +
            "Egg Break Bonus: " + DebugEggBreakBonus + "\n" +
            "Clicks To Break: " + DebugClicksToBreak;
    }

    private void SetClickPower()
    {
        if (int.TryParse(clickPowerInput.text, out int val))
        {
            GameManager.Instance.Data.clickPower = val;
            GameManager.Instance.SaveGame();
            Debug.Log("Click Power set: " + val);
        }
    }

    private void AddCoins()
    {
        if (long.TryParse(addCoinsInput.text, out long val))
        {
            GameManager.Instance.Data.AddCoins(val);
            GameManager.Instance.SaveGame();
            Debug.Log("Added " + val + " xu");
        }
    }

    private void SetScratchPower()
    {
        if (int.TryParse(scratchPowerInput.text, out int val))
        {
            GameManager.Instance.Data.scratchPower = val;
            GameManager.Instance.SaveGame();
            Debug.Log("Scratch Power set: " + val);
        }
    }

    private void SetLuck()
    {
        if (float.TryParse(luckInput.text, out float val))
        {
            GameManager.Instance.Data.luck = val;
            GameManager.Instance.SaveGame();
            Debug.Log("Luck set: " + val);
        }
    }

    private void SetXPRequirements()
    {
        if (xpRequirementsInput == null) return;
        string raw = xpRequirementsInput.text;
        if (string.IsNullOrWhiteSpace(raw)) return;

        string[] parts = raw.Split(',');
        var list = new System.Collections.Generic.List<int>();
        foreach (var p in parts)
        {
            if (int.TryParse(p.Trim(), out int v) && v > 0)
                list.Add(v);
        }
        if (list.Count == 0) return;

        GameManager.Instance.Data.SetXPRequirements(list.ToArray());
        GameManager.Instance.SaveGame();
        Debug.Log("XP requirements set: " + raw);
    }

    private void SetXPPerClick()
    {
        if (xpPerClickInput == null) return;
        if (int.TryParse(xpPerClickInput.text, out int val))
        {
            GameManager.Instance.Data.xpPerClick = Mathf.Max(1, val);
            GameManager.Instance.SaveGame();
            Debug.Log("XP per click set: " + GameManager.Instance.Data.xpPerClick);
        }
    }

    private void SetEggBreak()
    {
        if (int.TryParse(eggBreakBonusInput.text, out int bonus))
            DebugEggBreakBonus = bonus;

        if (int.TryParse(clicksToBreakInput.text, out int clicks))
            DebugClicksToBreak = clicks;

        Debug.Log("Egg Break Bonus: " + DebugEggBreakBonus + " | Clicks: " + DebugClicksToBreak);
    }

    private void ResetData()
    {
        PlayerData.DeleteSave();
        GameManager.Instance.Data = new PlayerData();
        GameManager.Instance.SaveGame();
        Debug.Log("DA RESET TOAN BO DU LIEU!");
    }

    private void AddAllTickets()
    {
        PlayerData d = GameManager.Instance.Data;
        for (int i = 0; i < d.ticketInventory.Length; i++)
        {
            d.ticketInventory[i] += 10;
        }
        GameManager.Instance.SaveGame();
        Debug.Log("Da them 10 ve moi loai");
    }

    private void MaxAllStats()
    {
        PlayerData d = GameManager.Instance.Data;
        d.coins = 999999;
        d.totalCoinsEarned = 999999;
        d.clickPower = 100;
        d.scratchPower = 100;
        d.luck = 50f;
        d.playerLevel = 5;
        for (int i = 0; i < d.ticketInventory.Length; i++)
            d.ticketInventory[i] = 99;
        GameManager.Instance.SaveGame();
        Debug.Log("DA MAX TOAN BO STATS!");
    }
}