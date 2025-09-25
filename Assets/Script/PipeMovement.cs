using UnityEngine;

public class PipeMovement : MonoBehaviour
{
    public float speed = 2f;
    public float leftLimit = -15f;

    void Update()
    {
         if (transform.position.x <= -4f)
    {
        Destroy(gameObject); // Xoá cột khi nó ra khỏi màn hình bên trái
    }

    // Di chuyển cột sang trái (nếu bạn chưa có phần này)
    transform.position += Vector3.left * speed * Time.deltaTime;
        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x < leftLimit)
        {
            Destroy(gameObject); // hoặc dùng Object Pool để tái sử dụng
        }
    }
}
