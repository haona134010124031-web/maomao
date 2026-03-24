using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SimpleTween : MonoBehaviour
{
    public static SimpleTween Instance { get; private set; }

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

    // Scale animation
    public static void Scale(GameObject target, Vector3 to, float duration,
        System.Action onComplete = null)
    {
        if (Instance == null) CreateInstance();
        Instance.StartCoroutine(Instance.ScaleRoutine(target, to, duration, onComplete));
    }

    private IEnumerator ScaleRoutine(GameObject target, Vector3 to, float duration,
        System.Action onComplete)
    {
        if (target == null) yield break;
        Vector3 from = target.transform.localScale;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            // EaseOutBack curve
            float c1 = 1.70158f;
            float c3 = c1 + 1f;
            float ease = 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);

            if (target == null) yield break;
            target.transform.localScale = Vector3.LerpUnclamped(from, to, ease);
            yield return null;
        }

        if (target != null) target.transform.localScale = to;
        onComplete?.Invoke();
    }

    // Alpha animation for CanvasGroup
    public static void AlphaCanvas(CanvasGroup cg, float to, float duration,
        System.Action onComplete = null)
    {
        if (Instance == null) CreateInstance();
        Instance.StartCoroutine(Instance.AlphaRoutine(cg, to, duration, onComplete));
    }

    private IEnumerator AlphaRoutine(CanvasGroup cg, float to, float duration,
        System.Action onComplete)
    {
        if (cg == null) yield break;
        float from = cg.alpha;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            if (cg == null) yield break;
            cg.alpha = Mathf.Lerp(from, to, t);
            yield return null;
        }

        if (cg != null) cg.alpha = to;
        onComplete?.Invoke();
    }

    // Move Y animation
    public static void MoveY(GameObject target, float toY, float duration,
        System.Action onComplete = null)
    {
        if (Instance == null) CreateInstance();
        Instance.StartCoroutine(Instance.MoveYRoutine(target, toY, duration, onComplete));
    }

    private IEnumerator MoveYRoutine(GameObject target, float toY, float duration,
        System.Action onComplete)
    {
        if (target == null) yield break;
        Vector3 from = target.transform.position;
        Vector3 to = new Vector3(from.x, toY, from.z);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            if (target == null) yield break;
            target.transform.position = Vector3.Lerp(from, to, t);
            yield return null;
        }

        if (target != null) target.transform.position = to;
        onComplete?.Invoke();
    }

    // Move Local
    public static void MoveLocal(GameObject target, Vector3 to, float duration,
        int loopCount = 0, System.Action onComplete = null)
    {
        if (Instance == null) CreateInstance();
        Instance.StartCoroutine(Instance.MoveLocalRoutine(target, to, duration, loopCount, onComplete));
    }

    private IEnumerator MoveLocalRoutine(GameObject target, Vector3 to, float duration,
        int loopCount, System.Action onComplete)
    {
        if (target == null) yield break;
        Vector3 from = target.transform.localPosition;

        for (int loop = 0; loop <= loopCount; loop++)
        {
            float elapsed = 0f;
            Vector3 start = (loop % 2 == 0) ? from : to;
            Vector3 end = (loop % 2 == 0) ? to : from;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                if (target == null) yield break;
                target.transform.localPosition = Vector3.Lerp(start, end, t);
                yield return null;
            }
        }

        if (target != null) target.transform.localPosition = from;
        onComplete?.Invoke();
    }

    // Cancel all tweens on target
    public static void Cancel(GameObject target)
    {
        if (Instance != null) Instance.StopAllCoroutines();
    }

    private static void CreateInstance()
    {
        GameObject go = new GameObject("SimpleTween");
        Instance = go.AddComponent<SimpleTween>();
        DontDestroyOnLoad(go);
    }
}