using UnityEngine;
using UnityEngine.SceneManagement;

public class Bird : MonoBehaviour
{
    public float jumpForce = 5f;
    private Rigidbody2D rb;
    private Animator animator; // Thêm animator
    private float tiltSmooth = 5f;
    private Quaternion upRotation;
    private Quaternion downRotation;

    private bool isDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>(); // Lấy animator gắn trên chim

        upRotation = Quaternion.Euler(0, 0, 35);
        downRotation = Quaternion.Euler(0, 0, -10);
        Time.timeScale = 0f; // Dừng game lúc bắt đầu
    }

    void Update()
    {
        if (isDead)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            transform.rotation = upRotation;

            animator.SetTrigger("Flap"); // Gọi animation vỗ cánh

            Time.timeScale = 1f; // Bắt đầu game khi nhấn phím Space
        }

        transform.rotation = Quaternion.Lerp(transform.rotation, downRotation, tiltSmooth * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Pipe"))
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;

        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        Debug.Log("Game Over!");

        Time.timeScale = 0f;
    }
}
