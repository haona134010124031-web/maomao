using UnityEngine;
using UnityEngine.EventSystems;

public class UIAnimator : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float pressScale = 0.9f;
    [SerializeField] private float animDuration = 0.1f;

    private Vector3 originalScale;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SimpleTween.Cancel(gameObject);
        SimpleTween.Scale(gameObject, originalScale * pressScale, animDuration);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        SimpleTween.Cancel(gameObject);
        SimpleTween.Scale(gameObject, originalScale, animDuration);
    }

    public static void PunchScale(GameObject target, float punch = 1.2f)
    {
        Vector3 orig = target.transform.localScale;
        SimpleTween.Scale(target, orig * punch, 0.1f, () =>
            SimpleTween.Scale(target, orig, 0.15f));
    }

    public static void ShakePosition(GameObject target, float intensity = 10f)
    {
        Vector3 orig = target.transform.localPosition;
        SimpleTween.Cancel(target);
        Vector3 offset = Random.insideUnitSphere * intensity;
        offset.z = 0;
        SimpleTween.MoveLocal(target, orig + offset, 0.05f, 6, null);
    }
}