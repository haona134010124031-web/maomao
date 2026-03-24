using UnityEngine;
using TMPro;

[RequireComponent(typeof(CanvasGroup))]
public class FloatingText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private float moveSpeed = 150f;
    [SerializeField] private float lifetime = 0.9f;

    private CanvasGroup canvasGroup;
    private float timer;

    public void Setup(string text, Color color)
    {
        if (label == null) label = GetComponentInChildren<TextMeshProUGUI>();
        label.text = text;
        label.color = color;
        canvasGroup = GetComponent<CanvasGroup>();
        timer = 0f;

        float scale = Random.Range(0.8f, 1.3f);
        transform.localScale = Vector3.one * scale;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        if (canvasGroup != null)
            canvasGroup.alpha = 1f - (timer / lifetime);

        if (timer >= lifetime) Destroy(gameObject);
    }
}