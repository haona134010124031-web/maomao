using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EggClickController : MonoBehaviour
{
    [Header("Egg")]
    [SerializeField] private Button eggButton;
    [SerializeField] private RectTransform eggTransform;
    [SerializeField] private Image eggImage;

    [Header("Egg Crack")]
    [SerializeField] private EggCrackController eggCrack;

    [Header("Egg 3D")]
    [SerializeField] private Egg3DController egg3D;

    [Header("Rainbow")]
    [SerializeField] private float rainbowSpeed = 2f;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private TextMeshProUGUI clickPowerText;
    [SerializeField] private TextMeshProUGUI cpsText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI autoClickText;
    [SerializeField] private TextMeshProUGUI multiplierText;
    [SerializeField] private TextMeshProUGUI luckyStatusText;
    [SerializeField] private TextMeshProUGUI crackStageText;

    [Header("MicroBar")]
    [SerializeField] private MicroBarWrapper levelMicroBar;
    [SerializeField] private MicroBarWrapper crackMicroBar;

    [Header("Floating Text")]
    [SerializeField] private GameObject floatingTextPrefab;
    [SerializeField] private Transform floatingTextParent;

    [Header("Particles")]
    [SerializeField] private ParticleSystem clickParticles;

    [Header("Navigation")]
    [SerializeField] private Button backBtn;
    [SerializeField] private Button shopBtn;

    [Header("XP")]
    [SerializeField] private int xpPerClickOverride = -1; // -1 = use PlayerData.xpPerClick

    [Header("Sound")]
    [SerializeField] private AudioClip levelUpSound;
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField][Range(0f,1f)] private float uiSoundVolume = 0.6f;
    [SerializeField] private bool uiPlayOnAwake = false;

    private PlayerData data;
    private Vector3 originalScale;
    private int clickCount = 0;
    private float cpsTimer = 0f;
    private int cpsCounter = 0;
    private float autoClickTimer = 0f;

    private bool isLucky = false;
    private float hue = 0f;
    private Color originalEggColor = Color.white;
    private bool isAnimating = false;

    private AudioSource uiAudioSource;
    private int lastLevelSfxLevel = 0;

    private void Start()
    {
        data = GameManager.Instance.Data;

        lastLevelSfxLevel = data.playerLevel;

        uiAudioSource = gameObject.AddComponent<AudioSource>();
        uiAudioSource.playOnAwake = uiPlayOnAwake;
        uiAudioSource.spatialBlend = 0f;
        uiAudioSource.volume = uiSoundVolume;

        if (eggTransform != null)
            originalScale = eggTransform.localScale;

        if (eggImage != null)
            originalEggColor = eggImage.color;

        if (eggButton != null)
            eggButton.onClick.AddListener(OnEggClick);

        if (backBtn != null)
        {
            AttachButtonSound(backBtn);
            backBtn.onClick.AddListener(() =>
                UnityEngine.SceneManagement.SceneManager.LoadScene("MenuScene"));
        }

        if (shopBtn != null)
            AttachButtonSound(shopBtn);

        if (luckyStatusText != null)
            luckyStatusText.gameObject.SetActive(false);

        InitBars();
        UpdateUI();
    }

    private void AttachButtonSound(Button btn)
    {
        if (btn == null) return;
        btn.onClick.AddListener(PlayButtonClickSound);
    }

    private void PlayButtonClickSound()
    {
        if (buttonClickSound != null && uiAudioSource != null)
            uiAudioSource.PlayOneShot(buttonClickSound, uiSoundVolume);
    }

    private void PlayLevelUpSound()
    {
        if (levelUpSound != null && uiAudioSource != null)
            uiAudioSource.PlayOneShot(levelUpSound, uiSoundVolume);
    }

    private void InitBars()
    {
        if (levelMicroBar != null)
        {
            if (data.playerLevel < PlayerData.LEVEL_NAMES.Length)
            {
                float currentXP = data.GetCurrentXP();
                float maxXP = data.GetXPToNextLevel();
                levelMicroBar.Initialize(currentXP, maxXP);
            }
            else
            {
                levelMicroBar.Initialize(1, 1);
            }
        }

        if (crackMicroBar != null)
            crackMicroBar.Initialize(0, DebugPanel.DebugClicksToBreak);
    }

    private void Update()
    {
        data = GameManager.Instance.Data;

        if (uiAudioSource == null)
        {
            uiAudioSource = gameObject.AddComponent<AudioSource>();
            uiAudioSource.playOnAwake = uiPlayOnAwake;
            uiAudioSource.spatialBlend = 0f;
            uiAudioSource.volume = uiSoundVolume;
        }

        if (data.playerLevel < lastLevelSfxLevel)
        {
            lastLevelSfxLevel = data.playerLevel;
        }
        else if (data.playerLevel > lastLevelSfxLevel)
        {
            PlayLevelUpSound();
            lastLevelSfxLevel = data.playerLevel;
        }

        cpsTimer += Time.deltaTime;
        if (cpsTimer >= 1f)
        {
            if (cpsText != null) cpsText.text = cpsCounter + " xu/giay";
            cpsCounter = 0;
            cpsTimer = 0f;
        }

        if (data.hasAutoClick)
        {
            autoClickTimer += Time.deltaTime;
            if (autoClickTimer >= data.autoClickInterval)
            {
                autoClickTimer = 0f;
                OnEggClick();
            }
        }

        if (eggImage != null && isLucky)
        {
            hue += rainbowSpeed * Time.deltaTime;
            if (hue > 1f) hue -= 1f;
            eggImage.color = Color.HSVToRGB(hue, 0.8f, 1f);

            if (luckyStatusText != null && luckyStatusText.gameObject.activeSelf)
            {
                float textHue = hue + 0.3f;
                if (textHue > 1f) textHue -= 1f;
                luckyStatusText.color = Color.HSVToRGB(textHue, 0.8f, 1f);
            }
        }

        UpdateUI();
    }

    public void OnEggClick()
    {
        int xpGain = xpPerClickOverride > 0 ? xpPerClickOverride : data.xpPerClick;

        if (isLucky)
        {
            int earned = data.clickPower * 2;
            data.AddCoins(earned);
            data.GainXP(xpGain);
            int displayAmount = (int)(earned * data.coinMultiplier);
            cpsCounter += displayAmount;
            SpawnFloatingText("MAY MAN! +" + displayAmount, new Color(1f, 0.85f, 0f));
            isLucky = false;
            if (eggImage != null) eggImage.color = originalEggColor;
            if (luckyStatusText != null) luckyStatusText.gameObject.SetActive(false);
            DoPunchEgg(1.3f);
            if (egg3D != null) egg3D.OnLuckyHit();
            return;
        }

        int normalEarned = data.clickPower;
        data.AddCoins(normalEarned);
        data.GainXP(xpGain);
        int normalDisplay = (int)(normalEarned * data.coinMultiplier);
        cpsCounter += normalDisplay;
        clickCount++;
        SpawnFloatingText("+" + normalDisplay, Color.white);
        DoPunchEgg(0.85f);

        if (clickParticles != null) clickParticles.Play();
        if (egg3D != null) egg3D.OnEggClicked();

        float luckyChance = data.luck * 0.005f;
        if (Random.value < luckyChance)
        {
            isLucky = true;
            hue = 0f;
            if (luckyStatusText != null)
            {
                luckyStatusText.gameObject.SetActive(true);
                luckyStatusText.text = "TRUNG MAY MAN! Bam de nhan!";
            }
        }

        HandleEggCrack();
        if (clickCount % 50 == 0) data.Save();
    }

    private void HandleEggCrack()
    {
        int clicksNeeded = DebugPanel.DebugClicksToBreak;
        float crackProgress = Mathf.Clamp01((float)clickCount / clicksNeeded);

        if (eggCrack != null) eggCrack.UpdateCrack(crackProgress);

        if (crackMicroBar != null)
            crackMicroBar.UpdateValue(clickCount, clicksNeeded);

        if (crackStageText != null && eggCrack != null)
        {
            int stage = eggCrack.GetCurrentStage();
            crackStageText.text = stage >= 0 ? "Nut: " + (stage + 1) + "/5" : "";
        }

        if (clickCount >= clicksNeeded)
        {
            clickCount = 0;
            int bonus = data.clickPower * DebugPanel.DebugEggBreakBonus;
            data.AddCoins(bonus);
            int displayBonus = (int)(bonus * data.coinMultiplier);
            SpawnFloatingText("TRUNG VO! +" + displayBonus, Color.cyan);

            if (eggCrack != null) eggCrack.ResetCrack();
            if (crackStageText != null) crackStageText.text = "";

            if (crackMicroBar != null)
                crackMicroBar.ResetBar(DebugPanel.DebugClicksToBreak);

            isLucky = false;
            if (eggImage != null) eggImage.color = originalEggColor;
            if (luckyStatusText != null) luckyStatusText.gameObject.SetActive(false);

            SimpleTween.Cancel(eggTransform.gameObject);
            isAnimating = true;
            eggTransform.localScale = originalScale;
            SimpleTween.Scale(eggTransform.gameObject, originalScale * 0.2f, 0.15f, () =>
            {
                SimpleTween.Scale(eggTransform.gameObject, originalScale, 0.3f, () =>
                {
                    eggTransform.localScale = originalScale;
                    isAnimating = false;
                });
            });

            if (egg3D != null) egg3D.OnEggBreak();
        }
    }

    private void DoPunchEgg(float scaleMultiplier)
    {
        if (eggTransform == null) return;
        if (isAnimating) return;
        isAnimating = true;
        SimpleTween.Cancel(eggTransform.gameObject);
        eggTransform.localScale = originalScale;

        if (scaleMultiplier < 1f)
        {
            SimpleTween.Scale(eggTransform.gameObject, originalScale * scaleMultiplier, 0.04f, () =>
            {
                SimpleTween.Scale(eggTransform.gameObject, originalScale, 0.12f, () =>
                {
                    eggTransform.localScale = originalScale;
                    isAnimating = false;
                });
            });
        }
        else
        {
            SimpleTween.Scale(eggTransform.gameObject, originalScale * scaleMultiplier, 0.08f, () =>
            {
                SimpleTween.Scale(eggTransform.gameObject, originalScale, 0.2f, () =>
                {
                    eggTransform.localScale = originalScale;
                    isAnimating = false;
                });
            });
        }
    }

    private void SpawnFloatingText(string text, Color color)
    {
        if (floatingTextPrefab == null || floatingTextParent == null) return;
        Vector3 pos = floatingTextParent.position + new Vector3(
            Random.Range(-80f, 80f), Random.Range(50f, 120f), 0);
        GameObject obj = Instantiate(floatingTextPrefab, pos, Quaternion.identity, floatingTextParent);
        FloatingText ft = obj.GetComponent<FloatingText>();
        if (ft != null) ft.Setup(text, color);
    }

    private void UpdateUI()
    {
        if (coinText != null) coinText.text = data.coins.ToString("N0");
        if (clickPowerText != null) clickPowerText.text = "Suc manh: " + data.clickPower;
        if (levelText != null)
        {
            int levelIndex = Mathf.Clamp(data.playerLevel - 1, 0, PlayerData.LEVEL_NAMES.Length - 1);
            levelText.text = "Lv." + data.playerLevel + " " + PlayerData.LEVEL_NAMES[levelIndex];
        }
        if (autoClickText != null)
            autoClickText.text = data.hasAutoClick ? "Auto: ON (" + data.autoClickInterval.ToString("F2") + "s)" : "";
        if (multiplierText != null)
            multiplierText.text = data.coinMultiplier > 1f ? "x" + data.coinMultiplier.ToString("F1") : "";

        if (levelMicroBar != null)
        {
            if (data.playerLevel < PlayerData.LEVEL_NAMES.Length)
            {
                float currentXP = data.GetCurrentXP();
                float maxXP = data.GetXPToNextLevel();
                levelMicroBar.UpdateValue(currentXP, maxXP);
            }
            else
            {
                levelMicroBar.UpdateValue(1, 1);
            }
        }
    }
}
