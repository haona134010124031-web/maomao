using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class EggCrackController : MonoBehaviour
{
    [Header("Crack Overlay (1 Image de hien vet nut)")]
    [SerializeField] private Image crackOverlayImage;

    [Header("Settings")]
    [SerializeField] private int textureSize = 256;

    [Header("Rung khi chuyen giai doan")]
    [SerializeField] private float shakeAmount = 5f;
    [SerializeField] private float shakeDuration = 0.15f;

    private Texture2D[] crackTextures;
    private Sprite[] crackSprites;
    private int currentStage = -1;
    private const int TOTAL_STAGES = 5;

    private void Awake()
    {
        GenerateCracks();
        ResetCrack();
    }

    private void GenerateCracks()
    {
        crackTextures = CrackGenerator.GenerateCrackTextures(textureSize, textureSize, TOTAL_STAGES);
        crackSprites = new Sprite[TOTAL_STAGES];

        for (int i = 0; i < TOTAL_STAGES; i++)
        {
            crackSprites[i] = Sprite.Create(
                crackTextures[i],
                new Rect(0, 0, textureSize, textureSize),
                new Vector2(0.5f, 0.5f),
                100f
            );
        }
    }

    public void UpdateCrack(float progress)
    {
        int stage = Mathf.Clamp((int)(progress * TOTAL_STAGES), 0, TOTAL_STAGES - 1);

        if (stage != currentStage && progress > 0f)
        {
            currentStage = stage;
            ShowCrackStage(stage);
        }
    }

    private void ShowCrackStage(int stage)
    {
        if (crackOverlayImage == null) return;

        crackOverlayImage.gameObject.SetActive(true);
        crackOverlayImage.sprite = crackSprites[stage];
        crackOverlayImage.color = Color.white;

        // Rung bang Coroutine thay vi SimpleTween.Move
        StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ShakeRoutine()
    {
        if (crackOverlayImage == null) yield break;

        RectTransform rt = crackOverlayImage.GetComponent<RectTransform>();
        if (rt == null) yield break;

        Vector3 originalPos = rt.localPosition;
        float timer = 0f;

        while (timer < shakeDuration)
        {
            float offsetX = Random.Range(-shakeAmount, shakeAmount);
            float offsetY = Random.Range(-shakeAmount, shakeAmount);
            rt.localPosition = originalPos + new Vector3(offsetX, offsetY, 0);

            timer += Time.deltaTime;
            yield return null;
        }

        rt.localPosition = originalPos;
    }

    public void ResetCrack()
    {
        currentStage = -1;
        if (crackOverlayImage != null)
        {
            crackOverlayImage.gameObject.SetActive(false);
            crackOverlayImage.sprite = null;
        }
    }

    public int GetCurrentStage()
    {
        return currentStage;
    }
}