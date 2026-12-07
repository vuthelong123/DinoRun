using UnityEngine;

/// <summary>
/// Chuyển đổi mượt giữa Ngày và Đêm dựa theo mốc điểm (mặc định mỗi 100 điểm:
/// 0-99 Ngày, 100-199 Đêm, 200-299 Ngày, ... lặp liên tục).
/// </summary>
public class DayNightCycle : MonoBehaviour
{
    [Header("Mốc điểm & Thời gian chuyển màu")]
    [SerializeField, Min(10)] private int scoreInterval = 100;
    [SerializeField, Min(0.05f)] private float transitionDuration = 1.2f;

    [Header("Tham chiếu các lớp Map & Camera")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private SpriteRenderer skyRenderer;
    [SerializeField] private SpriteRenderer[] cloudRenderers;
    [SerializeField] private SpriteRenderer[] mountainRenderers;
    [SerializeField] private SpriteRenderer[] groundRenderers;

    [Header("Màu Ban Ngày")]
    [SerializeField] private Color dayCameraColor = new Color(87f / 255f, 127f / 255f, 157f / 255f, 1f);
    [SerializeField] private Color daySkyColor = Color.white;
    [SerializeField] private Color dayCloudColor = Color.white;
    [SerializeField] private Color dayMountainColor = Color.white;
    [SerializeField] private Color dayGroundColor = Color.white;

    [Header("Màu Ban Đêm")]
    [SerializeField] private Color nightCameraColor = new Color(13f / 255f, 21f / 255f, 38f / 255f, 1f);
    [SerializeField] private Color nightSkyColor = new Color(29f / 255f, 43f / 255f, 74f / 255f, 1f);
    [SerializeField] private Color nightCloudColor = new Color(68f / 255f, 88f / 255f, 122f / 255f, 1f);
    [SerializeField] private Color nightMountainColor = new Color(56f / 255f, 67f / 255f, 102f / 255f, 1f);
    [SerializeField] private Color nightGroundColor = new Color(79f / 255f, 93f / 255f, 120f / 255f, 1f);

    private bool isNight;
    private float nightBlend; // 0 = Ngày, 1 = Đêm

    public bool IsNight => isNight;
    public float NightBlend => nightBlend;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        ApplyColors(0f);
    }

    private void Update()
    {
        float target = isNight ? 1f : 0f;
        if (Mathf.Approximately(nightBlend, target))
        {
            return;
        }

        float step = Time.deltaTime / Mathf.Max(0.05f, transitionDuration);
        nightBlend = Mathf.MoveTowards(nightBlend, target, step);
        ApplyColors(nightBlend);
    }

    /// <summary>
    /// Cập nhật trạng thái Ngày / Đêm theo điểm hiện tại (mỗi scoreInterval điểm đổi 1 lần).
    /// </summary>
    public void UpdateForScore(int score)
    {
        int phase = Mathf.Max(0, score) / Mathf.Max(1, scoreInterval);
        isNight = (phase % 2) == 1;
    }

    /// <summary>
    /// Đưa map về Ban Ngày ngay lập tức (dùng khi bắt đầu hoặc Restart game).
    /// </summary>
    public void ResetToDayImmediate()
    {
        isNight = false;
        nightBlend = 0f;
        ApplyColors(0f);
    }

    private void ApplyColors(float t)
    {
        if (targetCamera != null)
        {
            targetCamera.backgroundColor = Color.Lerp(dayCameraColor, nightCameraColor, t);
        }

        if (skyRenderer != null)
        {
            skyRenderer.color = Color.Lerp(daySkyColor, nightSkyColor, t);
        }

        SetRenderersColor(cloudRenderers, Color.Lerp(dayCloudColor, nightCloudColor, t));
        SetRenderersColor(mountainRenderers, Color.Lerp(dayMountainColor, nightMountainColor, t));
        SetRenderersColor(groundRenderers, Color.Lerp(dayGroundColor, nightGroundColor, t));
    }

    private static void SetRenderersColor(SpriteRenderer[] renderers, Color color)
    {
        if (renderers == null)
        {
            return;
        }

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
            {
                renderers[i].color = color;
            }
        }
    }
}
