using System;
using UnityEngine;

[System.Serializable]
public class PlayerData
{
    public long coins = 0;
    public long totalCoinsEarned = 0;
    public int playerLevel = 1;
    public int scratchPower = 1;
    public float luck = 1f;
    public int clickPower = 1;
    public int[] ticketInventory = new int[5];

    // Shop upgrade levels
    public bool hasAutoClick = false;
    public int coinMultiplierLevel = 0;
    public int xpMultiplierLevel = 0;
    public int clickPowerLevel = 0;
    public int scratchPowerLevel = 0;
    public int luckLevel = 0;
    public int autoClickSpeedLevel = 0;
    public float autoClickInterval = 1.0f;

    public float coinMultiplier = 1.0f;
    public float xpMultiplier = 1.0f;

    // XP
    public int currentXP = 0;
    public int xpPerClick = 1;
    public int[] xpRequirements = { 10, 150, 1000, 5000, 25000, 100000, 500000 };

    public static readonly string[] LEVEL_NAMES = { "Tap Su", "Nghiep Du", "Chuyen Nghiep", "Cao Thu", "Huyen Thoai", "Hacker", "Clicker" };
    public static readonly int[] TICKET_PRICES = { 100, 500, 2000, 10000, 50000 };
    public static readonly int[] TICKET_POWER_REQ = { 1, 5, 15, 30, 50 };
    public static readonly int[] TICKET_LEVEL_REQ = { 1, 2, 3, 4, 5 };
    public static readonly string[] TICKET_NAMES = { "Ve Dong", "Ve Bac", "Ve Vang", "Ve Kim Cuong", "Ve Huyen Thoai" };
    public static readonly Color[] TICKET_COLORS = {
        new Color(0.80f, 0.50f, 0.20f),
        new Color(0.75f, 0.75f, 0.75f),
        new Color(1.00f, 0.84f, 0.00f),
        new Color(0.00f, 0.75f, 1.00f),
        new Color(0.80f, 0.00f, 1.00f)
    };

    public void AddCoins(long amount)
    {
        long finalAmount = (long)(amount * coinMultiplier);
        coins += finalAmount;
        totalCoinsEarned += finalAmount;
    }

    public bool SpendCoins(long amount)
    {
        if (coins < amount) return false;
        coins -= amount;
        return true;
    }

    // Level is now XP-based; this is kept for compatibility only.
    private void UpdateLevel() { }

    public void GainXP(int amount)
    {
        if (amount <= 0) return;

        int finalAmount = Mathf.CeilToInt(amount * Mathf.Max(1f, xpMultiplier));

        if (playerLevel >= LEVEL_NAMES.Length)
        {
            currentXP = GetXPToNextLevel();
            return;
        }

        currentXP += finalAmount;

        while (playerLevel < LEVEL_NAMES.Length && currentXP >= GetXPToNextLevel())
        {
            currentXP -= GetXPToNextLevel();
            playerLevel++;

            if (playerLevel >= LEVEL_NAMES.Length)
            {
                currentXP = GetXPToNextLevel();
                break;
            }
        }
    }

    private int GetXPRequirementForLevelIndex(int levelIndex)
    {
        if (xpRequirements == null || xpRequirements.Length == 0) return 1;
        levelIndex = Mathf.Clamp(levelIndex, 0, xpRequirements.Length - 1);
        int req = xpRequirements[levelIndex];
        return req > 0 ? req : 1;
    }

    public int GetXPToNextLevel()
    {
        if (playerLevel >= LEVEL_NAMES.Length)
            return GetXPRequirementForLevelIndex(LEVEL_NAMES.Length - 1);
        return GetXPRequirementForLevelIndex(playerLevel - 1);
    }

    public int GetCurrentXP()
    {
        if (playerLevel >= LEVEL_NAMES.Length)
            return GetXPToNextLevel();
        return currentXP;
    }

    public float GetLevelProgress()
    {
        if (playerLevel >= LEVEL_NAMES.Length) return 1f;
        int xpNeeded = GetXPToNextLevel();
        return xpNeeded <= 0 ? 0f : Mathf.Clamp01((float)currentXP / xpNeeded);
    }

    public void SetXPRequirements(int[] newReq)
    {
        if (newReq == null || newReq.Length == 0) return;
        xpRequirements = newReq;
    }

    public void Save()
    {
        string json = JsonUtility.ToJson(this);
        PlayerPrefs.SetString("PlayerData", json);
        PlayerPrefs.Save();
    }

    public static PlayerData Load()
    {
        if (PlayerPrefs.HasKey("PlayerData"))
        {
            string json = PlayerPrefs.GetString("PlayerData");
            return JsonUtility.FromJson<PlayerData>(json);
        }
        return new PlayerData();
    }

    public static void DeleteSave()
    {
        PlayerPrefs.DeleteKey("PlayerData");
    }
}
