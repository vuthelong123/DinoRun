using UnityEngine;

/// <summary>
/// Thành phần gắn lên mỗi chướng ngại vật / quái (Crate, Frog, Eagle).
/// Di chuyển từ phải sang trái và tự trả về Object Pool khi đi ra ngoài màn hình.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class Hazard : MonoBehaviour
{
    [Header("Di chuyển & Thu hồi về Pool")]
    [SerializeField, Min(0.1f)] private float speedMultiplier = 1f;
    [SerializeField] private float despawnX = -11.5f;

    private ObstaclePool ownerPool;
    private Animator animator;
    private float currentBaseSpeed = 5f;
    private bool isMoving = true;

    public float SpeedMultiplier => speedMultiplier;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void OnSpawnFromPool(ObstaclePool pool, float baseSpeed, Vector3 spawnPosition)
    {
        ownerPool = pool;
        currentBaseSpeed = baseSpeed;
        isMoving = true;
        transform.position = spawnPosition;

        if (animator != null)
        {
            animator.speed = 1f;
        }
    }

    public void SetBaseSpeed(float baseSpeed)
    {
        currentBaseSpeed = Mathf.Max(0f, baseSpeed);
    }

    public void SetMoving(bool moving)
    {
        isMoving = moving;
        if (animator != null)
        {
            animator.speed = moving ? 1f : 0f;
        }
    }

    public void ReturnToPool()
    {
        if (ownerPool != null)
        {
            ownerPool.Return(this);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (!isMoving)
        {
            return;
        }

        float moveDelta = currentBaseSpeed * speedMultiplier * Time.deltaTime;
        Vector3 pos = transform.position;
        pos.x -= moveDelta;
        transform.position = pos;

        if (pos.x <= despawnX)
        {
            ReturnToPool();
        }
    }
}
