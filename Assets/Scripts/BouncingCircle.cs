using UnityEngine;

public class BouncingCircle : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    private Rigidbody2D rb;
    private int moveDirection = 1; // 1 = 向右, -1 = 向左

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f; // 假如不需要垂直掉落
        rb.linearVelocity = new Vector2(moveSpeed * moveDirection, 0f);
    }

    private void FixedUpdate()
    {
        // 每一幀都維持固定速度與方向
        rb.linearVelocity = new Vector2(moveSpeed * moveDirection, 0f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 偵測碰撞對象是否為牆壁
        if (collision.gameObject.CompareTag("Wall"))
        {
            // 反轉方向
            moveDirection *= -1;

            // 翻轉圖像（可選）
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }
}
