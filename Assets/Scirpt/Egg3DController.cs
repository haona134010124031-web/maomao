using UnityEngine;

public class Egg3DController : MonoBehaviour
{
    [Header("Rotation")]
    [SerializeField] private float rotateSpeed = 40f;

    [Header("Rainbow")]
    [SerializeField] private float rainbowSpeed = 0.5f;      // Toc do doi mau (thap = cham, dep)
    [SerializeField] private float saturation = 0.7f;         // Do dam mau (0-1)
    [SerializeField] private float brightness = 0.95f;        // Do sang (0-1)
    [SerializeField] private bool rainbowEnabled = true;      // Bat/tat cau vong

    [Header("Click Effect")]
    [SerializeField] private float punchScale = 1.3f;
    [SerializeField] private float punchDuration = 0.15f;

    [Header("Sound")]
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private AudioClip breakSound;
    [SerializeField] private AudioClip luckySound;
    [SerializeField] private AudioClip sparkleSound;
    [SerializeField][Range(0f, 1f)] private float volume = 0.5f;

    private AudioSource audioSource;
    private Vector3 originalScale;
    private bool isPunching = false;
    private Material eggMaterial;

    // Rainbow
    private float hue = 0f;

    // Sparkle (may man)
    private bool isSparkling = false;
    private float sparkleTimer = 0f;
    private float sparkleDuration = 0.8f;
    private float sparkleSpeed = 20f;

    private void Start()
    {
        originalScale = transform.localScale;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.volume = volume;

        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            eggMaterial = rend.material;
        }
    }

    private void Update()
    {
        // Xoay
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.Self);

        if (eggMaterial == null) return;

        // Uu tien: sparkle > rainbow
        if (isSparkling)
        {
            UpdateSparkle();
        }
        else if (rainbowEnabled)
        {
            UpdateRainbow();
        }
    }

    // ============ CAU VONG ============
    private void UpdateRainbow()
    {
        hue += rainbowSpeed * Time.deltaTime;
        if (hue > 1f) hue -= 1f;

        Color rainbowColor = Color.HSVToRGB(hue, saturation, brightness);
        eggMaterial.color = rainbowColor;
    }

    // ============ SPARKLE (may man) ============
    private void UpdateSparkle()
    {
        sparkleTimer += Time.deltaTime;

        // Nhap nhay nhanh giua trang sang va vang
        float t = Mathf.PingPong(sparkleTimer * sparkleSpeed, 1f);
        Color sparkleColor = Color.Lerp(Color.white, new Color(1f, 0.85f, 0f), t);
        eggMaterial.color = sparkleColor;

        if (sparkleTimer >= sparkleDuration)
        {
            StopSparkle();
        }
    }

    // ============ CLICK BINH THUONG ============
    public void OnEggClicked()
    {
        PlaySound(clickSound);

        if (!isPunching)
        {
            isPunching = true;
            SimpleTween.Scale(gameObject, originalScale * punchScale, punchDuration * 0.3f, () =>
            {
                SimpleTween.Scale(gameObject, originalScale, punchDuration * 0.7f, () =>
                {
                    isPunching = false;
                });
            });
        }
    }

    // ============ BAO HIEU MAY MAN ============
    public void StartSparkle()
    {
        isSparkling = true;
        sparkleTimer = 0f;
        PlaySound(sparkleSound);
    }

    public void StopSparkle()
    {
        isSparkling = false;
        sparkleTimer = 0f;
    }

    // ============ TRUNG MAY MAN ============
    public void OnLuckyHit()
    {
        PlaySound(luckySound);
        StopSparkle();

        // Flash trang > vang > ve cau vong
        if (eggMaterial != null)
            eggMaterial.color = Color.white;

        Invoke(nameof(FlashToGold), 0.1f);

        if (!isPunching)
        {
            isPunching = true;
            SimpleTween.Scale(gameObject, originalScale * 1.5f, 0.1f, () =>
            {
                SimpleTween.Scale(gameObject, originalScale, 0.3f, () =>
                {
                    isPunching = false;
                });
            });
        }
    }

    private void FlashToGold()
    {
        if (eggMaterial != null)
            eggMaterial.color = new Color(1f, 0.85f, 0f);
        // Khong can ResetColor, rainbow se tu tiep tuc trong Update
    }

    // ============ VET NUT ============
    public void ShowCrack(float progress)
    {
        // Giam brightness khi gan vo
        brightness = Mathf.Lerp(0.95f, 0.4f, progress);
        saturation = Mathf.Lerp(0.7f, 1f, progress);
    }

    // ============ TRUNG VO ============
    public void OnEggBreak()
    {
        PlaySound(breakSound);
        StopSparkle();

        SimpleTween.Scale(gameObject, Vector3.zero, 0.3f, () =>
        {
            // Reset ve sáng
            brightness = 0.95f;
            saturation = 0.7f;

            transform.localScale = Vector3.zero;
            SimpleTween.Scale(gameObject, originalScale, 0.5f);
        });
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(clip, volume);
        }
    }
}