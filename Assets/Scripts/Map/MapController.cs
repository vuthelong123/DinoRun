using UnityEngine;

/// <summary>
/// Điều khiển tốc độ chung và trạng thái chạy/dừng của toàn bộ các lớp map Parallax.
/// </summary>
public class MapController : MonoBehaviour
{
    [Header("Điều khiển chung toàn bộ map")]
    [SerializeField, Min(0f)] private float globalSpeedMultiplier = 1f;
    [SerializeField] private bool isScrolling = true;
    [SerializeField] private LoopingBackground[] layers;

    public float GlobalSpeedMultiplier => globalSpeedMultiplier;
    public bool IsScrolling => isScrolling;

    private void Awake()
    {
        if (layers == null || layers.Length == 0)
        {
            layers = GetComponentsInChildren<LoopingBackground>();
        }

        ApplySettings();
    }

    private void OnValidate()
    {
        if (layers == null || layers.Length == 0)
        {
            layers = GetComponentsInChildren<LoopingBackground>();
        }

        ApplySettings();
    }

    public void SetSpeedMultiplier(float multiplier)
    {
        globalSpeedMultiplier = Mathf.Max(0f, multiplier);
        ApplySettings();
    }

    public void SetScrolling(bool scrolling)
    {
        isScrolling = scrolling;
        ApplySettings();
    }

    private void ApplySettings()
    {
        if (layers == null)
        {
            return;
        }

        for (int i = 0; i < layers.Length; i++)
        {
            if (layers[i] == null)
            {
                continue;
            }

            layers[i].SpeedMultiplier = globalSpeedMultiplier;
            layers[i].IsScrolling = isScrolling;
        }
    }
}
