// Shop data
using UnityEngine;

[System.Serializable]
public class ShopUpgrade
{
    public string name;
    public int maxLevel;
    public int currentLevel;
    public long[] costs;
    public float[] values;

    public bool IsMaxed => currentLevel >= maxLevel;
    public long NextCost => IsMaxed ? 0 : costs[currentLevel];
    public float CurrentValue => currentLevel > 0 ? values[currentLevel - 1] : 0;
    public float NextValue => IsMaxed ? values[maxLevel - 1] : values[currentLevel];
}

[CreateAssetMenu(fileName = "ShopData", menuName = "Game/Shop Data")]
public class ShopData : ScriptableObject
{
    [Header("=== AUTO CLICK ===")]
    public long autoClickPrice = 100;
    public int autoClickCoinsPerSecond = 1;

    [Header("=== AUTO CLICK SPEED (10 cap) ===")]
    [Tooltip("Giam thoi gian giua moi auto click")]
    public string autoClickSpeedName = "Toc Do Auto";
    public int autoClickSpeedMaxLevel = 10;
    [Tooltip("Gia moi cap")]
    public long[] autoClickSpeedCosts = { 200, 500, 1000, 2000, 5000, 10000, 20000, 50000, 100000, 250000 };
    [Tooltip("Thoi gian giua moi click (giay). Nho hon = nhanh hon. Mac dinh 1.0s")]
    public float[] autoClickSpeedValues = { 0.8f, 0.65f, 0.5f, 0.4f, 0.3f, 0.25f, 0.2f, 0.15f, 0.1f, 0.05f };

    [Header("=== NHAN XU (10 cap) ===")]
    public string coinMultiplierName = "Nhan Xu";
    public int coinMultiplierMaxLevel = 10;
    public long[] coinMultiplierCosts = { 50, 150, 400, 800, 1500, 3000, 6000, 12000, 25000, 50000 };
    public float[] coinMultiplierValues = { 1.5f, 2.0f, 2.5f, 3.0f, 3.5f, 4.0f, 4.5f, 5.0f, 5.5f, 6.0f };

    [Header("=== SUC MANH CLICK (10 cap) ===")]
    public string clickPowerName = "Suc Manh Click";
    public int clickPowerMaxLevel = 10;
    public long[] clickPowerCosts = { 30, 100, 250, 500, 1000, 2000, 4000, 8000, 16000, 32000 };
    public float[] clickPowerValues = { 2f, 3f, 4f, 5f, 6f, 7f, 8f, 9f, 10f, 11f };

    [Header("=== SCRATCH POWER (10 cap) ===")]
    public string scratchPowerName = "Suc Manh Cao";
    public int scratchPowerMaxLevel = 10;
    public long[] scratchPowerCosts = { 100, 300, 600, 1200, 2500, 5000, 10000, 20000, 40000, 80000 };
    public float[] scratchPowerValues = { 2f, 5f, 10f, 15f, 20f, 25f, 30f, 40f, 50f, 60f };

    [Header("=== XP MULTIPLIER (10 cap) ===")]
    public string xpMultiplierName = "Nhan XP";
    public int xpMultiplierMaxLevel = 10;
    public long[] xpMultiplierCosts = { 150, 400, 900, 1800, 3600, 8000, 16000, 32000, 64000, 128000 };
    public float[] xpMultiplierValues = { 1.5f, 2.0f, 2.5f, 3.0f, 3.5f, 4.0f, 4.5f, 5.0f, 5.5f, 6.0f };

    [Header("=== MAY MAN (10 cap) ===")]
    public string luckName = "May Man";
    public int luckMaxLevel = 10;
    public long[] luckCosts = { 80, 200, 500, 1000, 2000, 4000, 8000, 16000, 32000, 64000 };
    public float[] luckValues = { 1.5f, 2.0f, 3.0f, 4.0f, 5.5f, 7.0f, 9.0f, 12.0f, 15.0f, 20.0f };
}
