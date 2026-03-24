using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PopupManager : MonoBehaviour
{
    public static PopupManager Instance { get; private set; }

    [Header("Popup Panel")]
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private TextMeshProUGUI popupTitle;
    [SerializeField] private TextMeshProUGUI popupMessage;
    [SerializeField] private Button popupCloseBtn;
    [SerializeField] private Image popupBackground;

    [Header("Toast")]
    [SerializeField] private GameObject toastPanel;
    [SerializeField] private TextMeshProUGUI toastText;

    [Header("Colors")]
    [SerializeField] private Color successColor = new Color(0.2f, 0.8f, 0.2f);
    [SerializeField] private Color errorColor = new Color(0.9f, 0.2f, 0.2f);
    [SerializeField] private Color infoColor = new Color(0.2f, 0.6f, 1f);
    [SerializeField] private Color jackpotColor = new Color(1f, 0.84f, 0f);

    private void Awake()
    {
        Instance = this;
        if (popupPanel != null) popupPanel.SetActive(false);
        if (toastPanel != null) toastPanel.SetActive(false);
        if (popupCloseBtn != null) popupCloseBtn.onClick.AddListener(ClosePopup);
    }

    public void ShowPopup(string title, string message, PopupType type = PopupType.Info)
    {
        if (popupPanel == null) return;
        popupTitle.text = title;
        popupMessage.text = message;

        Color c = type switch
        {
            PopupType.Success => successColor,
            PopupType.Error => errorColor,
            PopupType.Jackpot => jackpotColor,
            _ => infoColor
        };
        popupBackground.color = new Color(c.r, c.g, c.b, 0.95f);
        popupPanel.SetActive(true);
        popupPanel.transform.localScale = Vector3.zero;
        SimpleTween.Scale(popupPanel, Vector3.one, 0.3f);
    }

    public void ClosePopup()
    {
        SimpleTween.Scale(popupPanel, Vector3.zero, 0.2f, () =>
            popupPanel.SetActive(false));
    }

    public void ShowToast(string message, float duration = 2f)
    {
        StartCoroutine(ToastRoutine(message, duration));
    }

    private IEnumerator ToastRoutine(string message, float duration)
    {
        if (toastPanel == null) yield break;
        toastText.text = message;
        toastPanel.SetActive(true);

        CanvasGroup cg = toastPanel.GetComponent<CanvasGroup>();
        if (cg == null) cg = toastPanel.AddComponent<CanvasGroup>();

        cg.alpha = 0f;
        SimpleTween.AlphaCanvas(cg, 1f, 0.2f);
        yield return new WaitForSeconds(duration);
        SimpleTween.AlphaCanvas(cg, 0f, 0.3f, () =>
            toastPanel.SetActive(false));
    }
}

public enum PopupType { Info, Success, Error, Jackpot }