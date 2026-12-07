using UnityEngine;

/// <summary>
/// Cuộn nền vô tận theo chiều ngang bằng 2 Sprite nối đuôi nhau (Looping Background).
/// Đặt script này lên GameObject cha chứa 2 Sprite con có cùng kích thước.
/// </summary>
public class LoopingBackground : MonoBehaviour
{
    [Header("2 Sprite nối đuôi nhau")]
    [SerializeField] private SpriteRenderer firstSprite;
    [SerializeField] private SpriteRenderer secondSprite;

    [Header("Cài đặt tốc độ")]
    [SerializeField, Min(0f)] private float scrollSpeed = 2f;
    [SerializeField] private bool isScrolling = true;

    private float spriteWidth;
    private float wrapThresholdX;
    private float speedMultiplier = 1f;

    public float ScrollSpeed
    {
        get => scrollSpeed;
        set => scrollSpeed = Mathf.Max(0f, value);
    }

    public bool IsScrolling
    {
        get => isScrolling;
        set => isScrolling = value;
    }

    public float SpeedMultiplier
    {
        get => speedMultiplier;
        set => speedMultiplier = Mathf.Max(0f, value);
    }

    private void Awake()
    {
        if (firstSprite == null || secondSprite == null)
        {
            SpriteRenderer[] sprites = GetComponentsInChildren<SpriteRenderer>();
            if (sprites.Length >= 2)
            {
                firstSprite = sprites[0];
                secondSprite = sprites[1];
            }
        }

        if (firstSprite == null || secondSprite == null)
        {
            enabled = false;
            return;
        }

        float parentScaleX = Mathf.Abs(transform.lossyScale.x);
        if (parentScaleX <= Mathf.Epsilon)
        {
            parentScaleX = 1f;
        }

        spriteWidth = firstSprite.bounds.size.x / parentScaleX;
        if (spriteWidth <= Mathf.Epsilon)
        {
            enabled = false;
            return;
        }

        Vector3 firstPos = firstSprite.transform.localPosition;
        wrapThresholdX = firstPos.x - spriteWidth;

        // Căn tấm thứ 2 sát ngay sau mép phải tấm thứ 1 để không hở khe
        secondSprite.transform.localPosition = new Vector3(
            firstPos.x + spriteWidth,
            firstPos.y,
            firstPos.z
        );
    }

    private void Update()
    {
        if (!isScrolling || scrollSpeed <= 0f || speedMultiplier <= 0f)
        {
            return;
        }

        float moveDelta = scrollSpeed * speedMultiplier * Time.deltaTime;
        Transform firstTransform = firstSprite.transform;
        Transform secondTransform = secondSprite.transform;

        Vector3 firstPos = firstTransform.localPosition;
        Vector3 secondPos = secondTransform.localPosition;

        firstPos.x -= moveDelta;
        secondPos.x -= moveDelta;

        // Khi một tấm trôi hết sang trái, nối nó sát vào mép phải tấm còn lại
        while (firstPos.x <= wrapThresholdX || secondPos.x <= wrapThresholdX)
        {
            if (firstPos.x <= secondPos.x)
            {
                firstPos.x = secondPos.x + spriteWidth;
            }
            else
            {
                secondPos.x = firstPos.x + spriteWidth;
            }
        }

        firstTransform.localPosition = firstPos;
        secondTransform.localPosition = secondPos;
    }
}
