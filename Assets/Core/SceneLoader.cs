using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    [SerializeField] private CanvasGroup fadePanel;
    [SerializeField] private float fadeDuration = 0.3f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(FadeAndLoad(sceneName));
    }

    private IEnumerator FadeAndLoad(string sceneName)
    {
        if (fadePanel != null)
        {
            yield return StartCoroutine(Fade(0f, 1f));
        }

        SceneManager.LoadScene(sceneName);

        if (fadePanel != null)
        {
            yield return StartCoroutine(Fade(1f, 0f));
        }
    }

    private IEnumerator Fade(float from, float to)
    {
        float elapsed = 0f;
        fadePanel.blocksRaycasts = true;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadePanel.alpha = Mathf.Lerp(from, to, elapsed / fadeDuration);
            yield return null;
        }
        fadePanel.alpha = to;
        fadePanel.blocksRaycasts = (to > 0.5f);
    }

    // Shortcut methods
    public void LoadMenu() => LoadScene("MenuScene");
    public void LoadEggClick() => LoadScene("EggClickScene");
    public void LoadShop() => LoadScene("ShopScene");
    public void LoadScratch() => LoadScene("ScratchScene");
}