using UnityEngine;

public class PipeMovement : MonoBehaviour
{
    public float speed = 2f;
    public float leftLimit = -15f;

    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x < leftLimit)
        {
            Destroy(gameObject); // hoặc dùng Object Pool để tái sử dụng
        }
    }
}
