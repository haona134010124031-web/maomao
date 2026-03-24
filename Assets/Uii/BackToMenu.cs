using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class BackToMenu : MonoBehaviour
{
    [SerializeField] private Button backBtn;

    [Header("Sound")]
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField][Range(0f,1f)] private float uiSoundVolume = 0.6f;
    [SerializeField] private bool uiPlayOnAwake = false;

    private bool isLoading = false;
    private static AudioSource persistentSfxSource;

    private void Start()
    {
        EnsurePersistentSource();
        if (backBtn != null)
            backBtn.onClick.AddListener(OnBackClicked);
    }

    private void EnsurePersistentSource()
    {
        if (persistentSfxSource == null)
        {
            GameObject go = new GameObject("BackBtnSFX_Persistent");
            DontDestroyOnLoad(go);
            persistentSfxSource = go.AddComponent<AudioSource>();
        }

        persistentSfxSource.enabled = true;
        persistentSfxSource.playOnAwake = uiPlayOnAwake;
        persistentSfxSource.loop = false;
        persistentSfxSource.spatialBlend = 0f;
        persistentSfxSource.volume = uiSoundVolume;
        persistentSfxSource.priority = 0; // highest priority to avoid being culled
        persistentSfxSource.ignoreListenerPause = true;
        persistentSfxSource.ignoreListenerVolume = false;
        persistentSfxSource.bypassEffects = true;
        persistentSfxSource.bypassListenerEffects = true;
        persistentSfxSource.bypassReverbZones = true;
        persistentSfxSource.dopplerLevel = 0f;
        persistentSfxSource.rolloffMode = AudioRolloffMode.Linear;
    }

    private void OnBackClicked()
    {
        if (isLoading) return;
        isLoading = true;
        if (backBtn != null) backBtn.interactable = false;

        EnsurePersistentSource();
        float delay = 0.12f;
        if (buttonClickSound != null && persistentSfxSource != null)
        {
            persistentSfxSource.PlayOneShot(buttonClickSound, uiSoundVolume);
            delay = Mathf.Max(delay, buttonClickSound.length + 0.02f);
        }

        StartCoroutine(LoadMenuAfterDelay(delay));
    }

    private IEnumerator LoadMenuAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        SceneManager.LoadScene("MenuScene");
    }
}