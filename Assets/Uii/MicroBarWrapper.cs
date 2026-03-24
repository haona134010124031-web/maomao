using UnityEngine;
using Microlight.MicroBar;

/// <summary>
/// Wrapper goi MicroBar API dung.
/// Initialize(maxValue) roi UpdateBar(currentValue).
/// </summary>
public class MicroBarWrapper : MonoBehaviour
{
    [Header("Keo MicroBar component vao day")]
    [SerializeField] private MicroBar bar;

    private float maxValue = 1f;
    private bool initialized = false;

    /// <summary>
    /// Khoi tao bar. Goi 1 lan.
    /// current: gia tri hien tai
    /// max: gia tri toi da
    /// </summary>
    public void Initialize(float current, float max)
    {
        if (bar == null) return;

        maxValue = max > 0 ? max : 1f;
        float clamped = Mathf.Clamp(current, 0, maxValue);

        // MicroBar.Initialize(maxValue) set current = max
        bar.Initialize(maxValue);

        // Sau do UpdateBar ve gia tri thuc
        bar.UpdateBar(clamped, true);  // true = skip animation lan dau

        initialized = true;
    }

    /// <summary>
    /// Cap nhat gia tri bar
    /// current: gia tri hien tai
    /// max: gia tri toi da
    /// </summary>
    public void UpdateValue(float current, float max)
    {
        if (bar == null) return;

        // Neu chua init, init truoc
        if (!initialized)
        {
            Initialize(current, max);
            return;
        }

        // Neu max thay doi, cap nhat max
        if (Mathf.Abs(max - maxValue) > 0.01f)
        {
            maxValue = max > 0 ? max : 1f;
            bar.SetNewMaxHP(maxValue, true);
        }

        float clamped = Mathf.Clamp(current, 0, maxValue);

        // Xac dinh animation type: tang = Heal, giam = Damage
        if (clamped > bar.CurrentValue)
            bar.UpdateBar(clamped, Microlight.MicroBar.UpdateAnim.Heal);
        else
            bar.UpdateBar(clamped, Microlight.MicroBar.UpdateAnim.Damage);
    }

    /// <summary>
    /// Reset bar ve 0 ngay lap tuc (khong animation)
    /// </summary>
    public void ResetBar(float max)
    {
        if (bar == null) return;
        maxValue = max > 0 ? max : 1f;
        bar.SetNewMaxHP(maxValue, true);
        bar.UpdateBar(0f, true);
    }
}